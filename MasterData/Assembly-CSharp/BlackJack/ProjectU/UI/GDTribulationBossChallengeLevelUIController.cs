using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeLevelUIController : UIControllerBase
{
	private GameObjectPool<GDTribulationBossChallengeLevelPassItemUIController> m_passItemPool = new GameObjectPool<GDTribulationBossChallengeLevelPassItemUIController>();

	private GameObjectPool<GDTribulationBossChallengeLevelUnlockItemUIController> m_unlockItemPool = new GameObjectPool<GDTribulationBossChallengeLevelUnlockItemUIController>();

	private GameObjectPool<GDTribulationBossChallengeLevelLockItemUIController> m_lockItemPool = new GameObjectPool<GDTribulationBossChallengeLevelLockItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preLevelButton;

	[AutoBind("./Detail/ForwardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextLevelButton;

	[AutoBind("./Detail/MiddleList/BossItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./Detail/MiddleList/BossItem/TaskGroup/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./Detail/MiddleList/BossItem/TaskGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementText;

	[AutoBind("./Detail/MiddleList/BossItem/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNameText;

	[AutoBind("./Detail/MiddleList/BossItem/ScoreGroup/ScoreText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Detail/MiddleList/BossItem/TitleGroup/Mask/BossIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImage;

	[AutoBind("./Detail/MiddleList/BossItem/TitleGroup/Nature", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_actorSignImage;

	[AutoBind("./Detail/MiddleList/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passItemObj;

	[AutoBind("./Detail/MiddleList/DifficultyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockItemObj;

	[AutoBind("./Detail/MiddleList/TeamGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockItemObj;

	[AutoBind("./Detail/MiddleList/TeamRoot/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/MiddleList/TeamRoot", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_itemScroll;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemObj;

	public event Action<int, int> EventOnLevelItemResetButtonClick;

	public event Action<int> EventOnLevelItemNormalBattleButtonClick;

	public event Action<int> EventOnLevelItemChallengeBattleButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeLevelPassItemUIController>(m_passItemObj);
		GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeLevelUnlockItemUIController>(m_unlockItemObj);
		GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeLevelLockItemUIController>(m_lockItemObj);
		m_passItemPool.Setup(m_passItemObj, m_itemRoot);
		m_unlockItemPool.Setup(m_unlockItemObj, m_itemRoot);
		m_lockItemPool.Setup(m_lockItemObj, m_itemRoot);
		m_passItemObj.SetActiveSafely(p2: false);
		m_unlockItemObj.SetActiveSafely(p2: false);
		m_lockItemObj.SetActiveSafely(p2: false);
		m_heroItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetItemsShowOrCloseUIProcess(bool p1)
	{
		UIProcess uIProcess = null;
		foreach (GDTribulationBossChallengeLevelPassItemUIController item in m_passItemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				UIProcess showOrCloseUIProcess = item.GetShowOrCloseUIProcess(p1);
				if (uIProcess == null)
				{
					uIProcess = showOrCloseUIProcess;
				}
				else
				{
					uIProcess.AddChild(item.GetShowOrCloseUIProcess(p1));
				}
			}
		}
		foreach (GDTribulationBossChallengeLevelUnlockItemUIController item2 in m_unlockItemPool.GetList())
		{
			if (item2.gameObject.activeSelf)
			{
				UIProcess showOrCloseUIProcess2 = item2.GetShowOrCloseUIProcess(p1);
				if (uIProcess == null)
				{
					uIProcess = showOrCloseUIProcess2;
				}
				else
				{
					uIProcess.AddChild(item2.GetShowOrCloseUIProcess(p1));
				}
			}
		}
		foreach (GDTribulationBossChallengeLevelLockItemUIController item3 in m_lockItemPool.GetList())
		{
			if (item3.gameObject.activeSelf)
			{
				UIProcess showOrCloseUIProcess3 = item3.GetShowOrCloseUIProcess(p1);
				if (uIProcess == null)
				{
					uIProcess = showOrCloseUIProcess3;
				}
				else
				{
					uIProcess.AddChild(item3.GetShowOrCloseUIProcess(p1));
				}
			}
		}
		return uIProcess;
	}

	public void UpdatePanel(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p2);
		ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(p2);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataGDTribulationBossBattleInfo.BossActorSign);
		m_bossNameText.SetTextSafely(configDataGDTribulationBossBattleInfo.BossName);
		m_bossImage.sprite = AssetUtility.GetSprite(configDataGDTribulationBossBattleInfo.BossResPath);
		m_actorSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
		m_scoreText.SetTextSafely(gDTribulationLevelInfo._0024fjb());
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationBossBattleInfo.HardBattleID);
		if (configDataBattleSceneInfo != null && configDataBattleSceneInfo.BattleAchievementIds != null && configDataBattleSceneInfo.BattleAchievementIds.Count > 0)
		{
			m_titleStateCtrl.SetToUIStateExtra("Normal");
			int num = 0;
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (GameStaticVar.gamePlayer._0024yKd(battleAchievementId))
				{
					num++;
				}
			}
			m_achievementText.SetTextSafely($"{num}/{configDataBattleSceneInfo.BattleAchievementIds.Count}");
		}
		else
		{
			m_titleStateCtrl.SetToUIStateExtra("None");
		}
		m_passItemPool.Deactive();
		m_unlockItemPool.Deactive();
		m_lockItemPool.Deactive();
		int num2 = ((gDTribulationLevelInfo.BattleRecordInfos != null) ? gDTribulationLevelInfo.BattleRecordInfos.Count : 0);
		for (int i = 0; i < configDataGDTribulationBossBattleInfo.BattleRecordNum; i++)
		{
			bool p3 = false;
			if (i < num2)
			{
				GDTribulationBossChallengeLevelPassItemUIController gDTribulationBossChallengeLevelPassItemUIController = m_passItemPool.Allocate(out p3);
				if (p3)
				{
					gDTribulationBossChallengeLevelPassItemUIController.Init(m_heroItemObj);
					gDTribulationBossChallengeLevelPassItemUIController.EventOnResetButtonClick += OnLevelItemRecordResetButtonClick;
				}
				gDTribulationBossChallengeLevelPassItemUIController.UpdateItem(p1, p2, i, gDTribulationLevelInfo.BattleRecordInfos.get_Item(i));
				gDTribulationBossChallengeLevelPassItemUIController.gameObject.transform.SetAsLastSibling();
			}
			else if (i == num2)
			{
				GDTribulationBossChallengeLevelUnlockItemUIController gDTribulationBossChallengeLevelUnlockItemUIController = m_unlockItemPool.Allocate(out p3);
				if (p3)
				{
					gDTribulationBossChallengeLevelUnlockItemUIController.Init();
					gDTribulationBossChallengeLevelUnlockItemUIController.EventOnNormalBattleButtonClick += OnLevelItemNormalBattleButtonClick;
					gDTribulationBossChallengeLevelUnlockItemUIController.EventOnChallengeBattleButtonClick += OnLevelItemChallengeBattleButtonClick;
				}
				gDTribulationBossChallengeLevelUnlockItemUIController.UpdateItem(p1, p2);
				gDTribulationBossChallengeLevelUnlockItemUIController.gameObject.transform.SetAsLastSibling();
			}
			else
			{
				GDTribulationBossChallengeLevelLockItemUIController gDTribulationBossChallengeLevelLockItemUIController = m_lockItemPool.Allocate(out p3);
				gDTribulationBossChallengeLevelLockItemUIController.UpdateItem(i);
				gDTribulationBossChallengeLevelLockItemUIController.gameObject.transform.SetAsLastSibling();
			}
		}
		m_itemScroll.verticalNormalizedPosition = 1f;
	}

	public void UpdateLevelChangeButton(bool p1)
	{
		m_preLevelButton.SetActiveSafely(p1);
		m_nextLevelButton.SetActiveSafely(p1);
	}

	private void OnLevelItemRecordResetButtonClick(int p1, int p2)
	{
		if (EventOnLevelItemResetButtonClick != null)
		{
			EventOnLevelItemResetButtonClick(p1, p2);
		}
	}

	private void OnLevelItemNormalBattleButtonClick(int p1)
	{
		if (EventOnLevelItemNormalBattleButtonClick != null)
		{
			EventOnLevelItemNormalBattleButtonClick(p1);
		}
	}

	private void OnLevelItemChallengeBattleButtonClick(int p1)
	{
		if (EventOnLevelItemChallengeBattleButtonClick != null)
		{
			EventOnLevelItemChallengeBattleButtonClick(p1);
		}
	}
}
