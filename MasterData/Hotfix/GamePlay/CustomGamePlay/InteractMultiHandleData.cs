using System.Collections.Generic;

namespace CustomGamePlay;

public struct InteractMultiHandleData
{
	public uint TeamId;

	public float CurrentProcess;

	public List<uint> CurrentHandleList;

	public float LastHandleTime;
}
