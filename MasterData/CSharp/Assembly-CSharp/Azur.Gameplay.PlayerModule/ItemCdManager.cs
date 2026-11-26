using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.ItemCD;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public class ItemCdManager : BasePlay<EItemCdEvents>
{
	private ItemCdStore m_itemCdStore => StoreManager.GetStore<ItemCdStore>();

	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterNetListener();
	}

	public Dictionary<uint, MedicineInfo> GetMedicineInfo()
	{
		return m_itemCdStore.GetMedicineCdInfos();
	}

	public MedicineInfo GetMedicineInfoByType(uint type)
	{
		return m_itemCdStore.GetMedicineInfoByType(type);
	}

	public ItemCdStore GetItemCdStore()
	{
		return m_itemCdStore;
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}

	private void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.SCProtoMedicineInfo, OnSocket_11255);
	}

	private void OnSocket_11255(int protoId, object netInfo)
	{
		if (netInfo is SCMedicineInfoSync infoSync)
		{
			m_itemCdStore.syncMedicineCdInfo(infoSync);
		}
	}
}
