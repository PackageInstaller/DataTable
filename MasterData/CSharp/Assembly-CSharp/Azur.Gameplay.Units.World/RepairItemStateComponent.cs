using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class RepairItemStateComponent : AzurUnitComponent
{
	private int m_RepairBlueprint;

	private int m_DamageBlueprint;

	private Dictionary<string, int> m_BlueprintParam;

	private bool m_LastCompleteState;

	private bool m_IsRepairTriggered;

	protected override void OnCreate()
	{
		Init();
		MapObjSyncComponent component = m_Target.GetComponent<MapObjSyncComponent>();
		if (component != null)
		{
			component.onRefresh = (Action<ObjectServerData>)Delegate.Combine(component.onRefresh, new Action<ObjectServerData>(OnChange));
		}
	}

	public void Init()
	{
		OnInit();
		m_BlueprintParam = new Dictionary<string, int>();
		LoadBlueprintConfig();
		UpdateBlueprintState();
	}

	private void OnInit()
	{
		if (!(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldUnit.WorldMapId);
		if (serverData == null)
		{
			if (AzurWorld.service.map.IsObjectComplete(worldUnit.WorldMapId))
			{
				m_LastCompleteState = true;
				return;
			}
			WorldUnitStateComponent component = worldUnit.GetComponent<WorldUnitStateComponent>();
			m_LastCompleteState = component.StateComplete;
		}
		else
		{
			m_LastCompleteState = serverData.complete;
		}
	}

	private void OnChange(ObjectServerData data)
	{
		OnDataRefresh();
	}

	protected override void OnDispose()
	{
		m_BlueprintParam?.Clear();
		m_BlueprintParam = null;
		m_IsRepairTriggered = false;
		MapObjSyncComponent component = m_Target.GetComponent<MapObjSyncComponent>();
		if (component != null)
		{
			component.onRefresh = (Action<ObjectServerData>)Delegate.Remove(component.onRefresh, new Action<ObjectServerData>(OnChange));
		}
	}

	public void OnDataRefresh()
	{
		UpdateBlueprintState();
	}

	public void MarkRepairTriggered()
	{
		m_IsRepairTriggered = true;
	}

	private void LoadBlueprintConfig()
	{
		if (m_Target == null || !(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			TDWorldFsm data2 = TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetData(data.fsm);
			if (!(data2 == null))
			{
				m_RepairBlueprint = data2.intParam.get_Item("repair_blueprint");
				m_DamageBlueprint = data2.intParam.get_Item("damage_blueprint");
			}
		}
	}

	private void UpdateBlueprintState()
	{
		if (m_Target == null || !(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		bool flag = false;
		flag = AzurWorld.service.map.GetServerData(worldUnit.WorldMapId)?.complete ?? (AzurWorld.service.map.IsObjectComplete(worldUnit.WorldMapId) || worldUnit.GetComponent<WorldUnitStateComponent>().StateComplete);
		bool lastCompleteState = m_LastCompleteState;
		m_LastCompleteState = flag;
		int num = (flag ? m_RepairBlueprint : m_DamageBlueprint);
		if (num > 0)
		{
			SwitchBlueprint(num);
			if ((m_IsRepairTriggered && !lastCompleteState) & flag)
			{
				m_IsRepairTriggered = false;
				OverrideBlueprintParam("IsRepair", value: true);
			}
			OverrideAllBlueprintParams();
		}
	}

	private void SwitchBlueprint(int blueprintId)
	{
		if (m_Target == null || !(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		int num = worldUnit.TryGetEntityId();
		if (num != 0)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(num);
			if (aliveEntity != null)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("BlueprintId", blueprintId);
				aliveEntity.entity.Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
				commonArgs.Free();
			}
		}
	}

	private void OverrideBlueprintParam(string paramName, int value)
	{
		if (m_Target == null || m_BlueprintParam == null || !(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		int num = worldUnit.TryGetEntityId();
		if (num != 0)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(num);
			if (aliveEntity != null)
			{
				m_BlueprintParam.set_Item(paramName, value);
				OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
				overrideParamsData.intOverrideParamDict.Add(paramName, value);
				aliveEntity.entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
				ClassManager.Free(overrideParamsData);
			}
		}
	}

	private void OverrideBlueprintParam(string paramName, bool value)
	{
		if (m_Target == null || m_BlueprintParam == null || !(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		int num = worldUnit.TryGetEntityId();
		if (num != 0)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(num);
			if (aliveEntity != null)
			{
				OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
				overrideParamsData.boolOverrideParamDict.Add(paramName, value);
				aliveEntity.entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
				ClassManager.Free(overrideParamsData);
			}
		}
	}

	private void OverrideAllBlueprintParams()
	{
		if (m_Target == null || m_BlueprintParam == null || !(m_Target is WorldUnit worldUnit))
		{
			return;
		}
		int num = worldUnit.TryGetEntityId();
		if (num == 0)
		{
			return;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(num);
		if (aliveEntity == null)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return;
		}
		TDWorldFsm data2 = TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetData(data.fsm);
		if (data2 == null)
		{
			return;
		}
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		foreach (KeyValuePair<string, int> item in data2.intParam)
		{
			overrideParamsData.intOverrideParamDict.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<string, float> item2 in data2.floatParam)
		{
			overrideParamsData.floatOverrideParamDict.Add(item2.Key, item2.Value);
		}
		aliveEntity.entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}
}
