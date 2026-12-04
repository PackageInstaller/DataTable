using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MonthlyWeeklyCard : BeanBase
{
	public readonly int Id;

	public readonly int Rechargeid;

	public readonly int? Title;

	public readonly int? Subtitle;

	public readonly int[][] CompleteCondition;

	public readonly int Days;

	public readonly Dictionary<int, int> Instantlyrewards;

	public readonly Dictionary<int, int> FirstlySubscribeRewards;

	public readonly Dictionary<int, int> Privilege;

	public readonly Dictionary<int, int> Everdayrewards;

	public readonly int MaximumDays;

	public readonly int MailID;

	public readonly int? Help;

	public const int __ID__ = 1245924795;

	public MonthlyWeeklyCard(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Rechargeid = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Title = _buf.ReadInt();
		}
		else
		{
			Title = null;
		}
		if (_buf.ReadBool())
		{
			Subtitle = _buf.ReadInt();
		}
		else
		{
			Subtitle = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CompleteCondition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			CompleteCondition[i] = array;
		}
		Days = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Instantlyrewards = new Dictionary<int, int>(num4 * 3 / 2);
		for (int k = 0; k < num4; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Instantlyrewards.Add(key, value);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		FirstlySubscribeRewards = new Dictionary<int, int>(num5 * 3 / 2);
		for (int l = 0; l < num5; l++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			FirstlySubscribeRewards.Add(key2, value2);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		Privilege = new Dictionary<int, int>(num6 * 3 / 2);
		for (int m = 0; m < num6; m++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			Privilege.Add(key3, value3);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		Everdayrewards = new Dictionary<int, int>(num7 * 3 / 2);
		for (int n = 0; n < num7; n++)
		{
			int key4 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			Everdayrewards.Add(key4, value4);
		}
		MaximumDays = _buf.ReadInt();
		MailID = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Help = _buf.ReadInt();
		}
		else
		{
			Help = null;
		}
	}

	public static MonthlyWeeklyCard DeserializeMonthlyWeeklyCard(ByteBuf _buf)
	{
		return new MonthlyWeeklyCard(_buf);
	}

	public override int GetTypeId()
	{
		return 1245924795;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",rechargeid:" + Rechargeid + ",title:" + Title + ",subtitle:" + Subtitle + ",completeCondition:" + StringUtil.CollectionToString(CompleteCondition) + ",days:" + Days + ",instantlyrewards:" + StringUtil.CollectionToString(Instantlyrewards) + ",FirstlySubscribeRewards:" + StringUtil.CollectionToString(FirstlySubscribeRewards) + ",privilege:" + StringUtil.CollectionToString(Privilege) + ",Everdayrewards:" + StringUtil.CollectionToString(Everdayrewards) + ",MaximumDays:" + MaximumDays + ",MailID:" + MailID + ",Help:" + Help + ",}";
	}
}
