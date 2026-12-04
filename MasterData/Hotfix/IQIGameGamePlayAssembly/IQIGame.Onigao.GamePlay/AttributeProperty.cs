using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class AttributeProperty
{
	public int lv;

	public int guid;

	private readonly int[] _baseProperty = new int[46];

	private readonly int[] _percentProperty = new int[46];

	private readonly int[] _addProperty = new int[46];

	private readonly LFloat[] _outProperty = new LFloat[46];

	private static readonly Dictionary<EAttributeType, EAttributeType> MaxValuePair;

	static AttributeProperty()
	{
		MaxValuePair = new Dictionary<EAttributeType, EAttributeType>();
		MaxValuePair.set_Item(EAttributeType.MaxHp, EAttributeType.Hp);
		MaxValuePair.set_Item(EAttributeType.MaxSP, EAttributeType.SP);
	}

	public LFloat Get(EAttributeType type)
	{
		return _outProperty[(int)type];
	}

	public (int, int, int) GetAttributeDetail(EAttributeType type)
	{
		return (_baseProperty[(int)type], _percentProperty[(int)type], _addProperty[(int)type]);
	}

	public void Set(EAttributeType type, int value, EAttributeAddType addType = EAttributeAddType.Base)
	{
		int num = (int)type;
		int[] array = _baseProperty;
		switch (addType)
		{
		case EAttributeAddType.Percent:
			array = _percentProperty;
			break;
		case EAttributeAddType.Add:
			array = _addProperty;
			break;
		}
		if (num < 0 || num >= 46)
		{
			LogGame.LogError("属性越界" + num);
			return;
		}
		if (addType == EAttributeAddType.Base && type == EAttributeType.MaxHp)
		{
			value = Math.Max(value, 1);
		}
		array[num] = value;
		Refresh(num, addType == EAttributeAddType.Base);
	}

	public void Add(EAttributeType type, int value)
	{
		int num = (int)type;
		if (num < 0 || num >= 46)
		{
			LogGame.LogError("属性越界" + num);
			return;
		}
		_addProperty[num] += value;
		Refresh(num);
	}

	public void AddPercent(EAttributeType type, int value)
	{
		int num = (int)type;
		_percentProperty[num] += value;
		if (num < 0 || num >= 46)
		{
			LogGame.LogError("属性越界" + num);
		}
		else
		{
			Refresh(num);
		}
	}

	private void Refresh(int index, bool setPanel = false)
	{
		LFloat a = _baseProperty[index].ToLFloat() * (new LFloat(isUseRawVal: true, _percentProperty[index]) + LFloat.one) + _addProperty[index];
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(index);
		if (cfgAttribute == null)
		{
			return;
		}
		LFloat min = cfgAttribute.Min.ToLFloat();
		LFloat max = cfgAttribute.Max.ToLFloat();
		a = LMath.Clamp(a, min, max);
		if (MaxValuePair.TryGetValue((EAttributeType)index, out var value))
		{
			_addProperty[(int)value] = LMath.Clamp(_addProperty[(int)value].ToLFloat(), LFloat.zero, a).ToInt();
			Refresh((int)value);
		}
		LFloat lFloat = _outProperty[index];
		_outProperty[index] = a;
		if (!setPanel && index == 2)
		{
			LFloat lFloat2 = a;
			if (lFloat2 > lFloat)
			{
				int value2 = LMath.Clamp(_addProperty[1] + (lFloat2 - lFloat).ToInt(), 0, Get(EAttributeType.MaxHp).ToInt());
				Set(EAttributeType.Hp, value2, EAttributeAddType.Add);
			}
		}
	}

	public void Initialize(int[] attrValue, int lv, int guid)
	{
		Clear();
		this.lv = lv;
		this.guid = guid;
		int num = Math.Min(attrValue.Length, 46);
		for (int i = 1; i < num; i++)
		{
			EAttributeType eAttributeType = (EAttributeType)i;
			if (eAttributeType == EAttributeType.Hp || eAttributeType == EAttributeType.SP)
			{
				Add(eAttributeType, attrValue[i]);
			}
			else
			{
				Set(eAttributeType, attrValue[i]);
			}
		}
	}

	public void Initialize(IReadOnlyList<int> rAttr, int lv, int guid)
	{
		Initialize(rAttr.ToArray(), lv, guid);
	}

	private void Clear()
	{
		lv = 0;
		for (int i = 0; i < _addProperty.Length; i++)
		{
			_addProperty[i] = 0;
		}
		for (int j = 0; j < _percentProperty.Length; j++)
		{
			_percentProperty[j] = 0;
		}
	}
}
