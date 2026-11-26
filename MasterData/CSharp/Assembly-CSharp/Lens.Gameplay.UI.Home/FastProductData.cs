using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class FastProductData
{
	private uint m_productGuid;

	private uint m_productId;

	private uint m_startTime;

	private uint m_totalCount;

	private uint m_finishTime;

	public uint ProductGuid => m_productGuid;

	public uint ProductId => m_productId;

	public uint StartTime => m_startTime;

	public uint TotalCount => m_totalCount;

	public uint FinishTime => m_finishTime;

	public void Populate(BagSimpleProduct bagSimpleProduct)
	{
		m_productGuid = bagSimpleProduct.productGuid;
		m_productId = bagSimpleProduct.productId;
		m_startTime = bagSimpleProduct.startTime;
		m_totalCount = bagSimpleProduct.totalCount;
		m_finishTime = bagSimpleProduct.finishTime;
	}
}
