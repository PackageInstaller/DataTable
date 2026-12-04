using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ItemsBase : BeanBase
{
	public readonly int Id;

	public readonly int Name;

	public readonly int Type;

	public readonly int Param1;

	public readonly int Param2;

	public readonly int? Explain;

	public readonly List<int> Associateditem;

	public readonly List<int> Transform;

	public readonly int AutoUse;

	public readonly int Order;

	public readonly Dictionary<int, int> Cost;

	public readonly int Bag;

	public readonly bool IsCommunity;

	public readonly bool IsPoiInherit;

	public readonly int NewMark;

	public readonly int NumLimit;

	public readonly int Time;

	public readonly string FixedTime;

	public readonly bool IsLocalTime;

	public readonly int OverTimeType;

	public readonly List<int> TimeTransform;

	public readonly int Use;

	public readonly bool Lock;

	public readonly int Quality;

	public readonly int ObtainItemEffect;

	public readonly int SkinLabel;

	public readonly int RewardBroadcast;

	public readonly int Icon;

	public readonly int Image;

	public readonly List<int> ObtainId;

	public readonly string Prefab;

	public readonly int RandomId;

	public readonly int BuffId;

	public readonly int[][] ItemsShow;

	public const int __ID__ = 421000782;

	public ItemsBase(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadInt();
		Type = _buf.ReadInt();
		Param1 = _buf.ReadInt();
		Param2 = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Associateditem = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Associateditem.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Transform = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Transform.Add(item2);
		}
		AutoUse = _buf.ReadInt();
		Order = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Cost = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Cost.Add(key, value);
		}
		Bag = _buf.ReadInt();
		IsCommunity = _buf.ReadBool();
		IsPoiInherit = _buf.ReadBool();
		NewMark = _buf.ReadInt();
		NumLimit = _buf.ReadInt();
		Time = _buf.ReadInt();
		FixedTime = _buf.ReadString();
		IsLocalTime = _buf.ReadBool();
		OverTimeType = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		TimeTransform = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item3 = _buf.ReadInt();
			TimeTransform.Add(item3);
		}
		Use = _buf.ReadInt();
		Lock = _buf.ReadBool();
		Quality = _buf.ReadInt();
		ObtainItemEffect = _buf.ReadInt();
		SkinLabel = _buf.ReadInt();
		RewardBroadcast = _buf.ReadInt();
		Icon = _buf.ReadInt();
		Image = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ObtainId = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item4 = _buf.ReadInt();
			ObtainId.Add(item4);
		}
		Prefab = _buf.ReadString();
		RandomId = _buf.ReadInt();
		BuffId = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ItemsShow = new int[num6][];
		for (int n = 0; n < num6; n++)
		{
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num7];
			for (int num8 = 0; num8 < num7; num8++)
			{
				int num9 = _buf.ReadInt();
				array[num8] = num9;
			}
			ItemsShow[n] = array;
		}
	}

	public static ItemsBase DeserializeItemsBase(ByteBuf _buf)
	{
		return new ItemsBase(_buf);
	}

	public override int GetTypeId()
	{
		return 421000782;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",type:" + Type + ",param1:" + Param1 + ",param2:" + Param2 + ",explain:" + Explain + ",associateditem:" + StringUtil.CollectionToString(Associateditem) + ",transform:" + StringUtil.CollectionToString(Transform) + ",AutoUse:" + AutoUse + ",order:" + Order + ",cost:" + StringUtil.CollectionToString(Cost) + ",bag:" + Bag + ",isCommunity:" + IsCommunity + ",isPoiInherit:" + IsPoiInherit + ",newMark:" + NewMark + ",numLimit:" + NumLimit + ",time:" + Time + ",fixedTime:" + FixedTime + ",isLocalTime:" + IsLocalTime + ",overTimeType:" + OverTimeType + ",timeTransform:" + StringUtil.CollectionToString(TimeTransform) + ",use:" + Use + ",lock:" + Lock + ",quality:" + Quality + ",obtainItemEffect:" + ObtainItemEffect + ",SkinLabel:" + SkinLabel + ",rewardBroadcast:" + RewardBroadcast + ",Icon:" + Icon + ",Image:" + Image + ",obtainId:" + StringUtil.CollectionToString(ObtainId) + ",prefab:" + Prefab + ",randomId:" + RandomId + ",buffId:" + BuffId + ",itemsShow:" + StringUtil.CollectionToString(ItemsShow) + ",}";
	}
}
