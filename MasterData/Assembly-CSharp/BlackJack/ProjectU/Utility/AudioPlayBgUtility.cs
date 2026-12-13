using System.Collections.Generic;

namespace BlackJack.ProjectU.Utility;

public static class AudioPlayBgUtility
{
	private static List<string> m_bgMusic = new List<string>();

	public static void Clear()
	{
		m_bgMusic.Clear();
	}

	public static void PlayBackGroundMusic(string _1)
	{
		AudioPlayUtility.PlayBackGroundMusic(_1);
		if (!m_bgMusic.Contains(_1))
		{
			m_bgMusic.Add(_1);
			return;
		}
		m_bgMusic.Remove(_1);
		m_bgMusic.Add(_1);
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
