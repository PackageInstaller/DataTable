using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitRotate;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/Common")]
[Name("原地转向看向目标", 0)]
[Description("通过角速度原地旋转unit看向一个目标点，默认读取unit表moveDirAngularVelocity")]
public class UnitStayAndTurnAction : UpdateBaseActionTask
{
	[Name("旋转角速度", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("目标点", 0)]
	public BBParameter<Vector3> towardPoint;

	[Name("目标unit id", 0)]
	public BBParameter<ulong> tarUnitId;

	private float m_AngularVelocity;

	private int m_UpdateInvokeIndex = -1;

	private float m_UpdateDeltaTime = 0.05f;

	private int m_RotateID;

	protected override EStartStatus OnStart()
	{
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return EStartStatus.Failure;
		}
		if (tarUnitId != null && tarUnitId.value != 0L)
		{
			WorldUnit worldUnit2 = AzurWorld.worldUnitMgr.GetWorldUnit(tarUnitId.value);
			if (worldUnit2 != null)
			{
				towardPoint = worldUnit2.GetCurrentPos();
			}
		}
		if (towardPoint == null || towardPoint.value == Vector3.zero)
		{
			return EStartStatus.Success;
		}
		if (angularVelocity == null || angularVelocity.value == 0f)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldUnit.SpawnerId);
			if (data.BasicType == EWorldBasicType.NPC)
			{
				m_AngularVelocity = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId).rotationAngularVelocity;
			}
		}
		else
		{
			m_AngularVelocity = angularVelocity.value;
		}
		RegisterUpdate();
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		UnregisterUpdate();
		base.OnEnd(interrupted);
	}

	protected override bool OnPlay()
	{
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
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

	private Vector3 GetRotateVector()
	{
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return Vector3.zero;
		}
		return new Vector3(towardPoint.value.x, worldUnit.GetCurrentPos().y, towardPoint.value.z) - worldUnit.GetCurrentPos();
	}

	private Quaternion GetRotateAngle(Vector3 targetVector)
	{
		return Quaternion.LookRotation(targetVector);
	}

	private void RegisterUpdate()
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit != null)
		{
			UnitRotateComponent component = worldUnit.GetComponent<UnitRotateComponent>();
			if (component != null)
			{
				Vector3 rotateVector = GetRotateVector();
				Quaternion rotateAngle = GetRotateAngle(rotateVector);
				m_RotateID = component.StartRotate(rotateAngle, m_AngularVelocity);
			}
		}
	}

	private void UnregisterUpdate()
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit != null)
		{
			UnitRotateComponent component = worldUnit.GetComponent<UnitRotateComponent>();
			if (component != null)
			{
				component.StopRotateByID(m_RotateID);
				m_RotateID = 0;
			}
		}
	}
}
