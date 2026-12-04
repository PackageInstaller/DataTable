using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ShopList : BeanBase
{
	public readonly int Id;

	public readonly int ShopDec;

	public readonly int ShopType;

	public readonly int UIStyle;

	public readonly int Order;

	public readonly int SupShopId;

	public readonly int ActivityId;

	public readonly bool IsLocalTime;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly int[][] OpenCondition;

	public readonly int[][] CloseCondition;

	public readonly int Duration;

	public readonly int ResourceId;

	public readonly int Refresh;

	public readonly int FreeRefresh;

	public readonly int PayRefreshCount;

	public readonly List<int> RefreshCostItem;

	public readonly int Icon;

	public readonly int TabIcon;

	public const int __ID__ = -1648903817;

	public ShopList(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ShopDec = _buf.ReadInt();
		ShopType = _buf.ReadInt();
		UIStyle = _buf.ReadInt();
		Order = _buf.ReadInt();
		SupShopId = _buf.ReadInt();
		ActivityId = _buf.ReadInt();
		IsLocalTime = _buf.ReadBool();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		OpenCondition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			OpenCondition[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		CloseCondition = new int[num4][];
		for (int k = 0; k < num4; k++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num5];
			for (int l = 0; l < num5; l++)
			{
				int num6 = _buf.ReadInt();
				array2[l] = num6;
			}
			CloseCondition[k] = array2;
		}
		Duration = _buf.ReadInt();
		ResourceId = _buf.ReadInt();
		Refresh = _buf.ReadInt();
		FreeRefresh = _buf.ReadInt();
		PayRefreshCount = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		RefreshCostItem = new List<int>(num7);
		for (int m = 0; m < num7; m++)
		{
			int item = _buf.ReadInt();
			RefreshCostItem.Add(item);
		}
		Icon = _buf.ReadInt();
		TabIcon = _buf.ReadInt();
	}

	public static ShopList DeserializeShopList(ByteBuf _buf)
	{
		return new ShopList(_buf);
	}

	public override int GetTypeId()
	{
		return -1648903817;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",shopDec:" + ShopDec + ",shopType:" + ShopType + ",UIStyle:" + UIStyle + ",order:" + Order + ",supShopId:" + SupShopId + ",activityId:" + ActivityId + ",isLocalTime:" + IsLocalTime + ",startTime:" + StartTime + ",endTime:" + EndTime + ",openCondition:" + StringUtil.CollectionToString(OpenCondition) + ",closeCondition:" + StringUtil.CollectionToString(CloseCondition) + ",duration:" + Duration + ",resourceId:" + ResourceId + ",refresh:" + Refresh + ",freeRefresh:" + FreeRefresh + ",payRefreshCount:" + PayRefreshCount + ",refreshCostItem:" + StringUtil.CollectionToString(RefreshCostItem) + ",icon:" + Icon + ",tabIcon:" + TabIcon + ",}";
	}
}
