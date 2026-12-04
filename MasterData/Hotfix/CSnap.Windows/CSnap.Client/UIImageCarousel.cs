using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIImageCarousel : MonoBehaviour
{
	public List<int> ImageIdList = new List<int>();

	public float Interval = 1f;

	public Image ImageComponent;

	public RawImage RawImageComponent;

	public bool StopDoReset = true;

	private uint _timerId;

	private int _currentId;

	public void SetIconList(List<int> newIdList)
	{
		if (newIdList != null)
		{
			ImageIdList = newIdList;
		}
	}

	public void InitAndPlay()
	{
		if ((object)ImageComponent == null)
		{
			ImageComponent = GetComponent<Image>();
		}
		if ((object)RawImageComponent == null)
		{
			RawImageComponent = GetComponent<RawImage>();
		}
		_currentId = 0;
		StartPlaying();
	}

	public void StartPlaying()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(PlayImages, 0f, -1, Interval);
	}

	public void StopPlaying()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
		}
		_timerId = 0u;
		if (!StopDoReset)
		{
			return;
		}
		if (ImageIdList.Count > 0)
		{
			if (ImageComponent != null)
			{
				UIUtils.SetImageAsync(ImageIdList.get_Item(0), ImageComponent);
			}
			if (RawImageComponent != null)
			{
				UIUtils.SetImageAsync(ImageIdList.get_Item(0), RawImageComponent);
			}
		}
		_currentId = 0;
	}

	private void PlayImages()
	{
		if (ImageIdList.Count <= _currentId)
		{
			_currentId = 0;
		}
		if (ImageComponent != null)
		{
			UIUtils.SetImageAsync(ImageIdList.get_Item(_currentId), ImageComponent);
		}
		if (RawImageComponent != null)
		{
			UIUtils.SetImageAsync(ImageIdList.get_Item(_currentId), RawImageComponent);
		}
		_currentId++;
	}
}
