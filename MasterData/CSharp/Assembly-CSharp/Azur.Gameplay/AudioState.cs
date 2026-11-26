using System;

namespace Azur.Gameplay;

[Serializable]
public class AudioState : IComparable<AudioState>
{
	public string state;

	public int prority;

	public int CompareTo(AudioState other)
	{
		if (this == other)
		{
			return 0;
		}
		if (other == null)
		{
			return 1;
		}
		return prority.CompareTo(other.prority);
	}
}
