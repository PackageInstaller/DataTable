using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponSkin : BeanBase
{
	public readonly int Id;

	public readonly int WeaponId;

	public readonly int ResourceId;

	public readonly string WeaponName;

	public readonly int? Name;

	public readonly int? Explain;

	public readonly int Quality;

	public readonly int LIcon;

	public readonly string CardImage;

	public readonly int SIcon;

	public readonly int VideoId;

	public readonly int ListNum;

	public readonly List<int> Property;

	public readonly List<List<int>> PerformanceList;

	public readonly List<int> VariantList;

	public readonly int RandomVariantNum;

	public readonly string StageEffect;

	public readonly string GraphicEffect;

	public readonly string OverrideWeaponAnim;

	public readonly string OverrideWeaponAndChaAnim;

	public readonly string LobbyWeaponController;

	public readonly int ObtainId;

	public readonly List<int> Splinter;

	public readonly string SubTag;

	public const int __ID__ = -1331122756;

	public WeaponSkin(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		WeaponId = _buf.ReadInt();
		ResourceId = _buf.ReadInt();
		WeaponName = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		Quality = _buf.ReadInt();
		LIcon = _buf.ReadInt();
		CardImage = _buf.ReadString();
		SIcon = _buf.ReadInt();
		VideoId = _buf.ReadInt();
		ListNum = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Property = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Property.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		PerformanceList = new List<List<int>>(num2);
		for (int j = 0; j < num2; j++)
		{
			int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num3);
			for (int k = 0; k < num3; k++)
			{
				int item2 = _buf.ReadInt();
				list.Add(item2);
			}
			PerformanceList.Add(list);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		VariantList = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item3 = _buf.ReadInt();
			VariantList.Add(item3);
		}
		RandomVariantNum = _buf.ReadInt();
		StageEffect = _buf.ReadString();
		GraphicEffect = _buf.ReadString();
		OverrideWeaponAnim = _buf.ReadString();
		OverrideWeaponAndChaAnim = _buf.ReadString();
		LobbyWeaponController = _buf.ReadString();
		ObtainId = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		Splinter = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item4 = _buf.ReadInt();
			Splinter.Add(item4);
		}
		SubTag = _buf.ReadString();
	}

	public static WeaponSkin DeserializeWeaponSkin(ByteBuf _buf)
	{
		return new WeaponSkin(_buf);
	}

	public override int GetTypeId()
	{
		return -1331122756;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",WeaponId:" + WeaponId + ",ResourceId:" + ResourceId + ",WeaponName:" + WeaponName + ",name:" + Name + ",explain:" + Explain + ",quality:" + Quality + ",LIcon:" + LIcon + ",CardImage:" + CardImage + ",SIcon:" + SIcon + ",VideoId:" + VideoId + ",ListNum:" + ListNum + ",property:" + StringUtil.CollectionToString(Property) + ",PerformanceList:" + StringUtil.CollectionToString(PerformanceList) + ",VariantList:" + StringUtil.CollectionToString(VariantList) + ",RandomVariantNum:" + RandomVariantNum + ",stageEffect:" + StageEffect + ",GraphicEffect:" + GraphicEffect + ",OverrideWeaponAnim:" + OverrideWeaponAnim + ",OverrideWeaponAndChaAnim:" + OverrideWeaponAndChaAnim + ",LobbyWeaponController:" + LobbyWeaponController + ",ObtainId:" + ObtainId + ",splinter:" + StringUtil.CollectionToString(Splinter) + ",subTag:" + SubTag + ",}";
	}
}
