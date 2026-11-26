using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonGetInFightKiboData : ITransmitArgs, IClass
{
	public Dictionary<ulong, int> selfInFightDict = new Dictionary<ulong, int>();

	public Dictionary<ulong, int> enemyInFightDict = new Dictionary<ulong, int>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		selfInFightDict.Clear();
		enemyInFightDict.Clear();
	}
}
