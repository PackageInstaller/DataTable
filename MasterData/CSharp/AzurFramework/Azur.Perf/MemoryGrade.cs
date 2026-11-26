using System;

namespace Azur.Perf;

[Serializable]
public struct MemoryGrade
{
	public Platform platform;

	public int lowMemoryMB;

	public int mediumMemoryMB;

	public int highMemoryMB;
}
