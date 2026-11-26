using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgJourneyTaskComplete : FlymsgModule
{
	private const string txt_title = "txt_title";

	private const string img_journey = "img_journey";

	private const string txt_journeyName = "txt_journeyName";

	private const string imgFill = "imgFill";

	private const string anim_playAnimation = "anim_playAnimation";

	private const string img_icon = "img_icon";

	private const string onClick = "onClick";

	private int journeyTaskId;

	private bool isPlayEndAnim;

	private int timerClose;

	private int timerHandleSlider;

	private int timerDetailCountdownTween;

	private LTextMeshProUGUI descTMP;

	private LTextMeshProUGUI journeyNameTMP;

	private LTextMeshProUGUI enTMP;

	private Tween detailCountdownTween;

	public override void Created()
	{
		base.Created();
		descTMP = bind.GetComponent<LTextMeshProUGUI>("descTMP");
		journeyNameTMP = bind.GetComponent<LTextMeshProUGUI>("journeyNameTMP");
		enTMP = bind.GetComponent<LTextMeshProUGUI>("enTMP");
		bind.SetAction("onClick", Jump);
	}

	protected override void SetData(object data)
	{
		if (data is long num)
		{
			journeyTaskId = (int)num;
		}
		else if (data is int num2)
		{
			journeyTaskId = num2;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (journeyTaskId == 0)
		{
			CloseFlymsg();
			return;
		}
		if (!TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(journeyTaskId))
		{
			CloseFlymsg();
			return;
		}
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyTaskId);
		isPlayEndAnim = false;
		InitAsyncImageLoad();
		bind.SetString("txt_journeyName", data.title.value);
		bind.SetString("txt_title", TDWordsTable.Get("ui_journey_left_title"));
		_ = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(data.tabId) != null;
		LoadImageAsync(bind.Get<LImage>("img_journey"), data.pic[0]);
		FinishImageLoadSetup(OnAsyncLoadComplete, "moduleJourneyTaskComplete");
		UIManager.RegisterEvent(EUIStatus.Showed, OnUIOpened);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
		}
		AudioManager.Play("Play_SFX_System_HUD_General_Hint_L");
	}

	public override void OnClose()
	{
		base.OnClose();
		detailCountdownTween?.Kill();
		detailCountdownTween = null;
		TimerMgr.instance.Stop(timerClose);
		TimerMgr.instance.Stop(timerHandleSlider);
		TimerMgr.instance.Stop(timerDetailCountdownTween);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnUIOpened);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
		}
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		bind.SetString("anim_playAnimation", "anim_cellicon_commonlefttips_show");
		if (AppConfigManager.IsPcPlatformForUI)
		{
			descTMP.fontSize = 20f;
			journeyNameTMP.fontSize = 28f;
			enTMP.fontSize = 14f;
		}
		timerHandleSlider = TimerMgr.instance.Once(OnTimerHandleSlider, 1f, "handleSlider");
	}

	private void PlayAnimation()
	{
		if (!isPlayEndAnim)
		{
			isPlayEndAnim = true;
			bind.SetString("anim_playAnimation", "anim_cellicon_commonlefttips_hide");
			detailCountdownTween?.Kill();
			detailCountdownTween = null;
			timerClose = TimerMgr.instance.Once(OnTimerClose, 0.75f, "closeAfterAnim");
		}
	}

	private void OnLeftMsgKeyI(bool isPress)
	{
		if ((isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.ELeftMsgKeyI)) && LuaShitManager.ShortCutManager.DoFunc<bool>("getIsShortCutAllow"))
		{
			Jump();
		}
	}

	private void Jump()
	{
		if (AzurWorld.PriorityQueueManager.JumpEnabled() && !UIManager.IsPageShowed("pageMainMenu"))
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("journeyTaskId", journeyTaskId);
			UIManager.Open("pageJourney", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			PlayAnimation();
		}
	}

	private void OnUIOpened(EUIStatus status, object obj)
	{
	}

	private void OnTimerHandleSlider(float t)
	{
		bind.SetFloat("imgFill", 1f);
		float num = TDGameTable.QueryFloat(ConstType.UI_TRAVEL_COMPLETE_PLAYTIME, 3f);
		detailCountdownTween?.Kill();
		detailCountdownTween = DOTween.To(DetailGetter, DetailSetter, 0f, num).SetEase(Ease.Linear);
		timerDetailCountdownTween = TimerMgr.instance.Once(OnTimerCountdown, num);
	}

	private float DetailGetter()
	{
		return bind.Get<LImage>("imgFill").fillAmount;
	}

	private void DetailSetter(float value)
	{
		bind.SetFloat("imgFill", value);
	}

	private void OnTimerCountdown(float t)
	{
		PlayAnimation();
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}
}
