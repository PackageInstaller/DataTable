using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPSerialGroupActionData : EEPEntityGroupableActionData
{
	[SerializeReference]
	public List<EEPCommonActionDataBase> actionList = new List<EEPCommonActionDataBase>();
}
