using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffStunning : DCombatBuff
{
	private List<float> _listOverlap = new List<float>();

	private float _lastDestroyTime;

	private float _totlaValue;

	public List<float> ListOverlap => _listOverlap;

	protected override void Start()
	{
		_totlaValue = 0f;
		int b = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STUNNING_MAX_OVERLAP);
		b = Mathf.Max(1, b);
		if (_lastDestroyTime == Time.realtimeSinceStartup)
		{
			if (_listOverlap.Count == b)
			{
				_listOverlap.RemoveAt(0);
			}
		}
		else
		{
			_listOverlap.Clear();
			DCombatBuffStunning stunningBuff = _core.Self.GetStunningBuff(this);
			if (stunningBuff != null)
			{
				int num = stunningBuff.ListOverlap.Count - 1;
				while (num >= 0 && _listOverlap.Count != b - 1)
				{
					_listOverlap.Insert(0, stunningBuff.ListOverlap.get_Item(num));
					num--;
				}
			}
		}
		float item = _buffData.floatParam[0].ToFloat10000();
		_listOverlap.Add(item);
		for (int i = 0; i < _listOverlap.Count; i++)
		{
			_totlaValue += _listOverlap.get_Item(i);
		}
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (_core.Self.MaxShieldPoint > 0 && !_core.InWeaken() && _core.ShieldPoint > 0)
		{
			int num = (int)((float)_core.ShieldPoint * _totlaValue);
			_core.EarnShieldPoint(-1 * num);
		}
	}

	public override void Cancel()
	{
		_lastDestroyTime = Time.realtimeSinceStartup;
	}
}
