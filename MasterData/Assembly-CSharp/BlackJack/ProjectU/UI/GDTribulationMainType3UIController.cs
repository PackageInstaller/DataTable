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

public class GDTribulationMainType3UIController : UIControllerBase
{
	private CommonCurrencyItemsUIController m_currencyCtrl;

	private GameObject m_faBaoSpine;

	private string m_faBaoSpinePath;

	private int m_entryId;

	private int m_showHeroIndex;

	private List<int> m_newHeroList = new List<int>();

	private float m_clockTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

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

	[AutoBind("./RightBottomButtonGroup/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroButton;

	[AutoBind("./RightBottomButtonGroup/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_signStateCtrl;

	[AutoBind("./RightBottomButtonGroup/HeroButton/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroItemCtrl;

	[AutoBind("./RightBottomButtonGroup/HeroButton/HeroItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./RightBottomButtonGroup/HeroButton/HeroItem/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroRarityIcon;

	[AutoBind("./RightBottomButtonGroup/HeroButton/SPpoints/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage;

	[AutoBind("./RightBottomButtonGroup/HeroButton/SPpoints/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spPointCountText;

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

	public ButtonEx m_residentRewardBtn;

	[AutoBind("./ResidentRewardButton/State/RewardText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_residentRewardText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, int _1, int _1, RankingListInfo _1)
	{
		m_entryId = _1;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataGDTribulationEntryInfo.ESType);
		m_chuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
		if (!configDataGDTribulationEntryInfo.IsResident)
		{
			m_activityTimeText.SetActiveSafely(_1: true);
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
			if (iLBOperationalActivityBase != null)
			{
				string arg = iLBOperationalActivityBase._0024FCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
				string arg2 = iLBOperationalActivityBase._0024gCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
				m_activityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityTime), arg, arg2));
			}
			else
			{
				m_activityTimeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityEnded));
			}
		}
		else
		{
			m_activityTimeText.SetActiveSafely(_1: false);
		}
		ILBOperationalActivityBase iLBOperationalActivityBase2 = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase2 != null)
		{
			string text = UIUtility.TimeSpanToString(iLBOperationalActivityBase2._0024gCe() - GameStaticVar.gamePlayer._0024Jpd());
			m_challengeRemainTimeText.SetTextSafely(StringTableId.StringTableId_RemainTimeTip.GetString() + text);
		}
		UpdateFabaoSpine(_1);
		UpdateFaBaoDynamicInfo(_1);
		UpdateJump2ActivityInfo(_1, _1);
		UpdateHeroButtonState();
		UpdateResidentRewardInfo(_1);
	}

	public void UpdateFaBaoDynamicInfo(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		string fabaoNextFreshTime = GDTribulationMainUtil.GetFabaoNextFreshTime(_1);
		if (!string.IsNullOrEmpty(fabaoNextFreshTime))
		{
			m_faBaoChargeRoot.SetActiveSafely(_1: true);
			m_faBaoChargeText.SetTextSafely(fabaoNextFreshTime);
		}
		else
		{
			m_faBaoChargeRoot.SetActiveSafely(_1: false);
		}
		int num = gDTribulationEntryInfo._0024Tib();
		m_faBaoLevelText.SetTextSafely(UIUtility.GetComplexChineseNumber(num));
		m_faBaoLevelState.SetToUIStateExtra((num == 0) ? "None" : "Common");
		int remainSlotPointCount = GDTribulationMainUtil.GetRemainSlotPointCount(_1);
		m_faBaoRedMark.SetActiveSafely(remainSlotPointCount > 0);
		m_faBaoPointRoot.SetActiveSafely(remainSlotPointCount > 0);
		m_faBaoPointText.SetTextSafely(remainSlotPointCount);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.FaBaoSetupCfg.SlotPointItemId);
		m_faBaoPointImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
	}

	public void UpdateJump2ActivityInfo(int _1, RankingListInfo _1)
	{
		if (m_jump2ActivityBtn == null)
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1).IsResident)
		{
			m_jump2ActivityBtn.SetActiveSafely(_1: false);
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(GameStaticVar.gamePlayer._0024Jpd()) || !ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value))
		{
			m_jump2ActivityBtn.SetActiveSafely(_1: false);
			return;
		}
		m_jump2ActivityBtn.SetActiveSafely(_1: true);
		DateTime dateTime = iLBOperationalActivityBase._0024FCe().AddDays(value.JoinDays);
		if (GameStaticVar.gamePlayer._0024Jpd() < dateTime)
		{
			m_rewardTimeText.SetTextSafely(StringTableId.StringTableId_GDRankEndTime.GetString() + UIUtility.TimeSpanToString(dateTime - GameStaticVar.gamePlayer._0024Jpd()));
			m_activityRewardState.SetToUIStateExtra("Time");
			return;
		}
		int num = ((_1 != null) ? value.Rewards.Select((GDCRewardItem gDCRewardItem) => gDCRewardItem.UserNum).Count((int num2) => num2 <= _1.RankCount) : 0);
		m_activityRewardText.SetTextSafely(num + "/" + value.Rewards.Count);
		m_activityRewardState.SetToUIStateExtra("Reward");
	}

	private void UpdateFabaoSpine(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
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

	private void UpdateResidentRewardInfo(int _1)
	{
		if (!(m_residentRewardBtn == null))
		{
			if (!ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1).IsResident)
			{
				m_residentRewardBtn.SetActiveSafely(_1: false);
				return;
			}
			m_residentRewardBtn.SetActiveSafely(_1: true);
			int _2 = 0;
			List<int> residentRewardList = GDTribulationMainUtil.GetResidentRewardList(_1, out _2);
			m_residentRewardText.SetTextSafely($"{_2}/{residentRewardList.Count}");
		}
	}

	private void Update()
	{
		m_clockTime += Time.deltaTime;
		if (!(m_clockTime >= 7f))
		{
			return;
		}
		m_clockTime = 0.001f;
		if (m_newHeroList.Count > 1)
		{
			m_heroItemCtrl.SetToUIStateExtra("Hide", _1: false, _1: true, delegate
			{
				m_showHeroIndex++;
				UpdateHeroIcon();
			});
		}
	}

	protected void UpdateHeroButtonState()
	{
		gameObject.SetActiveSafely(_1: true);
		int spCount = GDTribulationSpUtil.GetSpCount(m_entryId);
		m_showHeroIndex = 0;
		m_newHeroList.Clear();
		m_newHeroList.AddRange(GDTribulationSpUtil.GetNewCharacterIds(m_entryId));
		if (m_spImage != null)
		{
			m_spImage.sprite = GDTribulationMainUtil.GetSpItemSprite(m_entryId);
		}
		if (m_newHeroList.Count > 0)
		{
			m_signStateCtrl.SetToUIStateExtra("Hero");
			UpdateHeroIcon();
		}
		else if (spCount > 0)
		{
			m_signStateCtrl.SetToUIStateExtra("SPpoints");
			m_spPointCountText.SetTextSafely(spCount);
		}
		else
		{
			m_signStateCtrl.SetToUIStateExtra("None");
		}
	}

	private void UpdateHeroIcon()
	{
		if (m_newHeroList.Count != 0)
		{
			m_showHeroIndex %= m_newHeroList.Count;
			int num = m_newHeroList.get_Item(m_showHeroIndex);
			m_heroIcon.sprite = UIUtility.GetHeadIconWithSkin(num);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(num);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			UIUtility.SetCircleRarityImgByCharId(num, staticActor?._0024IbC() ?? configDataCharacterInfo.Rarity, m_heroRarityIcon);
			m_heroItemCtrl.SetToUIStateExtra("Show");
		}
	}
}
