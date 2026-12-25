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
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardRoot.transform);
		PrefabControllerCreater.CreateAllControllers(p);
		p.SetActiveSafely(p2: false);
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

	public void UpdateLevelItem(int p1, int p2, int p3, int p4)
	{
		m_activityId = p1;
		m_riftUnrealSeaId = p2;
		m_chapterId = p3;
		m_levelId = p4;
		m_isComp = GameStaticVar.gamePlayer._0024TXD(m_levelId);
		m_buffRoot.SetActiveSafely(p2: false);
		m_achievementRoot.SetActiveSafely(p2: false);
		m_energyRoot.SetActiveSafely(p2: false);
		m_levelText.SetActiveSafely(p2: false);
		m_passObj.SetActiveSafely(p2: false);
		m_perfectOBj.SetActiveSafely(p2: false);
		m_sweepButton.SetActiveSafely(p2: false);
		m_itemPool.Deactive();
		foreach (GameObject gotTip in m_gotTipList)
		{
			gotTip.SetActiveSafely(p2: false);
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(p4);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p4);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataRiftSectionInfo.FirstRewardDropId, list);
		int p5 = 0;
		m_isUnlock = RiftUnrealSeaUtil.IsLevelUnlock(p4, out p5);
		m_lockStateCtrl.SetToUIStateExtra(m_isUnlock ? "Normal" : "Lock");
		if (m_isUnlock)
		{
			if (configDataRiftSectionInfo.RiftLevelId != 0)
			{
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
				m_levelText.SetActiveSafely(p2: true);
				m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelFormat), configDataBattleSceneInfo.DefaultNpcLevel));
				m_energyRoot.SetActiveSafely(p2: true);
				m_energyText.SetTextSafely((!m_isComp) ? configDataRiftLevelInfo.FirstEnergySuccess : 0);
				int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
				int num = 0;
				if (count > 0)
				{
					foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
					{
						if (GameStaticVar.gamePlayer._0024yKd(battleAchievementId))
						{
							num++;
						}
					}
					m_achievementRoot.SetActiveSafely(p2: true);
					m_achievementCountText.SetTextSafely($"{num}/{count}");
				}
				if (m_isComp)
				{
					if (count > num)
					{
						m_passObj.SetActiveSafely(p2: true);
					}
					else
					{
						m_perfectOBj.SetActiveSafely(p2: true);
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
						bool p6 = false;
						CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out p6, gameObject);
						if (p6)
						{
							commonItemIconUIController.RegisterDefaultItemClick();
						}
						commonItemIconUIController.SetItemInfo(item);
						if (m_isComp)
						{
							(m_gotTipList.IsIndexValid(num2) ? m_gotTipList.get_Item(num2) : null).SetActiveSafely(p2: true);
						}
					}
					num2++;
				}
				return;
			}
		}
		string p7 = ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelLockTip);
		if (p5 == 3318)
		{
			DateTime dateTime = iLBOperationalActivityBase._0024Gke();
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime dateTime2 = dateTime.AddDays(configDataRiftSectionExtInfo.DaysSinceActivity);
			if (currServerTime.Date < dateTime2.Date)
			{
				int days = (dateTime2.Date - currServerTime.Date).Days;
				if (days > 0)
				{
					p7 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
				}
			}
		}
		m_lockText.SetTextSafely(p7);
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

	public bool UpdateRedPoint(bool p1)
	{
		m_redMark.SetActiveSafely(p2: false);
		if (!m_isComp)
		{
			m_redMark.SetActiveSafely(p2: true);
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
