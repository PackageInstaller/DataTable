using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_hitThunderInSec : TaskProgress
{
	private Dictionary<uint, List<float>> _dictHit = new Dictionary<uint, List<float>>();

	private int _interval = -1;

	public int Interval
	{
		get
		{
			if (_interval == -1)
			{
				return _trait.y.ToInt();
			}
			return _interval;
		}
	}

	public TaskProgress_hitThunderInSec()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__DamageInfo>(CallBack_damageInfo);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__DamageInfo>(CallBack_damageInfo);
	}

	private void CallBack_damageInfo(DCombater in_foot, DCombater in_ass, Vector3 hitPoint, HarmValue harmValue, bool fromBuff, bool continusBuff)
	{
		if (in_foot == null || in_foot.BindChar == null || in_ass == null || (in_foot.Camp == Camp.Red && in_foot.IsSupporter && harmValue.Harm >= 0) || harmValue.BuffThunder <= 0)
		{
			return;
		}
		if (!_dictHit.ContainsKey(in_foot.BindChar.RemoteSerial))
		{
			_dictHit.Add(in_foot.BindChar.RemoteSerial, new List<float>());
		}
		List<float> list = _dictHit.get_Item(in_foot.BindChar.RemoteSerial);
		float frameTime = GLMisc.GetFrameTime();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			float num2 = list.get_Item(num);
			if (frameTime - num2 > (float)Interval)
			{
				list.RemoveAt(num);
			}
		}
		list.Add(frameTime);
		int count = list.Count;
		CheckUpdateProgress(count);
	}

	private void CheckUpdateProgress(int newHit)
	{
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && newHit >= value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
