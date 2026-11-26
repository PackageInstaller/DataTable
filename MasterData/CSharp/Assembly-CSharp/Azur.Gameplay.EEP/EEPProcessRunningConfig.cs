using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPProcessRunningConfig : ScriptableObject
{
	[SerializeReference]
	public List<EEPProcessConfigBase> processConfigList = new List<EEPProcessConfigBase>();
}
