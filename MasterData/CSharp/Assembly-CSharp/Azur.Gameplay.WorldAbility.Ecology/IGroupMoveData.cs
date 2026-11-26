using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IGroupMoveData
{
	void GetEntityS(ref List<int> entityList);

	Vector3 GetTargetPos();

	Action<bool, Dictionary<int, List<Vector3>>> GetMoveCompleteCallback();

	IReadOnlyList<Vector3> GetTargetPosList();

	IReadOnlyList<Vector3> GetMovePath(int entity);
}
