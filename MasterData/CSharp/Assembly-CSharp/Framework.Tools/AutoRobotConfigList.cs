using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools;

[CreateAssetMenu(fileName = "AutoRobotConfigList", menuName = "AutoSampler/AutoRobotConfigList", order = 1001)]
public class AutoRobotConfigList : ScriptableObject
{
	public List<AutoRobotConfig> configs = new List<AutoRobotConfig>();
}
