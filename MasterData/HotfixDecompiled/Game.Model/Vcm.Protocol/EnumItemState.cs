namespace Vcm.Protocol
{
	public enum EnumItemState
	{
		[OriginalName("E_ITEM_STATE_NORMAL")]
		EItemStateNormal = 0,
		[OriginalName("E_ITEM_STATE_RECENT")]
		EItemStateRecent = 1,
		[OriginalName("E_ITEM_STATE_EXPIRED")]
		EItemStateExpired = 2,
		[OriginalName("E_ITEM_STATE_SERVER_DEL_BY_POS")]
		EItemStateServerDelByPos = 11,
		[OriginalName("E_ITEM_STATE_SERVER_DEL_BY_USE")]
		EItemStateServerDelByUse = 12,
		[OriginalName("E_ITEM_STATE_SERVER_DEL_NEGATIVE")]
		EItemStateServerDelNegative = 13
	}
}
