using RenderHeads.Media.AVProVideo;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class MoviePlayController : MonoBehaviour
{
	[SerializeField]
	private MediaPlayer m_Player;

	public MediaPlayer Player
	{
		get
		{
			return m_Player;
		}
		set
		{
			m_Player = value;
		}
	}

	public void PlayMovieByPath(string path, bool loop)
	{
		if (m_Player != null)
		{
			m_Player.Loop = loop;
			m_Player.OpenMedia(MediaPathType.AbsolutePathOrURL, path);
		}
	}

	public void Stop()
	{
		if (m_Player != null)
		{
			m_Player.Stop();
		}
	}

	public void Pause()
	{
		if (m_Player != null)
		{
			m_Player.Pause();
		}
	}

	public void Resume()
	{
		if (m_Player != null)
		{
			m_Player.Play();
		}
	}

	public void Rewind(bool pause)
	{
		if (m_Player != null)
		{
			m_Player.Rewind(pause);
		}
	}
}
