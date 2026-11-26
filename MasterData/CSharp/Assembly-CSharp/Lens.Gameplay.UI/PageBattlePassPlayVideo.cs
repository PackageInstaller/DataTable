using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using CriWare;
using CriWare.CriMana;
using Lens.Gameplay.UI.BattlePass;
using Unity.Mathematics;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassPlayVideo")]
public class PageBattlePassPlayVideo : Page, IEscSystem, IUISystem
{
	private const string TXT_SKIP_TIPS = "txtSkipTips";

	private const string ON_CLICK_SKIP = "onClickSkip";

	private LTextMeshProUGUIBinderWrap<string> m_txtSkipTips;

	private LButtonBinderWrap<UnityAction> m_onClickSkip;

	private const string CRI_VIDEO = "CriVideo";

	private CriManaMovieControllerForUI m_criVideo;

	private TimerComponent timer;

	private float cachePlayTime;

	private float timeBeforeSkip;

	private bool enableSkip;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_criVideo = bind.GetComponent<CriManaMovieControllerForUI>("CriVideo");
		m_txtSkipTips = new LTextMeshProUGUIBinderWrap<string>("txtSkipTips", bind);
		m_onClickSkip = new LButtonBinderWrap<UnityAction>("onClickSkip", bind);
	}

	public override void Created()
	{
		timer = AddComponent<TimerComponent>();
		m_onClickSkip.Add = OnClickSkip;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (store.CheckPlayFirstInAnim())
		{
			timeBeforeSkip = 3f;
			enableSkip = false;
		}
		else
		{
			timeBeforeSkip = 0f;
			enableSkip = true;
		}
		RegisterEvents();
		PrepareVideo();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		PlayVideo();
		AddTimer();
	}

	public override void OnClose()
	{
		StopVideo();
		RemoveTimer();
		UnRegisterEvents();
		CheckJumpToBuyPremium();
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void PrepareVideo()
	{
		StopVideo();
		store.GetCurBattlePassId();
		string moviePath = "SoulEssence/usm_soulessence_108002_032.usm";
		m_criVideo.player.SetFile(null, moviePath);
		m_criVideo.player.Prepare();
		m_criVideo.player.statusChangeCallback = OnPlayerStatusChanged;
	}

	private void PlayVideo()
	{
		m_criVideo.Play();
	}

	private void StopVideo()
	{
		m_criVideo.Stop();
	}

	public void OnEsc()
	{
		OnClickSkip();
	}

	private void OnClickSkip()
	{
		if (enableSkip)
		{
			UIManager.Close(name);
		}
	}

	private void CheckJumpToBuyPremium()
	{
		if (store.CheckPlayFirstInAnim())
		{
			UIManager.OpenCutin(1);
			UIManager.Open("pageBattlePassBuyPremium");
		}
	}

	private void OnPlayerStatusChanged(Player.Status status)
	{
		switch (status)
		{
		case Player.Status.Error:
			MJLog.LogError("通行证动画播放错误 请检查资源", ELogModule.BattlePass);
			OnVideoEnd();
			break;
		case Player.Status.PlayEnd:
			OnVideoEnd();
			break;
		}
	}

	private void OnVideoEnd()
	{
		UIManager.Close(name);
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	private void AddTimer()
	{
		RemoveTimer();
		timer.AddTimer(OnTimerUpdate, 0.1f);
		OnTimerUpdate(0f);
	}

	private void RemoveTimer()
	{
		timer.ClearTimer();
		cachePlayTime = 0f;
		enableSkip = false;
	}

	private void OnTimerUpdate(float delta)
	{
		cachePlayTime += delta;
		if (enableSkip = cachePlayTime >= timeBeforeSkip)
		{
			m_txtSkipTips.Value = TDWordsTable.Get("battlepass_click_skip");
			return;
		}
		float arg = math.floor(timeBeforeSkip - cachePlayTime);
		m_txtSkipTips.Value = TDWordsTable.Get("battlepass_skip_after_seconds", arg);
	}
}
