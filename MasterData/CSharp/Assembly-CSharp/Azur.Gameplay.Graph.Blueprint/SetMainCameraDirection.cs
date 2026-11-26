using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置玩家主相机朝向", 0)]
[Category("世界/通用/相机")]
[Description("设置玩家主相机朝向。Rotation模式使用世界欧拉角；LookAt模式使用LookAt对象的Position计算朝向。")]
public class SetMainCameraDirection : WorldFlowNode
{
	public enum EDirectionMode
	{
		[Name("Rotation", 0)]
		Rotation,
		[Name("LookAt", 0)]
		LookAt
	}

	private const float LookAtPositionEpsilon = 1E-06f;

	[Name("模式", 0)]
	[GatherPortsCallback]
	public EDirectionMode mode;

	private ValueInput<Vector3> m_Rotation;

	private ValueInput<Vector3> m_LookAtPosition;

	private ValueInput<EntityHandle> m_LookAtEntity;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		switch (mode)
		{
		case EDirectionMode.Rotation:
			m_Rotation = AddValueInput<Vector3>("Rotation");
			break;
		case EDirectionMode.LookAt:
			m_LookAtPosition = AddValueInput<Vector3>("LookAt对象Position");
			m_LookAtEntity = AddValueInput<EntityHandle>("LookAt对象");
			break;
		}
	}

	private void OnInput(Flow flow)
	{
		if (!(CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager mainCamera))
		{
			MJLog.LogError("[SetMainCameraDirection] 玩家主相机不存在", ELogModule.CameraPlay);
			m_Out.Call(flow);
			return;
		}
		switch (mode)
		{
		case EDirectionMode.Rotation:
			ApplyRotation(mainCamera, m_Rotation.value);
			break;
		case EDirectionMode.LookAt:
			ApplyLookAt(mainCamera);
			break;
		}
		m_Out.Call(flow);
	}

	private void ApplyLookAt(NewBigWorldCameraTacticsManager mainCamera)
	{
		Transform transform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
		if (transform == null)
		{
			MJLog.LogError("[SetMainCameraDirection] 玩家Transform不存在", ELogModule.CameraPlay);
			return;
		}
		Vector3 zero = Vector3.zero;
		if (m_LookAtPosition != null && (m_LookAtPosition.isConnected || !m_LookAtPosition.isDefaultValue))
		{
			zero = m_LookAtPosition.value;
		}
		else
		{
			EntityHandle entityHandle = m_LookAtEntity?.value;
			entityHandle?.IsValid();
			Transform transform2 = entityHandle?.entity?.transform?.GetRawTransform();
			if (entityHandle == null || !entityHandle.IsValid() || !(transform2 != null))
			{
				if (m_LookAtPosition != null && !m_LookAtPosition.isConnected)
				{
					_ = m_LookAtPosition.isDefaultValue;
				}
				return;
			}
			zero = transform2.position;
		}
		Vector3 forward = zero - transform.position;
		if (!(forward.sqrMagnitude <= 1E-06f))
		{
			ApplyRotation(mainCamera, Quaternion.LookRotation(forward, Vector3.up).eulerAngles);
		}
	}

	private static void ApplyRotation(NewBigWorldCameraTacticsManager mainCamera, Vector3 rotation)
	{
		mainCamera.SetCameraPOVHorizontal(NormalizeAngle(rotation.y));
		mainCamera.SetCameraPOVVertical(NormalizeAngle(rotation.x));
	}

	private static float NormalizeAngle(float angle)
	{
		return Mathf.Repeat(angle + 180f, 360f) - 180f;
	}
}
