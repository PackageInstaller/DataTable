using System.Collections.Generic;
using Google.Protobuf.Reflection;
using ProtoBuf;

namespace Protocal.ExOptions;

public static class Extensions
{
	public static string GetReq(this EnumValueOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<string>(obj, 51000);
		}
		return null;
	}

	public static void SetReq(this EnumValueOptions obj, string value)
	{
		Extensible.AppendValue(obj, 51000, value);
	}

	public static string GetRsp(this EnumValueOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<string>(obj, 51001);
		}
		return null;
	}

	public static void SetRsp(this EnumValueOptions obj, string value)
	{
		Extensible.AppendValue(obj, 51001, value);
	}

	public static string GetDesc(this EnumValueOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<string>(obj, 51002);
		}
		return null;
	}

	public static void SetDesc(this EnumValueOptions obj, string value)
	{
		Extensible.AppendValue(obj, 51002, value);
	}

	public static bool GetMsgToServer(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52000);
		}
		return false;
	}

	public static void SetMsgToServer(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52000, value);
	}

	public static bool GetRedisExport(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52001);
		}
		return false;
	}

	public static void SetRedisExport(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52001, value);
	}

	public static bool GetSaveBlob(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52003);
		}
		return false;
	}

	public static void SetSaveBlob(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52003, value);
	}

	public static string GetUpdateKey(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<string>(obj, 52004);
		}
		return null;
	}

	public static void SetUpdateKey(this MessageOptions obj, string value)
	{
		Extensible.AppendValue(obj, 52004, value);
	}

	public static bool GetShard(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52005);
		}
		return false;
	}

	public static void SetShard(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52005, value);
	}

	public static bool GetGlobalOne(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52006);
		}
		return false;
	}

	public static void SetGlobalOne(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52006, value);
	}

	public static bool GetWholePack(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52007);
		}
		return false;
	}

	public static void SetWholePack(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52007, value);
	}

	public static bool GetRowHash(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52008);
		}
		return false;
	}

	public static void SetRowHash(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52008, value);
	}

	public static bool GetTtl(this MessageOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 52009);
		}
		return false;
	}

	public static void SetTtl(this MessageOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 52009, value);
	}

	public static bool GetKey(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53000);
		}
		return false;
	}

	public static void SetKey(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53000, value);
	}

	public static bool GetFieldToServer(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53001);
		}
		return false;
	}

	public static void SetFieldToServer(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53001, value);
	}

	public static bool GetNotSave(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53002);
		}
		return false;
	}

	public static void SetNotSave(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53002, value);
	}

	public static bool GetPk(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53003);
		}
		return false;
	}

	public static void SetPk(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53003, value);
	}

	public static bool GetNeedMap(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53004);
		}
		return false;
	}

	public static void SetNeedMap(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53004, value);
	}

	public static uint GetRepeatMaxSize(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<uint>(obj, 53005);
		}
		return 0u;
	}

	public static void SetRepeatMaxSize(this FieldOptions obj, uint value)
	{
		Extensible.AppendValue(obj, 53005, value);
	}

	public static bool GetUniqueIndex(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53006);
		}
		return false;
	}

	public static void SetUniqueIndex(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53006, value);
	}

	public static bool GetNormalIndex(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53007);
		}
		return false;
	}

	public static void SetNormalIndex(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53007, value);
	}

	public static bool GetAutoIncr(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53008);
		}
		return false;
	}

	public static void SetAutoIncr(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53008, value);
	}

	public static IEnumerable<uint> GetCompositeIndexs(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValues<uint>(obj, 53009);
		}
		return null;
	}

	public static void AddCompositeIndexs(this FieldOptions obj, uint value)
	{
		Extensible.AppendValue(obj, 53009, value);
	}

	public static uint GetDbLen(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<uint>(obj, 53010);
		}
		return 0u;
	}

	public static void SetDbLen(this FieldOptions obj, uint value)
	{
		Extensible.AppendValue(obj, 53010, value);
	}

	public static bool GetSqlOnly(this FieldOptions obj)
	{
		if (obj != null)
		{
			return Extensible.GetValue<bool>(obj, 53011);
		}
		return false;
	}

	public static void SetSqlOnly(this FieldOptions obj, bool value)
	{
		Extensible.AppendValue(obj, 53011, value);
	}
}
