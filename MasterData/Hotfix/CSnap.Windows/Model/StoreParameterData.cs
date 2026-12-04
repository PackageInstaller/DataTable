using CSnap.UIFramework;

namespace Model;

public class StoreParameterData : IParameterData
{
	public int shopId;

	public int productId;

	public StoreParameterData(int shopId)
	{
		this.shopId = shopId;
	}

	public StoreParameterData(int shopId, int productId)
	{
		this.shopId = shopId;
		this.productId = productId;
	}
}
