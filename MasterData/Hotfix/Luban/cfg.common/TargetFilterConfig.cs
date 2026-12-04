using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class TargetFilterConfig : BeanBase
{
	public readonly int Id;

	public readonly int FilterType;

	public readonly List<int> GamePlayTags;

	public readonly int FiterNum;

	public readonly List<int> SortParamList;

	public readonly int SortType;

	public readonly int FilterDeadEntity;

	public readonly List<int> FilterGamePlayTags;

	public readonly int FilterGamePlayTagsType;

	public readonly int ConditionGroupId;

	public readonly bool ColliderCheckType;

	public readonly int IgnoreTurret;

	public readonly List<int> ParamA;

	public readonly List<int> ParamB;

	public readonly List<int> ParamC;

	public readonly List<int> ParamD;

	public readonly List<int> ParamE;

	public readonly List<int> ParamF;

	public const int __ID__ = 2073756174;

	public TargetFilterConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		FilterType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GamePlayTags = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GamePlayTags.Add(item);
		}
		FiterNum = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		SortParamList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			SortParamList.Add(item2);
		}
		SortType = _buf.ReadInt();
		FilterDeadEntity = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		FilterGamePlayTags = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			FilterGamePlayTags.Add(item3);
		}
		FilterGamePlayTagsType = _buf.ReadInt();
		ConditionGroupId = _buf.ReadInt();
		ColliderCheckType = _buf.ReadBool();
		IgnoreTurret = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamA = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			ParamA.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamB = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			ParamB.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamC = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			ParamC.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamD = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			ParamD.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamE = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			ParamE.Add(item8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamF = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			ParamF.Add(item9);
		}
	}

	public static TargetFilterConfig DeserializeTargetFilterConfig(ByteBuf _buf)
	{
		return new TargetFilterConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2073756174;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",filterType:" + FilterType + ",gamePlayTags:" + StringUtil.CollectionToString(GamePlayTags) + ",fiterNum:" + FiterNum + ",sortParamList:" + StringUtil.CollectionToString(SortParamList) + ",sortType:" + SortType + ",filterDeadEntity:" + FilterDeadEntity + ",filterGamePlayTags:" + StringUtil.CollectionToString(FilterGamePlayTags) + ",filterGamePlayTagsType:" + FilterGamePlayTagsType + ",conditionGroupId:" + ConditionGroupId + ",ColliderCheckType:" + ColliderCheckType + ",IgnoreTurret:" + IgnoreTurret + ",paramA:" + StringUtil.CollectionToString(ParamA) + ",paramB:" + StringUtil.CollectionToString(ParamB) + ",paramC:" + StringUtil.CollectionToString(ParamC) + ",paramD:" + StringUtil.CollectionToString(ParamD) + ",paramE:" + StringUtil.CollectionToString(ParamE) + ",paramF:" + StringUtil.CollectionToString(ParamF) + ",}";
	}
}
