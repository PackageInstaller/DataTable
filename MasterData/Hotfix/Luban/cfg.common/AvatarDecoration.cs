using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AvatarDecoration : BeanBase
{
	public readonly int Id;

	public readonly string ResourceName;

	public readonly string LobbyResourceName;

	public readonly List<int> SocketList;

	public readonly List<int> UniversalTag;

	public readonly int BasicSequence;

	public readonly int ListIcon;

	public readonly int Name;

	public readonly int? Explain;

	public readonly int Quality;

	public readonly int Limit;

	public readonly List<string> EffectSocket;

	public readonly List<int> EffectId;

	public readonly List<float> DefaultLocation;

	public readonly int ObtainId;

	public const int __ID__ = -58463060;

	public AvatarDecoration(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ResourceName = _buf.ReadString();
		LobbyResourceName = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		SocketList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			SocketList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		UniversalTag = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			UniversalTag.Add(item2);
		}
		BasicSequence = _buf.ReadInt();
		ListIcon = _buf.ReadInt();
		Name = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		Quality = _buf.ReadInt();
		Limit = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectSocket = new List<string>(num3);
		for (int k = 0; k < num3; k++)
		{
			string item3 = _buf.ReadString();
			EffectSocket.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectId = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			EffectId.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		DefaultLocation = new List<float>(num5);
		for (int m = 0; m < num5; m++)
		{
			float item5 = _buf.ReadFloat();
			DefaultLocation.Add(item5);
		}
		ObtainId = _buf.ReadInt();
	}

	public static AvatarDecoration DeserializeAvatarDecoration(ByteBuf _buf)
	{
		return new AvatarDecoration(_buf);
	}

	public override int GetTypeId()
	{
		return -58463060;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ResourceName:" + ResourceName + ",LobbyResourceName:" + LobbyResourceName + ",SocketList:" + StringUtil.CollectionToString(SocketList) + ",UniversalTag:" + StringUtil.CollectionToString(UniversalTag) + ",BasicSequence:" + BasicSequence + ",ListIcon:" + ListIcon + ",name:" + Name + ",explain:" + Explain + ",quality:" + Quality + ",limit:" + Limit + ",EffectSocket:" + StringUtil.CollectionToString(EffectSocket) + ",EffectId:" + StringUtil.CollectionToString(EffectId) + ",DefaultLocation:" + StringUtil.CollectionToString(DefaultLocation) + ",ObtainId:" + ObtainId + ",}";
	}
}
