using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public struct StreamixStatusSnapshot
{
	public int Frame;

	public float Fps;

	public int DrawCalls;

	public int Arch;

	public int Inst;

	public int Entry;

	public int InstCapacity;

	public float CapUsagePct;

	public bool HasTracePos;

	public Vector3 TracePosition;

	public string TraceSource;

	public string MainLightName;
}
