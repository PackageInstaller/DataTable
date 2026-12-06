using System;
using System.Collections.Generic;

public class GameTimer : IDisposable
{
	private static readonly string[] _TIME_NAME = new string[9] { "GateConnectInfo", "MasterPlayer", "UI_LevelResult", "FriendManager", "MailManager", "SurvivalMainMgr", "SETTING", "UISceneMgr_gacha", "UIComponent_sign" };

	public static readonly string TIMER_GATE = _TIME_NAME[0];

	public static readonly string TIMER_STAMINIA = _TIME_NAME[1];

	public static readonly string TIMER_LEVEL_RESULT = _TIME_NAME[2];

	public static readonly string TIMER_FRIEND = _TIME_NAME[3];

	public static readonly string TIMER_MAIL = _TIME_NAME[4];

	public static readonly string TIMER_SURVIVAL = _TIME_NAME[5];

	public static readonly string TIMER_SETTING = _TIME_NAME[6];

	public static readonly string TIMER_GACHA = _TIME_NAME[7];

	public static readonly string TIMER_SIGN = _TIME_NAME[8];

	private static List<GameTimer> _defaultTimerPool = new List<GameTimer>();

	private static bool _outerUpdate;

	private static Dictionary<string, List<GameTimer>> _namedTimerPool = new Dictionary<string, List<GameTimer>>();

	private static Dictionary<string, GameTimer> _onceTimerPool = new Dictionary<string, GameTimer>();

	private static List<string> _listOnceTimerPoolKey = new List<string>();

	private static List<GameTimer> _listOnceTimerPoolValue = new List<GameTimer>();

	private static List<string> _listClearOnce = new List<string>();

	private float _setTime;

	private float _time;

	private Action<float, float> _updateAction;

	private Action _finishAction;

	private static List<string> _listName = new List<string>();

	private static List<GameTimer> _listDeleteTemp = new List<GameTimer>();

	public static void Create(float time, Action<float, float> updateAction, Action finishAction)
	{
		if (time <= 0f)
		{
			finishAction?.Invoke();
		}
		else
		{
			_defaultTimerPool.Add(new GameTimer(time, updateAction, finishAction));
		}
	}

	public static void Create(string name, float time, Action<float, float> updateAction, Action finishAction)
	{
		if (time <= 0f)
		{
			finishAction?.Invoke();
			return;
		}
		if (!_namedTimerPool.TryGetValue(name, out var value))
		{
			value = new List<GameTimer>();
			_namedTimerPool.set_Item(name, value);
		}
		value.Add(new GameTimer(time, updateAction, finishAction));
	}

	public static void CreateOnce(string name, float time, Action<float, float> updateAction, Action finishAction)
	{
		if (time <= 0f)
		{
			finishAction?.Invoke();
			return;
		}
		if (_listClearOnce.Contains(name))
		{
			_listClearOnce.Remove(name);
		}
		if (_onceTimerPool.ContainsKey(name))
		{
			_onceTimerPool.get_Item(name).Refresh(time, updateAction, finishAction);
		}
		else
		{
			_onceTimerPool.Add(name, new GameTimer(time, updateAction, finishAction));
		}
	}

	public static Action<float> EnterOuterUpdate()
	{
		_outerUpdate = true;
		return UpdateDefault;
	}

	public static void ExitOuterUpdate()
	{
		_outerUpdate = false;
	}

	public static void Update(float deltaTime)
	{
		if (!_outerUpdate)
		{
			UpdateDefault(deltaTime);
		}
		_listName.Clear();
		foreach (KeyValuePair<string, List<GameTimer>> item2 in _namedTimerPool)
		{
			_listName.Add(item2.Key);
		}
		for (int i = 0; i < _listName.Count; i++)
		{
			if (string.IsNullOrEmpty(_listName.get_Item(i)) || !_namedTimerPool.ContainsKey(_listName.get_Item(i)))
			{
				continue;
			}
			List<GameTimer> list = _namedTimerPool.get_Item(_listName.get_Item(i));
			if (list == null)
			{
				continue;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				GameTimer gameTimer = list.get_Item(num);
				gameTimer.Tick(deltaTime);
				if (gameTimer.IsFinished())
				{
					list.RemoveAt(num);
				}
			}
		}
		_listOnceTimerPoolKey.Clear();
		_listOnceTimerPoolValue.Clear();
		foreach (KeyValuePair<string, GameTimer> item3 in _onceTimerPool)
		{
			_listOnceTimerPoolKey.Add(item3.Key);
			_listOnceTimerPoolValue.Add(item3.Value);
		}
		for (int j = 0; j < _listOnceTimerPoolKey.Count; j++)
		{
			string item = _listOnceTimerPoolKey.get_Item(j);
			if (!_listClearOnce.Contains(item))
			{
				GameTimer gameTimer2 = _listOnceTimerPoolValue.get_Item(j);
				gameTimer2.Tick(deltaTime);
				if (gameTimer2.IsFinished() && !_listClearOnce.Contains(item))
				{
					_listClearOnce.Add(item);
				}
			}
		}
		_listOnceTimerPoolKey.Clear();
		_listOnceTimerPoolValue.Clear();
		for (int k = 0; k < _listClearOnce.Count; k++)
		{
			string key = _listClearOnce.get_Item(k);
			if (_onceTimerPool.ContainsKey(key))
			{
				_onceTimerPool.get_Item(key).Dispose();
				_onceTimerPool.Remove(key);
			}
		}
		_listClearOnce.Clear();
	}

	public static void Clear(bool ignoreAction)
	{
		for (int num = _defaultTimerPool.Count - 1; num >= 0; num--)
		{
			GameTimer gameTimer = _defaultTimerPool.get_Item(num);
			if (!ignoreAction)
			{
				try
				{
					gameTimer._finishAction?.Invoke();
				}
				catch (Exception)
				{
					gameTimer._finishAction = null;
				}
			}
		}
		_defaultTimerPool.Clear();
	}

	public static void Clear(string name, bool ignoreAction)
	{
		if (!_namedTimerPool.TryGetValue(name, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			GameTimer gameTimer = value.get_Item(num);
			if (!ignoreAction)
			{
				try
				{
					gameTimer._finishAction?.Invoke();
				}
				catch (Exception)
				{
					gameTimer._finishAction = null;
				}
			}
		}
		_namedTimerPool.Remove(name);
	}

	public static void ClearOnce(string name, bool ignoreAction)
	{
		if (_listClearOnce.Contains(name))
		{
			return;
		}
		if (_onceTimerPool.TryGetValue(name, out var value) && !ignoreAction)
		{
			try
			{
				value._finishAction?.Invoke();
			}
			catch (Exception)
			{
				value._finishAction = null;
			}
		}
		_listClearOnce.Add(name);
	}

	public static void ClearAllNameTimer()
	{
		for (int i = 0; i < _TIME_NAME.Length; i++)
		{
			Clear(_TIME_NAME[i], ignoreAction: true);
		}
	}

	public void Refresh(float time, Action<float, float> updateAction, Action finishAction)
	{
		_setTime = time;
		_updateAction = updateAction;
		_finishAction = finishAction;
		_time = 0f;
	}

	public void Dispose()
	{
	}

	private static void UpdateDefault(float deltaTime)
	{
		_listDeleteTemp.Clear();
		for (int i = 0; i < _defaultTimerPool.Count; i++)
		{
			GameTimer gameTimer = _defaultTimerPool.get_Item(i);
			gameTimer.Tick(deltaTime);
			if (gameTimer.IsFinished())
			{
				_listDeleteTemp.Add(gameTimer);
			}
		}
		for (int j = 0; j < _listDeleteTemp.Count; j++)
		{
			_defaultTimerPool.Remove(_listDeleteTemp.get_Item(j));
		}
	}

	private GameTimer(float time, Action<float, float> updateAction, Action finishAction)
	{
		_setTime = time;
		_updateAction = updateAction;
		_finishAction = finishAction;
	}

	private bool IsFinished()
	{
		return _time >= _setTime;
	}

	private void Tick(float deltaTime)
	{
		_time += deltaTime;
		if (IsFinished())
		{
			try
			{
				_finishAction?.Invoke();
				return;
			}
			catch (Exception)
			{
				_finishAction = null;
				return;
			}
		}
		try
		{
			_updateAction?.Invoke(_time, deltaTime);
		}
		catch (Exception)
		{
			_updateAction = null;
		}
	}
}
