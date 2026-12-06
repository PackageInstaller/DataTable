using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_003 : CameraSchemaFunc
{
	public override void CalcPhase1(Transform target, ref Vector3 pos, ref Vector3 dir)
	{
		if (_states.Count == 0)
		{
			return;
		}
		Vector3 position = target.position;
		for (int i = 0; i < _states.Count; i++)
		{
			State state = _states.get_Item(i);
			state.NearestPercent = state.Path.GetNearestPoint(position, ignoreNormalisation: false, 3);
			state.NearestPoint = state.Path.GetPathPosition(state.NearestPercent, ignoreNormalisation: false);
			state.NearestPointDir = state.Path.GetPathDirection(state.NearestPercent).normalized;
			state.DistanceToTarget = (state.NearestPoint - position).sqrMagnitude;
		}
		_states.Sort((State l, State r) => (!(l.DistanceToTarget - r.DistanceToTarget < 0f)) ? 1 : (-1));
		pos = _states.get_Item(0).NearestPoint;
		dir = _states.get_Item(0).NearestPointDir;
		if (_states.Count >= 2)
		{
			Vector3 lhs = _states.get_Item(0).NearestPoint - position;
			Vector3 rhs = _states.get_Item(1).NearestPoint - position;
			lhs.y = (rhs.y = 0f);
			if (Vector3.Dot(lhs, rhs) < 0f)
			{
				float magnitude = lhs.magnitude;
				float magnitude2 = rhs.magnitude;
				float num = magnitude / (magnitude + magnitude2);
				pos = pos * (1f - num) + _states.get_Item(1).NearestPoint * num;
				dir = dir * (1f - num) + _states.get_Item(1).NearestPointDir * num;
			}
		}
		pos.x = position.x;
		pos.z = position.z;
	}
}
