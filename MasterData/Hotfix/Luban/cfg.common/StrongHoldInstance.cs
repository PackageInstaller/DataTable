using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class StrongHoldInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int? Name;

	public readonly int Difficulty;

	public readonly List<int> LevelMissionGroups;

	public readonly float ActiveShutDownTime;

	public readonly bool StateBackClear;

	public readonly string RootPath;

	public readonly int PlayerEnterTip;

	public readonly int PlayerExitTip;

	public readonly int MissionClearTip;

	public const int __ID__ = -1056134226;

	public StrongHoldInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		Difficulty = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LevelMissionGroups = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			LevelMissionGroups.Add(item);
		}
		ActiveShutDownTime = _buf.ReadFloat();
		StateBackClear = _buf.ReadBool();
		RootPath = _buf.ReadString();
		PlayerEnterTip = _buf.ReadInt();
		PlayerExitTip = _buf.ReadInt();
		MissionClearTip = _buf.ReadInt();
	}

	public static StrongHoldInstance DeserializeStrongHoldInstance(ByteBuf _buf)
	{
		return new StrongHoldInstance(_buf);
	}

	public override int GetTypeId()
	{
		return -1056134226;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",name:" + Name + ",difficulty:" + Difficulty + ",levelMissionGroups:" + StringUtil.CollectionToString(LevelMissionGroups) + ",ActiveShutDownTime:" + ActiveShutDownTime + ",StateBackClear:" + StateBackClear + ",RootPath:" + RootPath + ",playerEnterTip:" + PlayerEnterTip + ",playerExitTip:" + PlayerExitTip + ",missionClearTip:" + MissionClearTip + ",}";
	}
}
