using CriWare;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class VideoPlayerForUI : VideoPlayerBase
{
	protected override CriManaMovieMaterial CreateRawPlayer(Transform root, bool applyTargetAlpha, bool additiveMode)
	{
		GameObject gameObject = new GameObject("_rawVideoPlayer");
		gameObject.transform.SetParent(root);
		gameObject.SetActive(value: false);
		_rawVideoPlayer = gameObject.AddComponent<CriManaMovieControllerForUI>();
		_rawVideoPlayer.applyTargetAlpha = applyTargetAlpha;
		_rawVideoPlayer.additiveMode = additiveMode;
		gameObject.SetActive(value: true);
		return _rawVideoPlayer;
	}

	public void SetVideoTarget(Graphic uiGraphic)
	{
		(_rawVideoPlayer as CriManaMovieControllerForUI).target = uiGraphic;
		if (uiGraphic != null)
		{
			_rawVideoPlayer.enabled = true;
		}
	}

	protected override bool CheckVideoTarget()
	{
		CriManaMovieControllerForUI criManaMovieControllerForUI = _rawVideoPlayer as CriManaMovieControllerForUI;
		if (criManaMovieControllerForUI != null)
		{
			return criManaMovieControllerForUI.target != null;
		}
		return false;
	}

	public override void OnReset()
	{
		CriManaMovieControllerForUI criManaMovieControllerForUI = _rawVideoPlayer as CriManaMovieControllerForUI;
		if (criManaMovieControllerForUI != null && criManaMovieControllerForUI.target != null)
		{
			Color color = criManaMovieControllerForUI.target.color;
			color.a = 1f;
			criManaMovieControllerForUI.target.color = color;
			criManaMovieControllerForUI.target = null;
		}
		base.OnReset();
	}
}
