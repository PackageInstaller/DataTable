using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CriManaMovieControllerPathHelper : MonoBehaviour
{
	private CriManaMovieMaterial _0024AxA;

	private void Awake()
	{
		_0024AxA = GetComponent<CriManaMovieMaterial>();
		CommonUtility.ConfigureVideoPlayback(_0024AxA);
		if (_0024AxA != null && !string.IsNullOrEmpty(_0024AxA.moviePath))
		{
			string videoFilePath = CommonUtility.GetVideoFilePath(_0024AxA.moviePath);
			Debug.LogWarning("CriManaMovieControllerPathHelper.SetVideoPath:" + videoFilePath);
			_0024AxA.moviePath = videoFilePath;
			if (_0024AxA.player != null)
			{
				_0024AxA.player.SetFile(null, videoFilePath);
			}
		}
	}
}
