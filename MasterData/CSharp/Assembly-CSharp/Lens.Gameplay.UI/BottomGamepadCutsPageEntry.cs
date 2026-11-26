using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutsPageEntry
{
	[FormerlySerializedAs("pageName")]
	public string prefabKey;

	public string prefabPath;

	public bool initNoShow;

	public bool isNoListenControlChange;

	public List<BottomGamepadCutsGroupEntry> groups;

	public string aliasTo;
}
