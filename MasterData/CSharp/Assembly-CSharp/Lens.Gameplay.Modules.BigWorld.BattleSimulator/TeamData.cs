using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

[Serializable]
public class TeamData
{
	public List<TeamHeroData> datas = new List<TeamHeroData>(3);
}
