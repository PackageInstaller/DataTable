using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponSkinsPerformance : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly string Animation;

	public readonly Dictionary<int, Dictionary<int, string>> KillPhases;

	public readonly Dictionary<int, Dictionary<int, string>> KillPhasesL;

	public readonly Dictionary<int, string> Effect;

	public readonly Dictionary<int, string> EffectL;

	public readonly float CyclingCD;

	public readonly string Voice;

	public readonly int Explain;

	public readonly List<float> Transform;

	public const int __ID__ = 675280249;

	public WeaponSkinsPerformance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		Animation = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		KillPhases = new Dictionary<int, Dictionary<int, string>>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			Dictionary<int, string> dictionary = new Dictionary<int, string>(num2 * 3 / 2);
			for (int j = 0; j < num2; j++)
			{
				int key2 = _buf.ReadInt();
				string value = _buf.ReadString();
				dictionary.Add(key2, value);
			}
			KillPhases.Add(key, dictionary);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		KillPhasesL = new Dictionary<int, Dictionary<int, string>>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key3 = _buf.ReadInt();
			int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
			Dictionary<int, string> dictionary2 = new Dictionary<int, string>(num4 * 3 / 2);
			for (int l = 0; l < num4; l++)
			{
				int key4 = _buf.ReadInt();
				string value2 = _buf.ReadString();
				dictionary2.Add(key4, value2);
			}
			KillPhasesL.Add(key3, dictionary2);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		Effect = new Dictionary<int, string>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			int key5 = _buf.ReadInt();
			string value3 = _buf.ReadString();
			Effect.Add(key5, value3);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectL = new Dictionary<int, string>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			int key6 = _buf.ReadInt();
			string value4 = _buf.ReadString();
			EffectL.Add(key6, value4);
		}
		CyclingCD = _buf.ReadFloat();
		Voice = _buf.ReadString();
		Explain = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		Transform = new List<float>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			float item = _buf.ReadFloat();
			Transform.Add(item);
		}
	}

	public static WeaponSkinsPerformance DeserializeWeaponSkinsPerformance(ByteBuf _buf)
	{
		return new WeaponSkinsPerformance(_buf);
	}

	public override int GetTypeId()
	{
		return 675280249;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",animation:" + Animation + ",KillPhases:" + StringUtil.CollectionToString(KillPhases) + ",KillPhasesL:" + StringUtil.CollectionToString(KillPhasesL) + ",effect:" + StringUtil.CollectionToString(Effect) + ",effectL:" + StringUtil.CollectionToString(EffectL) + ",CyclingCD:" + CyclingCD + ",voice:" + Voice + ",explain:" + Explain + ",transform:" + StringUtil.CollectionToString(Transform) + ",}";
	}
}
