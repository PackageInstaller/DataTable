using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class EEPSubActionData
{
	[SerializeReference]
	public List<EEPCommonActionDataBase> actionSequence = new List<EEPCommonActionDataBase>();

	public ICommonActionData PackageSubActionData()
	{
		if (actionSequence.Count == 1)
		{
			return actionSequence.get_Item(0);
		}
		EEPSerialGroupActionData eEPSerialGroupActionData = new EEPSerialGroupActionData();
		eEPSerialGroupActionData.actionList.AddRange(actionSequence);
		return eEPSerialGroupActionData;
	}
}
