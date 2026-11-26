using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeShowPetAction : WorldInteractActionBase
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
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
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
		if (data.groupId == 0)
		{
			MJLog.LogError("{0} OnClickBtn, m_buildingGuid == {1}, buildingGroupId:{2} 没有配置", GetType(), m_buildingGuid, groupId, ELogModule.Home);
			return;
		}
		int type = data.type;
		if (AzurWorld.HomeMgr.CheckBuildingUnlock(type))
		{
			PageShowPetManageOption options = new PageShowPetManageOption
			{
				BuildingGuid = (uint)m_buildingGuid
			};
			UIManager.Open("pageShowPetManage", options);
		}
	}
}
