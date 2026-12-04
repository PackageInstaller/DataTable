using System.Collections.Generic;

namespace CustomGamePlay;

public class BDDamageRaiseInfo
{
	public uint BDSourceId;

	public uint BDExistKillCount;

	public uint InitFrame;

	public List<uint> changeFrame = new List<uint>();

	public bool Open;

	public float BDExistTotalDamage;

	public float BDRaiseDamage;
}
