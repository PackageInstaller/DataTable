using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

public class MusicGameTrackConfig : ScriptableObject
{
	public float duration;

	public float bpm;

	public List<MusicGameNoteConfig> notes = new List<MusicGameNoteConfig>();
}
