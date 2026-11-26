using System.Collections.Generic;
using AK.Wwise;

namespace Azur.Gameplay.World.AreaTrigger;

public class SoundRefCounter : IAreaTriggerRefCounter
{
	private readonly struct TriggerSource(int worldMapId, int triggerEntityId)
	{
		public readonly int WorldMapId = worldMapId;

		public readonly int TriggerEntityId = triggerEntityId;
	}

	private class PlayEntry
	{
		public string StopEventStr;

		public readonly HashSet<TriggerSource> Sources = new HashSet<TriggerSource>();
	}

	private readonly Dictionary<string, PlayEntry> m_playingMap = new Dictionary<string, PlayEntry>();

	public void HandleRef(int worldMapId, int triggerEntityId, int targetEntityId, object context = null)
	{
		if (!(context is SoundRefContext soundRefContext))
		{
			return;
		}
		TriggerSource item = new TriggerSource(worldMapId, triggerEntityId);
		if (!string.IsNullOrEmpty(soundRefContext.RepelEventStr) && m_playingMap.TryGetValue(soundRefContext.RepelEventStr, out var value))
		{
			if (!string.IsNullOrEmpty(soundRefContext.EventStr) && string.IsNullOrEmpty(value.StopEventStr))
			{
				value.StopEventStr = soundRefContext.EventStr;
			}
			value.Sources.Remove(item);
			if (value.Sources.Count == 0)
			{
				if (!string.IsNullOrEmpty(value.StopEventStr))
				{
					AudioManager.Play(value.StopEventStr);
				}
				m_playingMap.Remove(soundRefContext.RepelEventStr);
			}
		}
		else if (!string.IsNullOrEmpty(soundRefContext.EventStr))
		{
			if (!m_playingMap.TryGetValue(soundRefContext.EventStr, out var value2))
			{
				value2 = new PlayEntry
				{
					StopEventStr = soundRefContext.RepelEventStr
				};
				m_playingMap.set_Item(soundRefContext.EventStr, value2);
				AudioManager.Play(soundRefContext.EventStr);
			}
			value2.Sources.Add(item);
		}
	}

	public void OnExitMap(int worldMapId)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, PlayEntry> item in m_playingMap)
		{
			PlayEntry value = item.Value;
			value.Sources.RemoveWhere((TriggerSource s) => s.WorldMapId == worldMapId);
			if (value.Sources.Count == 0)
			{
				if (!string.IsNullOrEmpty(value.StopEventStr))
				{
					AudioManager.Play(value.StopEventStr);
				}
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			m_playingMap.Remove(item2);
		}
	}

	public void Clear()
	{
		m_playingMap.Clear();
	}
}
