using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SettingLayoutConfig : BeanBase
{
	public readonly string UIControlType;

	public readonly int GroupId;

	public readonly List<float> RealPivot;

	public readonly EAnchorTypeEnum AnchorType;

	public readonly float PosX;

	public readonly float PosY;

	public readonly float Scale;

	public readonly float Alpha;

	public readonly bool IsInvisible;

	public const int __ID__ = -2062114599;

	public SettingLayoutConfig(ByteBuf _buf)
	{
		UIControlType = _buf.ReadString();
		GroupId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RealPivot = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			RealPivot.Add(item);
		}
		AnchorType = (EAnchorTypeEnum)_buf.ReadInt();
		PosX = _buf.ReadFloat();
		PosY = _buf.ReadFloat();
		Scale = _buf.ReadFloat();
		Alpha = _buf.ReadFloat();
		IsInvisible = _buf.ReadBool();
	}

	public static SettingLayoutConfig DeserializeSettingLayoutConfig(ByteBuf _buf)
	{
		return new SettingLayoutConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -2062114599;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ UIControlType:" + UIControlType + ",GroupId:" + GroupId + ",RealPivot:" + StringUtil.CollectionToString(RealPivot) + ",AnchorType:" + AnchorType.ToString() + ",PosX:" + PosX + ",PosY:" + PosY + ",Scale:" + Scale + ",Alpha:" + Alpha + ",IsInvisible:" + IsInvisible + ",}";
	}
}
