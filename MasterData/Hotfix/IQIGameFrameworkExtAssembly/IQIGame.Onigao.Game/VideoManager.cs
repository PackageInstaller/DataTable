using System.Collections.Generic;
using CriWare;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class VideoManager : FrameMonoModule
{
	private Transform m_rootTransform;

	private GameObject m_rootGameObject;

	public const int VideoPlayerPoolCount = 3;

	private readonly Dictionary<int, Stack<VideoPlayerForUI>> _videoPlayerForUIPool = new Dictionary<int, Stack<VideoPlayerForUI>>();

	private readonly Dictionary<int, Stack<VideoPlayerForRender>> _videoPlayerForRenderPool = new Dictionary<int, Stack<VideoPlayerForRender>>();

	private List<VideoPlayerBase> _videoPlayers = new List<VideoPlayerBase>();

	protected override void OnInit()
	{
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
		CriAtom criAtom = Object.FindObjectOfType<CriAtom>();
		if (criAtom != null)
		{
			m_rootGameObject = new GameObject("MovieManager");
			m_rootTransform = m_rootGameObject.transform;
			m_rootTransform.transform.SetParent(criAtom.transform, worldPositionStays: false);
		}
		else
		{
			LogGame.LogError("CriAtom 没有初始化，请检查！");
		}
	}

	protected override void OnShutdown()
	{
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		DisposeAllPlayers();
	}

	private void OnApplicationQuit()
	{
		DisposeAllPlayers();
	}

	private void DisposeAllPlayers()
	{
		for (int i = 0; i < _videoPlayers.Count; i++)
		{
			_videoPlayers.get_Item(i)?.Dispose();
		}
		_videoPlayers.Clear();
		foreach (Stack<VideoPlayerForUI> value in _videoPlayerForUIPool.Values)
		{
			while (value.Count > 0)
			{
				value.Pop()?.Dispose();
			}
		}
		_videoPlayerForUIPool.Clear();
		foreach (Stack<VideoPlayerForRender> value2 in _videoPlayerForRenderPool.Values)
		{
			while (value2.Count > 0)
			{
				value2.Pop()?.Dispose();
			}
		}
		_videoPlayerForRenderPool.Clear();
	}

	protected override void OnEnterGame()
	{
	}

	private void OnUpdate(float deltaTime, float unscaleDeltaTime)
	{
		for (int i = 0; i < _videoPlayers.Count; i++)
		{
			VideoPlayerBase videoPlayerBase = _videoPlayers.get_Item(i);
			videoPlayerBase.OnUpdate(deltaTime);
			if (videoPlayerBase.needReturnPool && videoPlayerBase.IsPlayerEnd)
			{
				ReturnPlayer(videoPlayerBase);
				_videoPlayers.RemoveAt(i);
				i--;
			}
		}
	}

	protected void ReturnPlayer(VideoPlayerBase player)
	{
		player.OnReset();
		player.Dispose();
	}

	public int GetVideoTypeKey(bool isApplyTargetAlpha, bool additiveMode)
	{
		int num = 0;
		if (isApplyTargetAlpha)
		{
			num |= 1;
		}
		if (additiveMode)
		{
			num |= 2;
		}
		return num;
	}

	public VideoPlayerForUI GetVideoPlayerForUI(bool isApplyTargetAlpha = false, bool additiveMode = false)
	{
		int videoTypeKey = GetVideoTypeKey(isApplyTargetAlpha, additiveMode);
		if (!_videoPlayerForUIPool.TryGetValue(videoTypeKey, out var value))
		{
			value = new Stack<VideoPlayerForUI>();
			_videoPlayerForUIPool.Add(videoTypeKey, value);
		}
		VideoPlayerForUI videoPlayerForUI = null;
		videoPlayerForUI = ((value.Count <= 0) ? new VideoPlayerForUI() : value.Pop());
		_videoPlayers.Add(videoPlayerForUI);
		videoPlayerForUI.InitPlayer(m_rootTransform, isApplyTargetAlpha, additiveMode);
		return videoPlayerForUI;
	}

	public VideoPlayerForRender GetVideoPlayerForRender(bool isApplyTargetAlpha = false, bool additiveMode = false)
	{
		int videoTypeKey = GetVideoTypeKey(isApplyTargetAlpha, additiveMode);
		if (!_videoPlayerForRenderPool.TryGetValue(videoTypeKey, out var value))
		{
			value = new Stack<VideoPlayerForRender>();
			_videoPlayerForRenderPool.Add(videoTypeKey, value);
		}
		VideoPlayerForRender videoPlayerForRender = null;
		videoPlayerForRender = ((value.Count <= 0) ? new VideoPlayerForRender() : value.Pop());
		_videoPlayers.Add(videoPlayerForRender);
		videoPlayerForRender.InitPlayer(m_rootTransform, isApplyTargetAlpha, additiveMode);
		return videoPlayerForRender;
	}
}
