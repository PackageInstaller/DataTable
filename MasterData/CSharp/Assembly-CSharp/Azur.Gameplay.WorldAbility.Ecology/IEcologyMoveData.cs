using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyMoveData : IMemberOrderedGraphData, IEcologyGraphData, IEcologyData
{
	Vector3 GetTargetPos();

	void SetTargetPos(Vector3 pos);

	float GetPrecision();

	void SetPrecision(float precision);

	bool IsAirMove();

	bool IsHeightConsideredInFormation();

	void SetAirMoveParams(bool isAirMove, bool isHeightConsideredInFormation);

	bool IsAvoidGround();

	bool IsAvoidWaterSurface();

	void SetGroundWaterConstraints(bool isAvoidGround, bool isAvoidWaterSurface);

	EGroupMoveType GetMoveType();

	void SetMoveType(EGroupMoveType type);

	EWorldMoveSpeedType GetMoveSpeedType();

	float GetMoveSpeed();

	float GetAcceleration();

	void SetMoveSpeed(EWorldMoveSpeedType speedType, float speed, float acceleration);

	ESteeringTureMode GetTurnMode();

	float GetAngularVelocity();

	float GetDirChangeSlerpTime();

	void SetTurnParams(ESteeringTureMode turnMode, float angularVelocity, float dirChangeSlerpTime);

	IReadOnlyList<Vector3> GetPathList();

	void SetPathList(List<Vector3> pathList);

	Action<bool, Dictionary<int, List<Vector3>>> GetFinishCallback();

	void SetFinishCallback(Action<bool, Dictionary<int, List<Vector3>>> callback);

	IReadOnlyDictionary<int, List<Vector3>> GetMovePosDict();

	IReadOnlyList<Vector3> GetMovePointToEntityID(int entityId);

	string GetWaitAnimName();

	void SetWaitAnimName(string name);
}
