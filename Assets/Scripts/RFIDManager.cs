using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class RFIDManager : MonoBehaviour
{
    private TcpListener server;
    private TcpClient client;
    private NetworkStream stream;
    private Thread listenerThread;
    private Thread receiveThread;
    private bool isRunning = false;

    [SerializeField] private int port;
    // [SerializeField] private Dalssu dalsu;

    [Header("수신된 데이터 처리")]
    private string receivedUID = "";
    private string receivedData = "";
    private bool hasNewData = false;
    //private Queue<string> receiveQueue = ;
    Queue<string> stringQueue = new Queue<string>();

    private int _rfidIdx = -1;

    public int GetRFIDIdx() { return _rfidIdx; }
    public void ResetRFIDIdx() { _rfidIdx = -1; }
    private int CheckUID()
    {
        int result = -1;
        string value = receivedUID.Trim().Replace("\r", "").Replace("\n", "");

        switch (value)
        {
            // 전시_대뇌피질
            case "9DC3B709530104E0":
                result = 0;
                break;
            // 전시_해마
            case "5B2DB809530104E0":
                result = 1;
                break;
            // 전시_측두엽
            case "312BB809530104E0":
                result = 2;
                break;
            // 전시_뇌
            case "2D01B809530104E0":
                result = 3;
                break;
            // 체험_표본미생물
            case "EE00B809530104E0":
                result = 4;
                break;
            // 체험_표본미세먼지
            case "6C01B809530104E0":
                result = 5;
                break;
            // 체험_표본현미경
            case "DDC3B709530104E0":
                result = 6;
                break;
            // 체험_뇌
            case "5DC3B709530104E0":
                result = 7;
                break;
        }

        return result;
    }


    void Start()
    {
        StartServer();
    }

    void StartServer()
    {
        try
        {
            server = new TcpListener(IPAddress.Any, port);
            server.Start();
            isRunning = true;

            listenerThread = new Thread(ListenForClients);
            listenerThread.IsBackground = true;
            listenerThread.Start();

            Debug.Log($"서버 시작: 포트 {port}");
        }
        catch (Exception e)
        {
            Debug.LogError($"서버 시작 실패: {e.Message}");
        }
    }

    void ListenForClients()
    {
        while (isRunning)
        {
            try
            {
                Debug.Log("클라이언트 대기 중...");

                // 새 클라이언트 대기 (블로킹)
                TcpClient newClient = server.AcceptTcpClient();

                // 기존 클라이언트 정리
                CloseClient();

                // 새 클라이언트 설정
                client = newClient;
                stream = client.GetStream();
                Debug.Log("클라이언트 연결됨!");

                // 수신 스레드 시작
                receiveThread = new Thread(ReceiveData);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"네트워크 오류: {e.Message}");
                Thread.Sleep(1000);
            }
        }
    }

    void ReceiveData()
    {
        byte[] buffer = new byte[1024];

        while (isRunning && client != null && client.Connected)
        {
            try
            {
                if (stream.DataAvailable)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        ProcessMessage(message);
                    }
                }
                Thread.Sleep(10);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"네트워크 오류: {e.Message}");
                break;
            }
        }

        Debug.Log("클라이언트 연결 종료. 재연결 대기 중...");
        CloseClient();
    }

    void CloseClient()
    {
        try
        {
            if (stream != null)
            {
                stream.Close();
                stream = null;
            }
            if (client != null)
            {
                client.Close();
                client = null;
            }
        }
        catch { }
    }

    void ProcessMessage(string message)
    {
        try
        {
            message = message.Trim();
            if (message.StartsWith("{") && message.EndsWith("}"))
            {
                RFIDData data = JsonUtility.FromJson<RFIDData>(message);

                lock (this)
                {
                    receivedUID = data.uid;
                    receivedData = data.data;
                    hasNewData = true;
                }

                Debug.Log($"수신됨: UID={data.uid}, Data={data.data}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"메시지 처리 오류: {e.Message}");
        }
    }

    void Update()
    {
        if (hasNewData)
        {
            lock (this)
            {
                hasNewData = false;
                Debug.Log($"Unity에서 처리: UID={receivedUID}, Data={receivedData}");

                _rfidIdx = CheckUID();
                if (-1 != _rfidIdx)
                {
                    if (VideoManager.Instance._bContentPlaying)
                    {
                        // 재생 중이면 다른 영상으로 교체
                        VideoManager.Instance.SwitchVideo(_rfidIdx);
                    }
                    else
                    {
                        // 대기 상태에서 새 영상 재생
                        VideoManager.Instance._bContentPlaying = true;
                        NavigationManager.Instance.GoTo<ContentState>();
                    }
                }
                else
                {
                    Debug.Log("No Match UID");
                }
            }
        }
    }

    void OnDestroy()
    {
        isRunning = false;

        CloseClient();

        if (server != null)
        {
            server.Stop();
        }

        if (listenerThread != null && listenerThread.IsAlive)
        {
            listenerThread.Abort();
        }

        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Abort();
        }

        Debug.Log("서버 종료");
    }

    [Serializable]
    public class RFIDData
    {
        public string uid;
        public string data;
    }
}
