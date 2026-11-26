using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.ActWait;

public class ActWaitPlayPetCatchStart : ActWaitBase
{
	private bool m_IsComplate;

	public override void OnCreate()
	{
		AzurWorld.PetCatchManagerMgr.SetFractalPetCatch(value: true);
		if (PetCatchManager.UseRealTimePetCatch)
		{
			AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnRealtimePetCatchEnter, OnPetCatchShow);
		}
		else
		{
			AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchStart, OnPetCatchShow);
		}
	}

	private void OnPetCatchShow(EActWait id, VarList args)
	{
		m_IsComplate = true;
		if (!PetCatchManager.UseRealTimePetCatch)
		{
			AzurWorld.PetCatchManagerMgr.TriggerHeroCatchChange(EPetCatchEventType.Catch_PauseCatch);
		}
	}

	public override void OnClear()
	{
	}

	public override void OnDestroy()
	{
		m_IsComplate = false;
		if (PetCatchManager.UseRealTimePetCatch)
		{
			AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnRealtimePetCatchEnter, OnPetCatchShow);
		}
		else
		{
			AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnPetCatchStart, OnPetCatchShow);
		}
	}

	public override bool IsComplete()
	{
		return m_IsComplate;
	}
}
