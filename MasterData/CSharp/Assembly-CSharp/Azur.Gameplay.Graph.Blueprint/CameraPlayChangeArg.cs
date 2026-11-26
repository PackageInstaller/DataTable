using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("调整相机参数【CameraPlayManager】", 0)]
[Category("世界/通用/相机")]
[Description("CameraPlayManager模块的 调整当前相机参数操作")]
public class CameraPlayChangeArg : WorldFlowNode
{
	private FlowOutput m_Out;

	[Name("是否调整视距==================================", 0)]
	public bool isDisChange;

	[Name("视距调整", 0)]
	public Vector3 camDisVal;

	[Name("镜头参数随视距同步调整", 0)]
	[GatherPortsCallback]
	public bool syncSensitivityWithDistance;

	[Name("是否从其他相机复制参数覆盖=================================", 0)]
	public bool isChangebyOtherCam;

	[Name("目标相机camType", 0)]
	public ECameraType sourceCameraType;

	[Name("是否仅pov| copyDefaultParam", 0)]
	public bool2 boolArg;

	[Name("是否复制坐标", 0)]
	[GatherPortsCallback]
	public bool copyPosition;

	[Name("是否指定LookAt目标", 0)]
	[GatherPortsCallback]
	public bool isSetLookAtEntity;

	[Name("是否聚焦(需要指定LookAt目标)", 0)]
	[GatherPortsCallback]
	public bool isZoomInEntity;

	private EntityInput<EntityHandle> m_LookAtEntity;

	private ValueInput<Vector3> m_LookAtOffset;

	private ValueInput<float> m_FocusFOV;

	private ValueInput<float> m_ZoomInAnimTime;

	private ValueInput<float> m_ZoomInDistance;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("完成");
		AddFlowInput("In", OnInput);
		if (isSetLookAtEntity)
		{
			m_LookAtEntity = AddEntityInput<EntityHandle>("聚焦目标");
			m_LookAtOffset = AddValueInput<Vector3>("聚焦偏移(避免看的是脚下)");
			if (isZoomInEntity)
			{
				m_FocusFOV = AddValueInput<float>("聚焦视角FOV(窄视角聚焦感强)");
				m_ZoomInAnimTime = AddValueInput<float>("聚焦动画时长(秒)");
				m_ZoomInDistance = AddValueInput<float>("相机靠近距离");
			}
		}
	}

	private void OnInput(Flow f)
	{
		if (isChangebyOtherCam)
		{
			CameraManager.PlayCopyCameraParam(sourceCameraType, boolArg.x, boolArg.y, copyPosition);
		}
		if (isDisChange)
		{
			if (syncSensitivityWithDistance)
			{
				CameraManager.PlayChangeCamDistanceWithSensitivity(camDisVal);
			}
			else
			{
				CameraManager.PlayChangeCamDistance(camDisVal);
			}
		}
		PlayableCameraTacticsManager playableCameraTacticsManager = CameraManager.GetTactics(ECameraType.PlayAble) as PlayableCameraTacticsManager;
		if (isSetLookAtEntity && m_LookAtEntity != null)
		{
			EntityHandle value = m_LookAtEntity.value;
			if (value.IsValid() && value.entity.transform != null)
			{
				Transform target = m_LookAtEntity.value.entity?.transform.GetRawTransform();
				playableCameraTacticsManager?.TriggerFocusEffect(target, m_LookAtOffset.value);
			}
			if (isZoomInEntity)
			{
				playableCameraTacticsManager?.PlayZoomInAnim(m_FocusFOV.value, m_ZoomInAnimTime.value, m_LookAtOffset.value, m_ZoomInDistance.value);
			}
		}
		m_Out.Call(f);
	}
}
