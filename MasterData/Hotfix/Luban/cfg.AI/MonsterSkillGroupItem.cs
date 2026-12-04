using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using UnityEngine;

namespace cfg.AI;

public sealed class MonsterSkillGroupItem : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int SkillGroupId;

	public readonly List<int> EffectIndexList;

	public readonly List<int> EffectHangPointList;

	public readonly List<Vector3> EffectScaleList;

	public const int __ID__ = -675213323;

	public MonsterSkillGroupItem(ByteBuf _buf)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		SkillGroupId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectIndexList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			EffectIndexList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectHangPointList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EffectHangPointList.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectScaleList = new List<Vector3>(num3);
		for (int k = 0; k < num3; k++)
		{
			Vector3 item3 = ExternalTypeUtil.NewVector3(vec3.Deserializevec3(_buf));
			EffectScaleList.Add(item3);
		}
	}

	public static MonsterSkillGroupItem DeserializeMonsterSkillGroupItem(ByteBuf _buf)
	{
		return new MonsterSkillGroupItem(_buf);
	}

	public override int GetTypeId()
	{
		return -675213323;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",skillGroupId:" + SkillGroupId + ",effectIndexList:" + StringUtil.CollectionToString(EffectIndexList) + ",effectHangPointList:" + StringUtil.CollectionToString(EffectHangPointList) + ",effectScaleList:" + StringUtil.CollectionToString(EffectScaleList) + ",}";
	}
}
