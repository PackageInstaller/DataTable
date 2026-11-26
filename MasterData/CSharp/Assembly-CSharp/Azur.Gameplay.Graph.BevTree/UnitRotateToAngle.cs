using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitRotate;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Unit")]
[Name("旋转unit", 0)]
[Description("旋转unit到一个角度")]
public class UnitRotateToAngle : UpdateBaseActionTask
{
	[Name("旋转角度", 0)]
	public BBParameter<Vector3> rotate;

	[Name("需要旋转的unit Id", 0)]
	public BBParameter<uint> targetUnitId;

	[Name("是否立即转向", 0)]
	public bool immediateRotate = true;

	[Name("旋转角速度(非npc有效)", 0)]
	public BBParameter<float> angularVelocity = 180f;

	private int m_RotateID;

	protected override EStartStatus OnStart()
	{
		WorldUnit worldUnit = null;
		if (targetUnitId != null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId.value);
		}
		if (worldUnit == null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		}
		if (worldUnit == null)
		{
			return EStartStatus.Failure;
		}
		if (rotate == null)
		{
			return EStartStatus.Failure;
		}
		if (immediateRotate)
		{
			worldUnit.SetCurrentRot(Quaternion.Euler(rotate.value));
			return EStartStatus.Success;
		}
		UnitRotateComponent component = worldUnit.GetComponent<UnitRotateComponent>();
		m_RotateID = component.StartRotate(Quaternion.Euler(rotate.value), angularVelocity.GetValue());
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		WorldUnit worldUnit = null;
		if (targetUnitId != null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId.value);
		}
		if (worldUnit == null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		}
		if (worldUnit == null)
		{
			return false;
		}
		if (worldUnit.GetComponent<UnitRotateComponent>().CheckRotateEnd(m_RotateID))
		{
			EndAction();
		}
		return true;
	}

	protected override void OnStop()
	{
		base.OnStop();
		WorldUnit worldUnit = null;
		if (targetUnitId != null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId.value);
		}
		if (worldUnit == null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		}
		if (worldUnit != null)
		{
			worldUnit.GetComponent<UnitRotateComponent>().StopRotateByID(m_RotateID);
			m_RotateID = 0;
		}
	}
}
