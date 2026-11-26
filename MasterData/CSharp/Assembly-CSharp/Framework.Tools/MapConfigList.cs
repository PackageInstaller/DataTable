using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools;

[CreateAssetMenu(fileName = "MapConfigList", menuName = "AutoSampler/MapConfigList", order = 1001)]
public class MapConfigList : ScriptableObject
{
	public List<MapConfigData> configs = new List<MapConfigData>();

	public MapLimitConfig PCLimit;

	public MapLimitConfig MobileLimit;
}
