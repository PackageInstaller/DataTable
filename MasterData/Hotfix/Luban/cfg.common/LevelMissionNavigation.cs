using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelMissionNavigation : BeanBase
{
	public readonly int ID;

	public readonly int DirectionTargetType;

	public readonly int NavLimitNum;

	public readonly int LifeType;

	public readonly int LifeParamInt;

	public readonly List<string> Icon;

	public readonly string NavigateLine;

	public readonly List<float> TargetShift;

	public readonly int CompleteNaviRange;

	public readonly int? Spedesc;

	public readonly int DisplayType;

	public readonly int ActiveDistance;

	public const int __ID__ = -394094305;

	public LevelMissionNavigation(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		DirectionTargetType = _buf.ReadInt();
		NavLimitNum = _buf.ReadInt();
		LifeType = _buf.ReadInt();
		LifeParamInt = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Icon = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			Icon.Add(item);
		}
		NavigateLine = _buf.ReadString();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TargetShift = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			TargetShift.Add(item2);
		}
		CompleteNaviRange = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Spedesc = _buf.ReadInt();
		}
		else
		{
			Spedesc = null;
		}
		DisplayType = _buf.ReadInt();
		ActiveDistance = _buf.ReadInt();
	}

	public static LevelMissionNavigation DeserializeLevelMissionNavigation(ByteBuf _buf)
	{
		return new LevelMissionNavigation(_buf);
	}

	public override int GetTypeId()
	{
		return -394094305;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",DirectionTargetType:" + DirectionTargetType + ",navLimitNum:" + NavLimitNum + ",lifeType:" + LifeType + ",lifeParamInt:" + LifeParamInt + ",Icon:" + StringUtil.CollectionToString(Icon) + ",navigateLine:" + NavigateLine + ",TargetShift:" + StringUtil.CollectionToString(TargetShift) + ",CompleteNaviRange:" + CompleteNaviRange + ",Spedesc:" + Spedesc + ",DisplayType:" + DisplayType + ",ActiveDistance:" + ActiveDistance + ",}";
	}
}
