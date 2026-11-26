using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class RechargeParser : IServerParser
{
	private MonthCardStore mMonthCardStore => StoreManager.GetStore<MonthCardStore>();

	public void SyncMonthlyCardInfo(int errorCode, SCMonthlyCardInfoSync protoData)
	{
		mMonthCardStore.SyncMonthlyCardInfo(errorCode, protoData);
	}

	public void Dispose()
	{
	}
}
