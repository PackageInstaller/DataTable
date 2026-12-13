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
	private const int _0024JYA = 10;

	private const int _0024kYA = 6;

	private const int _0024KYA = 2;

	private const int _0024lYA = 10;

	private List<string> _0024LYA = new List<string>();

	private HashSet<string> _0024mYA = new HashSet<string>();

	private HashSet<string> _0024MYA = new HashSet<string>();

	private int _0024nYA = 10;

	private List<string> _0024NYA;

	private List<string> _0024oYA;

	public List<string> RunningAndPausedTaskLst => _0024LYA;

	protected override void Init()
	{
		_0024nYA = 10;
		if (DeviceInfoRatingHelper._0024mNb())
		{
			_0024nYA = 6;
		}
		_0024LYA.Clear();
		_0024mYA.Clear();
		_0024MYA.Clear();
	}

	protected override void UnInit()
	{
		_0024LYA.Clear();
		_0024mYA.Clear();
		_0024MYA.Clear();
	}

	public void _0024Cqb()
	{
		_0024Fqb();
		_0024LYA.Clear();
		_0024MYA.Clear();
		_0024hqb("EnterBattle");
	}

	public void _0024dqb(UITaskBase _1)
	{
		if (_1 == null)
		{
			_0024hqb("error task is null! ");
			return;
		}
		if (string.IsNullOrEmpty(_1.Name))
		{
			_0024hqb("error task name is empty! ");
			return;
		}
		if (_0024LYA.Contains(_1.Name))
		{
			_0024LYA.Remove(_1.Name);
		}
		_0024LYA.Add(_1.Name);
		_0024mYA.Add(_1.Name);
		_0024Eqb(_1.Name);
		_0024fqb(_1.Name);
	}

	public void _0024Dqb(UITaskBase _1)
	{
		if (_1 != null && !string.IsNullOrEmpty(_1.Name))
		{
			_0024LYA.Remove(_1.Name);
			if (!_1.Name.Equals("MessageBoxUITask") && !_1.Name.Equals("LoadingUITask") && !_1.Name.Equals("QuickEnterUITask") && !_1.Name.Equals("DialogSkipBoxUITask") && !_1.Name.Equals("FunctionDescUITask"))
			{
				_0024MYA.Add(_1.Name);
			}
		}
	}

	public void _0024eqb(bool _1 = false)
	{
		if (_0024oYA == null)
		{
			_0024oYA = new List<string>();
		}
		_0024oYA.Clear();
		for (int i = 0; i < _0024LYA.Count; i++)
		{
			string text = _0024LYA.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(text);
				if (uITaskBase != null && !uITaskBase.IsLayerInStack() && uITaskBase.State != Task.TaskState.Running && uITaskBase.State != Task.TaskState.Init)
				{
					_0024oYA.Add(text);
				}
			}
		}
		for (int j = 0; j < _0024oYA.Count; j++)
		{
			string text2 = _0024oYA.get_Item(j);
			UIManager.Instance.FindUITaskWithName(text2).Stop();
			_0024LYA.Remove(text2);
		}
		_0024MYA.Clear();
		if (_1)
		{
			_0024Gqb();
		}
		_0024hqb("TryStopPausedUITask " + _1);
	}

	private void _0024Eqb(string _1)
	{
		if (_0024LYA.Count <= _0024nYA)
		{
			return;
		}
		string text = null;
		for (int i = 0; i < _0024LYA.Count - 1; i++)
		{
			string text2 = _0024LYA.get_Item(i);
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
		if (!string.IsNullOrEmpty(text) && !_1.Equals(text))
		{
			_0024LYA.Remove(text);
			UITaskBase uITaskBase2 = UIManager.Instance.FindUITaskWithName(text);
			if (uITaskBase2 != null)
			{
				_0024hqb("TryStopEarliestTask stop " + text);
				uITaskBase2.Stop();
			}
		}
	}

	private void _0024fqb(string _1)
	{
		if ((_0024MYA.Count > 2 || !_0024MYA.Contains(_1)) && _0024MYA.Count >= 2)
		{
			_0024MYA.Clear();
			_0024Gqb();
		}
	}

	private void _0024Fqb()
	{
		if (_0024mYA.Count < 10)
		{
			return;
		}
		string currLocalization = GameManager.Instance.StringTableManager.CurrLocalization;
		string text = currLocalization;
		if (_0024NYA == null)
		{
			_0024NYA = GameManager.Instance.StringTableManager.LocalizationList;
		}
		foreach (string item in _0024NYA)
		{
			if (item != currLocalization)
			{
				text = item;
				break;
			}
		}
		GameManager.Instance.StringTableManager.SetLocalization(text);
		GameManager.Instance.StringTableManager.SetLocalization(currLocalization);
		_0024hqb($"TryUnloadLocalization,monobefore{0},monoafter{0},curloc{currLocalization},switchloc{text}");
		_0024mYA.Clear();
	}

	private IEnumerator _0024gqb()
	{
		yield return new WaitForSeconds(0.5f);
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	private void _0024Gqb()
	{
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	private void _0024hqb(string _1)
	{
		Debug.Log($"UITaskPoolManager[{_1}]RemainingNum:{_0024LYA.Count}OpenedNum:{_0024mYA.Count}StopedNum:{_0024MYA.Count}isInBattle:{Singleton<BattleManager>.HasInstance}");
	}
}
