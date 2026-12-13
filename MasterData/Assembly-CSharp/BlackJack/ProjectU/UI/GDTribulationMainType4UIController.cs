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

	public void CreateMap(int _1, GDTribulationMainType4SceneType _1)
	{
		if (!(m_mapRoot == null) && (!(m_mapCtrl != null) || m_mapCtrl.EntryId != _1 || m_mapCtrl.SceneType != _1))
		{
			m_mapCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationParallaxMapUIController>(m_mapRoot);
			m_mapCtrl.InitMap(_1, _1);
			m_mapCtrl.EventOnPathPointClick += (int obj) =>
			{
				EventOnPathPointClick?.Invoke(obj);
			};
		}
	}

	public UIProcess CreateShowPanelState(bool _1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, int _1, RankingListInfo _1, GDTribulationMainType4SceneType _1)
	{
		m_entryId = _1;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo != null)
		{
			ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataGDTribulationEntryInfo.ESType);
			m_chuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
			PlayDetailState(_1: true);
			UpdateActivityTime(configDataGDTribulationEntryInfo, _1);
			UpdateChallengeRemainTime();
			UpdateFabaoSpine(configDataGDTribulationEntryInfo);
			UpdateFaBaoDynamicInfo(_1);
			UpdateJump2ActivityInfo(configDataGDTribulationEntryInfo, _1);
			UpdateHeroButtonState();
			UpdateLeaderButtonState(_1, configDataGDTribulationEntryInfo);
			UpdateResidentRewardInfo(_1, configDataGDTribulationEntryInfo);
			UpdateSceneSwitchButtons(_1, _1);
		}
	}

	public void UpdateMap(int _1, int _1, bool _1)
	{
		m_mapCtrl?.UpdateMap(_1, _1, _1);
	}

	public void PlayMapProcessState(Action _1)
	{
		if (m_mapCtrl == null)
		{
			_1?.Invoke();
		}
		else
		{
			m_mapCtrl.PlayMapProcessState(_1);
		}
	}

	public void FinishMapFxProcessStateByConfig()
	{
		m_mapCtrl?.FinishFxProcessStateByConfig();
	}

	public void PlayDetailState(bool _1)
	{
		m_detailStateCtrl?.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void UpdateLeaderButtonHudPosition(Camera _1, Transform _1)
	{
		if (m_leaderButton == null || m_leaderCharRawImage == null || _1 == null || _1 == null)
		{
			return;
		}
		RectTransform rectTransform = m_leaderButton.transform as RectTransform;
		RectTransform rectTransform2 = m_leaderCharRawImage.transform as RectTransform;
		if (!(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector3 vector = _1.WorldToViewportPoint(_1.position);
			if (!(vector.z < 0f))
			{
				Vector2 rawImageLocalPosition = GetRawImageLocalPosition(rectTransform2, vector);
				Vector3 vector2 = rectTransform2.TransformPoint(rawImageLocalPosition);
				UpdateLeaderButtonPosition(rectTransform, vector2);
			}
		}
	}

	public void LocateToLevel(int _1)
	{
		m_mapCtrl?.LocateToLevel(_1);
	}

	public void UpdateFaBaoDynamicInfo(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (gDTribulationEntryInfo != null && configDataGDTribulationEntryInfo != null)
		{
			string fabaoNextFreshTime = GDTribulationMainUtil.GetFabaoNextFreshTime(_1);
			m_faBaoChargeRoot.SetActiveSafely(!string.IsNullOrEmpty(fabaoNextFreshTime));
			m_faBaoChargeText.SetTextSafely(fabaoNextFreshTime);
			int num = gDTribulationEntryInfo._0024Tib();
			m_faBaoLevelText.SetTextSafely(UIUtility.GetComplexChineseNumber(num));
			m_faBaoLevelState?.SetToUIStateExtra((num == 0) ? "None" : "Common");
			int remainSlotPointCount = GDTribulationMainUtil.GetRemainSlotPointCount(_1);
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

	private void UpdateActivityTime(ConfigDataGDTribulationEntryInfo _1, int _1)
	{
		if (_1.IsResident)
		{
			m_activityTimeText.SetActiveSafely(_1: false);
			return;
		}
		m_activityTimeText.SetActiveSafely(_1: true);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			m_activityTimeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityEnded));
			return;
		}
		string arg = iLBOperationalActivityBase._0024FCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
		string arg2 = iLBOperationalActivityBase._0024gCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
		m_activityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityTime), arg, arg2));
	}

	private void UpdateChallengeRemainTime()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase != null)
		{
			string text = UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024gCe() - GameStaticVar.gamePlayer._0024Jpd());
			m_challengeRemainTimeText.SetTextSafely(StringTableId.StringTableId_RemainTimeTip.GetString() + text);
		}
	}

	private void UpdateFabaoSpine(ConfigDataGDTribulationEntryInfo _1)
	{
		if (m_faBaoSpineRoot == null || _1.FaBaoSetupCfg == null)
		{
			return;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1.FaBaoSetupCfg.FaBaoId);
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

	private void UpdateJump2ActivityInfo(ConfigDataGDTribulationEntryInfo _1, RankingListInfo _1)
	{
		if (m_jump2ActivityBtn == null)
		{
			return;
		}
		if (_1.IsResident)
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
			m_activityRewardState?.SetToUIStateExtra("Time");
			return;
		}
		int num = ((_1 != null) ? value.Rewards.Select((GDCRewardItem gDCRewardItem) => gDCRewardItem.UserNum).Count((int num2) => num2 <= _1.RankCount) : 0);
		m_activityRewardText.SetTextSafely(num + "/" + value.Rewards.Count);
		m_activityRewardState?.SetToUIStateExtra("Reward");
	}

	private void UpdateLeaderButtonState(int _1, ConfigDataGDTribulationEntryInfo _1)
	{
		if (!(m_leaderButton == null))
		{
			bool flag = _1.IsSupportLeader() && IsLeaderButtonUnlocked(_1);
			m_leaderButton.SetActiveSafely(flag);
			if (flag)
			{
				GetCurrentLeaderId(_1, _1);
				m_leaderRedMark.SetActiveSafely(GDTribulationLeaderUtil.HasAnyNewUnlockSkillMark(_1));
			}
		}
	}

	private bool IsLeaderButtonUnlocked(ConfigDataGDTribulationEntryInfo _1)
	{
		if (_1.LeaderBtnUnlockCond == null || _1.LeaderBtnUnlockCond.Count == 0)
		{
			return true;
		}
		int _2;
		return GameStaticVar.gamePlayer._0024kkD(_1.LeaderBtnUnlockCond.ToList(), out _2);
	}

	private int GetCurrentLeaderId(int _1, ConfigDataGDTribulationEntryInfo _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			return gDTribulationEntryInfo.LeaderCharId;
		}
		if (_1.DefaultLeaderId > 0)
		{
			return _1.DefaultLeaderId;
		}
		if (_1.LeaderIds.Count <= 0)
		{
			return 0;
		}
		return _1.LeaderIds.get_Item(0);
	}

	private Vector2 GetRawImageLocalPosition(RectTransform _1, Vector3 _1)
	{
		Rect uvRect = m_leaderCharRawImage.uvRect;
		float num = (Mathf.Approximately(uvRect.width, 0f) ? _1.x : ((_1.x - uvRect.x) / uvRect.width));
		float num2 = (Mathf.Approximately(uvRect.height, 0f) ? _1.y : ((_1.y - uvRect.y) / uvRect.height));
		Rect rect = _1.rect;
		return new Vector2((num - _1.pivot.x) * rect.width, (num2 - _1.pivot.y) * rect.height);
	}

	private void UpdateLeaderButtonPosition(RectTransform _1, Vector3 _1)
	{
		Vector3 position = _1.position;
		position.y = _1.y;
		_1.position = position;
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
			m_heroItemCtrl.SetToUIStateExtra("Hide", _1: false, _1: true, delegate
			{
				m_showHeroIndex++;
				UpdateHeroIcon();
			});
		}
	}

	private void UpdateHeroButtonState()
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

	private void UpdateResidentRewardInfo(int _1, ConfigDataGDTribulationEntryInfo _1)
	{
		if (!(m_residentRewardBtn == null))
		{
			if (!_1.IsResident)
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

	private void UpdateSceneSwitchButtons(int _1, GDTribulationMainType4SceneType _1)
	{
		m_houShanButton.SetActiveSafely(_1 switch
		{
			GDTribulationMainType4SceneType.QianShan => GDTribulationMainType4Util.IsHouShanUnlocked(_1), 
			GDTribulationMainType4SceneType.HouShan => true, 
			_ => false, 
		});
		m_bossButton.SetActiveSafely(GDTribulationMainType4Util.IsBossUnlocked(_1));
	}
}
