using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class DriftPlatformInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly HashSet<int> LegalEntityType;

	public readonly List<int> BDList;

	public readonly bool DefaultAddNavMesh;

	public readonly string ServerResPath;

	public readonly string ClientResPath;

	public readonly int ShowMap;

	public readonly int ShowMapIcon;

	public readonly int IconRender;

	public const int __ID__ = -720398322;

	public DriftPlatformInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LegalEntityType = new HashSet<int>();
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			LegalEntityType.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			BDList.Add(item2);
		}
		DefaultAddNavMesh = _buf.ReadBool();
		ServerResPath = _buf.ReadString();
		ClientResPath = _buf.ReadString();
		ShowMap = _buf.ReadInt();
		ShowMapIcon = _buf.ReadInt();
		IconRender = _buf.ReadInt();
	}

	public static DriftPlatformInstance DeserializeDriftPlatformInstance(ByteBuf _buf)
	{
		return new DriftPlatformInstance(_buf);
	}

	public override int GetTypeId()
	{
		return -720398322;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",legalEntityType:" + StringUtil.CollectionToString(LegalEntityType) + ",BDList:" + StringUtil.CollectionToString(BDList) + ",DefaultAddNavMesh:" + DefaultAddNavMesh + ",serverResPath:" + ServerResPath + ",clientResPath:" + ClientResPath + ",showMap:" + ShowMap + ",showMapIcon:" + ShowMapIcon + ",iconRender:" + IconRender + ",}";
	}
}
