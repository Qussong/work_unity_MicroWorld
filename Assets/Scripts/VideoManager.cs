using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// 비디오 재생을 제어하는 싱글톤 매니저 클래스
/// </summary>
public class VideoManager : MonoSingleton<VideoManager>
{
    [Header("=== UI 설정 ===")]
    public RawImage _rawImage;              // 비디오 표시할 RawImage

    [Header("=== 비디오 설정 ===")]
    public int _resolutionWidth;            // 비디오 렌더링 가로 해상도
    public int _resolutionHeight;           // 비디오 렌더링 세로 해상도

    private VideoPlayer _videoPlayer;       // 비디오 재생을 담당하는 컴포넌트
    private RenderTexture _renderTexture;   // 비디오 렌더링에 사용하는 텍스처 저장

    public Action<VideoPlayer> _videoEndHandler;    // 비디오 재생 완료 시 호출되는 이벤트 핸들러

    [Header("RFID")]
    public RFIDManager _rfidManager;
    public List<string> _videoNameList = new List<string>();
    public bool _bContentPlaying = false;
    private int _currentVideoIdx = -1;      // 현재 재생 중인 영상 인덱스

    #region 프로퍼티 이벤트 함수 + 추상 함수 구현

    /// <summary>
    /// VideoPlayer 및 RenderTexture 설정
    /// </summary>
    protected override void OnSingletonAwake()
    {
        // RenderTexture 설정 (비디오 렌더링 성능 향상)
        _renderTexture = new RenderTexture(_resolutionWidth, _resolutionHeight, 0);

        // VideoPlayer 컴포넌트 추가 및 설정
        _videoPlayer = gameObject.AddComponent<VideoPlayer>();
        _videoPlayer.targetTexture = _renderTexture;    // 비디오 출력 대상을 RenderTexture에 할당
        _videoPlayer.playOnAwake = false;               // 시작 시 자동 재생 금지
        _videoPlayer.isLooping = false;                 // 반복 재생 금지

        // RawImage에 RenderTexture 적용 (화면에 표시)
        _rawImage.texture = _renderTexture;

        // 비디오 재생 완료 이벤트 등록
        _videoPlayer.loopPointReached += (vp) =>
        {
            _bContentPlaying = false;
            _currentVideoIdx = -1;
            ResetVideo();
            _videoEndHandler?.Invoke(vp);
        };
    }

    protected override void OnSingletonApplicationQuit()
    {
        // 앱 종료 시 정리 작업 (필요 시 추가)
    }

    protected override void OnSingletonDestroy()
    {
        // 컴포넌트 파괴 시 정리 작업 (필요 시 추가)
    }

    #endregion

    #region 외부 호출 함수

    /// <summary>
    /// 비디오 재생 시작
    /// </summary>
    public void PlayVideo()
    {
        int idx = _rfidManager.GetRFIDIdx();
        _rfidManager.ResetRFIDIdx();

        PlayVideoByIndex(idx);
    }

    /// <summary>
    /// 현재 영상을 멈추고 다른 인덱스의 영상으로 교체 재생
    /// </summary>
    public void SwitchVideo(int newIdx)
    {
        if (newIdx == _currentVideoIdx) return;

        _videoPlayer.Stop();
        ClearRenderTexture();
        PlayVideoByIndex(newIdx);
    }

    /// <summary>
    /// 비디오 현재 재생 상태 확인
    /// </summary>
    public bool IsVideoPlaying()
    {
        return _videoPlayer.isPlaying;
    }

    /// <summary>
    /// 비디오 재생 후 화면 초기화 (검은색 화면으로)
    /// </summary>
    public void ResetVideo()
    {
        _videoPlayer.Stop();

        // RenderTexture 를 검정색으로 Clear
        ClearRenderTexture();
    }

    #endregion

    #region 내부 호출 함수

    /// <summary>
    /// 인덱스로 영상 재생 (내부 공통 로직)
    /// </summary>
    private void PlayVideoByIndex(int idx)
    {
        _currentVideoIdx = idx;

        string videoName = _videoNameList[idx];
        string videoPath = Path.Combine(Application.streamingAssetsPath, videoName);
        _videoPlayer.url = videoPath;

        _videoPlayer?.Play();
    }

    /// <summary>
    /// RenderTexture를 검정색으로 클리어
    /// 비디오 재생 후 화면 초기화되도록
    /// </summary>
    private void ClearRenderTexture()
    {
        RenderTexture.active = _renderTexture;  // 작업용 RenderTexture 설정 (활성화)
        GL.Clear(true, true, Color.black);      // 검정색으로 클리어
        RenderTexture.active = null;            // 작업 완료, 활성 초기화
    }

    #endregion

}
