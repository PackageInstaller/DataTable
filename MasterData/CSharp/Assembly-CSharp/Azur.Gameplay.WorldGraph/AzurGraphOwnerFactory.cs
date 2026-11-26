using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;

namespace Azur.Gameplay.WorldGraph;

public class AzurGraphOwnerFactory
{
	private Dictionary<EAzurGraphOwnerType, Func<AzurGraphOwnerCreateDataBase, IAzurGraphOwner>> m_CreateFuncDic;

	public void Init()
	{
		m_CreateFuncDic = AzurCollectionPool<Dictionary<EAzurGraphOwnerType, Func<AzurGraphOwnerCreateDataBase, IAzurGraphOwner>>, KeyValuePair<EAzurGraphOwnerType, Func<AzurGraphOwnerCreateDataBase, IAzurGraphOwner>>>.Get();
		m_CreateFuncDic.Add(EAzurGraphOwnerType.Flow, CreateFlowGraphOwner);
		m_CreateFuncDic.Add(EAzurGraphOwnerType.BehaviourTree, CreateBehaviourTreeOwner);
		m_CreateFuncDic.Add(EAzurGraphOwnerType.Fsm, CreateFsmGraphOwner);
		m_CreateFuncDic.Add(EAzurGraphOwnerType.SubBehaviourTree, CreateSubBehaviourTreeOwner);
	}

	private IAzurGraphOwner CreateFlowGraphOwner(AzurGraphOwnerCreateDataBase createData)
	{
		AzurFlowGraphOwner azurFlowGraphOwner = PoolManager.Instance.FastGet<AzurFlowGraphOwner>();
		azurFlowGraphOwner.CreateGraphOwner(createData);
		return azurFlowGraphOwner;
	}

	private IAzurGraphOwner CreateBehaviourTreeOwner(AzurGraphOwnerCreateDataBase createData)
	{
		AzurBehaviourTreeGraphOwner azurBehaviourTreeGraphOwner = PoolManager.Instance.FastGet<AzurBehaviourTreeGraphOwner>();
		azurBehaviourTreeGraphOwner.CreateGraphOwner(createData);
		return azurBehaviourTreeGraphOwner;
	}

	private IAzurGraphOwner CreateFsmGraphOwner(AzurGraphOwnerCreateDataBase createData)
	{
		AzurFsmGraphOwner azurFsmGraphOwner = PoolManager.Instance.FastGet<AzurFsmGraphOwner>();
		azurFsmGraphOwner.CreateGraphOwner(createData);
		return azurFsmGraphOwner;
	}

	private IAzurGraphOwner CreateSubBehaviourTreeOwner(AzurGraphOwnerCreateDataBase createData)
	{
		AzurSubBehaviourTreeGraphOwner azurSubBehaviourTreeGraphOwner = PoolManager.Instance.FastGet<AzurSubBehaviourTreeGraphOwner>();
		azurSubBehaviourTreeGraphOwner.CreateGraphOwner(createData);
		return azurSubBehaviourTreeGraphOwner;
	}

	public void FreeAzurGraphOwner(IAzurGraphOwner azurGraphOwner)
	{
		if (azurGraphOwner is AzurFlowGraphOwner azurFlowGraphOwner)
		{
			azurFlowGraphOwner.OnReset();
			PoolManager.Instance.FastRecycle(azurFlowGraphOwner);
		}
		else if (azurGraphOwner is AzurBehaviourTreeGraphOwner azurBehaviourTreeGraphOwner)
		{
			azurBehaviourTreeGraphOwner.OnReset();
			PoolManager.Instance.FastRecycle(azurBehaviourTreeGraphOwner);
		}
		else if (azurGraphOwner is AzurFsmGraphOwner azurFsmGraphOwner)
		{
			azurFsmGraphOwner.OnReset();
			PoolManager.Instance.FastRecycle(azurFsmGraphOwner);
		}
		else if (azurGraphOwner is AzurSubBehaviourTreeGraphOwner azurSubBehaviourTreeGraphOwner)
		{
			azurSubBehaviourTreeGraphOwner.OnReset();
			PoolManager.Instance.FastRecycle(azurSubBehaviourTreeGraphOwner);
		}
	}

	public IAzurGraphOwner GetAzurGraphOwner(AzurGraphOwnerCreateDataBase createData)
	{
		if (!m_CreateFuncDic.TryGetValue(createData.GetGraphType(), out var value))
		{
			return null;
		}
		return value(createData);
	}

	public void OnReset()
	{
		m_CreateFuncDic.Clear();
		AzurCollectionPool<Dictionary<EAzurGraphOwnerType, Func<AzurGraphOwnerCreateDataBase, IAzurGraphOwner>>, KeyValuePair<EAzurGraphOwnerType, Func<AzurGraphOwnerCreateDataBase, IAzurGraphOwner>>>.Release(m_CreateFuncDic);
	}
}
