using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class CutStoneStateArgs : IFsmArgs
{
	public int stoneId;

	public int weaponId;

	public ECollectType collectType;

	public bool slidingMove;

	public Vector3 destination;

	public void SetData(CutStoneStateArgs args)
	{
		stoneId = args.stoneId;
		weaponId = args.weaponId;
		collectType = args.collectType;
		slidingMove = args.slidingMove;
		destination = args.destination;
	}

	public override void OnReset()
	{
		slidingMove = false;
		weaponId = 0;
		stoneId = 0;
		collectType = ECollectType.None;
		destination = Vector3.zero;
	}
}
