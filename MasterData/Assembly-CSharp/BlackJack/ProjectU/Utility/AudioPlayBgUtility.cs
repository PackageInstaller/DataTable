using System.Collections.Generic;

namespace BlackJack.ProjectU.Utility;

public static class AudioPlayBgUtility
{
	private static List<string> m_bgMusic = new List<string>();

	public static void Clear()
	{
		m_bgMusic.Clear();
	}

	public static void PlayBackGroundMusic(string p1)
	{
		AudioPlayUtility.PlayBackGroundMusic(p1);
		if (!m_bgMusic.Contains(p1))
		{
			m_bgMusic.Add(p1);
			return;
		}
		m_bgMusic.Remove(p1);
		m_bgMusic.Add(p1);
	}

	public static void PopBgMusic()
	{
		if (m_bgMusic.Count != 0)
		{
			m_bgMusic.RemoveAt(m_bgMusic.Count - 1);
			if (m_bgMusic.Count > 0)
			{
				AudioPlayUtility.PlayBackGroundMusic(m_bgMusic.get_Item(m_bgMusic.Count - 1));
			}
		}
	}

	public static void ResumeBackGround()
	{
		if (m_bgMusic.Count != 0)
		{
			AudioPlayUtility.PlayBackGroundMusic(m_bgMusic.get_Item(m_bgMusic.Count - 1));
		}
	}
}
