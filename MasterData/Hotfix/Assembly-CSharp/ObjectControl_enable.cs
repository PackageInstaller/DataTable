using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class ObjectControl_enable : MonoBehaviour
{
	public int CharacterId;

	private bool _nowEnable;

	private void OnEnable()
	{
		_nowEnable = false;
		if (transform.childCount > 0)
		{
			_nowEnable = transform.GetChild(0).gameObject.activeSelf;
		}
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessageResult>(sig_Combat__CommonUseMessageResult);
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessageResult>(sig_Combat__CommonUseMessageResult);
	}

	private void sig_Combat__CommonUseMessage(int msgType, int msgId, string msgStr)
	{
		if (msgType != 3 || msgId != CharacterId)
		{
			return;
		}
		bool flag = msgStr == "true";
		if (_nowEnable != flag)
		{
			_nowEnable = flag;
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).gameObject.SetActive(flag);
			}
		}
	}

	private void sig_Combat__CommonUseMessageResult(int msgType, int msgId, string msgStr, Action<bool> callback)
	{
		if (msgType == 3 && msgId == CharacterId)
		{
			callback?.Invoke(_nowEnable);
		}
	}
}
