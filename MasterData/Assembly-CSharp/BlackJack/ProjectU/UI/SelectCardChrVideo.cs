using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using CriMana;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardChrVideo : UIControllerBase
{
	[AutoBind("./VideoImage", AutoBindAttribute.InitState.NotInit, false)]
	public CriManaMovieControllerForUI m_video;

	public void PlayVideo(string _1)
	{
		if (!(m_video == null))
		{
			string videoFilePath = CommonUtility.GetVideoFilePath(_1);
			Debug.LogWarning("SetVideoFile:" + videoFilePath);
			CommonUtility.ConfigureVideoPlayback(m_video);
			m_video.player.SetFile(null, videoFilePath);
			m_video.Play();
		}
	}

	private static void LogString(string _1)
	{
		Debug.LogWarning(_1);
	}

	public void StopVideo()
	{
		if (m_video != null && m_video.player.status != Player.Status.Stop)
		{
			m_video.Stop();
		}
	}
}
