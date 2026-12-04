using UnityEngine;

namespace CSnap.Client;

public interface IBlipData
{
	bool IsSpotted { get; set; }

	bool IsActive { get; set; }

	Vector3 Position { get; set; }

	Vector3 Angle { get; set; }

	float DeadTime { get; set; }

	uint EntityID { get; set; }

	bool KeepInView { get; set; }

	float FieldOfView { get; set; }

	float Radius { get; set; }

	void Init();

	void StartRound();

	void ClearAll();

	void SetupIconsFromStates(bool OffMap, out int flags, out float alpha);
}
