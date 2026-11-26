using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.EEP;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPCreateWorldUnitAction : EEPCommonActionBase
{
	private ulong m_CreatedUnitId;

	private WorldUnit m_CreatedUnit;

	private bool m_IsWaitingCreation;

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPCreateWorldUnitActionData configEEPData = GetConfigEEPData<EEPCreateWorldUnitActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (configEEPData.spawnerId == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		Vector3 pos = configEEPData.position;
		if (configEEPData.usePoint)
		{
			if (!GetBlackBoardValue<IEEPFindPoint>("EEP_FindPoint", out var value) || value == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			if (!value.GetPoint(configEEPData.targetPoint, out var point))
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			pos = point;
		}
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.spawnerId = configEEPData.spawnerId;
		worldUnitCreateData.pos = pos;
		worldUnitCreateData.rot = Quaternion.Euler(configEEPData.rotation);
		worldUnitCreateData.scale = configEEPData.scale;
		worldUnitCreateData.aiId = configEEPData.aiId;
		worldUnitCreateData.blueprintId = configEEPData.blueprintId;
		worldUnitCreateData.fsmId = configEEPData.fsmId;
		worldUnitCreateData.initAction = configEEPData.initAction;
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.alwaysShow = false;
		m_CreatedUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
		worldUnitCreateData.Dispose();
		if (m_CreatedUnit == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_CreatedUnitId = m_CreatedUnit.id;
		RegisterUnitToEEPLifecycle(m_CreatedUnit);
		m_IsWaitingCreation = true;
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnUnitCreated);
		SetStatus(ECommonActionStatus.Running);
	}

	protected override void OnUpdate(float deltaTime)
	{
		_ = m_IsWaitingCreation;
	}

	private void RegisterUnitToEEPLifecycle(WorldUnit unit)
	{
		if (unit != null && GetBlackBoardValue<List<ulong>>("EEP_CreatedUnit", out var value) && value != null && !value.Contains(unit.id))
		{
			value.Add(unit.id);
		}
	}

	private void UnregisterUnitFromEEPLifecycle(WorldUnit unit)
	{
		if (unit != null && GetBlackBoardValue<List<ulong>>("EEP_CreatedUnit", out var value) && value != null && value.Contains(unit.id))
		{
			value.Remove(unit.id);
		}
	}

	private void OnUnitCreated(EWorldObjectEvent id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		ulong num = args.GetUlong(0);
		bool flag = args.GetBool(2);
		if (!((num == m_CreatedUnitId) & flag))
		{
			return;
		}
		m_IsWaitingCreation = false;
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnUnitCreated);
		EEPCreateWorldUnitActionData configEEPData = GetConfigEEPData<EEPCreateWorldUnitActionData>();
		if (configEEPData != null && configEEPData.saveToBlackboard)
		{
			if (configEEPData.saveType == EEEPCreateUnitSaveType.BlackboardKey)
			{
				string name = configEEPData.blackboardKey.ToString();
				switch (configEEPData.blackboardKey)
				{
				case WorldConst.EEEPBlackboardKey.CreatedWorldUnitId:
					SetBlackBoardValue(name, m_CreatedUnitId);
					break;
				case WorldConst.EEEPBlackboardKey.CreatedEntityId:
				{
					WorldEntity instance = m_CreatedUnit.GetInstance<WorldEntity>();
					if (instance != null)
					{
						SetBlackBoardValue(name, instance.worldData.entityId);
					}
					break;
				}
				default:
					SetBlackBoardValue(name, m_CreatedUnit);
					break;
				}
			}
			else if (configEEPData.saveType == EEEPCreateUnitSaveType.RuntimeEntity)
			{
				string name2 = configEEPData.runtimeEntityKey.ToString();
				WorldEntity instance2 = m_CreatedUnit.GetInstance<WorldEntity>();
				if (instance2 != null)
				{
					SetBlackBoardValue(name2, instance2.worldData.entityId);
				}
			}
		}
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnStop()
	{
		if (m_IsWaitingCreation)
		{
			m_IsWaitingCreation = false;
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnUnitCreated);
			if (m_CreatedUnit != null)
			{
				UnregisterUnitFromEEPLifecycle(m_CreatedUnit);
				AzurWorld.worldUnitMgr.DestroyWorldUnit(m_CreatedUnit, immediately: true);
			}
		}
		m_CreatedUnit = null;
		m_CreatedUnitId = 0uL;
		base.OnStop();
	}

	public ulong GetCreatedUnitId()
	{
		return m_CreatedUnitId;
	}

	public WorldUnit GetCreatedUnit()
	{
		return m_CreatedUnit;
	}
}
