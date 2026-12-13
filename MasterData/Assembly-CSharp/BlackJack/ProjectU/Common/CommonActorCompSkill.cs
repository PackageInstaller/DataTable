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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024ik = m_owner._0024IAC();
		return true;
	}

	public int _0024NCC()
	{
		return _0024Ik;
	}

	public int _0024ckC()
	{
		return m_owner._0024Qcd()._0024YiC();
	}

	public IEnumerable<int> _0024OCC()
	{
		return _0024Hk._0024TnC();
	}

	public void _0024pCC(int _1)
	{
		_0024Hk._0024UnC(_1);
		if (_0024Fk != null)
		{
			_0024Fk(_1);
		}
	}

	public void _0024PCC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024pCC(item);
		}
	}

	public void _0024qCC(int _1)
	{
		_0024Hk._0024vnC(_1);
		if (_0024gk != null)
		{
			_0024gk(_1);
		}
	}

	public void _0024QCC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024qCC(item);
		}
	}

	public IEnumerable<int> _0024rCC(bool _1 = false)
	{
		return _0024ik._0024vJC(_1: true, _1);
	}

	public void _0024RCC(int _1, int _1)
	{
		if (_0024Hk._0024VnC(_1, _1))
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

	public IEnumerable<int> _0024sCC()
	{
		return _0024Hk._0024unC();
	}

	public void _0024SCC(int _1)
	{
		_0024Hk._0024wnC(_1);
		if (_0024Gk != null)
		{
			_0024Gk(_1);
		}
	}

	public void _0024tCC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024SCC(item);
		}
	}

	public void _0024TCC(int _1)
	{
		_0024Hk._0024WnC(_1);
		if (_0024hk != null)
		{
			_0024hk(_1);
		}
	}

	public void _0024uCC(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024TCC(item);
		}
	}

	public void _0024UCC(int _1, int _1)
	{
		if (_0024Hk._0024xnC(_1, _1))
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

	public IEnumerable<int> _0024vCC(bool _1 = false)
	{
		return _0024ik._0024vJC(_1: false, _1);
	}

	public bool _0024VCC(bool _1, int _1, out int _1)
	{
		if (_0024CkC(_1, _1))
		{
			_1 = 3206;
			return false;
		}
		if (_0024aV())
		{
			_1 = 3210;
			return false;
		}
		if (_0024WCC(_1, _1, out _1))
		{
			return false;
		}
		if (_0024AV(_1, _1))
		{
			_1 = 3208;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024wCC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TotalEquipSkillPointCount);
		if (!_0024ik._0024bFC())
		{
			return configDataConfigableConstInt;
		}
		return configDataConfigableConstInt + 1;
	}

	private bool _0024aV()
	{
		int num = _0024OCC().Count() + _0024sCC().Count();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num >= configDataConfigableConstInt;
	}

	private bool _0024AV(bool _1, int _1)
	{
		int num = _0024bV(_1, _1);
		int num2 = _0024wCC();
		return num + _0024BV() > num2;
	}

	private int _0024bV(bool _1, int _1)
	{
		if (_1)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024Pdb("GetConfigDataSkillInfo Err skillId:" + _1);
			}
			return configDataSkillInfo.SkillPointsCost;
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024Pdb("GetConfigDataPassiveSkillInfo Err skillId:" + _1);
		}
		return configDataPassiveSkillInfo.SkillPointsCost;
	}

	private int _0024BV()
	{
		int num = 0;
		foreach (int item in _0024OCC())
		{
			num += _0024bV(_1: true, item);
		}
		foreach (int item2 in _0024sCC())
		{
			num += _0024bV(_1: false, item2);
		}
		return num;
	}

	public bool _0024WCC(bool _1, int _1, out int _1)
	{
		List<int> list = new List<int>();
		list.AddRange(_0024OCC());
		list.AddRange(_0024sCC());
		return CharacterHelper.CheckSkillConflict(m_owner._0024Qcd()._0024QeC(), _1, list, out _1);
	}

	public bool _0024xCC()
	{
		foreach (int item in _0024rCC(_1: true))
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				return true;
			}
		}
		foreach (int item2 in _0024vCC(_1: true))
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item2))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024hCC()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = m_owner._0024Qcd()._0024dIC();
		if (configDataCharacterInfo != null)
		{
			return configDataCharacterInfo.ReInforceIds.Count > 0;
		}
		return false;
	}

	public bool _0024HCC(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCharacterInfo configDataCharacterInfo = m_owner._0024Qcd()._0024dIC();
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
		if (_0024ICC().Contains(_1))
		{
			_1 = 3242;
			return false;
		}
		int num = m_owner._0024Qcd()._0024FbC();
		if (configDataCharacterReInforceInfo.UnlockNeedStar > num)
		{
			_1 = 3314;
			return false;
		}
		return true;
	}

	public void _0024iCC(int _1)
	{
		_0024Hk._0024ynC(_1);
	}

	public IEnumerable<int> _0024ICC()
	{
		return _0024Hk._0024XnC();
	}

	public Dictionary<int, int> _0024jCC()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in _0024ICC())
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item);
			if (configDataCharacterReInforceInfo != null)
			{
				int num = m_owner._0024Qcd()._0024FbC();
				int skillId = configDataCharacterReInforceInfo.GetSkillId(num);
				if (skillId > 0)
				{
					dictionary.set_Item(configDataCharacterReInforceInfo.ID, skillId);
				}
			}
		}
		return dictionary;
	}

	public bool _0024CkC(bool _1, int _1)
	{
		if (_1)
		{
			return _0024OCC().Contains(_1);
		}
		return _0024sCC().Contains(_1);
	}

	public void _0024dkC(Action<int> _1)
	{
		_0024a += _1;
	}

	public void _0024DkC(Action<int> _1)
	{
		_0024A += _1;
	}

	public void _0024ekC(Action<int> _1)
	{
		_0024b += _1;
	}

	public void _0024EkC(Action<int> _1)
	{
		_0024B += _1;
	}

	public void _0024fkC(int _1)
	{
		if (_0024gk != null)
		{
			_0024gk(_1);
		}
	}

	public void _0024FkC(int _1)
	{
		if (_0024Fk != null)
		{
			_0024Fk(_1);
		}
	}

	public void _0024gkC(int _1)
	{
		if (_0024hk != null)
		{
			_0024hk(_1);
		}
	}

	public void _0024GkC(int _1)
	{
		if (_0024Gk != null)
		{
			_0024Gk(_1);
		}
	}
}
