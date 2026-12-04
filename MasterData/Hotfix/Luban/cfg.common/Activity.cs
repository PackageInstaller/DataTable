using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Activity : BeanBase
{
	public readonly int Id;

	public readonly int Title;

	public readonly int Subtitle;

	public readonly int Content;

	public readonly int Entrance;

	public readonly int[][] Condition;

	public readonly int Father;

	public readonly bool IsClose;

	public readonly string RegisterStartTime;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly string DelayEndTime;

	public readonly int CreateNDay;

	public readonly int During;

	public readonly bool OpenTips;

	public readonly int OpenIcon;

	public readonly int Order;

	public readonly int Version;

	public readonly int Channel;

	public readonly List<int> AbTest;

	public readonly List<string> ExtraParams;

	public readonly int HintId;

	public const int __ID__ = 1335629778;

	public Activity(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Title = _buf.ReadInt();
		Subtitle = _buf.ReadInt();
		Content = _buf.ReadInt();
		Entrance = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			Condition[i] = array;
		}
		Father = _buf.ReadInt();
		IsClose = _buf.ReadBool();
		RegisterStartTime = _buf.ReadString();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		DelayEndTime = _buf.ReadString();
		CreateNDay = _buf.ReadInt();
		During = _buf.ReadInt();
		OpenTips = _buf.ReadBool();
		OpenIcon = _buf.ReadInt();
		Order = _buf.ReadInt();
		Version = _buf.ReadInt();
		Channel = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		AbTest = new List<int>(num4);
		for (int k = 0; k < num4; k++)
		{
			int item = _buf.ReadInt();
			AbTest.Add(item);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExtraParams = new List<string>(num5);
		for (int l = 0; l < num5; l++)
		{
			string item2 = _buf.ReadString();
			ExtraParams.Add(item2);
		}
		HintId = _buf.ReadInt();
	}

	public static Activity DeserializeActivity(ByteBuf _buf)
	{
		return new Activity(_buf);
	}

	public override int GetTypeId()
	{
		return 1335629778;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",title:" + Title + ",subtitle:" + Subtitle + ",content:" + Content + ",entrance:" + Entrance + ",condition:" + StringUtil.CollectionToString(Condition) + ",father:" + Father + ",isClose:" + IsClose + ",registerStartTime:" + RegisterStartTime + ",startTime:" + StartTime + ",endTime:" + EndTime + ",delayEndTime:" + DelayEndTime + ",createNDay:" + CreateNDay + ",during:" + During + ",openTips:" + OpenTips + ",openIcon:" + OpenIcon + ",order:" + Order + ",version:" + Version + ",channel:" + Channel + ",abTest:" + StringUtil.CollectionToString(AbTest) + ",ExtraParams:" + StringUtil.CollectionToString(ExtraParams) + ",hintId:" + HintId + ",}";
	}
}
