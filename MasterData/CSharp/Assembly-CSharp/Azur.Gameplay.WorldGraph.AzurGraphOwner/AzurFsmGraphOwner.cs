using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph.AzurGraph;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurFsmGraphOwner : AzurGraphOwnerBase
{
	private TDWorldFsm m_GraphConfig;

	private FSMOwner m_graphOwner;

	private EntityHandle m_AttachEntity;

	private GameObject m_AttachObj;

	private ulong m_UnitId;

	private Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph m_Graph;

	public override bool CheckInitialized()
	{
		return m_graphOwner?.initialized ?? false;
	}

	protected override GraphOwner LoadGraphOwner()
	{
		if (m_graphOwner == null && m_AttachObj != null)
		{
			m_graphOwner = m_AttachObj.GetOrAddComponent<FSMOwner>();
		}
		return m_graphOwner;
	}

	protected override Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph OnGetGraph()
	{
		return m_Graph;
	}

	protected override EAzurGraphOwnerType OnGetOwnerType()
	{
		return EAzurGraphOwnerType.Fsm;
	}

	protected override void OnLoadConfig()
	{
		m_GraphConfig = TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetData(GetConfigId());
	}

	protected override AzurGraphCreateDataBase GetAzurGraphCreateData()
	{
		AzurFsmGraphCreateData azurFsmGraphCreateData = PoolManager.Instance.FastGet<AzurFsmGraphCreateData>();
		azurFsmGraphCreateData.SetGraphPath(m_GraphConfig.path.SafeGetData(0));
		azurFsmGraphCreateData.SetConfigId(m_GraphConfig.id);
		return azurFsmGraphCreateData;
	}

	protected override void RecycleAzurGraphCreateData(AzurGraphCreateDataBase graphData)
	{
		if (graphData is AzurFsmGraphCreateData azurFsmGraphCreateData)
		{
			azurFsmGraphCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurFsmGraphCreateData);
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

	private void SetExposedParameterValueByConfig(TDWorldFsm tdData)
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
		if (data is AzurFsmGraphOwnerCreateData azurFsmGraphOwnerCreateData)
		{
			m_AttachEntity = azurFsmGraphOwnerCreateData.entityEntity;
			m_AttachObj = azurFsmGraphOwnerCreateData.attachObj;
			m_UnitId = azurFsmGraphOwnerCreateData.unitId;
		}
	}

	protected override bool OnSetGraphOwnerInitParam()
	{
		if (m_graphOwner == null || (m_AttachEntity == null && m_UnitId == 0L))
		{
			return false;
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
		if (Macro.BATTLEMEMORY_OPT_VALUE)
		{
			m_AttachObj = null;
		}
		m_UnitId = 0uL;
	}

	protected override void OnStop()
	{
		m_Graph = null;
	}
}
