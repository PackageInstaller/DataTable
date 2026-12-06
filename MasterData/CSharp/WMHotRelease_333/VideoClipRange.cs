using System;
using UnityEngine.Video;

public class VideoClipRange : HotBehaviour
{
	public int beginFrame;

	public int endFrame;

	private VideoPlayer _player;

	private void Start()
	{
		_player = GetComponent<VideoPlayer>();
		if (_player == null)
		{
			throw new Exception("not find VideoPlayer");
		}
		_player.frame = beginFrame;
	}

	public override void Update()
	{
		if (_player.frame >= endFrame)
		{
			_player.Stop();
			_player.Play();
		}
	}
}
