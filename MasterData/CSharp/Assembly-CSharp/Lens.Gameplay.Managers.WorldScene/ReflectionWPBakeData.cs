using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ReflectionWPBakeData : ScriptableObject
{
	[Serializable]
	public struct CellReflectionEntry
	{
		public int CellIndex;

		public ushort[] ProbeIndices;
	}

	public int GlobalProbeIndex = -1;

	public CellReflectionEntry[] CellEntries;
}
