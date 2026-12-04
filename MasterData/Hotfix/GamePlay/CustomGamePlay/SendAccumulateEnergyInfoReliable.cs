using CSnap.Core;

namespace CustomGamePlay;

public class SendAccumulateEnergyInfoReliable : BaseReliableMsg
{
	public uint targetEntityId;

	public uint senderEntityId;

	public int energyProgressId;

	public float accumulateNum;

	public bool refreshDecreasePreTime;

	public override void OnReset()
	{
		targetEntityId = 0u;
		senderEntityId = 0u;
		energyProgressId = 0;
		accumulateNum = 0f;
		refreshDecreasePreTime = false;
	}
}
