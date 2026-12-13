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
		gameObject.SetActiveSafely(_1: false);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CrosswordAchievementItemUIController crosswordAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<CrosswordAchievementItemUIController>(_1.obj);
		_1.AddComponent(crosswordAchievementItemUIController);
	}

	public void UpdateView(ConfigDataBattleSceneInfo _1, List<int> _1 = null, bool _1 = true, bool _1 = false, BattleType _1 = BattleType.BattleType_None, BattleResultDataCollection _1 = null)
	{
		m_battleSceneId = _1.ID;
		m_needPlay = true;
		m_pool.ReleaseAll();
		m_uncompList.Clear();
		m_compeletedList.Clear();
		m_compeletingList.Clear();
		m_itemCtrlList.Clear();
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in _1.BattleAchievementInfos)
		{
			if (!battleAchievementInfo.IsHide)
			{
				List<ConfigDataBattleAchievementInfo> list;
				if (_1 != null && _1.Contains(battleAchievementInfo.ID))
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
		ShowItemList(m_compeletingList, AchievementItemUIController.EState.Completing, _1);
		ShowItemList(m_uncompList, AchievementItemUIController.EState.Normal, _1);
		ShowItemList(m_compeletedList, AchievementItemUIController.EState.Complete, _1);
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
				itemCtrl.SetState(AchievementItemUIController.EState.Completing, _1: true);
				itemCtrl.canStart = false;
			}
		}
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			gameObject.SetActiveSafely(_1: false);
			End();
		});
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			StartSequence();
		});
	}

	protected override void OnSequenceEnd(IBattleResultProcess _1)
	{
		m_returnBtnClickable = true;
	}

	private void ShowItemList(List<ConfigDataBattleAchievementInfo> _1, AchievementItemUIController.EState _1, bool _1)
	{
		foreach (ConfigDataBattleAchievementInfo item in _1)
		{
			CrosswordAchievementItemUIController crosswordAchievementItemUIController = m_pool.FetchComponent<CrosswordAchievementItemUIController>();
			crosswordAchievementItemUIController.UpdateView(item, _1);
			if (_1 == AchievementItemUIController.EState.Completing)
			{
				crosswordAchievementItemUIController.SetState(AchievementItemUIController.EState.Normal);
				crosswordAchievementItemUIController.canStart = true;
			}
			else
			{
				crosswordAchievementItemUIController.SetState(_1);
				crosswordAchievementItemUIController.canStart = false;
			}
			m_itemCtrlList.Add(crosswordAchievementItemUIController);
			AddProcess(crosswordAchievementItemUIController);
		}
	}
}
