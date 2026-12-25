using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainUIController : UIControllerBase
{
	public Action ActionOnJump2Activity;

	private GDTribulationMapUIController m_mapCtrl;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private GameObject m_faBaoSpine;

	private string m_faBaoSpinePath;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./MapGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./RightBottomButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_setOutButton;

	[AutoBind("./RightBottomButtonGroup/AssembleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./RightBottomButtonGroup/AssembleButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongObj;

	[AutoBind("./FaBaoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_faBaoButton;

	[AutoBind("./FaBaoGroup/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoSpineRoot;

	[AutoBind("./FaBaoGroup/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_faBaoNameText;

	[AutoBind("./FaBaoGroup/Title/Level", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_faBaoLevelState;

	[AutoBind("./FaBaoGroup/Title/Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_faBaoLevelText;

	[AutoBind("./FaBaoGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoRedMark;

	[AutoBind("./FaBaoGroup/Title/Time", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoChargeRoot;

	[AutoBind("./FaBaoGroup/Title/Time/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_faBaoChargeText;

	[AutoBind("./FaBaoGroup/SPpoints/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_faBaoPointText;

	[AutoBind("./FaBaoGroup/SPpoints", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoPointRoot;

	[AutoBind("./FaBaoGroup/SPpoints/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_faBaoPointImage;

	[AutoBind("./BG/PlotGorup1/1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startPointButton;

	[AutoBind("./EventTime/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./ShiXiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jump2ActivityBtn;

	[AutoBind("./ShiXiButton/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activityRewardState;

	[AutoBind("./ShiXiButton/State/RewardText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityRewardText;

	[AutoBind("./ShiXiButton/State/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeText;

	[AutoBind("./ShiXiButton/State/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeRemainTimeText;

	[AutoBind("./ResidentRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_residentRewardBtn;

	[AutoBind("./ResidentRewardButton/State/RewardText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_residentRewardText;

	public bool IsActorMove => m_mapCtrl.IsActorMove;

	public event Action<int> EventOnPathPointClick;

	public event Action EventOnStartPointClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_jump2ActivityBtn.AddClickListener(OnJump2ActivityBtnClick);
	}

	public void CreateMap(int p1)
	{
		if (m_mapCtrl != null && m_mapCtrl.EntryId == p1)
		{
			return;
		}
		m_mapCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationMapUIController>(m_mapRoot);
		m_mapCtrl.InitMap(p1);
		m_mapCtrl.EventOnPathPointClick += OnPathPointClick;
		m_mapCtrl.EventOnStartPointClick += OnStartPointClick;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(configDataGDTribulationEntryInfo.FaBaoSetupCfg.FaBaoId);
		if (m_faBaoSpine == null || m_faBaoSpinePath != configDataFaBaoInfo.Spine)
		{
			if (m_faBaoSpine != null)
			{
				UnityEngine.Object.Destroy(m_faBaoSpine);
				m_faBaoSpine = null;
				m_faBaoSpinePath = null;
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataFaBaoInfo.Spine);
			if (asset != null)
			{
				m_faBaoSpine = GameObjectInstanteUtil.Instantiate(asset, m_faBaoSpineRoot.transform);
				m_faBaoSpinePath = configDataFaBaoInfo.Spine;
				m_faBaoNameText.SetTextSafely(configDataFaBaoInfo.Name);
			}
		}
	}

	public void ClearMoveState()
	{
		if (m_mapCtrl != null)
		{
			m_mapCtrl.ClearMoveState();
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, int p2, int p3, RankingListInfo p4)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataGDTribulationEntryInfo.ESType);
		m_chuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
		if (!configDataGDTribulationEntryInfo.IsResident)
		{
			m_activityTimeText.SetActiveSafely(p2: true);
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p3);
			if (iLBOperationalActivityBase != null)
			{
				string arg = iLBOperationalActivityBase._0024Gke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
				string arg2 = iLBOperationalActivityBase._0024hke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
				m_activityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2));
			}
			else
			{
				m_activityTimeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded));
			}
		}
		else
		{
			m_activityTimeText.SetActiveSafely(p2: false);
		}
		ILBOperationalActivityBase iLBOperationalActivityBase2 = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase2 != null)
		{
			string text = UIUtility.TimeSpanToString(iLBOperationalActivityBase2._0024hke() - GameStaticVar.gamePlayer._0024PUd());
			m_challengeRemainTimeText.SetTextSafely(StringTableId.StringTableId_RemainTimeTip.GetString() + text);
		}
		UpdateFaBaoDynamicInfo(p1);
		UpdateJump2ActivityInfo(p1, p4);
		UpdateResidentRewardInfo(p1);
	}

	public void UpdateSpInfo(int p1)
	{
		m_mapCtrl.UpdateSpInfo(p1);
	}

	public void UpdateFaBaoDynamicInfo(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		string fabaoNextFreshTime = GDTribulationMainUtil.GetFabaoNextFreshTime(p1);
		if (!string.IsNullOrEmpty(fabaoNextFreshTime))
		{
			m_faBaoChargeRoot.SetActiveSafely(p2: true);
			m_faBaoChargeText.SetTextSafely(fabaoNextFreshTime);
		}
		else
		{
			m_faBaoChargeRoot.SetActiveSafely(p2: false);
		}
		int num = gDTribulationEntryInfo._0024cjb();
		m_faBaoLevelText.SetTextSafely(UIUtility.GetComplexChineseNumber(num));
		m_faBaoLevelState.SetToUIStateExtra((num == 0) ? "None" : "Common");
		int remainSlotPointCount = GDTribulationMainUtil.GetRemainSlotPointCount(p1);
		m_faBaoRedMark.SetActiveSafely(remainSlotPointCount > 0);
		m_faBaoPointRoot.SetActiveSafely(remainSlotPointCount > 0);
		m_faBaoPointText.SetTextSafely(remainSlotPointCount);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.FaBaoSetupCfg.SlotPointItemId);
		m_faBaoPointImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
	}

	public void UpdateJump2ActivityInfo(int p1, RankingListInfo p2)
	{
		if (m_jump2ActivityBtn == null)
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1).IsResident)
		{
			m_jump2ActivityBtn.SetActiveSafely(p2: false);
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(GameStaticVar.gamePlayer._0024PUd()) || !ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out var value))
		{
			m_jump2ActivityBtn.SetActiveSafely(p2: false);
			return;
		}
		m_jump2ActivityBtn.SetActiveSafely(p2: true);
		DateTime dateTime = iLBOperationalActivityBase._0024Gke().AddDays(value.JoinDays);
		if (GameStaticVar.gamePlayer._0024PUd() < dateTime)
		{
			m_rewardTimeText.SetTextSafely(StringTableId.StringTableId_GDRankEndTime.GetString() + UIUtility.TimeSpanToString(dateTime - GameStaticVar.gamePlayer._0024PUd()));
			m_activityRewardState.SetToUIStateExtra("Time");
			return;
		}
		int num = ((p2 != null) ? value.Rewards.Select((GDCRewardItem gDCRewardItem) => gDCRewardItem.UserNum).Count((int num2) => num2 <= p2.RankCount) : 0);
		m_activityRewardText.SetTextSafely(num + "/" + value.Rewards.Count);
		m_activityRewardState.SetToUIStateExtra("Reward");
	}

	private void UpdateResidentRewardInfo(int p1)
	{
		if (!(m_residentRewardBtn == null))
		{
			if (!ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1).IsResident)
			{
				m_residentRewardBtn.SetActiveSafely(p2: false);
				return;
			}
			m_residentRewardBtn.SetActiveSafely(p2: true);
			int p2 = 0;
			List<int> residentRewardList = GDTribulationMainUtil.GetResidentRewardList(p1, out p2);
			m_residentRewardText.SetTextSafely($"{p2}/{residentRewardList.Count}");
		}
	}

	public void UpdateMap(int p1, int p2)
	{
		m_mapCtrl.UpdateMap(p1, p2);
	}

	public void RefreshEventPoint(int p1)
	{
		m_mapCtrl.RefreshEventPoint(p1);
	}

	public void UpdateCloudState(Action p1)
	{
		m_mapCtrl.UpdateCloudState(p1: false, p1);
	}

	public void PlayActorMove(int p1, Action p2 = null)
	{
		m_mapCtrl.PlayActorMove(p1, p2);
	}

	private void OnPathPointClick(int p1)
	{
		if (EventOnPathPointClick != null)
		{
			EventOnPathPointClick(p1);
		}
	}

	private void OnStartPointClick()
	{
		if (EventOnStartPointClick != null)
		{
			EventOnStartPointClick();
		}
	}

	private void OnJump2ActivityBtnClick()
	{
		ActionOnJump2Activity?.Invoke();
	}
}
