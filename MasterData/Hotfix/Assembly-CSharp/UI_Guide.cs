using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine.Video;

public class UI_Guide : UIBase
{
	private static readonly string GUIDE_PIC_PATH = "GuidePic";

	private static readonly string GUIDE_VIDEO_PATH = "Video/Guide/";

	public UIPanel uiPanel_context;

	public UILabel uiLabel_title;

	public UITexture uiTexture_guide;

	public UILabel uiLabel_context;

	public UIWidget uiWidget_btnPre;

	public UIWidget uiWidget_noPre;

	public UIWidget uiWidget_btnNext;

	public UIWidget uiWidget_noNext;

	public UILabel uiLabel_page;

	public VideoPlayer vp_guide;

	private Ctrl_Guide _ctrl;

	public int TutNum { get; private set; }

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Guide>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Guide_RefreshPage>(CallBack_RefreshPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Guide_RefreshNum>(CallBack_SetGuideNum);
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		Singleton<SignalManager>.Get().Find<Signal_Input__InterruptLStickMove>()?.Invoke();
		if (MonoSingleton<DCombatFramePlayer>.Valid() && !MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
		}
	}

	public override void HideUIContent()
	{
		base.HideUIContent();
		if (MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Guide_RefreshPage>(CallBack_RefreshPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Guide_RefreshNum>(CallBack_SetGuideNum);
		vp_guide.Stop();
		vp_guide.clip = null;
		WorldTargetInput.ReleaseLongPressIfAny();
	}

	public void CB_Pre()
	{
		_ctrl.RP_PrePage();
	}

	public void CB_Next()
	{
		_ctrl.RP_NextPage();
	}

	private void CallBack_RefreshPage(string title, string pic, string context, string video, int current, int total)
	{
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel_context);
		uiLabel_title.text = Localization.Get(title);
		uiLabel_context.text = Localization.Get(context);
		uiLabel_page.text = current + "/" + total;
		uiWidget_btnPre.alpha = ((current > 1) ? 1 : 0);
		uiWidget_noPre.alpha = ((current <= 1) ? 1 : 0);
		uiWidget_btnNext.alpha = ((current < total) ? 1 : 0);
		uiWidget_noNext.alpha = ((current >= total) ? 1 : 0);
		bool flag = false;
		if (vp_guide.clip != null && vp_guide.clip.name == video)
		{
			flag = true;
		}
		if (!flag)
		{
			if (string.IsNullOrEmpty(video))
			{
				vp_guide.clip = null;
			}
			else
			{
				vp_guide.clip = Singleton<AssetsManager>.Get().Load<VideoClip>(GUIDE_VIDEO_PATH + video);
			}
		}
		if (vp_guide.clip != null)
		{
			if (!flag)
			{
				uiTexture_guide.mainTexture = vp_guide.targetTexture;
				vp_guide.Play();
			}
		}
		else
		{
			if (vp_guide.isPlaying)
			{
				vp_guide.Stop();
			}
			uiTexture_guide.mainTexture = GLMisc.LoadUITexture(pic, GUIDE_PIC_PATH);
		}
	}

	private void CallBack_SetGuideNum(int num)
	{
		TutNum = num;
	}
}
