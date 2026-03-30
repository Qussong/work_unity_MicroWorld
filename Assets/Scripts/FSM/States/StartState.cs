using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class StartState : BaseState<StartState, StartView>
{
    private bool _bSet = false;

    public StartState(StartView view) : base(view)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (false == _bSet)
        {
            _bSet = true;

            // vp Set
            // RenderTexture 생성 (비디오 출력을 담을 버퍼)
            RenderTexture renderTexture = new RenderTexture(1920, 1080, 0);

            // VideoPlayer 컴포넌트 추가 및 설정
            string videoPath = Path.Combine(Application.streamingAssetsPath, _view._videoName);
            _view._vp.url = videoPath;                   // 비디오 파일 경로 설정
            _view._vp.targetTexture = renderTexture;    // 비디오 출력 대상을 RenderTexture로 지정
            _view._vp.playOnAwake = false;               // 시작 시 자동 재생 방지
            _view._vp.isLooping = true;                 // 반복 재생 설정

            // RawImage에 RenderTexture 연결 (화면에 표시)
            _view._rawImage.texture = renderTexture;

            // VideoManager Set
            VideoManager.Instance._videoEndHandler += (vp) => NavigationManager.Instance.GoTo<StartState>();
        }

        // 대기화면 영상 재생
        _view._vp?.Play();
    }

    public override void Exit()
    {
        _view._vp?.Stop();

        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            NavigationManager.Instance.GoTo<ContentState>();
        }

    }

    private void PlayVideo()
    {

    }

}
