using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph.AzurGraph;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurFlowGraphOwner : AzurGraphOwnerBase
{
	private TDWorldBlueprint m_GraphConfig;

	private FlowScriptController m_graphOwner;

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
			m_graphOwner = m_AttachObj.GetOrAddComponent<FlowScriptController>();
		}
		return m_graphOwner;
	}

	protected override Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph OnGetGraph()
	{
		return m_Graph;
	}

	protected override EAzurGraphOwnerType OnGetOwnerType()
	{
		return EAzurGraphOwnerType.Flow;
	}

	protected override void OnInitAzurGraphOwner()
	{
	}

	protected override void OnLoadConfig()
	{
		m_GraphConfig = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(GetConfigId());
	}

	protected override AzurGraphCreateDataBase GetAzurGraphCreateData()
	{
		AzurFlowGraphCreateData azurFlowGraphCreateData = PoolManager.Instance.FastGet<AzurFlowGraphCreateData>();
		azurFlowGraphCreateData.SetGraphPath(m_GraphConfig.path.SafeGetData(0));
		azurFlowGraphCreateData.SetConfigId(m_GraphConfig.id);
		return azurFlowGraphCreateData;
	}

	protected override void RecycleAzurGraphCreateData(AzurGraphCreateDataBase graphData)
	{
		if (graphData is AzurFlowGraphCreateData azurFlowGraphCreateData)
		{
			azurFlowGraphCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurFlowGraphCreateData);
		}
	}

	protected override void OnGraphDeserialize(int azurGraphOwnerId)
	{
		if (!(m_GraphConfig == null))
		{
			m_Graph = m_graphOwner.graph;
			SetExposedParameterValueByConfig(m_GraphConfig);
		}
	}

	private void SetExposedParameterValueByConfig(TDWorldBlueprint tdData)
	{
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				SetGraphOwnerExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetStringParamCount(); j++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(j);
				SetGraphOwnerExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetIntParamCount(); k++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(k);
				SetGraphOwnerExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int l = 0; l < tdData.GetBoolParamCount(); l++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(l);
				SetGraphOwnerExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
	}

	protected override void OnObtainCreateData(AzurGraphOwnerCreateDataBase data)
	{
		if (data is AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData)
		{
			m_AttachEntity = azurFlowGraphOwnerCreateData.entityEntity;
			m_AttachObj = azurFlowGraphOwnerCreateData.attachObj;
			m_UnitId = azurFlowGraphOwnerCreateData.unitId;
		}
	}

	protected override bool OnSetGraphOwnerInitParam()
	{
		if (m_graphOwner == null)
		{
			return false;
		}
		if (m_AttachEntity == null && m_UnitId == 0L)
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
		m_UnitId = 0uL;
	}

	protected override void OnStop()
	{
		m_Graph = null;
	}
}
