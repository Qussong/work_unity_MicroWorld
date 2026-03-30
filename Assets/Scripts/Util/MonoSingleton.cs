using System;
using UnityEngine;

/// <summary>
/// MonoBehaviour 상속 싱글톤 베이스 클래스
/// </summary>
public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    #region 필드

    /// <summary>
    /// 싱글톤 인스턴스 저장 변수
    /// 프로그램에서 하나의 인스턴스만 존재하기 위한 static 멤버 변수
    /// </summary>
    private static T _instance;
    /// <summary>
    /// 멀티스레드 환경에서 안전 접근 보장을 위한 잠금 객체
    /// lock(_lock) 블록 안에 들어간 스레드가 동시에 Instance 에 접근할 때 중복 생성을 방지함
    /// readonly 로 선언하여 이 객체 자체가 교체되지 않도록 보장
    /// </summary>
    protected static readonly object _lock = new object();
    /// <summary>
    /// 애플리케이션 종료 플래그
    /// Unity 의 종료 시 컴포넌트 파괴 순서가 불확실하기에
    /// 종료 중에 Instance 접근 시 새 컴포넌트가 생성되는 것을 방지
    /// OnApplicationQuit() 에서 true 설정됨
    /// </summary>
    private static bool _isApplicationQuitting = false;

    #endregion

    #region 프로퍼티

    /// <summary>
    /// 싱글톤 인스턴스 접근자
    /// </summary>
    public static T Instance
    {
        get
        {
            if (true == _isApplicationQuitting)
            {
                return null;
            }

            lock (_lock)
            {
                if (null == _instance)
                {
                    // 현재 프리팹에서 찾기(싱글톤이 없는 경우)
                    _instance = FindAnyObjectByType<T>();

                    if (null == _instance)
                    {
                        // 새 GameObject 생성 후 컴포넌트 추가
                        GameObject singletonObj = new GameObject();
                        _instance = singletonObj.AddComponent<T>();
                        singletonObj.name = $"[Singleton] {typeof(T)}";

                        // 씬 전환시 객체 유지
                        DontDestroyOnLoad(singletonObj);
                    }
                }

                return _instance;
            }
        }
    }

    /// <summary>
    /// 인스턴스 존재 여부 확인 (인스턴스 생성 방지)
    /// </summary>
    public static bool HasInstance => null != _instance;

    #endregion

    #region 프로퍼티 이벤트 함수

    /// <summary>
    /// 싱글톤 초기화
    /// </summary>
    protected virtual void Awake()
    {
        if (null == _instance)
        {
            _instance = this as T;
            DontDestroyOnLoad(gameObject);
            OnSingletonAwake();
        }
        else if (this != _instance)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 앱 종료 시 자동 호출
    /// </summary>
    private void OnApplicationQuit()
    {
        _isApplicationQuitting = true;
        OnSingletonApplicationQuit();
    }

    /// <summary>
    /// 싱글톤 파괴
    /// 컴포넌트 파괴 시 자동호출
    /// </summary>
    private void OnDestroy()
    {
        if (this == _instance)
        {
            OnSingletonDestroy();
            _instance = null;
        }
    }

    #endregion

    #region 추상 함수

    /// <summary>
    /// 싱글톤 초기화 시 호출되는 가상 메서드
    /// 자식클래스에서 오버라이드하여 초기화 로직 구현
    /// </summary>
    protected abstract void OnSingletonAwake();

    /// <summary>
    /// 자식클래스에서 오버라이드하여 종료 구현
    /// </summary>
    protected abstract void OnSingletonApplicationQuit();

    /// <summary>
    /// 싱글톤 파괴 시 호출되는 가상 메서드
    /// 자식클래스에서 오버라이드하여 정리 로직 구현
    /// </summary>
    protected abstract void OnSingletonDestroy();

    #endregion

}
