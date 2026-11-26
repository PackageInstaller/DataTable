using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph.AzurGraph;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurBehaviourTreeGraphOwner : AzurGraphOwnerBase
{
	private TDWorldAi m_GraphConfig;

	private BehaviourTreeOwner m_graphOwner;

	private EntityHandle m_AttachEntity;

	private GameObject m_AttachObj;

	private Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph m_Graph;

	private ulong m_UnitId;

	public override bool CheckInitialized()
	{
		return m_graphOwner?.initialized ?? false;
	}

	protected override GraphOwner LoadGraphOwner()
	{
		if (m_graphOwner == null && m_AttachObj != null)
		{
			m_graphOwner = m_AttachObj.GetOrAddComponent<BehaviourTreeOwner>();
		}
		return m_graphOwner;
	}

	protected override Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph OnGetGraph()
	{
		return m_Graph;
	}

	protected override EAzurGraphOwnerType OnGetOwnerType()
	{
		return EAzurGraphOwnerType.BehaviourTree;
	}

	protected override void OnLoadConfig()
	{
		m_GraphConfig = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(GetConfigId());
	}

	protected override AzurGraphCreateDataBase GetAzurGraphCreateData()
	{
		if (m_GraphConfig == null)
		{
			return null;
		}
		AzurBehaviourTreeGraphCreateData azurBehaviourTreeGraphCreateData = PoolManager.Instance.FastGet<AzurBehaviourTreeGraphCreateData>();
		azurBehaviourTreeGraphCreateData.SetGraphPath(m_GraphConfig.GetPath());
		azurBehaviourTreeGraphCreateData.SetConfigId(m_GraphConfig.id);
		return azurBehaviourTreeGraphCreateData;
	}

	protected override void RecycleAzurGraphCreateData(AzurGraphCreateDataBase graphData)
	{
		if (graphData is AzurBehaviourTreeGraphCreateData azurBehaviourTreeGraphCreateData)
		{
			azurBehaviourTreeGraphCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurBehaviourTreeGraphCreateData);
		}
	}

	protected override void OnGraphDeserialize(int azurGraphOwnerId)
	{
		if (m_graphOwner == null)
		{
			return;
		}
		if (azurGraphOwnerId != GetAzurGraphOwnerId())
		{
			MJLog.LogError("GraphOwnerId is not equal to AzurGraphOwnerId azurGraphOwnerId : {0},GetAzurGraphOwnerId:{1}", azurGraphOwnerId, GetAzurGraphOwnerId(), ELogModule.Graph);
		}
		else if (!(m_graphOwner.graph == null))
		{
			m_Graph = m_graphOwner.graph;
			BehaviourTree behaviourTree = m_graphOwner.graph as BehaviourTree;
			if (behaviourTree != null)
			{
				behaviourTree.AIId = m_GraphConfig.id;
			}
			if (!(m_GraphConfig == null))
			{
				SetExposedParameterValueByConfig(m_GraphConfig);
			}
		}
	}

	private void SetExposedParameterValueByConfig(TDWorldAi tdData)
	{
		if (tdData.battleTreeId > 0)
		{
			TDBattleBehaviortree data = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(tdData.battleTreeId);
			if (null != data)
			{
				if (data.paramFloat != null)
				{
					GraphHelper.OverrideGraphFloatParams(m_graphOwner, data.paramFloat);
				}
				if (data.paramStr != null)
				{
					GraphHelper.OverrideGraphParams(m_graphOwner, data.paramStr);
				}
				if (data.paramInt != null)
				{
					GraphHelper.OverrideGraphParams(m_graphOwner, data.paramInt);
				}
				if (data.paramBool != null)
				{
					GraphHelper.OverrideGraphParams(m_graphOwner, data.paramBool);
				}
			}
		}
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				SetGraphOwnerExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetIntParamCount(); j++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(j);
				SetGraphOwnerExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetBoolParamCount(); k++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(k);
				SetGraphOwnerExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int l = 0; l < tdData.GetStringParamCount(); l++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(l);
				SetGraphOwnerExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (tdData.GetEnumParamCount() > 0)
		{
			for (int m = 0; m < tdData.GetEnumParamCount(); m++)
			{
				KeyValuePair<string, KeyValuePair<string, int>> enumParamListData = tdData.GetEnumParamListData(m);
				SetEnumParam(enumParamListData.Key, enumParamListData.Value);
			}
		}
	}

	private void SetEnumParam(string key, KeyValuePair<string, int> value)
	{
		if (value.Key == "EWorldMoveSpeedType")
		{
			EWorldMoveSpeedType value2 = (EWorldMoveSpeedType)value.Value;
			SetGraphOwnerExposedParameterValue(key, value2);
		}
	}

	protected override void OnObtainCreateData(AzurGraphOwnerCreateDataBase data)
	{
		if (data is AzurBehaviourTreeGraphOwnerCreateData azurBehaviourTreeGraphOwnerCreateData)
		{
			m_AttachEntity = azurBehaviourTreeGraphOwnerCreateData.entityEntity;
			m_AttachObj = azurBehaviourTreeGraphOwnerCreateData.attachObj;
			m_UnitId = azurBehaviourTreeGraphOwnerCreateData.unitId;
		}
	}

	protected override bool OnSetGraphOwnerInitParam()
	{
		if (m_graphOwner == null || (m_AttachEntity == null && m_UnitId == 0L))
		{
			return true;
		}
		m_graphOwner.entityHandle = m_AttachEntity;
		m_graphOwner.SetUnitId(m_UnitId);
		return true;
	}

	protected override void OnClear()
	{
		m_GraphConfig = default;
		m_graphOwner = null;
		m_AttachEntity = null;
		m_AttachObj = null;
	}

	protected override void OnStop()
	{
		m_Graph = null;
		m_GraphConfig = default;
		m_graphOwner = null;
		m_AttachEntity = null;
		m_AttachObj = null;
	}
}
