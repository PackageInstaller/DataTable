using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class ActiveDoor : WorldUnit
{
	public override string ClassName => "ActiveDoor";

	protected override void OnCreate(VarList varList = null)
	{
		base.OnCreate(varList);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitCreate, OnWorldUnitCreate);
		AzurWorld.WorldMapMgr.GetWorldMapUnit<RebornDoor>(m_CreateDataCache.expandId)?.SetStateComplete(complete: true);
	}

	protected override void OnDispose(VarList varList = null)
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitCreate, OnWorldUnitCreate);
		if (m_CreateDataCache != null)
		{
			AzurWorld.WorldMapMgr.GetWorldMapUnit<RebornDoor>(m_CreateDataCache.expandId)?.SetStateComplete(complete: false);
		}
		base.OnDispose(varList);
	}

	public override void GenAOIObjectData()
	{
	}

	private void OnWorldUnitCreate(EWorldObjectEvent eWorldObjectEvent, VarList varlist)
	{
		int num = varlist.GetInt(1);
		if (varlist.GetBool(2) && num == m_CreateDataCache.expandId)
		{
			AzurWorld.WorldMapMgr.GetWorldMapUnit<RebornDoor>(num)?.SetStateComplete(complete: true);
		}
	}
}
