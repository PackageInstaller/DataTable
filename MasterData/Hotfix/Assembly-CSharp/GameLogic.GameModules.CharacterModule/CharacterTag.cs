using System;
using UnityEngine;

namespace GameLogic.GameModules.CharacterModule;

[Serializable]
public class CharacterTag
{
	[SerializeField]
	private int _value;

	public static CharacterTag Zero => new CharacterTag();

	public int Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public CharacterTag Add(params TagEnum[] charTags)
	{
		for (int i = 0; i < charTags.Length; i++)
		{
			Value |= 1 << (int)charTags[i];
		}
		return this;
	}

	public void Add(CharacterTag another)
	{
		_value |= another._value;
	}

	public void Remove(params TagEnum[] charTags)
	{
		for (int i = 0; i < charTags.Length; i++)
		{
			Value &= ~(1 << (int)charTags[i]);
		}
	}

	public bool Check(TagEnum charTag)
	{
		return (Value & (1 << (int)charTag)) != 0;
	}

	public bool Check(params TagEnum[] charTags)
	{
		int num = 0;
		for (int i = 0; i < charTags.Length; i++)
		{
			num |= 1 << (int)charTags[i];
		}
		return (Value & num) != 0;
	}

	public bool Check(CharacterTag another)
	{
		return (Value & another.Value) != 0;
	}
}
