using System.Collections.Generic;

namespace Azur.Gameplay.World.WorldInteract;

public sealed class FoundVoiceOnceManager
{
	private static class Holder
	{
		internal static readonly FoundVoiceOnceManager Instance = new FoundVoiceOnceManager();
	}

	private HashSet<int> m_PlayedItem = new HashSet<int>();

	public static FoundVoiceOnceManager Instance => Holder.Instance;

	private FoundVoiceOnceManager()
	{
	}

	public bool IsPlayed(int spawnerID)
	{
		return m_PlayedItem.Contains(spawnerID);
	}

	public void AddPlayed(int spawnerID)
	{
		m_PlayedItem.Add(spawnerID);
	}

	public void ClearAllPlayed()
	{
		m_PlayedItem.Clear();
	}
}
