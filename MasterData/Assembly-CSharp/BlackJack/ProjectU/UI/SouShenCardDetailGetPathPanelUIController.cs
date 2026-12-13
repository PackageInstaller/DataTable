using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenCardDetailGetPathPanelUIController : UIControllerBase
{
	private GameObjectPool<SouShenCardGetPathItemUIController> m_getPathItemPool = new GameObjectPool<SouShenCardGetPathItemUIController>();

	private GameObjectPool<SouShenCardGetPathItemUIController> m_battleItemPool = new GameObjectPool<SouShenCardGetPathItemUIController>();

	private GameObjectPool<SouShenCardGetPathItemUIController> m_qinLingItemPool = new GameObjectPool<SouShenCardGetPathItemUIController>();

	public Action<GetPathData> EventOnGetPathButtonGoClick;

	[AutoBind("./Reward/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getPathObj;

	[AutoBind("./Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getPathRoot;

	[AutoBind("./Battle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battlePathRoot;

	[AutoBind("./Battle/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battlePathObj;

	[AutoBind("./QingLing", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qinLingPathRoot;

	[AutoBind("./QingLing/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qinLingPathObj;

	[AutoBind("./QingLing", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qinLingStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<SouShenCardGetPathItemUIController>(m_battlePathObj);
		GameObjectUtility.AddControllerToGameObject<SouShenCardGetPathItemUIController>(m_getPathObj);
		GameObjectUtility.AddControllerToGameObject<SouShenCardGetPathItemUIController>(m_qinLingPathObj);
		m_getPathItemPool.Setup(m_getPathObj, m_getPathRoot);
		m_battleItemPool.Setup(m_battlePathObj, m_battlePathRoot);
		m_qinLingItemPool.Setup(m_qinLingPathObj, m_qinLingPathRoot);
		m_getPathObj.SetActiveSafely(_1: false);
		m_battlePathObj.SetActiveSafely(_1: false);
		m_qinLingPathObj.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(int _1)
	{
		m_getPathItemPool.Deactive();
		m_battleItemPool.Deactive();
		m_qinLingItemPool.Deactive();
		m_battlePathRoot.SetActiveSafely(_1: false);
		m_getPathRoot.SetActiveSafely(_1: false);
		gameObject.SetActiveSafely(_1: false);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		m_qinLingStateCtrl.SetToUIStateExtra((configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character) ? "Character" : "Other");
		m_qinLingPathRoot.SetActiveSafely(_1: false);
		List<GetPathData> list = new List<GetPathData>();
		List<GetPathData> list2 = new List<GetPathData>();
		List<GetPathData> list3 = new List<GetPathData>();
		List<int> list4 = new List<int>();
		foreach (SouShenFengYaoLuInfo item in GameStaticVar.gamePlayer._0024gEe())
		{
			ConfigDataSouShenGuildHallMonsterRefinerInfo configDataSouShenGuildHallMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenGuildHallMonsterRefinerInfo(item.FengYaoLuConf.GuildHallMonsterRefinerId);
			if (configDataSouShenGuildHallMonsterRefinerInfo == null)
			{
				continue;
			}
			foreach (RewardCardInfo item2 in configDataSouShenGuildHallMonsterRefinerInfo.RewardCardsInfo)
			{
				if (item2.CardId == _1)
				{
					list4.Add(item.ID);
					break;
				}
			}
		}
		foreach (GetPathData getPath in configDataSouShenCardInfo.GetPathList)
		{
			if (getPath.PathType == GetPathType.GetPathType_TextOnly)
			{
				list3.Add(getPath);
			}
			else if (getPath.PathType == GetPathType.GetPathType_SouShenBattle)
			{
				list2.Add(getPath);
			}
			else
			{
				list.Add(getPath);
			}
		}
		if (list3.Count > 0)
		{
			gameObject.SetActiveSafely(_1: true);
			m_qinLingPathRoot.SetActiveSafely(_1: true);
			foreach (GetPathData item3 in list3)
			{
				SouShenCardGetPathItemUIController souShenCardGetPathItemUIController = m_qinLingItemPool.Allocate(out var _2);
				if (_2)
				{
					souShenCardGetPathItemUIController.Init();
					souShenCardGetPathItemUIController.EventOnGetPathButtonGoClick = (Action<GetPathData>)Delegate.Combine(souShenCardGetPathItemUIController.EventOnGetPathButtonGoClick, new Action<GetPathData>(OnGoButtonClick));
				}
				souShenCardGetPathItemUIController.UpdateItem(item3);
			}
		}
		if (list.Count > 0)
		{
			gameObject.SetActiveSafely(_1: true);
			m_getPathRoot.SetActiveSafely(_1: true);
			foreach (GetPathData item4 in list)
			{
				SouShenCardGetPathItemUIController souShenCardGetPathItemUIController2 = m_getPathItemPool.Allocate(out var _3);
				if (_3)
				{
					souShenCardGetPathItemUIController2.Init();
					souShenCardGetPathItemUIController2.EventOnGetPathButtonGoClick = (Action<GetPathData>)Delegate.Combine(souShenCardGetPathItemUIController2.EventOnGetPathButtonGoClick, new Action<GetPathData>(OnGoButtonClick));
				}
				souShenCardGetPathItemUIController2.UpdateItem(item4);
			}
		}
		if (list2.Count <= 0 && list4.Count <= 0)
		{
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		m_battlePathRoot.SetActiveSafely(_1: true);
		foreach (GetPathData item5 in list2)
		{
			SouShenCardGetPathItemUIController souShenCardGetPathItemUIController3 = m_battleItemPool.Allocate(out var _4);
			if (_4)
			{
				souShenCardGetPathItemUIController3.Init();
				souShenCardGetPathItemUIController3.EventOnGetPathButtonGoClick = (Action<GetPathData>)Delegate.Combine(souShenCardGetPathItemUIController3.EventOnGetPathButtonGoClick, new Action<GetPathData>(OnGoButtonClick));
			}
			souShenCardGetPathItemUIController3.UpdateItem(item5);
		}
		foreach (int item6 in list4)
		{
			SouShenCardGetPathItemUIController souShenCardGetPathItemUIController4 = m_battleItemPool.Allocate(out var _5);
			if (_5)
			{
				souShenCardGetPathItemUIController4.Init();
				souShenCardGetPathItemUIController4.EventOnGetPathButtonGoClick = (Action<GetPathData>)Delegate.Combine(souShenCardGetPathItemUIController4.EventOnGetPathButtonGoClick, new Action<GetPathData>(OnGoButtonClick));
			}
			souShenCardGetPathItemUIController4.UpdateItem(item6);
		}
	}

	private void OnGoButtonClick(GetPathData _1)
	{
		if (EventOnGetPathButtonGoClick != null)
		{
			EventOnGetPathButtonGoClick(_1);
		}
	}
}
