using System.Collections.Generic;
using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class AbbysInsideSingleSettleOption : UIOptions
{
	public int m_Dungeon_CurLevelTime;

	public int m_Dungeon_AllLevelTime;

	public List<AbyssHeroUnitHP> m_list_heros;

	public int m_starNum;

	public override void OnReset()
	{
		base.OnReset();
		m_Dungeon_CurLevelTime = 0;
		m_Dungeon_AllLevelTime = 0;
		m_starNum = 0;
		m_list_heros = null;
	}
}
