using UnityEngine;

namespace CSnap.Client;

public interface ICullingGroup
{
	string Name { get; }

	int ID { get; }

	CullingGroupType CullingGroupType { get; }

	bool IsInitBoundingSphere { get; }

	Vector3 BoundingSpherePosition { get; }

	float BoundingSphereRadius { get; }

	bool CullingGroupVisible { get; set; }

	int CullingGroupLOD { get; set; }

	bool IsRegisteredToCullingGroup { get; set; }

	float CoverageRatio { get; set; }

	void SetupBoundingSphere();

	void ResetCullingState();

	void DebugCullingStateChange(bool isActive, float distance, bool maxRadiusUseDistanceLOD);
}
