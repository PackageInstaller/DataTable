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
	private const int _0024SWA = 10;

	private const int _0024tWA = 6;

	private const int _0024TWA = 2;

	private const int _0024uWA = 10;

	private List<string> _0024UWA = new List<string>();

	private HashSet<string> _0024vWA = new HashSet<string>();

	private HashSet<string> _0024VWA = new HashSet<string>();

	private int _0024wWA = 10;

	private List<string> _0024WWA;

	private List<string> _0024xWA;

	public List<string> RunningAndPausedTaskLst => _0024UWA;

	protected override void Init()
	{
		_0024wWA = 10;
		if (DeviceInfoRatingHelper._0024INb())
		{
			_0024wWA = 6;
		}
		_0024UWA.Clear();
		_0024vWA.Clear();
		_0024VWA.Clear();
	}

	protected override void UnInit()
	{
		_0024UWA.Clear();
		_0024vWA.Clear();
		_0024VWA.Clear();
	}

	public void _0024zPb()
	{
		_0024cqb();
		_0024UWA.Clear();
		_0024VWA.Clear();
		_0024Dqb("EnterBattle");
	}

	public void _0024ZPb(UITaskBase _1)
	{
		if (_1 == null)
		{
			_0024Dqb("error task is null! ");
			return;
		}
		if (string.IsNullOrEmpty(_1.Name))
		{
			_0024Dqb("error task name is empty! ");
			return;
		}
		if (_0024UWA.Contains(_1.Name))
		{
			_0024UWA.Remove(_1.Name);
		}
		_0024UWA.Add(_1.Name);
		_0024vWA.Add(_1.Name);
		_0024bqb(_1.Name);
		_0024Bqb(_1.Name);
	}

	public void _0024aqb(UITaskBase _1)
	{
		if (_1 != null && !string.IsNullOrEmpty(_1.Name))
		{
			_0024UWA.Remove(_1.Name);
			if (!_1.Name.Equals("MessageBoxUITask") && !_1.Name.Equals("LoadingUITask") && !_1.Name.Equals("QuickEnterUITask") && !_1.Name.Equals("DialogSkipBoxUITask") && !_1.Name.Equals("FunctionDescUITask"))
			{
				_0024VWA.Add(_1.Name);
			}
		}
	}

	public void _0024Aqb(bool _1 = false)
	{
		if (_0024xWA == null)
		{
			_0024xWA = new List<string>();
		}
		_0024xWA.Clear();
		for (int i = 0; i < _0024UWA.Count; i++)
		{
			string text = _0024UWA.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(text);
				if (uITaskBase != null && !uITaskBase.IsLayerInStack() && uITaskBase.State != Task.TaskState.Running && uITaskBase.State != Task.TaskState.Init)
				{
					_0024xWA.Add(text);
				}
			}
		}
		for (int j = 0; j < _0024xWA.Count; j++)
		{
			string text2 = _0024xWA.get_Item(j);
			UIManager.Instance.FindUITaskWithName(text2).Stop();
			_0024UWA.Remove(text2);
		}
		_0024VWA.Clear();
		if (_1)
		{
			_0024dqb();
		}
		_0024Dqb("TryStopPausedUITask " + _1);
	}

	private void _0024bqb(string _1)
	{
		if (_0024UWA.Count <= _0024wWA)
		{
			return;
		}
		string text = null;
		for (int i = 0; i < _0024UWA.Count - 1; i++)
		{
			string text2 = _0024UWA.get_Item(i);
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
			_0024UWA.Remove(text);
			UITaskBase uITaskBase2 = UIManager.Instance.FindUITaskWithName(text);
			if (uITaskBase2 != null)
			{
				_0024Dqb("TryStopEarliestTask stop " + text);
				uITaskBase2.Stop();
			}
		}
	}

	private void _0024Bqb(string _1)
	{
		if ((_0024VWA.Count > 2 || !_0024VWA.Contains(_1)) && _0024VWA.Count >= 2)
		{
			_0024VWA.Clear();
			_0024dqb();
		}
	}

	private void _0024cqb()
	{
		if (_0024vWA.Count < 10)
		{
			return;
		}
		string currLocalization = GameManager.Instance.StringTableManager.CurrLocalization;
		string text = currLocalization;
		if (_0024WWA == null)
		{
			_0024WWA = GameManager.Instance.StringTableManager.LocalizationList;
		}
		foreach (string item in _0024WWA)
		{
			if (item != currLocalization)
			{
				text = item;
				break;
			}
		}
		GameManager.Instance.StringTableManager.SetLocalization(text);
		GameManager.Instance.StringTableManager.SetLocalization(currLocalization);
		_0024Dqb($"TryUnloadLocalization,monobefore{0},monoafter{0},curloc{currLocalization},switchloc{text}");
		_0024vWA.Clear();
	}

	private IEnumerator _0024Cqb()
	{
		yield return new WaitForSeconds(0.5f);
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	private void _0024dqb()
	{
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	private void _0024Dqb(string _1)
	{
		Debug.Log($"UITaskPoolManager[{_1}]RemainingNum:{_0024UWA.Count}OpenedNum:{_0024vWA.Count}StopedNum:{_0024VWA.Count}isInBattle:{Singleton<BattleManager>.HasInstance}");
	}
}
