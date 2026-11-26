using System;
using Cysharp.Text;

namespace Azur.Gameplay.MusicGame;

[Serializable]
public struct MusicGameNoteConfig
{
	public int uIndex;

	public EMusicGameNoteType noteType;

	public float time;

	public float duration;

	public bool IsLongNote => duration > 0f;

	public MusicGameNoteConfig(EMusicGameNoteType noteType, float time, float duration = 0f)
	{
		uIndex = 0;
		this.noteType = noteType;
		this.time = time;
		this.duration = duration;
	}

	public void SetUIndex(int index)
	{
		uIndex = index;
	}

	public override string ToString()
	{
		return ZString.Format("Note: UIndex: {0}, Type: {1}, Duration: {2}", uIndex, noteType, duration);
	}

	public readonly string GetName()
	{
		return ZString.Format("Note{2}_{0}_{1}", noteType, uIndex, (duration > 0f) ? "Long" : "Single");
	}
}
