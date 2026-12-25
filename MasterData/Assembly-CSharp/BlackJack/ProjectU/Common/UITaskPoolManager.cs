using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class UITaskPoolManager : MonoSingleton<UITaskPoolManager>
{
	private const int _0024hzA = 10;

	private const int _0024HzA = 6;

	private const int _0024izA = 2;

	private const int _0024IzA = 10;

	private List<string> _0024jzA = new List<string>();

	private HashSet<string> _0024JzA = new HashSet<string>();

	private HashSet<string> _0024kzA = new HashSet<string>();

	private int _0024KzA = 10;

	private List<string> _0024lzA;

	private List<string> _0024LzA;

	public List<string> RunningAndPausedTaskLst => _0024jzA;

	protected override void Init()
	{
		_0024KzA = 10;
		if (DeviceInfoRatingHelper._0024sob())
		{
			_0024KzA = 6;
		}
		_0024jzA.Clear();
		_0024JzA.Clear();
		_0024kzA.Clear();
	}

	protected override void UnInit()
	{
		_0024jzA.Clear();
		_0024JzA.Clear();
		_0024kzA.Clear();
	}

	public void _0024kQb()
	{
		_0024nQb();
		_0024jzA.Clear();
		_0024kzA.Clear();
		_0024OQb("EnterBattle");
	}

	public void _0024KQb(UITaskBase p1)
	{
		if (p1 == null)
		{
			_0024OQb("error task is null! ");
			return;
		}
		if (string.IsNullOrEmpty(p1.Name))
		{
			_0024OQb("error task name is empty! ");
			return;
		}
		if (_0024jzA.Contains(p1.Name))
		{
			_0024jzA.Remove(p1.Name);
		}
		_0024jzA.Add(p1.Name);
		_0024JzA.Add(p1.Name);
		_0024mQb(p1.Name);
		_0024MQb(p1.Name);
	}

	public void _0024lQb(UITaskBase p1)
	{
		if (p1 != null && !string.IsNullOrEmpty(p1.Name))
		{
			_0024jzA.Remove(p1.Name);
			if (!p1.Name.Equals("MessageBoxUITask") && !p1.Name.Equals("LoadingUITask") && !p1.Name.Equals("QuickEnterUITask") && !p1.Name.Equals("DialogSkipBoxUITask") && !p1.Name.Equals("FunctionDescUITask"))
			{
				_0024kzA.Add(p1.Name);
			}
		}
	}

	public void _0024LQb(bool p1 = false)
	{
		if (_0024LzA == null)
		{
			_0024LzA = new List<string>();
		}
		_0024LzA.Clear();
		for (int i = 0; i < _0024jzA.Count; i++)
		{
			string text = _0024jzA.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(text);
				if (uITaskBase != null && !uITaskBase.IsLayerInStack() && uITaskBase.State != Task.TaskState.Running && uITaskBase.State != Task.TaskState.Init)
				{
					_0024LzA.Add(text);
				}
			}
		}
		for (int j = 0; j < _0024LzA.Count; j++)
		{
			string text2 = _0024LzA.get_Item(j);
			UIManager.Instance.FindUITaskWithName(text2).Stop();
			_0024jzA.Remove(text2);
		}
		_0024kzA.Clear();
		if (p1)
		{
			_0024oQb();
		}
		_0024OQb("TryStopPausedUITask " + p1);
	}

	private void _0024mQb(string p1)
	{
		if (_0024jzA.Count <= _0024KzA)
		{
			return;
		}
		string text = null;
		for (int i = 0; i < _0024jzA.Count - 1; i++)
		{
			string text2 = _0024jzA.get_Item(i);
			if (!string.IsNullOrEmpty(text2))
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(text2);
				if (uITaskBase != null && !uITaskBase.IsLayerInStack() && uITaskBase.State != Task.TaskState.Init && uITaskBase.State != Task.TaskState.Running)
				{
					text = text2;
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(text) && !p1.Equals(text))
		{
			_0024jzA.Remove(text);
			UITaskBase uITaskBase2 = UIManager.Instance.FindUITaskWithName(text);
			if (uITaskBase2 != null)
			{
				_0024OQb("TryStopEarliestTask stop " + text);
				uITaskBase2.Stop();
			}
		}
	}

	private void _0024MQb(string p1)
	{
		if ((_0024kzA.Count > 2 || !_0024kzA.Contains(p1)) && _0024kzA.Count >= 2)
		{
			_0024kzA.Clear();
			_0024oQb();
		}
	}

	private void _0024nQb()
	{
		if (_0024JzA.Count < 10)
		{
			return;
		}
		string currLocalization = GameManager.Instance.StringTableManager.CurrLocalization;
		string text = currLocalization;
		if (_0024lzA == null)
		{
			_0024lzA = GameManager.Instance.StringTableManager.LocalizationList;
		}
		foreach (string item in _0024lzA)
		{
			if (item != currLocalization)
			{
				text = item;
				break;
			}
		}
		GameManager.Instance.StringTableManager.SetLocalization(text);
		GameManager.Instance.StringTableManager.SetLocalization(currLocalization);
		_0024OQb($"TryUnloadLocalization,monobefore{0},monoafter{0},curloc{currLocalization},switchloc{text}");
		_0024JzA.Clear();
	}

	private IEnumerator _0024NQb()
	{
		yield return new WaitForSeconds(0.5f);
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	private void _0024oQb()
	{
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	private void _0024OQb(string p1)
	{
		Debug.Log($"UITaskPoolManager[{p1}]RemainingNum:{_0024jzA.Count}OpenedNum:{_0024JzA.Count}StopedNum:{_0024kzA.Count}isInBattle:{Singleton<BattleManager>.HasInstance}");
	}
}
