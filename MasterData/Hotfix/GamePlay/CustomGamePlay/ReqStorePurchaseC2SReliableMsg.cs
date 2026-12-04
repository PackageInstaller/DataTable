using CSnap.Core;

namespace CustomGamePlay;

public class ReqStorePurchaseC2SReliableMsg : BaseReliableMsg
{
	public uint playerId;

	public int goodsIndex;

	public int goodsId;

	public int realId;

	public int slotIndex;

	public ePurchaseType purchaseType;

	public override void OnReset()
	{
		playerId = 0u;
		goodsIndex = 0;
		goodsId = 0;
		realId = 0;
		slotIndex = 0;
		purchaseType = ePurchaseType.Normal;
	}
}
