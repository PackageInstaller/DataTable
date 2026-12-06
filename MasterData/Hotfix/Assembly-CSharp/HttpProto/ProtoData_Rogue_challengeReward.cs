using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Rogue_challengeReward
{
	public int area;

	public int difficulty;

	public bool isSuccess;

	public ProtoData_Item[] firstReward;

	public int[] plugin;

	public int[] supply;

	public int score;

	public int talent;
}
