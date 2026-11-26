using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("等待进入玩家察觉范围", 0)]
[Description("Entity等待进入玩家察觉范围")]
public class WaitForPlayerSense : EntityUpdateBaseAction
{
	[Name("察觉区域近身区域半径", 0)]
	public BBParameter<float> closeRadius = 15f;

	[Name("察觉区域远端区域半径", 0)]
	public BBParameter<float> farRadius = 35f;

	[Name("察觉区域远端区域夹角", 0)]
	public BBParameter<float> farAngle = 100f;

	[Name("察觉区域最低相对高度", 0)]
	public BBParameter<float> minHeight = -2.5f;

	[Name("察觉区域最高相对高度", 0)]
	public BBParameter<float> maxHeight = 2.5f;

	[Name("使用相机方向", 0)]
	public BBParameter<int> useCameraDir = 1;

	private float m_farRadiusSqr;

	private float m_halfFarAngle;

	private float m_closeRadiusSqr;

	protected override EStartStatus OnStart()
	{
		m_closeRadiusSqr = closeRadius.value * closeRadius.value;
		m_farRadiusSqr = farRadius.value * farRadius.value;
		m_halfFarAngle = 0.5f * farAngle.value;
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		RelativeTransform relativeTransform = entity.entity?.transform;
		if (relativeTransform == null)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		RelativeTransform relativeTransform2 = controllingEntity.entity?.transform;
		if (relativeTransform2 == null)
		{
			return false;
		}
		bool flag = useCameraDir.value == 1;
		Transform transform = CameraManager.mainCamera?.transform;
		if ((transform == null) & flag)
		{
			return false;
		}
		if (IsInPlayerSenseRegion(relativeTransform, relativeTransform2, transform, flag))
		{
			OnEndPlay();
		}
		return true;
	}

	private bool IsInPlayerSenseRegion(RelativeTransform entityTransform, RelativeTransform playerTransform, Transform cameraTransform, bool isUseCameraDir)
	{
		Vector3 position = playerTransform.position;
		Vector3 vector = entityTransform.position - position;
		float y = vector.y;
		if (y < minHeight.value || y > maxHeight.value)
		{
			return false;
		}
		vector.y = 0f;
		if (vector.sqrMagnitude < m_closeRadiusSqr)
		{
			return true;
		}
		if (vector.sqrMagnitude > m_farRadiusSqr)
		{
			return false;
		}
		Vector3 to = (isUseCameraDir ? cameraTransform.forward : playerTransform.forward);
		to.y = 0f;
		if (Vector3.Angle(vector, to) > m_halfFarAngle)
		{
			return false;
		}
		return true;
	}
}
