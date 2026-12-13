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

	private List<CommonPropertyInfo> _0024IW = new List<CommonPropertyInfo>();

	private BitArray _0024jW = new BitArray();

	public Action<int> EventOnPropertiesGroupDirty;

	protected void _0024Nbb()
	{
		_0024Qbb();
		_0024rbb();
	}

	protected void _0024obb(CommonPropertyInfo _1)
	{
		_0024IW.Add(_1);
		_0024qbb();
	}

	protected void _0024Obb(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024IW.AddRange(_1);
		_0024qbb();
	}

	protected void _0024pbb(PropertiesId _1, int _1)
	{
		_0024IW.Add(new CommonPropertyInfo
		{
			Id = _1,
			Value = _1
		});
		_0024qbb();
	}

	protected void _0024Pbb()
	{
		_0024IW.Clear();
		_0024jW.Clear();
	}

	private void _0024qbb()
	{
		_0024jW.Clear();
		for (int i = 0; i < _0024IW.Count; i++)
		{
			_0024jW.SetABit((int)_0024IW.get_Item(i).Id);
		}
	}

	private void _0024Qbb()
	{
		for (int i = 0; i < _0024IW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024IW.get_Item(i);
			m_propertiesGroupMask |= PropertiesCalculater._0024qw(commonPropertyInfo.Id);
		}
	}

	private void _0024rbb()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		for (int i = 0; i < _0024IW.Count; i++)
		{
			int num = PropertiesCalculater._0024Qw(_0024IW.get_Item(i).Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	private bool _0024IBd(int _1)
	{
		return (_0024Rbb() & (1 << _1)) != 0;
	}

	bool IPropertiesProvider._0024HIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IBd
		return this._0024IBd(_1);
	}

	private bool _0024jBd(PropertiesId _1)
	{
		return _0024jW.IsBitSet((int)_1);
	}

	bool IPropertiesProvider._0024iIC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jBd
		return this._0024jBd(_1);
	}

	private int _0024JBd()
	{
		return _0024Rbb();
	}

	int IPropertiesProvider._0024IIC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JBd
		return this._0024JBd();
	}

	protected int _0024Rbb()
	{
		return m_propertiesGroupMask;
	}

	public int _0024sbb()
	{
		return m_propertiesGroupIdMin;
	}

	private bool _0024kBd(PropertiesId _1, out Fix64 _1)
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _0024IW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024IW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				num += commonPropertyInfo.Value;
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024jIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kBd
		return this._0024kBd(_1, out _1);
	}

	private bool _0024KBd(PropertiesId _1, out Fix64 _1)
	{
		int num = int.MaxValue;
		bool flag = false;
		for (int i = 0; i < _0024IW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024IW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				num = Math.Min(commonPropertyInfo.Value, num);
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024JIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KBd
		return this._0024KBd(_1, out _1);
	}

	private bool _0024lBd(PropertiesId _1, out Fix64 _1)
	{
		int num = int.MinValue;
		bool flag = false;
		for (int i = 0; i < _0024IW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024IW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				num = Math.Max(commonPropertyInfo.Value, num);
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024kIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lBd
		return this._0024lBd(_1, out _1);
	}

	private bool _0024LBd(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		for (int i = 0; i < _0024IW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024IW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				_1 *= Fix64.One + new Fix64(commonPropertyInfo.Value);
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024KIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LBd
		return this._0024LBd(_1, out _1);
	}

	private bool _0024mBd(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		for (int i = 0; i < _0024IW.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024IW.get_Item(i);
			if (commonPropertyInfo.Id == _1)
			{
				_1 *= Fix64.One - new Fix64(commonPropertyInfo.Value);
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024lIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mBd
		return this._0024mBd(_1, out _1);
	}

	private void _0024MBd(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024LIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MBd
		this._0024MBd(_1);
	}

	private void _0024nBd(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024mIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nBd
		this._0024nBd(_1);
	}

	public void _0024Sbb()
	{
		DebugUtility._0024Odb("Source:" + _0024tbb());
		foreach (CommonPropertyInfo item in _0024IW)
		{
			DebugUtility._0024Odb("Property:" + item.Id.ToString() + " Value:" + item.Value);
		}
	}

	protected string _0024tbb()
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
