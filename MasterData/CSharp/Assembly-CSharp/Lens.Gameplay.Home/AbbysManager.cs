using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Home;

public class AbbysManager : BasePlay<EAbbysEvents>
{
	public void DispatchRotationUpdate()
	{
		Dispatch(EAbbysEvents.RotationUpdate);
	}

	public void DispatchLevelInfoUpdate()
	{
		Dispatch(EAbbysEvents.LevelInfoUpdate);
	}

	public void DispatchEditTeam(int mode, int teamIndex, int slotIndex, moduleAbbysLevelTeam module)
	{
		Dispatch(EAbbysEvents.AbbysEditTeam, VarList.Get() < mode < teamIndex < slotIndex < module);
	}

	public void DispatchSelectBuff(int buffId, int teamIndex)
	{
		Dispatch(EAbbysEvents.AbbysEditSelectBuff, VarList.Get() < buffId < teamIndex);
	}

	public void DispatchSelectPresetTeam(int teamIndex, List<TeamSlotData> slotDatas)
	{
		Dispatch(EAbbysEvents.AbbysSelectPresetTeam, VarList.Get() < teamIndex < slotDatas);
	}

	public void DispatchSlotUIChange()
	{
		Dispatch(EAbbysEvents.AbbysSoltUIChange);
	}

	public void DispatchRefreshPrestTeamState(int teamIndex)
	{
		Dispatch(EAbbysEvents.AbbysRefreshPrestTeamState, VarList.Get() < teamIndex);
	}
}
