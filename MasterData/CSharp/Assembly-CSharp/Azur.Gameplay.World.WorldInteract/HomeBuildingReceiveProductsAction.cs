using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeBuildingReceiveProductsAction : WorldInteractActionBase
{
	private int m_buildingGuid;

	private BaseHomeBuild m_baseHomeBuild;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		List<int> list = new List<int>();
		interact.Data.overrideParam.ToListInt(list);
		m_buildingGuid = list.get_Item(0);
		list.Clear();
		list = null;
		if (m_buildingGuid <= 0)
		{
			MJLog.LogError("{0} InitAction m_buildingGuid <= 0", GetType(), ELogModule.Home);
			return;
		}
		m_baseHomeBuild = AzurWorld.HomeMgr.GetHomeBuild((uint)m_buildingGuid);
		if (m_baseHomeBuild == null)
		{
			MJLog.LogError("{0} InitAction m_buildingGuid:{1} m_baseHomeBuild == null", GetType(), m_buildingGuid, ELogModule.Home);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			OnClickBtn();
		}
	}

	private void OnClickBtn()
	{
		if (m_buildingGuid <= 0 || m_baseHomeBuild == null)
		{
			MJLog.LogError("{0} OnClickBtn, m_buildingGuid <= 0 || m_baseHomeBuild == null", GetType(), ELogModule.Home);
			return;
		}
		uint num = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid)?.buildId ?? 0;
		if (num == 0)
		{
			MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, buildingId == 0", GetType(), m_buildingGuid, ELogModule.Home);
			return;
		}
		int groupId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)num).groupId;
		if (groupId == 0)
		{
			MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, buildingGroupId == -1", GetType(), m_buildingGuid, ELogModule.Home);
			return;
		}
		TDHomeBuildingGroup data = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(groupId);
		if (data.type == 0)
		{
			MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, buildingGroupId:{2} 没有配置", GetType(), m_buildingGuid, groupId, ELogModule.Home);
			return;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid);
		switch (data.type)
		{
		case 12:
			if (buildData == null)
			{
				MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, homeBuildData == null", GetType(), m_buildingGuid, ELogModule.Home);
			}
			else if (buildData.products == null || Enumerable.Count(buildData.products) == 0 || buildData.products.get_Item(0).specialGuid == 0)
			{
				MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, 没有宠物蛋specialGuid", GetType(), m_buildingGuid, ELogModule.Home);
			}
			else
			{
				LuaShitManager.L_PetStore.DoAction("onClickHatchOutPetEgg", m_buildingGuid, (int)buildData.products.get_Item(0).specialGuid, t3: true);
			}
			break;
		case 16:
			if (buildData?.auto == null)
			{
				MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, homeBuildData?.auto == null", GetType(), m_buildingGuid);
			}
			else
			{
				buildData.auto.Req_GetReward(null);
			}
			break;
		case 24:
			StoreManager.GetStore<HomeStore>().HomeCollectModule.ReqCollectTarget((uint)m_buildingGuid, null);
			break;
		default:
			StoreManager.GetStore<HomeStore>().ProductModule.ReqCollectProduct((uint)m_buildingGuid);
			break;
		}
	}
}
