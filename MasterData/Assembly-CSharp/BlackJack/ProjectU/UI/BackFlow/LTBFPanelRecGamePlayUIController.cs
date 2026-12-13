using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelRecGamePlayUIController : LTBFPanelBaseUIController
{
	private const int RECCOUNT = 3;

	private readonly List<BackFlowRecommendItemInfo> m_showingRecList = new List<BackFlowRecommendItemInfo>(3);

	private Queue<BackFlowRecommendItemInfo> m_initRecQueue;

	private EasyObjectPool m_recItemPool;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_recItemPrefabRoot;

	[AutoBind("./ScrollView/Viewport/Content/RecommendItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_recItemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recItemPrefab.SetActiveSafely(_1: false);
		if (m_recItemPool == null)
		{
			m_recItemPool = m_recItemPrefabRoot.GetOrAddComponent<EasyObjectPool>();
			PoolInfo poolInfo = new PoolInfo
			{
				poolName = typeof(LTBFPanelRecItemUICtrl).Name,
				prefab = m_recItemPrefab,
				poolSize = 3
			};
			m_recItemPool.poolInfo = new PoolInfo[1] { poolInfo };
			m_recItemPool.EventOnPoolObjectCreated += OnRecItemCreate;
		}
		m_recItemPool.CreatePools();
	}

	public void InitRecInfo(List<BackFlowRecommendItemInfo> _1)
	{
		m_initRecQueue = new Queue<BackFlowRecommendItemInfo>(_1);
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		base.UpdatePanel(_1, _1);
		RefreshRecItemsInfo(_1);
	}

	private void OnRecItemCreate(string _1, GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<LTBFPanelRecItemUICtrl>(_1).ActionOnRecItemChange = OnRecItemChange;
	}

	private void RefreshRecItemsInfo(bool _1)
	{
		if (m_initRecQueue == null)
		{
			Debug.LogError("m_initRecList is null!");
			return;
		}
		while (m_showingRecList.Count < 3 && m_initRecQueue.Count > 0)
		{
			BackFlowRecommendItemInfo backFlowRecommendItemInfo = m_initRecQueue.Dequeue();
			m_showingRecList.Add(backFlowRecommendItemInfo);
			LTBFPanelRecItemUICtrl component = m_recItemPool.GetObjectFromPool(typeof(LTBFPanelRecItemUICtrl).Name).GetComponent<LTBFPanelRecItemUICtrl>();
			component.UpdateRecItemInfo(backFlowRecommendItemInfo);
			component.transform.SetAsLastSibling();
		}
	}

	private void OnRecItemChange(LTBFPanelRecItemUICtrl _1)
	{
		int num = m_showingRecList.FindIndex((BackFlowRecommendItemInfo backFlowRecommendItemInfo2) => backFlowRecommendItemInfo2 == _1.RecItemInfo);
		if (num < 0)
		{
			Debug.LogError("recItemInfo not found!");
			return;
		}
		if (m_initRecQueue.Count <= 0)
		{
			Debug.LogError("m_initRecList.Count is 0");
			return;
		}
		BackFlowRecommendItemInfo backFlowRecommendItemInfo = m_initRecQueue.Dequeue();
		m_initRecQueue.Enqueue(m_showingRecList.get_Item(num));
		m_showingRecList.set_Item(num, backFlowRecommendItemInfo);
		_1.UpdateRecItemInfo(backFlowRecommendItemInfo);
	}
}
