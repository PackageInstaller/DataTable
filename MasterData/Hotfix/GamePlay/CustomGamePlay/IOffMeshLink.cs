using CSnap.Math;

namespace CustomGamePlay;

public interface IOffMeshLink
{
	float3 GetStartPos();

	float3 GetEndPos();

	bool GetIsOnOffMeshLink();

	void CompleteOffMeshLink();

	void OnOffMeshLinkStart();

	float GetGravity();
}
