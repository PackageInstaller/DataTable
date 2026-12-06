using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_001 : CameraSchemaFunc
{
	public override void CalcPhase1(Transform target, ref Vector3 pos, ref Vector3 dir)
	{
		if (_states.Count != 0)
		{
			pos = Vector3.zero;
			dir = Vector3.zero;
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
			float num = 1f;
			_states.get_Item(0).ImpactFactor = 1f;
			for (int num2 = 1; num2 < _states.Count; num2++)
			{
				float num3 = _states.get_Item(num2).DistanceToTarget / _states.get_Item(0).DistanceToTarget;
				_states.get_Item(num2).ImpactFactor = 1f / num3 / num3;
				num += _states.get_Item(num2).ImpactFactor;
			}
			for (int num4 = 0; num4 < _states.Count; num4++)
			{
				_states.get_Item(num4).ImpactRatio = _states.get_Item(num4).ImpactFactor / num;
			}
			for (int num5 = 0; num5 < _states.Count; num5++)
			{
				pos += _states.get_Item(num5).ImpactRatio * _states.get_Item(num5).NearestPoint;
				dir += _states.get_Item(num5).ImpactRatio * _states.get_Item(num5).NearestPointDir;
			}
		}
	}
}
