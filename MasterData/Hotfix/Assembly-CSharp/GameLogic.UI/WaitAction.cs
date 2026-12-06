using System;
using Framework.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class WaitAction
{
	private Action _action;

	private string _key = string.Empty;

	private float _timer;

	public WaitActionStatus Status { get; private set; }

	public WaitActionSort Priority { get; private set; }

	public string Key => _key;

	public WaitAction(string key, WaitActionSort priority, Action action)
	{
		Status = WaitActionStatus.Idle;
		Priority = priority;
		_key = key;
		_action = action;
	}

	public bool CheckPop()
	{
		bool result = false;
		UIBase topUI = MonoSingleton<UIMgr>.Get().GetTopUI(UIType.Window);
		if (topUI == null || topUI.PrefabName == Name_UI.UI_DungeonEntrance)
		{
			result = true;
		}
		return result;
	}

	public void Excute()
	{
		Status = WaitActionStatus.Dealing;
		_timer = Time.time;
		_action?.Invoke();
		if (string.IsNullOrEmpty(_key))
		{
			Finish(_key, force: true);
		}
	}

	public void CheckSuccess()
	{
		if (_timer > 0f && Time.time - _timer > 2f)
		{
			_timer = 0f;
			if (!MonoSingleton<UIMgr>.Valid() || !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(_key))
			{
				Finish(_key, force: true);
			}
		}
	}

	public void Finish(string key, bool force = false)
	{
		if (!(_key != key) || force)
		{
			Status = WaitActionStatus.Finish;
			_key = string.Empty;
			_action = null;
			_timer = 0f;
		}
	}
}
