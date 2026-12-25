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

public class GDTribulationMainType4UIController : UIControllerBase
{
	private GDTribulationParallaxMapUIController m_mapCtrl;

	private GameObject m_faBaoSpine;

	private string m_faBaoSpinePath;

	private int m_entryId;

	private int m_showHeroIndex;

	private readonly List<int> m_newHeroList = new List<int>();

	private float m_clockTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_detailStateCtrl;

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

	[AutoBind("./JinJingScroll/Viewport/Content/TagItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leaderButton;

	[AutoBind("./JinJingScroll/Viewport/Content/Char", AutoBindAttribute.InitState.NotInit, false)]
	public RawImage m_leaderCharRawImage;

	[AutoBind("./JinJingScroll/Viewport/Content/TagItem", AutoBindAttribute.InitState.NotInit, false)]
	public TweenPos2 m_leaderTagPosTween;

	[AutoBind("./JinJingScroll/Viewport/Content/TagItem/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_leaderRedMark;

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

	[AutoBind("./ResidentRewardButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_residentRewardBtn;

	[AutoBind("./ResidentRewardButton/State/RewardText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_residentRewardText;

	[AutoBind("./HouShanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_houShanButton;

	[AutoBind("./TanDiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossButton;

	public event Action<int> EventOnPathPointClick;

	public void CreateMap(int p1, GDTribulationMainType4SceneType p2)
	{
		if (!(m_mapRoot == null) && (!(m_mapCtrl != null) || m_mapCtrl.EntryId != p1 || m_mapCtrl.SceneType != p2))
		{
			m_mapCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationParallaxMapUIController>(m_mapRoot);
			m_mapCtrl.InitMap(p1, p2);
			m_mapCtrl.EventOnPathPointClick += (int obj) =>
			{
				EventOnPathPointClick?.Invoke(obj);
			};
		}
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, int p2, RankingListInfo p3, GDTribulationMainType4SceneType p4)
	{
		m_entryId = p1;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo != null)
		{
			ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataGDTribulationEntryInfo.ESType);
			m_chuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
			PlayDetailState(p1: true);
			UpdateActivityTime(configDataGDTribulationEntryInfo, p2);
			UpdateChallengeRemainTime();
			UpdateFabaoSpine(configDataGDTribulationEntryInfo);
			UpdateFaBaoDynamicInfo(p1);
			UpdateJump2ActivityInfo(configDataGDTribulationEntryInfo, p3);
			UpdateHeroButtonState();
			UpdateLeaderButtonState(p1, configDataGDTribulationEntryInfo);
			UpdateResidentRewardInfo(p1, configDataGDTribulationEntryInfo);
			UpdateSceneSwitchButtons(p1, p4);
		}
	}

	public void UpdateMap(int p1, int p2, bool p3)
	{
		m_mapCtrl?.UpdateMap(p1, p2, p3);
	}

	public void PlayMapProcessState(Action p1)
	{
		if (m_mapCtrl == null)
		{
			p1?.Invoke();
		}
		else
		{
			m_mapCtrl.PlayMapProcessState(p1);
		}
	}

	public void FinishMapFxProcessStateByConfig()
	{
		m_mapCtrl?.FinishFxProcessStateByConfig();
	}

	public void PlayDetailState(bool p1)
	{
		m_detailStateCtrl?.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void UpdateLeaderButtonHudPosition(Camera p1, Transform p2)
	{
		if (m_leaderButton == null || m_leaderCharRawImage == null || p1 == null || p2 == null)
		{
			return;
		}
		RectTransform rectTransform = m_leaderButton.transform as RectTransform;
		RectTransform rectTransform2 = m_leaderCharRawImage.transform as RectTransform;
		if (!(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector3 p3 = p1.WorldToViewportPoint(p2.position);
			if (!(p3.z < 0f))
			{
				Vector2 rawImageLocalPosition = GetRawImageLocalPosition(rectTransform2, p3);
				Vector3 p4 = rectTransform2.TransformPoint(rawImageLocalPosition);
				UpdateLeaderButtonPosition(rectTransform, p4);
			}
		}
	}

	public void LocateToLevel(int p1)
	{
		m_mapCtrl?.LocateToLevel(p1);
	}

	public void UpdateFaBaoDynamicInfo(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (gDTribulationEntryInfo != null && configDataGDTribulationEntryInfo != null)
		{
			string fabaoNextFreshTime = GDTribulationMainUtil.GetFabaoNextFreshTime(p1);
			m_faBaoChargeRoot.SetActiveSafely(!string.IsNullOrEmpty(fabaoNextFreshTime));
			m_faBaoChargeText.SetTextSafely(fabaoNextFreshTime);
			int num = gDTribulationEntryInfo._0024cjb();
			m_faBaoLevelText.SetTextSafely(UIUtility.GetComplexChineseNumber(num));
			m_faBaoLevelState?.SetToUIStateExtra((num == 0) ? "None" : "Common");
			int remainSlotPointCount = GDTribulationMainUtil.GetRemainSlotPointCount(p1);
			m_faBaoRedMark.SetActiveSafely(remainSlotPointCount > 0);
			m_faBaoPointRoot.SetActiveSafely(remainSlotPointCount > 0);
			m_faBaoPointText.SetTextSafely(remainSlotPointCount);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.FaBaoSetupCfg.SlotPointItemId);
			if (m_faBaoPointImage != null)
			{
				m_faBaoPointImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
			}
		}
	}

	private void UpdateActivityTime(ConfigDataGDTribulationEntryInfo p1, int p2)
	{
		if (p1.IsResident)
		{
			m_activityTimeText.SetActiveSafely(p2: false);
			return;
		}
		m_activityTimeText.SetActiveSafely(p2: true);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p2);
		if (iLBOperationalActivityBase == null)
		{
			m_activityTimeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded));
			return;
		}
		string arg = iLBOperationalActivityBase._0024Gke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
		string arg2 = iLBOperationalActivityBase._0024hke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
		m_activityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2));
	}

	private void UpdateChallengeRemainTime()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase != null)
		{
			string text = UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024hke() - GameStaticVar.gamePlayer._0024PUd());
			m_challengeRemainTimeText.SetTextSafely(StringTableId.StringTableId_RemainTimeTip.GetString() + text);
		}
	}

	private void UpdateFabaoSpine(ConfigDataGDTribulationEntryInfo p1)
	{
		if (m_faBaoSpineRoot == null || p1.FaBaoSetupCfg == null)
		{
			return;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1.FaBaoSetupCfg.FaBaoId);
		if (configDataFaBaoInfo != null && (!(m_faBaoSpine != null) || !(m_faBaoSpinePath == configDataFaBaoInfo.Spine)))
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

	private void UpdateJump2ActivityInfo(ConfigDataGDTribulationEntryInfo p1, RankingListInfo p2)
	{
		if (m_jump2ActivityBtn == null)
		{
			return;
		}
		if (p1.IsResident)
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
			m_activityRewardState?.SetToUIStateExtra("Time");
			return;
		}
		int num = ((p2 != null) ? value.Rewards.Select((GDCRewardItem gDCRewardItem) => gDCRewardItem.UserNum).Count((int num2) => num2 <= p2.RankCount) : 0);
		m_activityRewardText.SetTextSafely(num + "/" + value.Rewards.Count);
		m_activityRewardState?.SetToUIStateExtra("Reward");
	}

	private void UpdateLeaderButtonState(int p1, ConfigDataGDTribulationEntryInfo p2)
	{
		if (!(m_leaderButton == null))
		{
			bool flag = p2.IsSupportLeader() && IsLeaderButtonUnlocked(p2);
			m_leaderButton.SetActiveSafely(flag);
			if (flag)
			{
				GetCurrentLeaderId(p1, p2);
				m_leaderRedMark.SetActiveSafely(GDTribulationLeaderUtil.HasAnyNewUnlockSkillMark(p1));
			}
		}
	}

	private bool IsLeaderButtonUnlocked(ConfigDataGDTribulationEntryInfo p1)
	{
		if (p1.LeaderBtnUnlockCond == null || p1.LeaderBtnUnlockCond.Count == 0)
		{
			return true;
		}
		int p2;
		return GameStaticVar.gamePlayer._0024cQD(p1.LeaderBtnUnlockCond.ToList(), out p2);
	}

	private int GetCurrentLeaderId(int p1, ConfigDataGDTribulationEntryInfo p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			return gDTribulationEntryInfo.LeaderCharId;
		}
		if (p2.DefaultLeaderId > 0)
		{
			return p2.DefaultLeaderId;
		}
		if (p2.LeaderIds.Count <= 0)
		{
			return 0;
		}
		return p2.LeaderIds.get_Item(0);
	}

	private Vector2 GetRawImageLocalPosition(RectTransform p1, Vector3 p2)
	{
		Rect uvRect = m_leaderCharRawImage.uvRect;
		float num = (Mathf.Approximately(uvRect.width, 0f) ? p2.x : ((p2.x - uvRect.x) / uvRect.width));
		float num2 = (Mathf.Approximately(uvRect.height, 0f) ? p2.y : ((p2.y - uvRect.y) / uvRect.height));
		Rect rect = p1.rect;
		return new Vector2((num - p1.pivot.x) * rect.width, (num2 - p1.pivot.y) * rect.height);
	}

	private void UpdateLeaderButtonPosition(RectTransform p1, Vector3 p2)
	{
		Vector3 position = p1.position;
		position.y = p2.y;
		p1.position = position;
		if (!(m_leaderTagPosTween == null))
		{
			Vector3 value = m_leaderTagPosTween.value;
			m_leaderTagPosTween.from = value;
			Vector3 to = value;
			to.y += 10f;
			m_leaderTagPosTween.to = to;
			m_leaderTagPosTween.ResetToBeginning();
		}
	}

	private void Update()
	{
		m_clockTime += Time.deltaTime;
		if (m_clockTime < 7f)
		{
			return;
		}
		m_clockTime = 0.001f;
		if (m_newHeroList.Count > 1 && !(m_heroItemCtrl == null))
		{
			m_heroItemCtrl.SetToUIStateExtra("Hide", p2: false, p3: true, (bool p1) =>
			{
				m_showHeroIndex++;
				UpdateHeroIcon();
			});
		}
	}

	private void UpdateHeroButtonState()
	{
		gameObject.SetActiveSafely(p2: true);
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
			int p = m_newHeroList.get_Item(m_showHeroIndex);
			m_heroIcon.sprite = UIUtility.GetHeadIconWithSkin(p);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
			UIUtility.SetCircleRarityImgByCharId(p, staticActor?._0024aGC() ?? configDataCharacterInfo.Rarity, m_heroRarityIcon);
			m_heroItemCtrl.SetToUIStateExtra("Show");
		}
	}

	private void UpdateResidentRewardInfo(int p1, ConfigDataGDTribulationEntryInfo p2)
	{
		if (!(m_residentRewardBtn == null))
		{
			if (!p2.IsResident)
			{
				m_residentRewardBtn.SetActiveSafely(p2: false);
				return;
			}
			m_residentRewardBtn.SetActiveSafely(p2: true);
			int p3 = 0;
			List<int> residentRewardList = GDTribulationMainUtil.GetResidentRewardList(p1, out p3);
			m_residentRewardText.SetTextSafely($"{p3}/{residentRewardList.Count}");
		}
	}

	private void UpdateSceneSwitchButtons(int p1, GDTribulationMainType4SceneType p2)
	{
		m_houShanButton.SetActiveSafely(p2 switch
		{
			GDTribulationMainType4SceneType.QianShan => GDTribulationMainType4Util.IsHouShanUnlocked(p1), 
			GDTribulationMainType4SceneType.HouShan => true, 
			_ => false, 
		});
		m_bossButton.SetActiveSafely(GDTribulationMainType4Util.IsBossUnlocked(p1));
	}
}
