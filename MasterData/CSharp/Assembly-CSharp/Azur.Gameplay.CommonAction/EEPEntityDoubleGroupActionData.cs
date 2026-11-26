using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public abstract class EEPEntityDoubleGroupActionData : EEPEntityGroupActionData
{
	public WorldConst.EEEPEntityGroup sndEntityGroup = WorldConst.EEEPEntityGroup.Group2;

	public EEPGroupMatchMode matchMode;
}
