using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.EEP;

public interface IEEPFindEntity
{
	bool GetEntity(WorldConst.EEEPEntityGroup enemyGroup, ref List<int> entityIDList);
}
