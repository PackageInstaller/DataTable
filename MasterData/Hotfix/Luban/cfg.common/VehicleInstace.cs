using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class VehicleInstace : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly HashSet<int> LegalEntityType;

	public readonly string ServerResPath;

	public readonly string ClientResPath;

	public readonly int ShowMap;

	public readonly int ShowMapIcon;

	public readonly int IconRender;

	public const int __ID__ = -1561572812;

	public VehicleInstace(ByteBuf _buf)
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
		ServerResPath = _buf.ReadString();
		ClientResPath = _buf.ReadString();
		ShowMap = _buf.ReadInt();
		ShowMapIcon = _buf.ReadInt();
		IconRender = _buf.ReadInt();
	}

	public static VehicleInstace DeserializeVehicleInstace(ByteBuf _buf)
	{
		return new VehicleInstace(_buf);
	}

	public override int GetTypeId()
	{
		return -1561572812;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",legalEntityType:" + StringUtil.CollectionToString(LegalEntityType) + ",serverResPath:" + ServerResPath + ",clientResPath:" + ClientResPath + ",showMap:" + ShowMap + ",showMapIcon:" + ShowMapIcon + ",iconRender:" + IconRender + ",}";
	}
}
