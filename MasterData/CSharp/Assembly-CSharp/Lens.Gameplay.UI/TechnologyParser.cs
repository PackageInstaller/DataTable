using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class TechnologyParser : IServerParser
{
	public void OnSocket_6102(int errorCode, SCHomeSync data)
	{
		if (data != null && data.technology != null)
		{
			TechnologyStore store = StoreManager.GetStore<TechnologyStore>();
			if (store.RspSyncTechnologyInfo(data.technology))
			{
				store.CallLuaEvent("refresh");
			}
		}
	}

	public void OnSocket_6205(int errorCode, SCTechnologyTypeSync data)
	{
		if (data != null)
		{
			TechnologyStore store = StoreManager.GetStore<TechnologyStore>();
			if (store.RspSyncTechnologyTypeInfo(data))
			{
				store.CallLuaEvent("refresh");
			}
		}
	}

	public void Dispose()
	{
	}
}
