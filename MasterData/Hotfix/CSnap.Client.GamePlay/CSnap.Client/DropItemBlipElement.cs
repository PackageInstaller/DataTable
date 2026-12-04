using UnityEngine;

namespace CSnap.Client;

public class DropItemBlipElement : IBlipData
{
	public bool IsSpotted { get; set; }

	public bool IsActive { get; set; }

	public Vector3 Position { get; set; }

	public Vector3 Angle { get; set; }

	public float DeadTime { get; set; }

	public uint EntityID { get; set; }

	public bool KeepInView { get; set; }

	public float FieldOfView { get; set; }

	public float Radius { get; set; }

	public void Init()
	{
		Radius = 10f;
	}

	public void StartRound()
	{
	}

	public void ClearAll()
	{
	}

	public void SetupIconsFromStates(bool OffMap, out int flags, out float alpha)
	{
		flags = 0;
		alpha = 1f;
	}
}
