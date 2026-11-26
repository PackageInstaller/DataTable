using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World;

public class WorldUnitGroupWorldUnitInfo : WorldUnitGroupUnitInfoBase
{
	private ulong m_WorldUnitId;

	public void SetWorldUnitId(ulong worldUnitId)
	{
		m_WorldUnitId = worldUnitId;
	}

	public override void InformWhenMasterInstanceAllCreated()
	{
		AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId)?.OnUnitGroupMasterInstanceAllCreated();
	}

	public override void InformWhenMasterEntityDestroyed()
	{
		AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId)?.OnUnitGroupMasterInstanceAnyDestroyed();
	}

	public override bool TryGetUnitTransform(out Transform transform)
	{
		transform = null;
		if (m_WorldUnitId == 0L)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance != null)
		{
			transform = instance.transform?.GetRawTransform();
		}
		else
		{
			WorldInstance instance2 = worldUnit.GetInstance<WorldInstance>();
			if ((object)instance2 != null)
			{
				transform = instance2.transform;
			}
		}
		return transform != null;
	}

	public override bool HasCreateUnit()
	{
		return m_WorldUnitId != 0;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_WorldUnitId = 0uL;
	}
}
