using CriWare;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class VideoPlayerForRender : VideoPlayerBase
{
	protected override CriManaMovieMaterial CreateRawPlayer(Transform root, bool applyTargetAlpha, bool additiveMode)
	{
		GameObject gameObject = new GameObject("_rawVideoPlayer");
		gameObject.transform.SetParent(root);
		gameObject.SetActive(value: false);
		_rawVideoPlayer = gameObject.AddComponent<CriManaMovieController>();
		_rawVideoPlayer.applyTargetAlpha = applyTargetAlpha;
		_rawVideoPlayer.additiveMode = additiveMode;
		gameObject.SetActive(value: true);
		return _rawVideoPlayer;
	}

	public void SetVideoTarget(Renderer render)
	{
		(_rawVideoPlayer as CriManaMovieController).target = render;
		if (render != null)
		{
			_rawVideoPlayer.enabled = true;
		}
	}

	protected override bool CheckVideoTarget()
	{
		CriManaMovieController criManaMovieController = _rawVideoPlayer as CriManaMovieController;
		if (criManaMovieController != null)
		{
			return criManaMovieController.target != null;
		}
		return false;
	}

	public override void OnReset()
	{
		CriManaMovieController criManaMovieController = _rawVideoPlayer as CriManaMovieController;
		if (criManaMovieController != null)
		{
			criManaMovieController.target = null;
		}
		base.OnReset();
	}
}
