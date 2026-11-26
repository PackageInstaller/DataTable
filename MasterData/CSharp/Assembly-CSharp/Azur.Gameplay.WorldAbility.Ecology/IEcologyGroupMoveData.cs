using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyGroupMoveData : IEcologyGroupActionData
{
	IReadOnlyList<Vector3> GetMovePath();

	EGroupMoveType GroupMoveType();

	Action<bool, Dictionary<int, List<Vector3>>> GetFinishCallback();

	Vector3 GetTargetPos();

	float GetMoveSpeed();

	IReadOnlyDictionary<int, List<Vector3>> GetMovePointDataDict();

	void SetMovePath(IReadOnlyList<Vector3> movePos);

	void SetGroupMoveType(EGroupMoveType type);

	void SetFinishCallback(Action<bool, Dictionary<int, List<Vector3>>> callback);

	void SetTargetPos(Vector3 pos);

	void SetMoveSpeed(float speed);
}
