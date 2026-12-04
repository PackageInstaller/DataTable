using System.Diagnostics;
using CriWare;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(CriManaMovieController))]
public class CriMovieAutoPlayer : MonoBehaviour
{
	[Header("视频路径，/Vidies/之后的路径，不带后缀名。")]
	public string moviePath;

	[Header("循环设置")]
	public bool loop = true;

	private CriManaMovieController _movieController;

	private string _finalPath;

	private string _playedPath;

	private bool _isVisible;

	private bool _prepared;

	private void Awake()
	{
		_movieController = GetComponent<CriManaMovieController>();
	}

	private void Start()
	{
		Play();
		if (!_isVisible)
		{
			PauseVideo();
		}
	}

	private void Play()
	{
		_finalPath = FrameworkPath.GetVideoFilePath(moviePath);
		if (_movieController == null || string.IsNullOrEmpty(_finalPath))
		{
			LogGame.LogError("场景视频播放器播放错误，找不到movieController，或找不到路径。配置的路径：" + moviePath + "。");
			return;
		}
		_playedPath = moviePath;
		_movieController.player.Loop(loop);
		_movieController.player.SetFile(null, _finalPath);
		_movieController.player.Start();
		_prepared = true;
	}

	[Conditional("UNITY_EDITOR")]
	private void Log(string statusInfo)
	{
	}

	private void OnBecameVisible()
	{
		if (!_isVisible)
		{
			_isVisible = true;
			if (_prepared)
			{
				ResumeVideo();
			}
		}
	}

	private void OnBecameInvisible()
	{
		if (_isVisible)
		{
			_isVisible = false;
			if (_prepared)
			{
				PauseVideo();
			}
		}
	}

	private void ResumeVideo()
	{
		_movieController.player.Pause(sw: false);
	}

	private void PauseVideo()
	{
		_movieController.player.Pause(sw: true);
	}
}
