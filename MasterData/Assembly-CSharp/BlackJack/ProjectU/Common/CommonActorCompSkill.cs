using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompSkill : CommonActorCompBase, ICommonActorCompSkill, ICommonActorComp, ICommonActorSkill
{
	[CompilerGenerated]
	private Action<int> _0024Fk;

	[CompilerGenerated]
	private Action<int> _0024gk;

	[CompilerGenerated]
	private Action<int> _0024Gk;

	[CompilerGenerated]
	private Action<int> _0024hk;

	private readonly ICommonActorSkillDataContainer _0024Hk;

	private ICommonActorCompInnerPower _0024ik;

	private readonly int _0024Ik;

	private event Action<int> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Fk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Fk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action<int> _0024A
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024gk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024gk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action<int> _0024b
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Gk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Gk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Gk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Gk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action<int> _0024B
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024hk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024hk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompSkill(ICommonActorCompOwner _1, int _1, ICommonActorSkillDataContainer _1)
		: base(_1)
	{
		_0024Hk = _1;
		_0024Ik = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024ik = m_owner._0024EfC();
		return true;
	}

	public int _0024jhC()
	{
		return _0024Ik;
	}

	public int _0024YoC()
	{
		return m_owner._0024SGd()._0024vMC();
	}

	public IEnumerable<int> _0024khC()
	{
		return _0024Hk._0024QRC();
	}

	public void _0024KhC(int _1)
	{
		_0024Hk._0024RRC(_1);
		if (_0024Fk != null)
		{
			_0024Fk(_1);
		}
	}

	public void _0024lhC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024KhC(item);
		}
	}

	public void _0024LhC(int _1)
	{
		_0024Hk._0024sRC(_1);
		if (_0024gk != null)
		{
			_0024gk(_1);
		}
	}

	public void _0024mhC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024LhC(item);
		}
	}

	public IEnumerable<int> _0024MhC(bool _1 = false)
	{
		return _0024ik._0024RoC(_1: true, _1);
	}

	public void _0024nhC(int _1, int _1)
	{
		if (_0024Hk._0024SRC(_1, _1))
		{
			if (_0024gk != null)
			{
				_0024gk(_1);
			}
			if (_0024Fk != null)
			{
				_0024Fk(_1);
			}
		}
	}

	public IEnumerable<int> _0024NhC()
	{
		return _0024Hk._0024rRC();
	}

	public void _0024ohC(int _1)
	{
		_0024Hk._0024tRC(_1);
		if (_0024Gk != null)
		{
			_0024Gk(_1);
		}
	}

	public void _0024OhC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024ohC(item);
		}
	}

	public void _0024phC(int _1)
	{
		_0024Hk._0024TRC(_1);
		if (_0024hk != null)
		{
			_0024hk(_1);
		}
	}

	public void _0024PhC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024phC(item);
		}
	}

	public void _0024qhC(int _1, int _1)
	{
		if (_0024Hk._0024uRC(_1, _1))
		{
			if (_0024hk != null)
			{
				_0024hk(_1);
			}
			if (_0024Gk != null)
			{
				_0024Gk(_1);
			}
		}
	}

	public IEnumerable<int> _0024QhC(bool _1 = false)
	{
		return _0024ik._0024RoC(_1: false, _1);
	}

	public bool _0024rhC(bool _1, int _1, out int _1)
	{
		if (_0024zoC(_1, _1))
		{
			_1 = 3206;
			return false;
		}
		if (_0024Zv())
		{
			_1 = 3210;
			return false;
		}
		if (_0024shC(_1, _1, out _1))
		{
			return false;
		}
		if (_0024aV(_1, _1))
		{
			_1 = 3208;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024RhC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TotalEquipSkillPointCount);
		if (!_0024ik._0024XJC())
		{
			return configDataConfigableConstInt;
		}
		return configDataConfigableConstInt + 1;
	}

	private bool _0024Zv()
	{
		int num = _0024khC().Count() + _0024NhC().Count();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num >= configDataConfigableConstInt;
	}

	private bool _0024aV(bool _1, int _1)
	{
		int num = _0024AV(_1, _1);
		int num2 = _0024RhC();
		return num + _0024bV() > num2;
	}

	private int _0024AV(bool _1, int _1)
	{
		if (_1)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024rdb("GetConfigDataSkillInfo Err skillId:" + _1);
			}
			return configDataSkillInfo.SkillPointsCost;
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024rdb("GetConfigDataPassiveSkillInfo Err skillId:" + _1);
		}
		return configDataPassiveSkillInfo.SkillPointsCost;
	}

	private int _0024bV()
	{
		int num = 0;
		foreach (int item in _0024khC())
		{
			num += _0024AV(_1: true, item);
		}
		foreach (int item2 in _0024NhC())
		{
			num += _0024AV(_1: false, item2);
		}
		return num;
	}

	public bool _0024shC(bool _1, int _1, out int _1)
	{
		List<int> list = new List<int>();
		list.AddRange(_0024khC());
		list.AddRange(_0024NhC());
		return CharacterHelper.CheckSkillConflict(m_owner._0024SGd()._0024MIC(), _1, list, out _1);
	}

	public bool _0024ShC()
	{
		foreach (int item in _0024MhC(_1: true))
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				return true;
			}
		}
		foreach (int item2 in _0024QhC(_1: true))
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item2))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024ChC()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = m_owner._0024SGd()._0024ZMC();
		if (configDataCharacterInfo != null)
		{
			return configDataCharacterInfo.ReInforceIds.Count > 0;
		}
		return false;
	}

	public bool _0024dhC(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCharacterInfo configDataCharacterInfo = m_owner._0024SGd()._0024ZMC();
		if (configDataCharacterInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataCharacterInfo.ReInforceIds.Contains(_1))
		{
			_1 = 3241;
			return false;
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		if (configDataCharacterReInforceInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024ehC().Contains(_1))
		{
			_1 = 3242;
			return false;
		}
		int num = m_owner._0024SGd()._0024BFC();
		if (configDataCharacterReInforceInfo.UnlockNeedStar > num)
		{
			_1 = 3314;
			return false;
		}
		return true;
	}

	public void _0024DhC(int _1)
	{
		_0024Hk._0024vRC(_1);
	}

	public IEnumerable<int> _0024ehC()
	{
		return _0024Hk._0024URC();
	}

	public Dictionary<int, int> _0024EhC()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in _0024ehC())
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item);
			if (configDataCharacterReInforceInfo != null)
			{
				int num = m_owner._0024SGd()._0024BFC();
				int skillId = configDataCharacterReInforceInfo.GetSkillId(num);
				if (skillId > 0)
				{
					dictionary.set_Item(configDataCharacterReInforceInfo.ID, skillId);
				}
			}
		}
		return dictionary;
	}

	public bool _0024zoC(bool _1, int _1)
	{
		if (_1)
		{
			return _0024khC().Contains(_1);
		}
		return _0024NhC().Contains(_1);
	}

	public void _0024ZoC(Action<int> _1)
	{
		_0024a += _1;
	}

	public void _0024aOC(Action<int> _1)
	{
		_0024A += _1;
	}

	public void _0024AOC(Action<int> _1)
	{
		_0024b += _1;
	}

	public void _0024bOC(Action<int> _1)
	{
		_0024B += _1;
	}

	public void _0024BOC(int _1)
	{
		if (_0024gk != null)
		{
			_0024gk(_1);
		}
	}

	public void _0024cOC(int _1)
	{
		if (_0024Fk != null)
		{
			_0024Fk(_1);
		}
	}

	public void _0024COC(int _1)
	{
		if (_0024hk != null)
		{
			_0024hk(_1);
		}
	}

	public void _0024dOC(int _1)
	{
		if (_0024Gk != null)
		{
			_0024Gk(_1);
		}
	}
}
