using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class DungeonEntrustParser : IServerParser
{
	private DungeonEntrustStore m_store => StoreManager.GetStore<DungeonEntrustStore>();

	public void OnSocket_9516(int errorCode, SCEntrustInfoSync arg)
	{
		if (errorCode == 0 && arg != null)
		{
			for (int i = 0; i < arg.datas.Count; i++)
			{
				m_store.rsp_CSProtoEntrustInfoSync(arg.datas.get_Item(i));
			}
			StoreManager.GetStore<EntrustTaskNewStore>().RspEntrustInfo(arg, errorCode);
		}
	}

	public void OnSocket_9517(int errorCode, SCEntrustStarRewardSync arg)
	{
		if (errorCode == 0 && arg != null && arg.datas != null)
		{
			StoreManager.GetStore<EntrustTaskNewStore>()?.rsp_entrustReward(arg.datas, errorCode);
		}
	}

	public void OnSocket_11600(int errorCode, SCDungeonMaterialInfoSync arg)
	{
		if (errorCode == 0 && arg?.infos != null)
		{
			m_store.rsp_SCDungeonMaterialInfoSync(arg.infos);
		}
	}

	public void Dispose()
	{
	}
}
