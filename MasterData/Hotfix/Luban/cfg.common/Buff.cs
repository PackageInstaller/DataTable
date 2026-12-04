using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Buff : BeanBase
{
	public readonly int Id;

	public readonly string DisPlayName;

	public readonly string DisPlayDescribe;

	public readonly string BuffIcon;

	public readonly int Priority;

	public readonly int MaxStack;

	public readonly bool BIsPermanent;

	public readonly int TickTime;

	public readonly int StackDuration;

	public readonly List<int> GamePlayTags;

	public readonly string Note;

	public readonly int BuffRemoveProxy;

	public readonly int BuffAddProxy;

	public readonly int LogicID;

	public readonly List<int> LogicParamA;

	public readonly List<int> LogicParamB;

	public readonly List<int> LogicParamC;

	public readonly List<int> LogicParamD;

	public readonly List<int> LogicParamE;

	public readonly List<int> EffectParamA;

	public readonly List<int> EffectParamB;

	public readonly List<int> EffectParamC;

	public readonly List<int> EffectParamD;

	public readonly List<int> EffectParamE;

	public const int __ID__ = -1971499370;

	public Buff(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DisPlayName = _buf.ReadString();
		DisPlayDescribe = _buf.ReadString();
		BuffIcon = _buf.ReadString();
		Priority = _buf.ReadInt();
		MaxStack = _buf.ReadInt();
		BIsPermanent = _buf.ReadBool();
		TickTime = _buf.ReadInt();
		StackDuration = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GamePlayTags = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GamePlayTags.Add(item);
		}
		Note = _buf.ReadString();
		BuffRemoveProxy = _buf.ReadInt();
		BuffAddProxy = _buf.ReadInt();
		LogicID = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamA = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			LogicParamA.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamB = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			LogicParamB.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamC = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			LogicParamC.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamD = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			LogicParamD.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamE = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			LogicParamE.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamA = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			EffectParamA.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamB = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			EffectParamB.Add(item8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamC = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			EffectParamC.Add(item9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamD = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item10 = _buf.ReadInt();
			EffectParamD.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamE = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item11 = _buf.ReadInt();
			EffectParamE.Add(item11);
		}
	}

	public static Buff DeserializeBuff(ByteBuf _buf)
	{
		return new Buff(_buf);
	}

	public override int GetTypeId()
	{
		return -1971499370;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",DisPlayName:" + DisPlayName + ",DisPlayDescribe:" + DisPlayDescribe + ",BuffIcon:" + BuffIcon + ",Priority:" + Priority + ",MaxStack:" + MaxStack + ",bIsPermanent:" + BIsPermanent + ",TickTime:" + TickTime + ",StackDuration:" + StackDuration + ",GamePlayTags:" + StringUtil.CollectionToString(GamePlayTags) + ",Note:" + Note + ",BuffRemoveProxy:" + BuffRemoveProxy + ",BuffAddProxy:" + BuffAddProxy + ",LogicID:" + LogicID + ",LogicParamA:" + StringUtil.CollectionToString(LogicParamA) + ",LogicParamB:" + StringUtil.CollectionToString(LogicParamB) + ",LogicParamC:" + StringUtil.CollectionToString(LogicParamC) + ",LogicParamD:" + StringUtil.CollectionToString(LogicParamD) + ",LogicParamE:" + StringUtil.CollectionToString(LogicParamE) + ",EffectParamA:" + StringUtil.CollectionToString(EffectParamA) + ",EffectParamB:" + StringUtil.CollectionToString(EffectParamB) + ",EffectParamC:" + StringUtil.CollectionToString(EffectParamC) + ",EffectParamD:" + StringUtil.CollectionToString(EffectParamD) + ",EffectParamE:" + StringUtil.CollectionToString(EffectParamE) + ",}";
	}
}
