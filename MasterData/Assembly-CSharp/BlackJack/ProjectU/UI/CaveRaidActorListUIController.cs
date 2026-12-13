using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidActorListUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Bg", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./HeroListPanel/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_pool;

	public Action actionOnCloseBtnClicked;

	public Action<CaveRaidActorUIController> actionOnActorItemClicked;

	private List<int> m_actorIdList = new List<int>();

	private List<int> m_normalActorIdList = new List<int>();

	private List<int> m_deadActorIdList = new List<int>();

	private List<int> m_doneActorIdList = new List<int>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_pool.CreatePools();
	}

	public void UpdateView()
	{
		CollectActors();
		CollectActors();
		m_scrollRect.totalCount = m_actorIdList.Count;
		m_scrollRect.RefillCells();
	}

	public void PlayShow()
	{
		this.SetActiveSafely(_1: true);
	}

	public void PlayClose(Action _1)
	{
		if (gameObject.activeSelf)
		{
			this.SetActiveSafely(_1: false);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CaveRaidActorUIController caveRaidActorUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidActorUIController>(_1);
		caveRaidActorUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(caveRaidActorUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		caveRaidActorUIController.actionOnClicked = (Action<CaveRaidActorUIController>)Delegate.Combine(caveRaidActorUIController.actionOnClicked, new Action<CaveRaidActorUIController>(OnItemClicked));
		caveRaidActorUIController.Init(caveRaidActorUIController);
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		CaveRaidActorUIController caveRaidActorUIController = _1 as CaveRaidActorUIController;
		int num = m_actorIdList.get_Item(caveRaidActorUIController.ItemIndex);
		caveRaidActorUIController.UpdateView(num);
		if (m_deadActorIdList.Contains(num))
		{
			caveRaidActorUIController.SetState(CaveRaidActorUIController.EState.Dead);
		}
		else if (m_doneActorIdList.Contains(num))
		{
			caveRaidActorUIController.SetState(CaveRaidActorUIController.EState.Done);
		}
		else
		{
			caveRaidActorUIController.SetState(CaveRaidActorUIController.EState.Normal);
		}
	}

	private void OnItemClicked(CaveRaidActorUIController _1)
	{
		if (actionOnActorItemClicked != null)
		{
			actionOnActorItemClicked(_1);
		}
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void CollectActors()
	{
		m_normalActorIdList.Clear();
		m_doneActorIdList.Clear();
		m_deadActorIdList.Clear();
		m_actorIdList.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024QmD())
		{
			int num = item._0024MIC();
			if (GameStaticVar.gamePlayer._0024kYD().Contains(num))
			{
				m_deadActorIdList.Add(num);
				continue;
			}
			if (GameStaticVar.gamePlayer._0024lyd().ContainsKey(num))
			{
				m_doneActorIdList.Add(num);
			}
			m_normalActorIdList.Add(num);
		}
		m_normalActorIdList.Sort(SortByBattlePower);
		m_deadActorIdList.Sort(SortByBattlePower);
		m_actorIdList.AddRange(m_normalActorIdList);
		m_actorIdList.AddRange(m_deadActorIdList);
	}

	private int SortByBattlePower(int _1, int _1)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		return GameStaticVar.gamePlayer._0024qmD(_1)._0024dJC().CompareTo(staticActor._0024dJC());
	}
}
