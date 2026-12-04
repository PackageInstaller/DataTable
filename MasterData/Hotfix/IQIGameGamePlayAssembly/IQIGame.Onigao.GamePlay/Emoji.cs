using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExImage))]
public class Emoji : MonoBehaviour
{
	[InspectorName("帧率")]
	public int Frame = 6;

	[InspectorName("播放次数大于1生效，默认一直循环")]
	public int PlayCount;

	[InspectorName("Play On Enable")]
	public bool PlayOnEnable = true;

	public List<Sprite> _emojiSprites = new List<Sprite>();

	private bool _play;

	private int _deltaFrame;

	private int _currentSpriteIndex;

	private int _playedCount;

	private ExImage _image;

	private void Awake()
	{
		_image = GetComponent<ExImage>();
		ResetPlaybackState(PlayOnEnable);
	}

	private void OnEnable()
	{
		ResetPlaybackState(PlayOnEnable);
	}

	public void PlayFromStart()
	{
		ResetPlaybackState(play: true);
	}

	public void StopAtLastFrame()
	{
		EnsureImage();
		_play = false;
		_deltaFrame = 0;
		_playedCount = 0;
		if (_emojiSprites == null || _emojiSprites.Count == 0 || _image == null)
		{
			_currentSpriteIndex = 0;
			return;
		}
		_currentSpriteIndex = _emojiSprites.Count - 1;
		_image.sprite = _emojiSprites.get_Item(_currentSpriteIndex);
	}

	public void ResetToFirstFrame()
	{
		ResetPlaybackState(play: false);
	}

	private void ResetPlaybackState(bool play)
	{
		EnsureImage();
		_deltaFrame = 0;
		_currentSpriteIndex = 0;
		_playedCount = 0;
		_play = play;
		if (_emojiSprites != null && _emojiSprites.Count > 0 && _image != null)
		{
			_image.sprite = _emojiSprites.get_Item(0);
		}
	}

	private void Update()
	{
		if (!_play || _emojiSprites == null || _emojiSprites.Count == 0 || _image == null)
		{
			return;
		}
		_deltaFrame++;
		if (_deltaFrame < Frame)
		{
			return;
		}
		_deltaFrame = 0;
		_currentSpriteIndex++;
		if (_currentSpriteIndex >= _emojiSprites.Count)
		{
			if (PlayCount > 0)
			{
				_playedCount++;
				if (_playedCount >= PlayCount)
				{
					_currentSpriteIndex = _emojiSprites.Count - 1;
					_play = false;
				}
				else
				{
					_currentSpriteIndex = 0;
				}
			}
			else
			{
				_currentSpriteIndex = 0;
			}
		}
		_image.sprite = _emojiSprites.get_Item(_currentSpriteIndex);
	}

	private void EnsureImage()
	{
		if (_image == null)
		{
			_image = GetComponent<ExImage>();
		}
	}
}
