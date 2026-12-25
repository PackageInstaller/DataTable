using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class MajorBattleFieldMapMoveProcess : UIProcess
{
	private readonly Action m_onArrived;

	private readonly Action<bool> m_onMovementChanged;

	private readonly Transform m_mapRoot;

	private const float MoveSpeed = 500f;

	private readonly Transform m_marker;

	private readonly MajorBattleFieldMapMarkerUIController m_markerController;

	private readonly MajorBattleFieldMapEnemyUIController m_enemyController;

	private readonly List<Vector3> m_points;

	private readonly Vector3 m_destination;

	private Vector3 m_position;

	private readonly Action<Transform, bool> m_follow;

	private Sequence m_sequence;

	public MajorBattleFieldMapMoveProcess(Transform p1, List<Vector3> p2, Transform p3, Action<Transform, bool> p4, Action<bool> p5, Action p6)
		: base(ProcessExecMode.Serial)
	{
		m_marker = p1;
		m_markerController = p1.GetComponent<MajorBattleFieldMapMarkerUIController>();
		m_enemyController = p1.GetComponent<MajorBattleFieldMapEnemyUIController>();
		m_points = p2;
		m_mapRoot = p3;
		m_destination = ((m_enemyController == null) ? p3.InverseTransformPoint(p1.position) : p2.get_Item(p2.Count - 1));
		m_follow = p4;
		m_onMovementChanged = p5;
		m_onArrived = p6;
	}

	protected override void OnStart()
	{
		m_position = m_points.get_Item(0);
		m_marker.position = m_mapRoot.TransformPoint(m_position);
		if (m_onMovementChanged != null)
		{
			m_onMovementChanged(obj: true);
		}
		m_follow(m_marker, arg2: true);
		m_sequence = DOTween.Sequence();
		m_sequence.SetUpdate(isIndependentUpdate: true);
		for (int i = 1; i < m_points.Count; i++)
		{
			Vector3 vector = ((i == m_points.Count - 1) ? m_destination : m_points.get_Item(i));
			float duration = Vector3.Distance(m_points.get_Item(i - 1), vector) / 500f;
			m_sequence.Append(DOTween.To(() => m_position, UpdatePosition, vector, duration).SetEase(Ease.Linear));
		}
		m_sequence.OnComplete(OnArrived);
		base.OnStart();
	}

	private void UpdatePosition(Vector3 p1)
	{
		if (m_markerController != null)
		{
			m_markerController.SetMovement(p1: true, p1 - m_position);
		}
		if (m_enemyController != null)
		{
			m_enemyController.SetMovement(p1: true, p1 - m_position);
		}
		m_position = p1;
		m_marker.position = m_mapRoot.TransformPoint(p1);
		m_follow(m_marker, arg2: false);
	}

	private void OnArrived()
	{
		if (m_markerController != null)
		{
			m_markerController.SetMovement(p1: false, Vector2.zero);
		}
		if (m_enemyController != null)
		{
			m_enemyController.SetMovement(p1: false, Vector2.zero);
		}
		m_sequence = null;
		if (m_onMovementChanged != null)
		{
			m_onMovementChanged(obj: false);
		}
		m_onArrived();
		OnStop(StopOption.Complete);
	}

	protected override void OnCancel()
	{
		if (m_markerController != null)
		{
			m_markerController.SetMovement(p1: false, Vector2.zero);
		}
		if (m_enemyController != null)
		{
			m_enemyController.SetMovement(p1: false, Vector2.zero);
		}
		if (m_sequence != null)
		{
			m_sequence.Kill();
		}
		m_sequence = null;
		if (m_marker != null)
		{
			m_marker.position = m_mapRoot.TransformPoint(m_destination);
		}
		if (m_onMovementChanged != null)
		{
			m_onMovementChanged(obj: false);
		}
		base.OnCancel();
	}
}
