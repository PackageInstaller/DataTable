using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AITeamConfig : BeanBase
{
	public readonly int Id;

	public readonly int? Name;

	public readonly bool IfShow;

	public readonly List<int> AiRoleId;

	public const int __ID__ = 1912029546;

	public AITeamConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		IfShow = _buf.ReadBool();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		AiRoleId = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			AiRoleId.Add(item);
		}
	}

	public static AITeamConfig DeserializeAITeamConfig(ByteBuf _buf)
	{
		return new AITeamConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1912029546;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Name:" + Name + ",IfShow:" + IfShow + ",aiRoleId:" + StringUtil.CollectionToString(AiRoleId) + ",}";
	}
}
