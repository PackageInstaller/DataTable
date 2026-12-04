using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ChainLightningConfig : BeanBase
{
	public readonly int Id;

	public readonly string Note;

	public readonly int MaxJumpTimes;

	public readonly int SingleJumpDelayTime;

	public readonly int JumpSearchFuncId;

	public readonly int JumpSearchSortType;

	public readonly int ChainEffectIndex;

	public readonly string ChainEffectSocketName;

	public readonly int ApplyEffectId;

	public readonly List<int> EffectParamA;

	public readonly List<int> EffectParamB;

	public readonly List<int> EffectParamC;

	public const int __ID__ = 2126283246;

	public ChainLightningConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Note = _buf.ReadString();
		MaxJumpTimes = _buf.ReadInt();
		SingleJumpDelayTime = _buf.ReadInt();
		JumpSearchFuncId = _buf.ReadInt();
		JumpSearchSortType = _buf.ReadInt();
		ChainEffectIndex = _buf.ReadInt();
		ChainEffectSocketName = _buf.ReadString();
		ApplyEffectId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamA = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			EffectParamA.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamB = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EffectParamB.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectParamC = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			EffectParamC.Add(item3);
		}
	}

	public static ChainLightningConfig DeserializeChainLightningConfig(ByteBuf _buf)
	{
		return new ChainLightningConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2126283246;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Note:" + Note + ",MaxJumpTimes:" + MaxJumpTimes + ",SingleJumpDelayTime:" + SingleJumpDelayTime + ",JumpSearchFuncId:" + JumpSearchFuncId + ",JumpSearchSortType:" + JumpSearchSortType + ",ChainEffectIndex:" + ChainEffectIndex + ",ChainEffectSocketName:" + ChainEffectSocketName + ",ApplyEffectId:" + ApplyEffectId + ",EffectParamA:" + StringUtil.CollectionToString(EffectParamA) + ",EffectParamB:" + StringUtil.CollectionToString(EffectParamB) + ",EffectParamC:" + StringUtil.CollectionToString(EffectParamC) + ",}";
	}
}
