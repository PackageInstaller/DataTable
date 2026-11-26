using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeBuildingHarvestAction : WorldInteractActionBase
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
		}
		else if (!(m_baseHomeBuild is HomeCropBuild homeCropBuild))
		{
			MJLog.LogError("{0} OnClickBtn, m_baseHomeBuild is not HomeCropBuild", GetType(), ELogModule.Home);
		}
		else
		{
			homeCropBuild.InvokeHarvest();
		}
	}
}
