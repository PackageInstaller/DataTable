using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public abstract class CommonPropertiesProvider : IPropertiesProvider
{
	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	private List<CommonPropertyInfo> _0024LW = new List<CommonPropertyInfo>();

	private BitArray _0024mW = new BitArray();

	public Action<int> EventOnPropertiesGroupDirty;

	protected void _0024pbb()
	{
		_0024sbb();
		_0024Sbb();
	}

	protected void _0024Pbb(CommonPropertyInfo _1)
	{
		_0024LW.Add(_1);
		_0024Rbb();
	}

	protected void _0024qbb(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024LW.AddRange(_1);
		_0024Rbb();
	}

	protected void _0024Qbb(PropertiesId _1, int _1)
	{
		_0024LW.Add(new CommonPropertyInfo
		{
			Id = _1,
			Value = _1
		});
		_0024Rbb();
	}

	protected void _0024rbb()
	{
		_0024LW.Clear();
		_0024mW.Clear();
	}

	private void _0024Rbb()
	{
		_0024mW.Clear();
		for (int i = 0; i < _0024LW.Count; i++)
		{
			_0024mW.SetABit((int)_0024LW.get_Item(i).Id);
		}
	}

	private void _0024sbb()
	{
		for (int i = 0; i < _0024LW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024LW.get_Item(i);
			m_propertiesGroupMask |= PropertiesCalculater._0024Pw(commonPropertyInfo.Id);
		}
	}

	private void _0024Sbb()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		for (int i = 0; i < _0024LW.Count; i++)
		{
			int num = PropertiesCalculater._0024qw(_0024LW.get_Item(i).Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	private bool _0024Kgd(int _1)
	{
		return (_0024tbb() & (1 << _1)) != 0;
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kgd
		return this._0024Kgd(_1);
	}

	private bool _0024lgd(PropertiesId _1)
	{
		return _0024mW.IsBitSet((int)_1);
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lgd
		return this._0024lgd(_1);
	}

	private int _0024Lgd()
	{
		return _0024tbb();
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lgd
		return this._0024Lgd();
	}

	protected int _0024tbb()
	{
		return m_propertiesGroupMask;
	}

	public int _0024Tbb()
	{
		return m_propertiesGroupIdMin;
	}

	private bool _0024mgd(PropertiesId _1, out Fix64 _1)
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _0024LW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024LW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				num += commonPropertyInfo.Value;
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mgd
		return this._0024mgd(_1, out _1);
	}

	private bool _0024Mgd(PropertiesId _1, out Fix64 _1)
	{
		int num = int.MaxValue;
		bool flag = false;
		for (int i = 0; i < _0024LW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024LW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				num = Math.Min(commonPropertyInfo.Value, num);
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mgd
		return this._0024Mgd(_1, out _1);
	}

	private bool _0024ngd(PropertiesId _1, out Fix64 _1)
	{
		int num = int.MinValue;
		bool flag = false;
		for (int i = 0; i < _0024LW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024LW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				num = Math.Max(commonPropertyInfo.Value, num);
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ngd
		return this._0024ngd(_1, out _1);
	}

	private bool _0024Ngd(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		for (int i = 0; i < _0024LW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024LW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				_1 *= Fix64.One + new Fix64(commonPropertyInfo.Value);
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ngd
		return this._0024Ngd(_1, out _1);
	}

	private bool _0024ogd(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		for (int i = 0; i < _0024LW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024LW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				_1 *= Fix64.One - new Fix64(commonPropertyInfo.Value);
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ogd
		return this._0024ogd(_1, out _1);
	}

	private void _0024Ogd(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ogd
		this._0024Ogd(_1);
	}

	private void _0024pgd(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pgd
		this._0024pgd(_1);
	}

	public void _0024ubb()
	{
		DebugUtility._0024qdb("Source:" + _0024Ubb());
		foreach (CommonPropertyInfo item in _0024LW)
		{
			DebugUtility._0024qdb("Property:" + item.Id.ToString() + " Value:" + item.Value);
		}
	}

	protected string _0024Ubb()
	{
		string name = GetType().Name;
		return name switch
		{
			"CharacterInnerPowerPropertiesProvider" => "五内", 
			"CharacterEquipEnchantmentPropertiesProvider" => "饰品", 
			"CharacterEquipSectionPropertiesProvider" => "装备位阶", 
			"CharacterEquipSuitPropertiesProvider" => "装备套装", 
			"CharacterFetterGroupPropertiesProvider" => "羁绊", 
			"CharacterLevelPropertiesProvider" => "英雄等级", 
			"CharacterPassiveSkillPropertiesProvider" => "被动技能", 
			"CharacterPresetPropertiesProvider" => "预设", 
			"CharacterStarPropertiesProvider" => "英雄星级", 
			"CharacterStargazingPropertiesProvider" => "羁绊-观星", 
			"CharacterWeaponEnhancePropertiesProvider" => "武器强化等级", 
			"CharacterWeaponGradePropertiesProvider" => "武器品阶", 
			"CharacterWeaponSoulPropertiesProvider" => "魂魄", 
			"CharacterStarCrystalPropertiesProvider" => "星之晶", 
			"CharacterInnerForcePropertiesProvider" => "五内", 
			"CharacterBigStarStepPropertiesProvider" => "角色羁绊-大星", 
			_ => name, 
		};
	}
}
