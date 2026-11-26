using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessLookAtConfigData : IClass
{
	public Vector3 Offset;

	public Vector3 PivotOffsetFromRoot = Vector3.up;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Offset = Vector3.zero;
		PivotOffsetFromRoot = Vector3.up;
	}
}
