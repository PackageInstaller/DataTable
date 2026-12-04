using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("BATA MoveToFormSpline", 0)]
[Category("CustomMovement/Pathfinding")]
public class BATA_MoveToFormSpline : BT_ActionTask
{
	public BBParameter<bool> needGallop;

	public BBParameter<int> splineIndex;

	private SplineComputer _spline;

	private SplinePoint[] splinePoints;

	private bool curNeedGallop;

	private int _currentPathIndex;

	private bool _isOnSpline;

	protected int _pathId;

	protected override void OnExecute()
	{
		if (Context.OwnerEntity == null)
		{
			EndAction(success: false);
			return;
		}
		_spline = GetSpline(splineIndex.value);
		if (_spline == null)
		{
			EndAction(success: false);
			return;
		}
		splinePoints = _spline.GetPoints();
		if (splinePoints.Length == 0)
		{
			EndAction(success: false);
			return;
		}
		Vector3 point = FindNearestPointOnSpline();
		AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		curNeedGallop = needGallop.value && RandomUtil.worldRandomFloat(0f, 1f) < iConfigData.GetAIGallopRate(component.AiId);
		if (!MoveToPoint(point))
		{
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		if (Context.OwnerEntity == null || PawnUtil.IsDead(Context.OwnerEntity))
		{
			EndAction(success: false);
		}
		else if (_currentPathIndex >= splinePoints.Length)
		{
			EndAction(success: true);
		}
		else
		{
			if (!(math.distancesq(Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition, splinePoints[_currentPathIndex].position.ToFloat3()) < 0.1f) && Context.AICommand.HasPath())
			{
				return;
			}
			_isOnSpline = true;
			if (_currentPathIndex < splinePoints.Length - 1)
			{
				if (MoveToNextPoint())
				{
					_currentPathIndex++;
				}
				else
				{
					EndAction(success: false);
				}
			}
			else
			{
				EndAction(success: true);
			}
		}
	}

	private Vector3 FindNearestPointOnSpline()
	{
		Vector3 worldPoint = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3();
		SplineSample splineSample = _spline.Project(worldPoint);
		_currentPathIndex = _spline.PercentToPointIndex(splineSample.percent, Spline.Direction.Backward);
		return splinePoints[_currentPathIndex].position;
	}

	private bool MoveToNextPoint()
	{
		if (_currentPathIndex < splinePoints.Length - 1)
		{
			return MoveToPoint(splinePoints[_currentPathIndex + 1].position);
		}
		return false;
	}

	private bool MoveToPoint(Vector3 point)
	{
		if (BotUtility.SearchForEnemyTurret(Context.AttachedEntityWorld, Context.OwnerEntity, out var _, out var center, out var radius))
		{
			float3 logicPosition = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			List<float3> list = CollectionPool<List<float3>, float3>.Get();
			list.Add(logicPosition);
			list.Add(point.ToFloat3());
			bool flag = BotUtility.CheckAcrossCircle(list, center, radius);
			CollectionPool<List<float3>, float3>.Release(list);
			if (flag)
			{
				return false;
			}
		}
		return Context.AICommand.ComputePath(point.ToFloat3(), out _pathId, 1, curNeedGallop);
	}

	protected override void OnPause()
	{
		OnStop();
	}

	protected override void OnStop()
	{
		if (Context.OwnerEntity != null)
		{
			Context.AICommand.ClearNavMeshPath(_pathId);
		}
		splinePoints = null;
		_currentPathIndex = 0;
		_isOnSpline = false;
	}

	protected SplineComputer GetSpline(int splineIndex)
	{
		return AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, splineIndex)?.Spline as SplineComputer;
	}
}
