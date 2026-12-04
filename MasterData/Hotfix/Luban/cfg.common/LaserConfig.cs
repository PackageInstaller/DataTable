using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LaserConfig : BeanBase
{
	public readonly int Id;

	public readonly List<int> Width;

	public readonly int LifeTimeType;

	public readonly int LifeTime;

	public readonly int TickTime;

	public readonly int EffectIndex;

	public readonly int CheckBehavior;

	public readonly List<int> CheckParamA;

	public readonly List<int> CheckParamB;

	public readonly List<int> CheckParamC;

	public readonly int TickBehavior;

	public readonly List<int> TickBehaviorA;

	public readonly List<int> TickBehaviorB;

	public readonly List<int> TickBehaviorC;

	public const int __ID__ = 2054466122;

	public LaserConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Width = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Width.Add(item);
		}
		LifeTimeType = _buf.ReadInt();
		LifeTime = _buf.ReadInt();
		TickTime = _buf.ReadInt();
		EffectIndex = _buf.ReadInt();
		CheckBehavior = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		CheckParamA = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			CheckParamA.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		CheckParamB = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			CheckParamB.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		CheckParamC = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			CheckParamC.Add(item4);
		}
		TickBehavior = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		TickBehaviorA = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			TickBehaviorA.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		TickBehaviorB = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			TickBehaviorB.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		TickBehaviorC = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			TickBehaviorC.Add(item7);
		}
	}

	public static LaserConfig DeserializeLaserConfig(ByteBuf _buf)
	{
		return new LaserConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2054466122;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",width:" + StringUtil.CollectionToString(Width) + ",lifeTimeType:" + LifeTimeType + ",lifeTime:" + LifeTime + ",tickTime:" + TickTime + ",effectIndex:" + EffectIndex + ",checkBehavior:" + CheckBehavior + ",checkParamA:" + StringUtil.CollectionToString(CheckParamA) + ",checkParamB:" + StringUtil.CollectionToString(CheckParamB) + ",checkParamC:" + StringUtil.CollectionToString(CheckParamC) + ",tickBehavior:" + TickBehavior + ",tickBehaviorA:" + StringUtil.CollectionToString(TickBehaviorA) + ",tickBehaviorB:" + StringUtil.CollectionToString(TickBehaviorB) + ",tickBehaviorC:" + StringUtil.CollectionToString(TickBehaviorC) + ",}";
	}
}
