using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CriManaMovieControllerPathHelper : MonoBehaviour
{
	private CriManaMovieMaterial _0024RYA;

	private void Awake()
	{
		_0024RYA = GetComponent<CriManaMovieMaterial>();
		CommonUtility.ConfigureVideoPlayback(_0024RYA);
		if (_0024RYA != null && !string.IsNullOrEmpty(_0024RYA.moviePath))
		{
			string videoFilePath = CommonUtility.GetVideoFilePath(_0024RYA.moviePath);
			Debug.LogWarning("CriManaMovieControllerPathHelper.SetVideoPath:" + videoFilePath);
			_0024RYA.moviePath = videoFilePath;
			if (_0024RYA.player != null)
			{
				_0024RYA.player.SetFile(null, videoFilePath);
			}
		}
	}
}
