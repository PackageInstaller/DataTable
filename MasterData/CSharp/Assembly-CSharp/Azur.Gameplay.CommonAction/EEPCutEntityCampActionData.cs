using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPCutEntityCampActionData : EEPEntityGroupActionData
{
	[Tooltip("阵营CampType")]
	public ECampType campType;
}
