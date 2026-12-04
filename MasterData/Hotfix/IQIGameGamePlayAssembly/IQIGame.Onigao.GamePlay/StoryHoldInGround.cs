using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryHoldInGround : MonoBehaviour
{
	public Vector3 max = new Vector3(0f, 0f, 30f);

	public Vector3 min = new Vector3(0f, 0f, -30f);

	private Vector3 _targetLocalPos = -Vector3.one;

	private void Update()
	{
		Vector3 position = transform.position;
		Vector3 pos = ((transform.parent != null) ? transform.parent.TransformPoint(min) : min);
		Vector3 vector;
		if (CalculateRate(position, pos, out var targetPos))
		{
			vector = targetPos;
		}
		else
		{
			Vector3 pos2 = ((transform.parent != null) ? transform.parent.TransformPoint(max) : max);
			if (CalculateRate(position, pos2, out var targetPos2))
			{
				vector = targetPos2;
			}
			else
			{
				vector = ((targetPos.y > targetPos2.y) ? targetPos2 : targetPos);
			}
		}
		if (vector != transform.position)
		{
			_targetLocalPos = transform.parent.InverseTransformPoint(vector);
		}
		if (_targetLocalPos != -Vector3.one)
		{
			if (Vector3.SqrMagnitude(transform.localPosition - _targetLocalPos) > 0.01f)
			{
				transform.localPosition = Vector3.Lerp(transform.localPosition, _targetLocalPos, 0.5f);
			}
			else
			{
				transform.localPosition = _targetLocalPos;
			}
		}
		Singleton<PlayerSightFocus>.Instance.SetPlayerSightFocus(transform.position, PlayerSightFocus.Priority.Hijack);
	}

	private bool CalculateRate(Vector3 pos1, Vector3 pos2, out Vector3 targetPos)
	{
		float num = Math.Abs(pos1.y);
		float num2 = Math.Abs(pos2.y);
		if (pos1.y >= 0f != pos2.y >= 0f)
		{
			float num3 = num / (num + num2);
			targetPos = pos1 + (pos2 - pos1) * num3;
			return true;
		}
		targetPos = ((num > num2) ? pos2 : pos1);
		return false;
	}
}
