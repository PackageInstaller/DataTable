using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class Guide : BeanBase
{
	public readonly int GroupId;

	public readonly int TypeId;

	public readonly List<int> PreGroup;

	public readonly int PostGroup;

	public readonly bool Examine;

	public readonly bool IsBranch;

	public readonly bool Instantly;

	public readonly int TargetGameMode;

	public const int __ID__ = 1761601273;

	public Guide(ByteBuf _buf)
	{
		GroupId = _buf.ReadInt();
		TypeId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PreGroup = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			PreGroup.Add(item);
		}
		PostGroup = _buf.ReadInt();
		Examine = _buf.ReadBool();
		IsBranch = _buf.ReadBool();
		Instantly = _buf.ReadBool();
		TargetGameMode = _buf.ReadInt();
	}

	public static Guide DeserializeGuide(ByteBuf _buf)
	{
		return new Guide(_buf);
	}

	public override int GetTypeId()
	{
		return 1761601273;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ groupId:" + GroupId + ",typeId:" + TypeId + ",preGroup:" + StringUtil.CollectionToString(PreGroup) + ",postGroup:" + PostGroup + ",examine:" + Examine + ",IsBranch:" + IsBranch + ",Instantly:" + Instantly + ",targetGameMode:" + TargetGameMode + ",}";
	}
}
