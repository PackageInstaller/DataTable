using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay;

[CreateAssetMenu(fileName = "AudioConfig", menuName = "Config/Audio")]
public class AudioConfig : ScriptableObject
{
	public List<AudioStateGroup> groups;
}
