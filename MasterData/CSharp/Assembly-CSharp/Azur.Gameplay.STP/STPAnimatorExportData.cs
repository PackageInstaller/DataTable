using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Azur.Gameplay.STP;

public class STPAnimatorExportData : ScriptableObject
{
	public List<STPSpecialIdleGroupData> specialIdleGroupList = new List<STPSpecialIdleGroupData>();

	public SerializedDictionary<string, string> stateTransitionInfo = new SerializedDictionary<string, string>();
}
