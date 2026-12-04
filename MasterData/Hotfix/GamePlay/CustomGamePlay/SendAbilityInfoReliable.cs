using CSnap.Core;

namespace CustomGamePlay;

public class SendAbilityInfoReliable : BaseReliableMsg
{
	public EAbilityOperation OperationType;

	public uint TargetEntityID;

	public uint CasterEntityID;

	public int AbilityID;

	public int AbilityLevel;

	public SendAbilityTriggerReliable? DetailInfo;

	public override void OnReset()
	{
		OperationType = EAbilityOperation.Add;
		TargetEntityID = 0u;
		CasterEntityID = 0u;
		AbilityID = 0;
		AbilityLevel = 0;
		if (DetailInfo != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref DetailInfo);
		}
	}
}
