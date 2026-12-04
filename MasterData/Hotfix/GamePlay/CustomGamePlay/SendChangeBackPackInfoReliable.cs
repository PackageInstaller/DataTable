using CSnap.Core;

namespace CustomGamePlay;

public class SendChangeBackPackInfoReliable : BaseReliableMsg
{
	public EBackPackItemType BackPackItemType;

	public uint TargetEntityId;

	public int ItemId;

	public int ChangeNum;

	public EEnterBackPackWay EnterBackPackWay;

	public override void OnReset()
	{
		BackPackItemType = EBackPackItemType.None;
		TargetEntityId = 0u;
		ItemId = 0;
		ChangeNum = 0;
		EnterBackPackWay = EEnterBackPackWay.None;
	}
}
