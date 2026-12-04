using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class SettingStaticConfig : BeanBase
{
	public readonly string Key;

	public readonly int? TitleName;

	public readonly int? TipsName;

	public readonly float MaxValue;

	public readonly bool Hide;

	public readonly Dictionary<string, int> PreKey;

	public readonly int PreKeyParam;

	public readonly bool IsControlOther;

	public readonly int SettingScope;

	public const int __ID__ = 1534266109;

	public SettingStaticConfig(ByteBuf _buf)
	{
		Key = _buf.ReadString();
		if (_buf.ReadBool())
		{
			TitleName = _buf.ReadInt();
		}
		else
		{
			TitleName = null;
		}
		if (_buf.ReadBool())
		{
			TipsName = _buf.ReadInt();
		}
		else
		{
			TipsName = null;
		}
		MaxValue = _buf.ReadFloat();
		Hide = _buf.ReadBool();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PreKey = new Dictionary<string, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			int value = _buf.ReadInt();
			PreKey.Add(key, value);
		}
		PreKeyParam = _buf.ReadInt();
		IsControlOther = _buf.ReadBool();
		SettingScope = _buf.ReadInt();
	}

	public static SettingStaticConfig DeserializeSettingStaticConfig(ByteBuf _buf)
	{
		return new SettingStaticConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1534266109;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ key:" + Key + ",titleName:" + TitleName + ",tipsName:" + TipsName + ",maxValue:" + MaxValue + ",hide:" + Hide + ",preKey:" + StringUtil.CollectionToString(PreKey) + ",preKeyParam:" + PreKeyParam + ",isControlOther:" + IsControlOther + ",settingScope:" + SettingScope + ",}";
	}
}
