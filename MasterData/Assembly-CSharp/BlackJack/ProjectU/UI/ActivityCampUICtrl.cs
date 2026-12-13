using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityCampUICtrl : UIControllerBase
{
	public ActivityCampUITask mUITask;

	private PlayerCurrencyUIController mCurrencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./MapRoot/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./MapRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./MapRoot/EntryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStory;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/BossChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnChallenge;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStore;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/SwordGodButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGame;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/LinkSelectCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSelectCard;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/LinkSelectCardButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_btnSelectCardState;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GoWorldMapButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGoWld;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GoWorldMapButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goWldRdMark;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/PassButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnPass;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/PanelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnToy;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/BattleOrderButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBattle;

	[AutoBind("./MapRoot/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_diaryButton;

	[AutoBind("./MapRoot/NewNotic", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goNewNotic;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/StoreButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_shopRedMark;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/BossChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_bossChallengeRed;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/LinkSelectCardButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectCardRedMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_goCurrency);
		mCurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.Gold, ShowCurrencyType.Crystal, ShowCurrencyType.Energy);
		m_btnStore.OnClick.AddListener(OnStore);
		m_btnGame.OnClick.AddListener(OnGame);
		m_btnPass.OnClick.AddListener(OnPass);
		m_btnToy.OnClick.AddListener(OnToy);
		m_btnBattle.OnClick.AddListener(OnBattle);
	}

	public void SetBelongUITask(ActivityCampUITask _1)
	{
		mUITask = _1;
		mCurrencyCtrl.m_belongTask = _1;
	}

	public void OnStore()
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(ActivityCampMapTask.CurrentActivityID());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityCampUICtrl storeId is null !");
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6", m_btnStore.gameObject);
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			int? num = recycleStoreInstanceId;
			Debug.LogError("ActivityCampUICtrl storeInfo is null !!!" + num);
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6", m_btnStore.gameObject);
		}
		else
		{
			AudioPlayUtility.PlayUISound("UI_XianJianQiXiaZhuan_MengJingXiaoPu", m_btnStore.gameObject);
			ActivityStoreExchangeUITask.StartTask(exchangeStore, mUITask.CurrentIntent);
		}
	}

	public void OnGame()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_ShiLiPoGame) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShilipoMiniGame))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6", m_btnGame.gameObject);
			return;
		}
		AudioPlayUtility.PlayUISound("UI_XianJianQiXiaZhuan_ShiLiPoJianShen", m_btnGame.gameObject);
		mUITask.Pause();
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(mUITask.CurrentIntent, typeof(MiniGameShiLiPoEntryUITask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public void UpdateRedPoint()
	{
		if (ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(ActivityCampMapTask.CurrentActivityID()).ActivityType == OperationalActivityType.OperationalActivityType_XianJian)
		{
			ActivityCampMapTask.AddActivityShowRedPoint();
			MiniGameShiLiPoHelper.UpdateShiLiPoIconRedPoint();
		}
		UpdateStoreRedPoint();
		XianJianChallengeUtils.UpdateChallengeRedPoint();
		m_bossChallengeRed._0024Fpb();
		m_selectCardRedMark.SetActiveSafely(CheckSelectCardRedPoint());
		m_goWldRdMark.SetActiveSafely(UnRealSeaManualUITask.HasCanStartLevel(ActivityCampMapTask.CurrentActivityID()));
	}

	public static bool CheckSelectCardRedPoint()
	{
		bool flag = false;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
		int  = 0;
		if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_QianNv, 1, out ))
		{
			if ( == 0)
			{
				return true;
			}
			return  != dayOfYear;
		}
		return true;
	}

	public void ResetSelectCardRedPoint()
	{
		int  = 0;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
			if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_QianNv, 1, out ))
			{
				playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_QianNv, 1);
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_QianNv, 1, dayOfYear);
			}
			else
			{
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_QianNv, 1, dayOfYear);
			}
		}
	}

	private void UpdateStoreRedPoint()
	{
		m_shopRedMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(ActivityCampMapTask.CurrentActivityID()));
	}

	public void OnPass()
	{
	}

	public void OnToy()
	{
	}

	public void OnBattle()
	{
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public void Show()
	{
		gameObject.SetActiveSafely(_1: true);
		UpdateRedPoint();
		UpdateSelectCardBtn();
	}

	public void Initial()
	{
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	private void UpdateSelectCardBtn()
	{
		if (m_btnSelectCardState == null)
		{
			return;
		}
		m_btnSelectCardState.SetActiveSafely(_1: true);
		m_btnSelectCardState.SetToUIStateExtra("Name2");
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(ActivityCampMapTask.CurrentActivityID());
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_QianNv)
		{
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
			int ;
			if (configDataCardPoolInfo == null)
			{
				Debug.LogError("cardPoolConf == null: " + p);
			}
			else if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024dxD(p, out ))
			{
				m_btnSelectCardState.SetToUIStateExtra("Name1");
			}
			else if (GameStaticVar.gamePlayer._0024zWD(p) <= GameStaticVar.playerContext.GetCurrServerTime())
			{
				m_btnSelectCardState.SetActiveSafely(_1: false);
			}
		}
	}
}
