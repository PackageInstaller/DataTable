using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class DynamicRedDotComponent : MonoBehaviour
{
	private int redDotId;

	private long dynamicId;

	private bool _isListening;

	[SerializeField]
	private ExImage exImage;

	public RedDotTreeKey redDotTreeKey => new RedDotTreeKey(redDotId, dynamicId);

	private void Awake()
	{
		MsgDispatcher.AddListener<RedDotTreeKey, int>(MsgEventType.RedDotValueChange, OnRedDotChanged);
		MsgDispatcher.AddListener(MsgEventType.RedDotReset, OnRedDotReset);
		_isListening = true;
		if (redDotId != 0 && dynamicId != 0L)
		{
			RefreshValue();
		}
	}

	private void OnDestroy()
	{
		if (_isListening)
		{
			_isListening = false;
			MsgDispatcher.RemoveListener<RedDotTreeKey, int>(MsgEventType.RedDotValueChange, OnRedDotChanged);
			MsgDispatcher.RemoveListener(MsgEventType.RedDotReset, OnRedDotReset);
		}
	}

	private ExImage GetExImage()
	{
		if (exImage == null)
		{
			exImage = GetComponentInChildren<ExImage>();
			LogGame.LogError(transform.GetFullPath() + " reddot eximage not bind");
		}
		return exImage;
	}

	private void OnRedDotReset()
	{
		OnRedDotChanged(redDotTreeKey, 0);
	}

	public void OnRedDotChanged(RedDotTreeKey key, int value)
	{
		if (!_isListening || key != redDotTreeKey)
		{
			return;
		}
		try
		{
			GetExImage().enabled = value > 0;
		}
		catch (Exception)
		{
		}
	}

	public void RemoveSelf()
	{
		dynamicId = 0L;
		redDotId = 0;
		GetExImage().enabled = false;
	}

	public void Refresh(RedDotId redDotId, long dynamicId)
	{
		if (dynamicId == 0L)
		{
			Debug.LogError("RedDotDynamicComponent Refresh dynamicId error");
			return;
		}
		this.redDotId = (int)redDotId;
		this.dynamicId = dynamicId;
		RefreshValue();
	}

	private void RefreshValue()
	{
		int redDotValue = Singleton<RedDotManager>.Instance.GetRedDotValue(redDotId, dynamicId);
		GetExImage().enabled = redDotValue > 0;
	}
}
