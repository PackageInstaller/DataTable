using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundPrefabData : ScriptableObject
{
	public List<SubSoundPrefabData> dataList = new List<SubSoundPrefabData>();
}
