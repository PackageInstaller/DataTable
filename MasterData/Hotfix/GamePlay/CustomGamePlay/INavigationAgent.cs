using CSnap.Math;

namespace CustomGamePlay;

public interface INavigationAgent : INavigation, IOffMeshLink
{
	void ShutDown();

	float3 GetDesiredVelocity();

	float3 GetVelocity();

	void SetVelocity(float3 velocity);

	float3 GetDesiredAcceleration();

	float GetAcceleration();

	float GetMaxSpeed();

	float GetRotationSpeed();

	void SetRotationSpeed(float newRotationSpeed);

	void SetSpeed(float newSpeed);

	bool IsOrientToMovement();

	void SetOrientToMovement(bool enable);

	bool IsPathFollowing();

	void SetEnable(bool enable);

	float GetStoppingDistance();

	void SetStoppingDistance(float newValue);

	AIGait GetGait();

	bool SetGait(AIGait newGait);

	float GetSpeedByGait(AIGait gait);

	void OnMoveFinish(bool success);

	bool Warp(float3 newPosition);

	bool WarpHorizontal(float3 newPosition);

	bool GetPathDistance(float3 from, float3 dest, out float distance, bool sample = true);

	bool IsOnGround();

	float2 GetSimulatedInput();

	float3 GetGravityDirection()
	{
		return float3.down * 9.8f;
	}

	FNavigationAgentSetting GetSetting();

	bool IsPathPending();

	void ExecuteAgent();

	void MonoUpdateAgent(float deltaTime);

	float GetRemainingDistance();

	float3 GetNextPosition();

	void SetAgentRadius(float radius);

	void ResetAgentRadius();
}
