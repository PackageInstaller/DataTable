using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectLevelItemUICtrl : UIControllerBase
{
	private bool m_isDialogSection;

	private int m_boxId;

	private int m_activityId;

	private int m_unrealSeaId;

	private int m_sectionId;

	private int m_levelId;

	private bool m_isLock;

	private bool m_isComp;

	private bool m_isActivity;

	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	private List<GameObject> m_rewardDummyList = new List<GameObject>();

	private List<GameObject> m_gotTipList = new List<GameObject>();

	public Action<bool, int, int, int> EventOnFightButtonClick;

	[AutoBind("./Item/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Item/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Item/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Item/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./Item/EngryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffRoot;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockStateCtrl;

	[AutoBind("./Item/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementRoot;

	[AutoBind("./Item/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./Item/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Item/GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotTipRoot;

	[AutoBind("./Item/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementCountText;

	[AutoBind("./Item/ChapterFontGroup/Clear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passObj;

	[AutoBind("./Item/ChapterFontGroup/Good", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_perfectOBj;

	[AutoBind("./Item/BattleButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redMark;

	[AutoBind("./NoneItem/NoneText/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	public int LevelId => m_levelId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardRoot.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.SetActiveSafely(_1: false);
	}

	public void Init(bool _1)
	{
		m_isActivity = _1;
		m_fightButton.OnClick.RemoveListener(OnClick);
		m_fightButton.OnClick.AddListener(OnClick);
		m_achievementButton.OnClick.RemoveListener(ShowAchievementUITask);
		m_achievementButton.OnClick.AddListener(ShowAchievementUITask);
		m_rewardDummyList.Clear();
		m_gotTipList.Clear();
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			if (child.name.Contains("ItemDummy"))
			{
				m_rewardDummyList.Add(child);
			}
			CommonItemIconUIController component = child.GetComponent<CommonItemIconUIController>();
			if (component != null)
			{
				m_itemPool.Setup(component.gameObject, m_rewardRoot);
			}
		}
		m_gotTipList.AddRange(m_gotTipRoot.GetChildren());
	}

	public void UpdateDialogSectionItem(int _1, int _1, int _1, int _1)
	{
		m_boxId = _1;
		m_activityId = _1;
		m_unrealSeaId = _1;
		m_sectionId = _1;
		m_levelId = 0;
		m_isDialogSection = true;
		m_isComp = GameStaticVar.gamePlayer._0024xTD(_1);
		m_itemPool.Deactive();
		foreach (GameObject gotTip in m_gotTipList)
		{
			gotTip.SetActiveSafely(_1: false);
		}
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(m_sectionId);
		m_achievementRoot.SetActiveSafely(_1: false);
		m_buffRoot.SetActiveSafely(_1: false);
		m_energyRoot.SetActiveSafely(_1: false);
		m_levelText.SetActiveSafely(_1: false);
		m_nameText.SetTextSafely(configDataUnrealSeaDialogSectionInfo.Name);
		bool flag = (m_isActivity ? GameStaticVar.gamePlayer._0024yTD(m_activityId, m_unrealSeaId, out var _2) : GameStaticVar.gamePlayer._0024YTD(m_activityId, m_unrealSeaId, out _2));
		m_lockStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
	}

	public void UpdateBattleSectionLevelItem(int _1, int _1, int _1, int _1, int _1, bool _1 = false)
	{
		m_boxId = _1;
		m_activityId = _1;
		m_unrealSeaId = _1;
		m_sectionId = _1;
		m_levelId = _1;
		m_isDialogSection = false;
		m_isComp = GameStaticVar.gamePlayer._0024WTD(m_levelId);
		m_buffRoot.SetActiveSafely(_1: false);
		m_achievementRoot.SetActiveSafely(_1: false);
		m_energyRoot.SetActiveSafely(_1: true);
		m_levelText.SetActiveSafely(_1: true);
		m_passObj.SetActiveSafely(_1: false);
		m_perfectOBj.SetActiveSafely(_1: false);
		m_itemPool.Deactive();
		foreach (GameObject gotTip in m_gotTipList)
		{
			gotTip.SetActiveSafely(_1: false);
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
		int _2 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		bool flag = iLBOperationalActivityBase?._0024jCe(currServerTime) ?? false;
		bool flag2 = (m_isActivity ? GameStaticVar.gamePlayer._0024yTD(m_activityId, m_unrealSeaId, out _2) : GameStaticVar.gamePlayer._0024YTD(m_activityId, m_unrealSeaId, out _2)) && (configDataUnrealSeaLevelInfo.PreLevel == null || GameStaticVar.gamePlayer._0024WTD(configDataUnrealSeaLevelInfo.PreLevel.ID));
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(flag ? configDataUnrealSeaLevelInfo.FirstRewardDropId : configDataUnrealSeaLevelInfo.CommonFirstRewardDropId, list);
		m_lockStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Lock");
		if (flag2 | _1)
		{
			m_buffRoot.SetActiveSafely(configDataUnrealSeaLevelInfo.Buff != null && configDataUnrealSeaLevelInfo.Buff.Count > 0);
			m_nameText.SetTextSafely(configDataUnrealSeaLevelInfo.Desc);
			m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelFormat), configDataBattleSceneInfo.DefaultNpcLevel));
			m_energyText.SetTextSafely(m_isComp ? configDataUnrealSeaLevelInfo.EnergySuccess : configDataUnrealSeaLevelInfo.FirstEnergySuccess);
			if (m_typeStateCtrl != null)
			{
				CommonUIStateController typeStateCtrl = m_typeStateCtrl;
				string text;
				if (configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario || configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_ULRBox)
				{
					text = "Story";
				}
				else
				{
					text = (configDataUnrealSeaLevelInfo.LoopStage ? "Repeat" : "Challenge");
				}
				typeStateCtrl.SetToUIStateExtra(text);
			}
			int num = 0;
			foreach (ItemInfo item in list)
			{
				GameObject gameObject = (m_rewardDummyList.IsIndexValid(num) ? m_rewardDummyList.get_Item(num) : null);
				if (gameObject != null)
				{
					bool _3 = false;
					CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out _3, gameObject);
					if (_3)
					{
						commonItemIconUIController.RegisterDefaultItemClick();
					}
					commonItemIconUIController.SetItemInfo(item);
					if (m_isComp)
					{
						(m_gotTipList.IsIndexValid(num) ? m_gotTipList.get_Item(num) : null).SetActiveSafely(_1: true);
					}
				}
				num++;
			}
			int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
			int num2 = GameStaticVar.gamePlayer._0024ZTD(m_levelId).Count();
			if (count > 0)
			{
				m_achievementRoot.SetActiveSafely(_1: true);
				m_achievementCountText.SetTextSafely($"{num2}/{count}");
			}
			if (m_isComp)
			{
				if (count == 0 || count > num2)
				{
					m_passObj.SetActiveSafely(_1: true);
				}
				else
				{
					m_perfectOBj.SetActiveSafely(_1: true);
				}
			}
		}
		if (flag2)
		{
			return;
		}
		string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelLockTip);
		if (flag && _2 == 7310)
		{
			DateTime dateTime = iLBOperationalActivityBase._0024FCe();
			if (configDataUnrealSeaLevelInfo.Belong.Belong.DaysSinceFuncOpen > 0)
			{
				DateTime dateTime2 = dateTime.AddDays(configDataUnrealSeaLevelInfo.Belong.Belong.DaysSinceFuncOpen);
				if (currServerTime.Date < dateTime2.Date)
				{
					int days = (dateTime2.Date - currServerTime.Date).Days;
					if (days > 0)
					{
						text2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
					}
				}
			}
		}
		m_lockText.SetTextSafely(text2);
	}

	public void ShowAchievementUITask()
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}

	public bool UpdateRedPoint(bool _1)
	{
		m_redMark.SetActiveSafely(_1: false);
		if (m_isDialogSection && !m_isComp)
		{
			m_redMark.SetActiveSafely(_1: true);
			return true;
		}
		if (!m_isDialogSection && ((ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId).ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario && !m_isComp) || (_1 && !m_isComp)))
		{
			m_redMark.SetActiveSafely(_1: true);
			return true;
		}
		return false;
	}

	private void OnClick()
	{
		if (EventOnFightButtonClick != null)
		{
			EventOnFightButtonClick(m_isDialogSection, m_unrealSeaId, m_sectionId, m_levelId);
		}
	}
}
