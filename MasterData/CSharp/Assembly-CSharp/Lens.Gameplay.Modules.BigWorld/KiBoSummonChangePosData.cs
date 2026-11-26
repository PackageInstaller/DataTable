using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonChangePosData : ITransmitArgs, IClass
{
	public Vector3 pos;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		pos = default;
	}
}
