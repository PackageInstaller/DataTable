using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class RoleSkin : BeanBase
{
	public readonly int Id;

	public readonly int RoleId;

	public readonly int AvatarId;

	public readonly int? Name;

	public readonly int? Explain;

	public readonly int Quality;

	public readonly int VideoId;

	public readonly int ListNum;

	public readonly string CardImage;

	public readonly List<int> Property;

	public readonly List<List<int>> PerformanceList;

	public readonly int ObtainId;

	public readonly string SubTag;

	public readonly List<int> SpecialForm;

	public readonly float Duration;

	public readonly int SpecialVFX;

	public readonly float[] VFXBiasPosition;

	public readonly List<float> VFXLobbyTransform;

	public readonly string TimelineLobby;

	public readonly List<float> Track;

	public const int __ID__ = -1569991722;

	public RoleSkin(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		RoleId = _buf.ReadInt();
		AvatarId = _buf.ReadInt();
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
		VideoId = _buf.ReadInt();
		ListNum = _buf.ReadInt();
		CardImage = _buf.ReadString();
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
		ObtainId = _buf.ReadInt();
		SubTag = _buf.ReadString();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		SpecialForm = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item3 = _buf.ReadInt();
			SpecialForm.Add(item3);
		}
		Duration = _buf.ReadFloat();
		SpecialVFX = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXBiasPosition = new float[num5];
		for (int m = 0; m < num5; m++)
		{
			float num6 = _buf.ReadFloat();
			VFXBiasPosition[m] = num6;
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXLobbyTransform = new List<float>(num7);
		for (int n = 0; n < num7; n++)
		{
			float item4 = _buf.ReadFloat();
			VFXLobbyTransform.Add(item4);
		}
		TimelineLobby = _buf.ReadString();
		int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
		Track = new List<float>(num8);
		for (int num9 = 0; num9 < num8; num9++)
		{
			float item5 = _buf.ReadFloat();
			Track.Add(item5);
		}
	}

	public static RoleSkin DeserializeRoleSkin(ByteBuf _buf)
	{
		return new RoleSkin(_buf);
	}

	public override int GetTypeId()
	{
		return -1569991722;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",RoleId:" + RoleId + ",AvatarId:" + AvatarId + ",name:" + Name + ",explain:" + Explain + ",quality:" + Quality + ",VideoId:" + VideoId + ",ListNum:" + ListNum + ",CardImage:" + CardImage + ",property:" + StringUtil.CollectionToString(Property) + ",PerformanceList:" + StringUtil.CollectionToString(PerformanceList) + ",ObtainId:" + ObtainId + ",subTag:" + SubTag + ",SpecialForm:" + StringUtil.CollectionToString(SpecialForm) + ",Duration:" + Duration + ",SpecialVFX:" + SpecialVFX + ",VFXBiasPosition:" + StringUtil.CollectionToString(VFXBiasPosition) + ",VFXLobbyTransform:" + StringUtil.CollectionToString(VFXLobbyTransform) + ",TimelineLobby:" + TimelineLobby + ",Track:" + StringUtil.CollectionToString(Track) + ",}";
	}
}
