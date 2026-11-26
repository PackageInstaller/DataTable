using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class PresetTeam
{
	public List<TeamSlotData> slotDatas;

	public int index;

	public string teamName;

	public bool IsTeamEmpty()
	{
		if (slotDatas == null)
		{
			return true;
		}
		if (slotDatas.Count == 0)
		{
			return true;
		}
		foreach (TeamSlotData slotData in slotDatas)
		{
			if (slotData.petGuid != 0L || slotData.heroGuid != 0L)
			{
				return false;
			}
		}
		return true;
	}
}
