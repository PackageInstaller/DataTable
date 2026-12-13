using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class YiJianLuMainUICtrl : UIControllerBase
{
	public CurrencyItemUIController m_energyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./TransState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_transStateCtrl;

	[AutoBind("./PlayerCurrency/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCurrencyArea;

	[AutoBind("./PlayerCurrency/Energy/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCurrencyAdd;

	[AutoBind("./PlayerCurrency/Energy/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCurrencyIcon;

	[AutoBind("./PlayerCurrency/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurrencyAmount;

	[AutoBind("./Detail/Trans/TransButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSelectChapter;

	[AutoBind("./Detail/Trans/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChapterNum;

	[AutoBind("./Detail/Trans/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChapterTitle;

	[AutoBind("./Detail/YiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStartLevel;

	[AutoBind("./Detail/YiButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redPointStartBattle;

	[AutoBind("./Detail/YiButton/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costArea;

	[AutoBind("./Detail/YiButton/Energy/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCostIcon;

	[AutoBind("./Detail/YiButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCostAmount;

	[AutoBind("./Detail/EntryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnEntry;

	[AutoBind("./Detail/EntryButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redPointEntry;

	[AutoBind("./Detail/BookButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBook;

	[AutoBind("./Detail/BookButton/NewTag", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bookActivityTip;

	[AutoBind("./Detail/BookButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redPointBook;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./Detail/StoreButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_storeRedMark;

	[AutoBind("./Text", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_activityTimeText;

	[AutoBind("./Detail/WeekGuideRoot", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_weekGuideRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	private void InitViews()
	{
		m_energyCtrl = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_btnCurrencyArea.gameObject);
		m_txtChapterTitle.SetTextSafely(string.Empty);
		m_txtChapterNum.SetTextSafely(string.Empty);
		m_txtCostAmount.SetTextSafely(string.Empty);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SwitchPage(YiJianLuPage _1, bool _1, Action<bool> _1 = null)
	{
		switch (_1)
		{
		case YiJianLuPage.Entry:
			m_transStateCtrl.SetToUIStateExtra(_1 ? "ToMain" : "MainStay", _1: false, _1: true, _1);
			break;
		case YiJianLuPage.LevelGraph:
			m_transStateCtrl.SetToUIStateExtra(_1 ? "ToChapter" : "ChapterStay", _1: false, _1: true, _1);
			break;
		}
	}

	public void ShowChapterInfo(ConfigDataSwordCompetitionChapterInfo _1, YiJianLuPage _1)
	{
		if (_1 == null)
		{
			HideChapterInfo();
			m_storeButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_txtChapterTitle.SetTextSafely(_1.GetLocName());
			m_txtChapterNum.SetTextSafely(_1.GetLocDesc());
			m_storeButton.SetActiveSafely(YiJianLuHelper.GetStoreId(_1.ID) != 0 && _1 != YiJianLuPage.Entry);
		}
	}

	public void HideChapterInfo()
	{
		m_txtChapterTitle.SetTextSafely(string.Empty);
		m_txtChapterNum.SetTextSafely(string.Empty);
	}

	public void ShowLevelInfo(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 == null)
		{
			HideLevelInfo();
			return;
		}
		YiJianLuMainUITask.Log($"Show level info {_1.ID} {_1.Name}");
		m_btnStartLevel.SetActiveSafely(_1: true);
		if (_1.SwordCompetitionType == SwordCompetitionType.SwordCompetitionType_Battle)
		{
			ConfigDataSwordCompetitionBattleInfo battleInfo = _1.BattleInfo;
			if (battleInfo != null)
			{
				bool flag = !YiJianLuHelper.IsLevelCompleted(_1);
				ShowCost(flag ? battleInfo.FirstEnergySuccess : battleInfo.EnergySuccess);
			}
			else
			{
				HideCost();
			}
		}
		else if (_1.SwordCompetitionType == SwordCompetitionType.SwordCompetitionType_Dialog)
		{
			ShowCost(0);
		}
		else
		{
			HideCost();
		}
	}

	public void HideLevelInfo()
	{
		m_btnStartLevel.SetActiveSafely(_1: false);
	}

	public void ShowCost(int _1)
	{
		m_costArea.SetActiveSafely(_1: true);
		m_txtCostAmount.SetTextSafely(_1);
	}

	public void HideCost()
	{
		m_costArea.SetActiveSafely(_1: false);
		m_txtCostAmount.SetTextSafely(string.Empty);
	}

	public void UpdateActivityInfo(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			m_storeButton.SetActiveSafely(_1: false);
			m_activityTimeText.SetActiveSafely(_1: false);
			m_bookActivityTip.SetActiveSafely(_1: false);
		}
		else if (!_1._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			m_storeButton.SetActiveSafely(_1: false);
			m_bookActivityTip.SetActiveSafely(_1: false);
			m_activityTimeText.SetActiveSafely(_1: false);
		}
		else
		{
			string arg = _1._0024FCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			string arg2 = _1._0024gCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			m_activityTimeText.SetActiveSafely(_1: true);
			m_activityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityTime), arg, arg2));
			m_bookActivityTip.SetActiveSafely(_1: true);
		}
	}
}
