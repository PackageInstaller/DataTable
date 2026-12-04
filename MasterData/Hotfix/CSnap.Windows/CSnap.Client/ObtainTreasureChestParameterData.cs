using System.Collections.Generic;
using CSnap.UIFramework;
using ProtoObject;

namespace CSnap.Client;

public class ObtainTreasureChestParameterData : IParameterData
{
	public Dictionary<uint, RewardData> rewardData;

	public TimeTreasureChestSlot treasureChestData;

	public int treasureChestId;

	public ObtainTreasureChestParameterData(Dictionary<uint, RewardData> data, int treasureChestId)
	{
		rewardData = data;
		this.treasureChestId = treasureChestId;
	}
}
