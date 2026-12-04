using UnityEngine;

namespace CSnap.Gameplay;

public interface IEntityCullingGroup
{
	(float, Vector3) GetCullingBoundSphere();

	void OnCullingStateChanged(bool visible, int distance);
}
