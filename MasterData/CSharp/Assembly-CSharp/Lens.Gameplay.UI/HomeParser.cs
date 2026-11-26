using Lens.Gameplay.UI.Home;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class HomeParser : IServerParser
{
	private HomeStore mHomeStore => StoreManager.GetStore<HomeStore>();

	private HomeDormStore mHomeDormStore => StoreManager.GetStore<HomeDormStore>();

	private ReputationStore mReputationStore => StoreManager.GetStore<ReputationStore>();

	public void OnSCHome_6102(int errorCode, SCHomeSync data)
	{
		mHomeStore.OnSCHome_6102(errorCode, data);
	}

	public void OnHomeSync(int errCode, SCHomeSync scHomeSync)
	{
		mHomeDormStore.OnHomeSync(errCode, scHomeSync);
	}

	public void OnSCHome_6219(int errorCode, HomeExchangeNewInfo data)
	{
		mHomeStore.ExchangeModule.OnSCHome_6219(errorCode, data);
	}

	public void OnExchangeModule_ExchangeInfo_6228(int errorCode, SCHomeExchangeInfo data)
	{
		mHomeStore.ExchangeModule.OnSCHome_ExchangeInfo_6228(errorCode, data);
	}

	public void OnSCHome_ExchangeObj_6229(int errorCode, SCExchangeObj data)
	{
		mHomeStore.ExchangeModule.OnSCHome_ExchangeObj_6229(errorCode, data);
	}

	public void OnOrderModule_ExchangeInfo_6228(int errorCode, SCHomeExchangeInfo data)
	{
		mHomeStore.OrderModule.OnSCHome_ExchangeInfo_6228(errorCode, data);
	}

	public void OnPetHandingProductSync_6550(int errorCode, SCPetHandingProduct data)
	{
		mHomeStore.ProductModule.OnPetHandingProductSync_6550(errorCode, data);
	}

	public void OnSCDormHeroInfo_6217(int errorCode, SCDormHeroInfo dormHeroInfo)
	{
		mHomeDormStore.OnSCDormHeroInfo_6217(errorCode, dormHeroInfo);
	}

	public void RspSyncReputationInfo(int errorCode, SCReputationInfoSync data)
	{
		mReputationStore.RspSyncReputationInfo(errorCode, data);
	}

	public void Dispose()
	{
	}
}
