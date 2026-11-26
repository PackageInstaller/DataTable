using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeDormStoreRolePajamasData : BaseStoreData
{
	private Dictionary<ulong, uint> m_heroGuid2PajamasItemIdDic = new Dictionary<ulong, uint>();

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_heroGuid2PajamasItemIdDic.Clear();
	}

	public void OnHomeSync(SCHomeSync scHomeSync)
	{
		if (scHomeSync?.dorm?.heroPajamas == null)
		{
			return;
		}
		foreach (DormHeroPajamas heroPajama in scHomeSync.dorm.heroPajamas)
		{
			ulong heroId = heroPajama.heroId;
			uint pajamasItemid = heroPajama.pajamasItemid;
			if (!m_heroGuid2PajamasItemIdDic.ContainsKey(heroId))
			{
				m_heroGuid2PajamasItemIdDic.set_Item(heroId, 0u);
			}
			uint num = m_heroGuid2PajamasItemIdDic.get_Item(heroId);
			m_heroGuid2PajamasItemIdDic.set_Item(heroId, pajamasItemid);
			if (num != pajamasItemid)
			{
				EventAdapter<EHomeDormStoreEvent>.instance.Dispatch(EHomeDormStoreEvent.HomeDormRolePajamasChange, VarList.Get() < heroId < pajamasItemid);
			}
		}
	}

	public uint GetCurPajamasItemIdByHeroGuid(ulong heroGuid)
	{
		m_heroGuid2PajamasItemIdDic.TryGetValue(heroGuid, out var value);
		if (value != 0)
		{
			return value;
		}
		return 0u;
	}

	public int GetHeroOwnedNextPajamasItemId(ulong heroGuid)
	{
		int configId = AzurWorld.heroMgr.GetHero(heroGuid).configId;
		uint curPajamasItemIdByHeroGuid = GetCurPajamasItemIdByHeroGuid(heroGuid);
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(configId);
		int num = -1;
		for (int i = 0; i < data.PajamasItemIdList.Count; i++)
		{
			if (data.PajamasItemIdList.get_Item(i) == curPajamasItemIdByHeroGuid)
			{
				num = i;
			}
		}
		if (num == -1)
		{
			MJLog.LogError("角色id:{0} 当前睡衣itemId:{1}不在配置中", configId, curPajamasItemIdByHeroGuid, ELogModule.Home);
			return -1;
		}
		for (int num2 = (num + 1) % data.PajamasItemIdList.Count; num2 != num; num2 = (num2 + 1) % data.PajamasItemIdList.Count)
		{
			int num3 = data.PajamasItemIdList.get_Item(num2);
			if (num3 == 0)
			{
				return num3;
			}
			if (AzurWorld.BagMgr.getItemNumByItemId(num3) > 0)
			{
				return num3;
			}
		}
		return -1;
	}

	public int GetCurDormHeroOwnedNextPajamasItemId()
	{
		if (AzurWorld.HomeMgr.isInHome)
		{
			MJLog.LogError("不在宿舍不应该调用函数 GetCurDormHeroOwnedNextPajamasItemId", ELogModule.Home);
			return -1;
		}
		int heroConfigId = StoreManager.GetStore<HomeDormStore>().OnGetDormRoleId();
		ulong guid = AzurWorld.heroMgr.GetHeroByConfigId(heroConfigId).guid;
		return GetHeroOwnedNextPajamasItemId(guid);
	}
}
