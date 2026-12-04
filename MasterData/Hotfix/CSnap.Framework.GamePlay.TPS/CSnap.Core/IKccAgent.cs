using CSnap.Math;
using CustomGamePlay;
using KinematicCharacterController;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

public interface IKccAgent
{
	string GetName { get; }

	NavMeshAgent GetNavMeshAgent { get; set; }

	KinematicCharacterMotor GetKinematicCharacterMotor { get; set; }

	NavMeshCharacterKCC GetNavMeshCharacterKCC { get; set; }

	CapsuleCollider GetCapsuleCollider { get; set; }

	void SetAgentRotation(quaternion rotation);

	PawnMoveConfigs GetStaticMonsterPawnMoveConfig();

	quaternion GetAgentRotation();

	void PauseMonsterCommonBrain();

	void ResumeMonsterCommonBrain();

	void SetAgentPosition(float3 pos);

	float3 GetAgentPosition();
}
