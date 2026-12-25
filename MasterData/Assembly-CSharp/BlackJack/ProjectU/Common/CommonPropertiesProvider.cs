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

	private List<CommonPropertyInfo> _0024cx = new List<CommonPropertyInfo>();

	private BitArray _0024Cx = new BitArray();

	public Action<int> EventOnPropertiesGroupDirty;

	protected void _0024uBb()
	{
		_0024xBb();
		_0024XBb();
	}

	protected void _0024UBb(CommonPropertyInfo p1)
	{
		_0024cx.Add(p1);
		_0024WBb();
	}

	protected void _0024vBb(IEnumerable<CommonPropertyInfo> p1)
	{
		_0024cx.AddRange(p1);
		_0024WBb();
	}

	protected void _0024VBb(PropertiesId p1, int p2)
	{
		_0024cx.Add(new CommonPropertyInfo
		{
			Id = p1,
			Value = p2
		});
		_0024WBb();
	}

	protected void _0024wBb()
	{
		_0024cx.Clear();
		_0024Cx.Clear();
	}

	private void _0024WBb()
	{
		_0024Cx.Clear();
		for (int i = 0; i < _0024cx.Count; i++)
		{
			_0024Cx.SetABit((int)_0024cx.get_Item(i).Id);
		}
	}

	private void _0024xBb()
	{
		for (int i = 0; i < _0024cx.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024cx.get_Item(i);
			m_propertiesGroupMask |= PropertiesCalculater._0024rw(commonPropertyInfo.Id);
		}
	}

	private void _0024XBb()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		for (int i = 0; i < _0024cx.Count; i++)
		{
			int num = PropertiesCalculater._0024Rw(_0024cx.get_Item(i).Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	private bool _0024Mhd(int p1)
	{
		return (_0024yBb() & (1 << p1)) != 0;
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mhd
		return this._0024Mhd(p1);
	}

	private bool _0024nhd(PropertiesId p1)
	{
		return _0024Cx.IsBitSet((int)p1);
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nhd
		return this._0024nhd(p1);
	}

	private int _0024Nhd()
	{
		return _0024yBb();
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nhd
		return this._0024Nhd();
	}

	protected int _0024yBb()
	{
		return m_propertiesGroupMask;
	}

	public int _0024YBb()
	{
		return m_propertiesGroupIdMin;
	}

	private bool _0024ohd(PropertiesId p1, out Fix64 p2)
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _0024cx.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024cx.get_Item(i);
			if (commonPropertyInfo.Id == p1)
			{
				num += commonPropertyInfo.Value;
				flag = true;
			}
		}
		p2 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ohd
		return this._0024ohd(p1, out p2);
	}

	private bool _0024Ohd(PropertiesId p1, out Fix64 p2)
	{
		int num = int.MaxValue;
		bool flag = false;
		for (int i = 0; i < _0024cx.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024cx.get_Item(i);
			if (commonPropertyInfo.Id == p1)
			{
				num = Math.Min(commonPropertyInfo.Value, num);
				flag = true;
			}
		}
		p2 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ohd
		return this._0024Ohd(p1, out p2);
	}

	private bool _0024phd(PropertiesId p1, out Fix64 p2)
	{
		int num = int.MinValue;
		bool flag = false;
		for (int i = 0; i < _0024cx.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024cx.get_Item(i);
			if (commonPropertyInfo.Id == p1)
			{
				num = Math.Max(commonPropertyInfo.Value, num);
				flag = true;
			}
		}
		p2 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $phd
		return this._0024phd(p1, out p2);
	}

	private bool _0024Phd(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		for (int i = 0; i < _0024cx.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024cx.get_Item(i);
			if (commonPropertyInfo.Id == p1)
			{
				p2 *= Fix64.One + new Fix64(commonPropertyInfo.Value);
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Phd
		return this._0024Phd(p1, out p2);
	}

	private bool _0024qhd(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		for (int i = 0; i < _0024cx.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _0024cx.get_Item(i);
			if (commonPropertyInfo.Id == p1)
			{
				p2 *= Fix64.One - new Fix64(commonPropertyInfo.Value);
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qhd
		return this._0024qhd(p1, out p2);
	}

	private void _0024Qhd(Action<int> p1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, p1);
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qhd
		this._0024Qhd(p1);
	}

	private void _0024rhd(Action<int> p1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, p1);
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rhd
		this._0024rhd(p1);
	}

	public void _0024zBb()
	{
		DebugUtility._0024VDb("Source:" + _0024ZBb());
		foreach (CommonPropertyInfo item in _0024cx)
		{
			DebugUtility._0024VDb("Property:" + item.Id.ToString() + " Value:" + item.Value);
		}
	}

	protected string _0024ZBb()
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
