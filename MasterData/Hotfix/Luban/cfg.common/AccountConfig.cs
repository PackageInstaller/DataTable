using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AccountConfig : BeanBase
{
	public readonly int Id;

	public readonly int Exp;

	public readonly Dictionary<int, int> Reward;

	public readonly Dictionary<int, int> DisplayReward;

	public readonly int Mail;

	public readonly int ResourceType;

	public readonly int ResourceId;

	public readonly string CommonResource;

	public readonly bool PrizeTag;

	public readonly List<int> Hints;

	public readonly List<int> Hints2;

	public readonly List<float> Location;

	public readonly List<float> Rotary;

	public readonly int BDGroupID;

	public const int __ID__ = -1417133844;

	public AccountConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Exp = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Reward = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Reward.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DisplayReward = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			DisplayReward.Add(key2, value2);
		}
		Mail = _buf.ReadInt();
		ResourceType = _buf.ReadInt();
		ResourceId = _buf.ReadInt();
		CommonResource = _buf.ReadString();
		PrizeTag = _buf.ReadBool();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Hints = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item = _buf.ReadInt();
			Hints.Add(item);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Hints2 = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item2 = _buf.ReadInt();
			Hints2.Add(item2);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		Location = new List<float>(num5);
		for (int m = 0; m < num5; m++)
		{
			float item3 = _buf.ReadFloat();
			Location.Add(item3);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		Rotary = new List<float>(num6);
		for (int n = 0; n < num6; n++)
		{
			float item4 = _buf.ReadFloat();
			Rotary.Add(item4);
		}
		BDGroupID = _buf.ReadInt();
	}

	public static AccountConfig DeserializeAccountConfig(ByteBuf _buf)
	{
		return new AccountConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1417133844;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",exp:" + Exp + ",reward:" + StringUtil.CollectionToString(Reward) + ",displayReward:" + StringUtil.CollectionToString(DisplayReward) + ",mail:" + Mail + ",ResourceType:" + ResourceType + ",ResourceId:" + ResourceId + ",CommonResource:" + CommonResource + ",PrizeTag:" + PrizeTag + ",hints:" + StringUtil.CollectionToString(Hints) + ",hints2:" + StringUtil.CollectionToString(Hints2) + ",location:" + StringUtil.CollectionToString(Location) + ",rotary:" + StringUtil.CollectionToString(Rotary) + ",BDGroupID:" + BDGroupID + ",}";
	}
}
