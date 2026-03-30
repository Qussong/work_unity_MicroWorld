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

            // RenderTexture 생성 (영상 렌더링용)
            RenderTexture renderTexture = new RenderTexture(1920, 1080, 0);

            // VideoPlayer 설정
            string videoPath = Path.Combine(Application.streamingAssetsPath, _view._videoName);
            _view._vp.url = videoPath;                   // 영상 파일 경로 설정
            _view._vp.targetTexture = renderTexture;    // 영상 출력 대상을 RenderTexture로 지정
            _view._vp.playOnAwake = false;               // 시작 시 자동 재생 비활성화
            _view._vp.isLooping = true;                 // 반복 재생 설정

            // RawImage에 RenderTexture 적용 (화면에 표시)
            _view._rawImage.texture = renderTexture;

            // 콘텐츠 영상 재생 완료 시 대기 화면으로 복귀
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
