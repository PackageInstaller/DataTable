using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordAchievementUIController : BattleResultProcessSequenceUIController, IAchievementUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/ScrollView/Viewport/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	private List<ConfigDataBattleAchievementInfo> m_uncompList = new List<ConfigDataBattleAchievementInfo>();

	private List<ConfigDataBattleAchievementInfo> m_compeletedList = new List<ConfigDataBattleAchievementInfo>();

	private List<ConfigDataBattleAchievementInfo> m_compeletingList = new List<ConfigDataBattleAchievementInfo>();

	private List<CrosswordAchievementItemUIController> m_itemCtrlList = new List<CrosswordAchievementItemUIController>();

	private int m_battleSceneId;

	private bool m_returnBtnClickable;

	private bool m_needPlay = true;

	public override bool canStart
	{
		get
		{
			if (m_needPlay)
			{
				return base.canStart;
			}
			return false;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/XunZiAchItemUIPrefab.prefab"), OnItemInit);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_returnBtnClickable = false;
		gameObject.SetActiveSafely(p2: false);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		CrosswordAchievementItemUIController p2 = GameObjectUtility.AddControllerToGameObject<CrosswordAchievementItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	public void UpdateView(ConfigDataBattleSceneInfo p1, List<int> p2 = null, bool p3 = true, bool p4 = false, BattleType p5 = BattleType.BattleType_None, BattleResultDataCollection p6 = null)
	{
		m_battleSceneId = p1.ID;
		m_needPlay = true;
		m_pool.ReleaseAll();
		m_uncompList.Clear();
		m_compeletedList.Clear();
		m_compeletingList.Clear();
		m_itemCtrlList.Clear();
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in p1.BattleAchievementInfos)
		{
			if (!battleAchievementInfo.IsHide)
			{
				List<ConfigDataBattleAchievementInfo> list;
				if (p2 != null && p2.Contains(battleAchievementInfo.ID))
				{
					list = m_compeletingList;
				}
				else
				{
					list = ((!AchievementUtility.IsAchievementCompleted(battleAchievementInfo.ID)) ? m_uncompList : m_compeletedList);
				}
				list.Add(battleAchievementInfo);
			}
		}
		ShowItemList(m_compeletingList, AchievementItemUIController.EState.Completing, p3);
		ShowItemList(m_uncompList, AchievementItemUIController.EState.Normal, p3);
		ShowItemList(m_compeletedList, AchievementItemUIController.EState.Complete, p3);
		m_returnBtnClickable = false;
	}

	public void SkipPlay()
	{
		m_needPlay = false;
	}

	private void OnReturnBtnClicked()
	{
		if (!m_returnBtnClickable)
		{
			return;
		}
		m_returnBtnClickable = false;
		foreach (CrosswordAchievementItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.canStart)
			{
				itemCtrl.SetState(AchievementItemUIController.EState.Completing, p2: true);
				itemCtrl.canStart = false;
			}
		}
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
			End();
		});
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			StartSequence();
		});
	}

	protected override void OnSequenceEnd(IBattleResultProcess p1)
	{
		m_returnBtnClickable = true;
	}

	private void ShowItemList(List<ConfigDataBattleAchievementInfo> p1, AchievementItemUIController.EState p2, bool p3)
	{
		foreach (ConfigDataBattleAchievementInfo item in p1)
		{
			CrosswordAchievementItemUIController crosswordAchievementItemUIController = m_pool.FetchComponent<CrosswordAchievementItemUIController>();
			crosswordAchievementItemUIController.UpdateView(item, p3);
			if (p2 == AchievementItemUIController.EState.Completing)
			{
				crosswordAchievementItemUIController.SetState(AchievementItemUIController.EState.Normal);
				crosswordAchievementItemUIController.canStart = true;
			}
			else
			{
				crosswordAchievementItemUIController.SetState(p2);
				crosswordAchievementItemUIController.canStart = false;
			}
			m_itemCtrlList.Add(crosswordAchievementItemUIController);
			AddProcess(crosswordAchievementItemUIController);
		}
	}
}
