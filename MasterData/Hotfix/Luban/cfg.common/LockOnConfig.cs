using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LockOnConfig : BeanBase
{
	public readonly int Id;

	public readonly int TargetFilterId;

	public readonly int Radius;

	public readonly int KeepDistance;

	public readonly int MaxNum;

	public readonly int IsSetAbilityTarget;

	public readonly int BlockWhenOwnerDead;

	public readonly int LockOnType;

	public readonly List<int> ParamA;

	public readonly List<int> ParamB;

	public readonly List<int> ParamC;

	public readonly List<int> ParamD;

	public readonly List<string> ParamE;

	public const int __ID__ = -1853541489;

	public LockOnConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		TargetFilterId = _buf.ReadInt();
		Radius = _buf.ReadInt();
		KeepDistance = _buf.ReadInt();
		MaxNum = _buf.ReadInt();
		IsSetAbilityTarget = _buf.ReadInt();
		BlockWhenOwnerDead = _buf.ReadInt();
		LockOnType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamA = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ParamA.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamB = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			ParamB.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamC = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			ParamC.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamD = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			ParamD.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamE = new List<string>(num5);
		for (int m = 0; m < num5; m++)
		{
			string item5 = _buf.ReadString();
			ParamE.Add(item5);
		}
	}

	public static LockOnConfig DeserializeLockOnConfig(ByteBuf _buf)
	{
		return new LockOnConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1853541489;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",TargetFilterId:" + TargetFilterId + ",Radius:" + Radius + ",KeepDistance:" + KeepDistance + ",MaxNum:" + MaxNum + ",IsSetAbilityTarget:" + IsSetAbilityTarget + ",BlockWhenOwnerDead:" + BlockWhenOwnerDead + ",LockOnType:" + LockOnType + ",paramA:" + StringUtil.CollectionToString(ParamA) + ",paramB:" + StringUtil.CollectionToString(ParamB) + ",paramC:" + StringUtil.CollectionToString(ParamC) + ",paramD:" + StringUtil.CollectionToString(ParamD) + ",paramE:" + StringUtil.CollectionToString(ParamE) + ",}";
	}
}
