using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CriManaMovieControllerPathHelper : MonoBehaviour
{
	private CriManaMovieMaterial _0024pzA;

	private void Awake()
	{
		_0024pzA = GetComponent<CriManaMovieMaterial>();
		CommonUtility.ConfigureVideoPlayback(_0024pzA);
		if (_0024pzA != null && !string.IsNullOrEmpty(_0024pzA.moviePath))
		{
			string videoFilePath = CommonUtility.GetVideoFilePath(_0024pzA.moviePath);
			Debug.LogWarning("CriManaMovieControllerPathHelper.SetVideoPath:" + videoFilePath);
			_0024pzA.moviePath = videoFilePath;
			if (_0024pzA.player != null)
			{
				_0024pzA.player.SetFile(null, videoFilePath);
			}
		}
	}
}
