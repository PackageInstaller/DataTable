using System.Collections.Generic;
using Cinemachine.Utility;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("有终点走终点，没终点走最近的行进路线")]
[Name("奇波行进", 0)]
public class KiboMove : ActionTask
{
	public enum MoveType
	{
		[InspectorName("泳道模式")]
		swimmingLane,
		[InspectorName("终点横线模式")]
		endPointHorizontalLine,
		[InspectorName("Boss位置模式")]
		bossPosition,
		[InspectorName("本塔位置模式")]
		baseTowerPosition,
		[InspectorName("技能目标模式")]
		skillTargetPosition,
		[InspectorName("最近敌方单位位置模式")]
		nearstEnemyPos
	}

	public enum MoveActionType
	{
		Run,
		EngageForward
	}

	private struct ClosestData
	{
		public Vector3 closestPoint;

		public float distance;

		public int pathIdx;

		public int posIdx;
	}

	[Name("行进模式选择", 0)]
	public MoveType m_MoveType;

	[Name("技能目标", 0)]
	[ShowIf("m_MoveType", 4, false)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> m_SkillTarget;

	[Name("行进动作选择", 0)]
	public MoveActionType m_MoveActionType;

	[Name("选择路径是否开启寻路", 0)]
	[ShowIf("m_MoveType", 0, false)]
	[BlackboardOnly]
	public bool m_isFindPath;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	[Name("是否画出寻路路径", 0)]
	public bool isDrawPath;

	[Name("是否开启寻路", 0)]
	public bool isFindPath = true;

	public float precision = 1.5f;

	private List<PathData> m_paths;

	private Vector3 m_endPos;

	private Vector3 m_enemyEndPos;

	private bool m_isPathMove;

	private List<ClosestData> m_closestPoints;

	private ClosestData m_closePath;

	private int m_curPosIdx;

	private bool endPointHorizontalLineToTower;

	private DoMoveHandler m_moveHandler;

	private List<EntityHandle> kibos;

	protected override void OnExecute()
	{
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
		if (entity.entity.data.campType == ECampType.Blue)
		{
			m_endPos = endPos;
			m_enemyEndPos = endPos2;
		}
		else
		{
			m_endPos = endPos2;
			m_enemyEndPos = endPos;
		}
		if (m_MoveType != MoveType.skillTargetPosition && (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVP) && (entity.entity.data.entityType == EEntityType.KiBo || entity.entity.data.entityType == EEntityType.KiBoMonster))
		{
			m_MoveType = MoveType.bossPosition;
		}
		ECampType eCampType = entity.entity.data.campType;
		if (m_MoveType == MoveType.endPointHorizontalLine)
		{
			eCampType = ((eCampType == ECampType.Blue) ? ECampType.Red : ECampType.Blue);
		}
		m_paths = KiboDuelAPI.GetMapData().GetPathList(eCampType);
		if (m_MoveType == MoveType.swimmingLane)
		{
			m_isPathMove = false;
			if (m_paths != null && m_paths.Count > 0)
			{
				m_isPathMove = true;
				m_curPosIdx = -1;
				if (m_closestPoints == null)
				{
					m_closestPoints = new List<ClosestData>();
				}
				m_closestPoints.Clear();
				for (int i = 0; i < m_paths.Count; i++)
				{
					ClosestData item = new ClosestData
					{
						distance = float.MaxValue,
						pathIdx = -1,
						posIdx = -1
					};
					m_closestPoints.Add(item);
				}
				CalcNearstPoint();
			}
		}
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveToPoint(GetPosition(out var dir));
		m_moveHandler.WithAutoFinish(autoFinish: false);
		m_moveHandler.WithAngularVelocity(angularVelocity.value);
		m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
		if (m_moveHandler.GetSteeringBehavior<KiboPathMoveBehavior>() is KiboPathMoveBehavior kiboPathMoveBehavior)
		{
			kiboPathMoveBehavior.NearWaypointThresh = precision;
			kiboPathMoveBehavior.IsFindPath = isFindPath;
			kiboPathMoveBehavior.FindPathInternalTime = 2000f;
			kiboPathMoveBehavior.IsDrawPath = isDrawPath;
			kiboPathMoveBehavior.SegementDir = dir;
			kiboPathMoveBehavior.MoveActionType = m_MoveActionType;
			kiboPathMoveBehavior.UseStuckBasedRepath = KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP;
		}
	}

	protected override void OnUpdate()
	{
		if (!m_moveHandler.IsValid)
		{
			EndAction();
		}
		else
		{
			if (!(m_moveHandler.GetSteeringBehavior<KiboPathMoveBehavior>() is KiboPathMoveBehavior kiboPathMoveBehavior))
			{
				return;
			}
			switch (m_MoveType)
			{
			case MoveType.swimmingLane:
				if (!kiboPathMoveBehavior.IsFinished())
				{
					break;
				}
				if (m_isPathMove)
				{
					int count = m_paths.get_Item(m_closePath.pathIdx).posList.Count;
					if (m_curPosIdx < count - 1)
					{
						kiboPathMoveBehavior.ChangeDestination(GetPosition(out var dir3));
						kiboPathMoveBehavior.SegementDir = dir3;
					}
					else
					{
						EndAction();
					}
				}
				else
				{
					EndAction();
				}
				break;
			case MoveType.endPointHorizontalLine:
				if (!endPointHorizontalLineToTower)
				{
					if (kiboPathMoveBehavior.IsFinished())
					{
						kiboPathMoveBehavior.ChangeDestination(m_enemyEndPos);
						kiboPathMoveBehavior.SegementDir = Vector3.zero;
						endPointHorizontalLineToTower = true;
					}
					else
					{
						kiboPathMoveBehavior.ChangeDestination(GetPosition(out var dir2));
						kiboPathMoveBehavior.SegementDir = dir2;
					}
				}
				else if (kiboPathMoveBehavior.IsFinished())
				{
					EndAction();
				}
				break;
			case MoveType.bossPosition:
			case MoveType.baseTowerPosition:
			case MoveType.skillTargetPosition:
			case MoveType.nearstEnemyPos:
			{
				if (kiboPathMoveBehavior.IsFinished())
				{
					EndAction();
					break;
				}
				kiboPathMoveBehavior.ChangeDestination(GetPosition(out var dir));
				kiboPathMoveBehavior.SegementDir = dir;
				break;
			}
			}
		}
	}

	protected override void OnStop()
	{
		m_paths = null;
		if (m_closestPoints != null)
		{
			m_closestPoints.Clear();
			m_closestPoints = null;
		}
		m_curPosIdx = -1;
		m_moveHandler.Kill();
	}

	private void CalcNearstPoint()
	{
		for (int i = 0; i < m_paths.Count; i++)
		{
			float num = float.MaxValue;
			Vector3 closestPoint = entity.entity.data.transform.position;
			List<Vector3> posList = m_paths.get_Item(i).posList;
			int posIdx = -1;
			if (posList == null)
			{
				continue;
			}
			int count = posList.Count;
			if (count <= 1)
			{
				continue;
			}
			for (int j = 1; j < count; j++)
			{
				Vector3 vector = posList.get_Item(j - 1);
				Vector3 vector2 = posList.get_Item(j);
				Vector3 position = entity.entity.data.transform.position;
				float t = position.ClosestPointOnSegment(vector, vector2);
				Vector3 vector3 = Vector3.Lerp(vector, vector2, t);
				float num2 = Vector3.SqrMagnitude(vector3 - position);
				if (num2 < num)
				{
					num = num2;
					closestPoint = vector3;
					posIdx = j - 1;
				}
			}
			ClosestData value = m_closestPoints.get_Item(i);
			value.closestPoint = closestPoint;
			value.distance = num;
			value.pathIdx = i;
			value.posIdx = posIdx;
			m_closestPoints.set_Item(i, value);
		}
		if (m_isFindPath)
		{
			return;
		}
		float num3 = float.MaxValue;
		for (int k = 0; k < m_closestPoints.Count; k++)
		{
			float distance = m_closestPoints.get_Item(k).distance;
			if (m_closestPoints.get_Item(k).pathIdx != -1 && distance < float.MaxValue && distance < num3)
			{
				num3 = distance;
				m_closePath = m_closestPoints.get_Item(k);
			}
		}
	}

	private Vector3 GetPosition(out Vector3 dir)
	{
		switch (m_MoveType)
		{
		case MoveType.endPointHorizontalLine:
			if (m_paths.Count > 0)
			{
				endPointHorizontalLineToTower = false;
				float t = entity.entity.data.transform.position.ClosestPointOnSegment(m_paths.get_Item(0).posList.get_Item(0), m_paths.get_Item(0).posList.get_Item(1));
				Vector3 vector2 = Vector3.Lerp(m_paths.get_Item(0).posList.get_Item(0), m_paths.get_Item(0).posList.get_Item(1), t);
				dir = vector2 - entity.entity.data.transform.position;
				return vector2;
			}
			endPointHorizontalLineToTower = true;
			dir = Vector3.zero;
			return m_enemyEndPos;
		case MoveType.swimmingLane:
			if (!m_isPathMove)
			{
				dir = Vector3.zero;
				return m_enemyEndPos;
			}
			dir = Vector3.zero;
			if (m_closePath.posIdx != -1 && m_curPosIdx == -1)
			{
				m_curPosIdx = m_closePath.posIdx;
				if (m_curPosIdx + 1 < m_paths.get_Item(m_closePath.pathIdx).posList.Count)
				{
					dir = m_paths.get_Item(m_closePath.pathIdx).posList.get_Item(m_curPosIdx + 1) - m_closePath.closestPoint;
				}
				if (m_closePath.posIdx + 1 < m_paths.get_Item(m_closePath.pathIdx).posList.Count)
				{
					return m_paths.get_Item(m_closePath.pathIdx).posList.get_Item(m_closePath.posIdx + 1);
				}
				return m_closePath.closestPoint;
			}
			m_curPosIdx++;
			if (m_curPosIdx + 1 < m_paths.get_Item(m_closePath.pathIdx).posList.Count)
			{
				dir = m_paths.get_Item(m_closePath.pathIdx).posList.get_Item(m_curPosIdx + 1) - m_paths.get_Item(m_closePath.pathIdx).posList.get_Item(m_curPosIdx);
			}
			return m_paths.get_Item(m_closePath.pathIdx).posList.get_Item(m_curPosIdx);
		case MoveType.bossPosition:
		{
			EntityHandle kiBoBoss = EntityManager.GetKiBoBoss();
			if (kiBoBoss != null)
			{
				AliveEntity aliveEntity = kiBoBoss.GetEntity<AliveEntity>();
				if (aliveEntity != null)
				{
					Vector3 position3 = aliveEntity.transform.position;
					dir = position3 - entity.entity.data.transform.position;
					return position3;
				}
			}
			dir = Vector3.zero;
			return entity.entity.data.transform.position;
		}
		case MoveType.baseTowerPosition:
			dir = m_enemyEndPos - entity.entity.data.transform.position;
			return m_enemyEndPos;
		case MoveType.skillTargetPosition:
		{
			EntityHandle entityHandle = m_SkillTarget.value.entity;
			if (entityHandle != null && entityHandle.IsValid())
			{
				Vector3 position2 = entityHandle.entity.data.transform.position;
				dir = position2 - entity.entity.data.transform.position;
				return position2;
			}
			dir = Vector3.zero;
			return entity.entity.data.transform.position;
		}
		case MoveType.nearstEnemyPos:
		{
			if (kibos == null)
			{
				kibos = new List<EntityHandle>();
			}
			else
			{
				kibos.Clear();
			}
			float num = float.MaxValue;
			Vector3 vector = Vector3.zero;
			EntityManager.GetKiBoList(kibos, EEntityType.KiBo);
			for (int num2 = kibos.Count - 1; num2 >= 0; num2--)
			{
				KiBoEntity kiBoEntity = kibos.get_Item(num2).GetEntity<KiBoEntity>();
				if (kiBoEntity.data.campType == entity.entity.data.campType)
				{
					kibos.RemoveAt(num2);
				}
				else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE && kiBoEntity.data.kiBoCardProperty.state != KiBoCardProperty.State.Battle)
				{
					kibos.RemoveAt(num2);
				}
				else
				{
					Vector3 position = kiBoEntity.transform.position;
					float num3 = Vector3.SqrMagnitude(entity.entity.data.transform.position - position);
					if (num3 < num)
					{
						num = num3;
						vector = position;
					}
				}
			}
			if (num < float.MaxValue)
			{
				dir = vector - entity.entity.data.transform.position;
				return vector;
			}
			dir = Vector3.zero;
			return entity.entity.data.transform.position;
		}
		default:
			dir = Vector3.zero;
			return entity.entity.data.transform.position;
		}
	}
}
