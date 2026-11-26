using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("瞬移到目标单位附近的安全位置")]
[Name("瞬移到目标附近", 0)]
public class BlinkToEntity : ActionTask
{
	[Name("目标Entity", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> target;

	[Name("相对目标偏移", 0)]
	public BBParameter<Vector3> offset = Vector3.zero;

	[Name("寻点迭代次数", 0)]
	public BBParameter<int> iterationMaxCount = 4;

	private Vector3 m_targetPosition;

	private int m_iterationMaxCount;

	protected override void OnExecute()
	{
		if (entity == null || !entity.IsValid() || target.isNoneOrNull || target.value.entity == null)
		{
			EndAction(success: false);
			return;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		AliveEntity aliveEntity2 = target.value.entity.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity2 == null)
		{
			EndAction(success: false);
			return;
		}
		m_targetPosition = aliveEntity2.transform.position;
		m_iterationMaxCount = Mathf.Max(1, iterationMaxCount.value);
		Vector3 placePoint = m_targetPosition + aliveEntity2.transform.rotation * offset.value;
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(aliveEntity.transform.position, placePoint, aliveEntity.characterMovement.collider as CapsuleCollider, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)aliveEntity.data.collisionType, 0.1f, m_iterationMaxCount);
		param.SetCheckGroundInfo(15f);
		param.SetCheckConnectivityInfo(aliveEntity.transform.position, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
		param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
		Vector3 position = ((findPointResult.status == FindPointManager.FindPointStatus.Succeed) ? findPointResult.point : m_targetPosition);
		aliveEntity.data.SetPosition(position);
		EndAction(success: true);
	}

	private Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		if (iterationCount == 0)
		{
			return param.placePoint;
		}
		float y = 360f * (float)iterationCount / (float)m_iterationMaxCount;
		Vector3 vector = (param.placePoint - m_targetPosition).toXZ();
		return Quaternion.Euler(0f, y, 0f) * vector + m_targetPosition;
	}
}
