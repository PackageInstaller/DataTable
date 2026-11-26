using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.TeleportGate;

public class TeleportGateInitData : IClass
{
	public List<TeleportGateCubemapArgs> cubemapConfig = new List<TeleportGateCubemapArgs>();

	public ETeleportGateConditionType condition;

	public EPetPuzzleType petPuzzleType;

	public EDamageElementalType damageElementType = EDamageElementalType.Thunder;

	public int interactId = 4103;

	public string tagGate;

	public string tagMonster;

	public string gateUnlockTimeline;

	public string gatePuzzleTimeline;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		cubemapConfig = null;
	}
}
