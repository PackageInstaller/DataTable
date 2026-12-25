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
	private Action<int> _0024gk;

	[CompilerGenerated]
	private Action<int> _0024Gk;

	[CompilerGenerated]
	private Action<int> _0024hk;

	[CompilerGenerated]
	private Action<int> _0024Hk;

	private readonly ICommonActorSkillDataContainer _0024ik;

	private ICommonActorCompInnerPower _0024Ik;

	private readonly int _0024jk;

	private event Action<int> _0024a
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

	private event Action<int> _0024A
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

	private event Action<int> _0024b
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

	private event Action<int> _0024B
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Hk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Hk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Hk;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Hk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompSkill(ICommonActorCompOwner p1, int p2, ICommonActorSkillDataContainer p3)
		: base(p1)
	{
		_0024ik = p3;
		_0024jk = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024Ik = m_owner._0024agC();
		return true;
	}

	public int _0024fiC()
	{
		return _0024jk;
	}

	public int _0024xpC()
	{
		return m_owner._0024UHd()._0024TNC();
	}

	public IEnumerable<int> _0024giC()
	{
		return _0024ik._0024pSC();
	}

	public void _0024GiC(int p1)
	{
		_0024ik._0024qSC(p1);
		if (_0024gk != null)
		{
			_0024gk(p1);
		}
	}

	public void _0024hiC(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024GiC(item);
		}
	}

	public void _0024HiC(int p1)
	{
		_0024ik._0024QSC(p1);
		if (_0024Gk != null)
		{
			_0024Gk(p1);
		}
	}

	public void _0024iiC(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024HiC(item);
		}
	}

	public IEnumerable<int> _0024IiC(bool p1 = false)
	{
		return _0024Ik._0024qpC(p1: true, p1);
	}

	public void _0024jiC(int p1, int p2)
	{
		if (_0024ik._0024rSC(p1, p2))
		{
			if (_0024Gk != null)
			{
				_0024Gk(p1);
			}
			if (_0024gk != null)
			{
				_0024gk(p2);
			}
		}
	}

	public IEnumerable<int> _0024JiC()
	{
		return _0024ik._0024PSC();
	}

	public void _0024kiC(int p1)
	{
		_0024ik._0024RSC(p1);
		if (_0024hk != null)
		{
			_0024hk(p1);
		}
	}

	public void _0024KiC(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024kiC(item);
		}
	}

	public void _0024liC(int p1)
	{
		_0024ik._0024sSC(p1);
		if (_0024Hk != null)
		{
			_0024Hk(p1);
		}
	}

	public void _0024LiC(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024liC(item);
		}
	}

	public void _0024miC(int p1, int p2)
	{
		if (_0024ik._0024SSC(p1, p2))
		{
			if (_0024Hk != null)
			{
				_0024Hk(p1);
			}
			if (_0024hk != null)
			{
				_0024hk(p2);
			}
		}
	}

	public IEnumerable<int> _0024MiC(bool p1 = false)
	{
		return _0024Ik._0024qpC(p1: false, p1);
	}

	public bool _0024niC(bool p1, int p2, out int p3)
	{
		if (_0024XpC(p1, p2))
		{
			p3 = 3206;
			return false;
		}
		if (_0024bV())
		{
			p3 = 3210;
			return false;
		}
		if (_0024oiC(p1, p2, out p3))
		{
			return false;
		}
		if (_0024BV(p1, p2))
		{
			p3 = 3208;
			return false;
		}
		p3 = 0;
		return true;
	}

	public int _0024NiC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TotalEquipSkillPointCount);
		if (!_0024Ik._0024vKC())
		{
			return configDataConfigableConstInt;
		}
		return configDataConfigableConstInt + 1;
	}

	private bool _0024bV()
	{
		int num = _0024giC().Count() + _0024JiC().Count();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num >= configDataConfigableConstInt;
	}

	private bool _0024BV(bool p1, int p2)
	{
		int num = _0024cV(p1, p2);
		int num2 = _0024NiC();
		return num + _0024CV() > num2;
	}

	private int _0024cV(bool p1, int p2)
	{
		if (p1)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024WDb("GetConfigDataSkillInfo Err skillId:" + p2);
			}
			return configDataSkillInfo.SkillPointsCost;
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024WDb("GetConfigDataPassiveSkillInfo Err skillId:" + p2);
		}
		return configDataPassiveSkillInfo.SkillPointsCost;
	}

	private int _0024CV()
	{
		int num = 0;
		foreach (int item in _0024giC())
		{
			num += _0024cV(p1: true, item);
		}
		foreach (int item2 in _0024JiC())
		{
			num += _0024cV(p1: false, item2);
		}
		return num;
	}

	public bool _0024oiC(bool p1, int p2, out int p3)
	{
		List<int> list = new List<int>();
		list.AddRange(_0024giC());
		list.AddRange(_0024JiC());
		return CharacterHelper.CheckSkillConflict(m_owner._0024UHd()._0024IJC(), p2, list, out p3);
	}

	public bool _0024OiC()
	{
		foreach (int item in _0024IiC(p1: true))
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				return true;
			}
		}
		foreach (int item2 in _0024MiC(p1: true))
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item2))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024YHC()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = m_owner._0024UHd()._0024yNC();
		if (configDataCharacterInfo != null)
		{
			return configDataCharacterInfo.ReInforceIds.Count > 0;
		}
		return false;
	}

	public bool _0024zHC(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataCharacterInfo configDataCharacterInfo = m_owner._0024UHd()._0024yNC();
		if (configDataCharacterInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!configDataCharacterInfo.ReInforceIds.Contains(p1))
		{
			p2 = 3241;
			return false;
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p1);
		if (configDataCharacterReInforceInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (_0024aiC().Contains(p1))
		{
			p2 = 3242;
			return false;
		}
		int num = m_owner._0024UHd()._0024xgC();
		if (configDataCharacterReInforceInfo.UnlockNeedStar > num)
		{
			p2 = 3314;
			return false;
		}
		return true;
	}

	public void _0024ZHC(int p1)
	{
		_0024ik._0024TSC(p1);
	}

	public IEnumerable<int> _0024aiC()
	{
		return _0024ik._0024tSC();
	}

	public Dictionary<int, int> _0024AiC()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in _0024aiC())
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item);
			if (configDataCharacterReInforceInfo != null)
			{
				int p = m_owner._0024UHd()._0024xgC();
				int skillId = configDataCharacterReInforceInfo.GetSkillId(p);
				if (skillId > 0)
				{
					dictionary.set_Item(configDataCharacterReInforceInfo.ID, skillId);
				}
			}
		}
		return dictionary;
	}

	public bool _0024XpC(bool p1, int p2)
	{
		if (p1)
		{
			return _0024giC().Contains(p2);
		}
		return _0024JiC().Contains(p2);
	}

	public void _0024ypC(Action<int> p1)
	{
		_0024a += p1;
	}

	public void _0024YpC(Action<int> p1)
	{
		_0024A += p1;
	}

	public void _0024zpC(Action<int> p1)
	{
		_0024b += p1;
	}

	public void _0024ZpC(Action<int> p1)
	{
		_0024B += p1;
	}

	public void _0024aPC(int p1)
	{
		if (_0024Gk != null)
		{
			_0024Gk(p1);
		}
	}

	public void _0024APC(int p1)
	{
		if (_0024gk != null)
		{
			_0024gk(p1);
		}
	}

	public void _0024bPC(int p1)
	{
		if (_0024Hk != null)
		{
			_0024Hk(p1);
		}
	}

	public void _0024BPC(int p1)
	{
		if (_0024hk != null)
		{
			_0024hk(p1);
		}
	}
}
