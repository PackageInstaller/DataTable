using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GameModeRules : BeanBase
{
	public readonly int Id;

	public readonly int ModeId;

	public readonly List<int> MapId;

	public readonly int? ModeLabel;

	public readonly int? ModeRules;

	public const int __ID__ = -1602015649;

	public GameModeRules(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ModeId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MapId = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			MapId.Add(item);
		}
		if (_buf.ReadBool())
		{
			ModeLabel = _buf.ReadInt();
		}
		else
		{
			ModeLabel = null;
		}
		if (_buf.ReadBool())
		{
			ModeRules = _buf.ReadInt();
		}
		else
		{
			ModeRules = null;
		}
	}

	public static GameModeRules DeserializeGameModeRules(ByteBuf _buf)
	{
		return new GameModeRules(_buf);
	}

	public override int GetTypeId()
	{
		return -1602015649;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Id:" + Id + ",ModeId:" + ModeId + ",MapId:" + StringUtil.CollectionToString(MapId) + ",ModeLabel:" + ModeLabel + ",ModeRules:" + ModeRules + ",}";
	}
}
