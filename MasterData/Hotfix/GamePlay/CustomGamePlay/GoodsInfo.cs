namespace CustomGamePlay;

public struct GoodsInfo(GoodsInfo ori)
{
	public int goodsId = ori.goodsId;

	public int actuaId = ori.actuaId;

	public InGameGoodsType goodsType = ori.goodsType;

	public InGameGoodsStat goodsStat = ori.goodsStat;

	public uint nextRefreshFrame = ori.nextRefreshFrame;

	public int weight = ori.weight;
}
