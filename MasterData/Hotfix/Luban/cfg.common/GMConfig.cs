using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GMConfig : BeanBase
{
	public readonly string Name;

	public readonly bool ShowCustomize;

	public readonly string HandlerDes;

	public readonly string Handler;

	public readonly List<string> ParamList;

	public readonly int GrayUseable;

	public readonly string Desc;

	public const int __ID__ = -540183445;

	public GMConfig(ByteBuf _buf)
	{
		Name = _buf.ReadString();
		ShowCustomize = _buf.ReadBool();
		HandlerDes = _buf.ReadString();
		Handler = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamList = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			ParamList.Add(item);
		}
		GrayUseable = _buf.ReadInt();
		Desc = _buf.ReadString();
	}

	public static GMConfig DeserializeGMConfig(ByteBuf _buf)
	{
		return new GMConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -540183445;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ name:" + Name + ",showCustomize:" + ShowCustomize + ",handlerDes:" + HandlerDes + ",handler:" + Handler + ",paramList:" + StringUtil.CollectionToString(ParamList) + ",grayUseable:" + GrayUseable + ",desc:" + Desc + ",}";
	}
}
