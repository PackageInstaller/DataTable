using System;
using System.Collections.Generic;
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

public class RiftUnrealSeaLevelItemUIController : UIControllerBase
{
	private int m_activityId;

	private int m_riftUnrealSeaId;

	private int m_chapterId;

	private int m_levelId;

	private bool m_isUnlock;

	private bool m_isComp;

	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	private List<GameObject> m_rewardDummyList = new List<GameObject>();

	private List<GameObject> m_gotTipList = new List<GameObject>();

	public Action<int, int, int> EventOnFightButtonClick;

	[AutoBind("./UnlockGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./UnlockGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./UnlockGroup/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./UnlockGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./UnlockGroup/EngryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./UnlockGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffRoot;

	[AutoBind("./UnlockGroup/TipGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockStateCtrl;

	[AutoBind("./UnlockGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementRoot;

	[AutoBind("./UnlockGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./UnlockGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./UnlockGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./UnlockGroup/GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotTipRoot;

	[AutoBind("./UnlockGroup/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementCountText;

	[AutoBind("./UnlockGroup/ChapterFontGroup/Clear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passObj;

	[AutoBind("./UnlockGroup/ChapterFontGroup/Good", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_perfectOBj;

	[AutoBind("./UnlockGroup/BattleButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redMark;

	[AutoBind("./LockGroup/NoneText/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	public int LevelId => m_levelId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardRoot.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.SetActiveSafely(_1: false);
	}

	public void Init()
	{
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

	public void UpdateLevelItem(int _1, int _1, int _1, int _1)
	{
		m_activityId = _1;
		m_riftUnrealSeaId = _1;
		m_chapterId = _1;
		m_levelId = _1;
		m_isComp = GameStaticVar.gamePlayer._0024aRD(m_levelId);
		m_buffRoot.SetActiveSafely(_1: false);
		m_achievementRoot.SetActiveSafely(_1: false);
		m_energyRoot.SetActiveSafely(_1: false);
		m_levelText.SetActiveSafely(_1: false);
		m_passObj.SetActiveSafely(_1: false);
		m_perfectOBj.SetActiveSafely(_1: false);
		m_sweepButton.SetActiveSafely(_1: false);
		m_itemPool.Deactive();
		foreach (GameObject gotTip in m_gotTipList)
		{
			gotTip.SetActiveSafely(_1: false);
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(_1);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataRiftSectionInfo.FirstRewardDropId, list);
		int _2 = 0;
		m_isUnlock = RiftUnrealSeaUtil.IsLevelUnlock(_1, out _2);
		m_lockStateCtrl.SetToUIStateExtra(m_isUnlock ? "Normal" : "Lock");
		if (m_isUnlock)
		{
			if (configDataRiftSectionInfo.RiftLevelId != 0)
			{
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
				m_levelText.SetActiveSafely(_1: true);
				m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelFormat), configDataBattleSceneInfo.DefaultNpcLevel));
				m_energyRoot.SetActiveSafely(_1: true);
				m_energyText.SetTextSafely((!m_isComp) ? configDataRiftLevelInfo.FirstEnergySuccess : 0);
				int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
				int num = 0;
				if (count > 0)
				{
					foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
					{
						if (GameStaticVar.gamePlayer._0024ufd(battleAchievementId))
						{
							num++;
						}
					}
					m_achievementRoot.SetActiveSafely(_1: true);
					m_achievementCountText.SetTextSafely($"{num}/{count}");
				}
				if (m_isComp)
				{
					if (count > num)
					{
						m_passObj.SetActiveSafely(_1: true);
					}
					else
					{
						m_perfectOBj.SetActiveSafely(_1: true);
					}
				}
			}
			else
			{
				m_passObj.SetActiveSafely(m_isComp);
			}
			m_nameText.SetTextSafely(configDataRiftSectionInfo.Name);
			if (m_typeStateCtrl != null)
			{
				m_typeStateCtrl.SetToUIStateExtra((configDataRiftSectionExtInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario) ? "Story" : "Challenge");
			}
			int num2 = 0;
			{
				foreach (ItemInfo item in list)
				{
					GameObject gameObject = (m_rewardDummyList.IsIndexValid(num2) ? m_rewardDummyList.get_Item(num2) : null);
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
							(m_gotTipList.IsIndexValid(num2) ? m_gotTipList.get_Item(num2) : null).SetActiveSafely(_1: true);
						}
					}
					num2++;
				}
				return;
			}
		}
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelLockTip);
		if (_2 == 3318)
		{
			DateTime dateTime = iLBOperationalActivityBase._0024FCe();
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime dateTime2 = dateTime.AddDays(configDataRiftSectionExtInfo.DaysSinceActivity);
			if (currServerTime.Date < dateTime2.Date)
			{
				int days = (dateTime2.Date - currServerTime.Date).Days;
				if (days > 0)
				{
					text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
				}
			}
		}
		m_lockText.SetTextSafely(text);
	}

	public void ShowAchievementUITask()
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_levelId);
		ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}

	public bool UpdateRedPoint(bool _1)
	{
		m_redMark.SetActiveSafely(_1: false);
		if (!m_isComp)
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
			EventOnFightButtonClick(m_riftUnrealSeaId, m_chapterId, m_levelId);
		}
	}
}
