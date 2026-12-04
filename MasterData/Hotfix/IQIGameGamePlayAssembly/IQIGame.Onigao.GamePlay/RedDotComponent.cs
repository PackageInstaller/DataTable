using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class RedDotComponent : MonoBehaviour
{
	[SerializeField]
	private int redDotId;

	[SerializeField]
	private ExImage exImage;

	private bool _isListening;

	public RedDotTreeKey redDotTreeKey => new RedDotTreeKey(redDotId);

	private void OnDestroy()
	{
		if (_isListening)
		{
			_isListening = false;
			MsgDispatcher.RemoveListener<RedDotTreeKey, int>(MsgEventType.RedDotValueChange, OnRedDotChanged);
			MsgDispatcher.RemoveListener(MsgEventType.RedDotReset, OnRedDotReset);
		}
	}

	private void Awake()
	{
		MsgDispatcher.AddListener<RedDotTreeKey, int>(MsgEventType.RedDotValueChange, OnRedDotChanged);
		MsgDispatcher.AddListener(MsgEventType.RedDotReset, OnRedDotReset);
		_isListening = true;
		int redDotValue = Singleton<RedDotManager>.Instance.GetRedDotValue(redDotId, 0L);
		GetExImage().enabled = redDotValue > 0;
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

	public void RefrehID(RedDotId id)
	{
		redDotId = (int)id;
		int redDotValue = Singleton<RedDotManager>.Instance.GetRedDotValue(redDotId, 0L);
		GetExImage().enabled = redDotValue > 0;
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
}
