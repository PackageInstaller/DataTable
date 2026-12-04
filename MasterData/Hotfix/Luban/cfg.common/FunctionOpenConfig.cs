using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class FunctionOpenConfig : BeanBase
{
	public readonly int Id;

	public readonly string Name;

	public readonly string Enum;

	public readonly int Belong;

	public readonly int FunctionName;

	public readonly int? FuncName;

	public readonly int Area;

	public readonly bool IsOpen;

	public readonly int[][] Condition;

	public readonly bool OpenTips;

	public readonly bool Display;

	public readonly int UnopenedTips;

	public readonly int Icon;

	public readonly int UnlockIcon;

	public readonly int Order;

	public readonly int GuideId;

	public const int __ID__ = 1786570023;

	public FunctionOpenConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadString();
		Enum = _buf.ReadString();
		Belong = _buf.ReadInt();
		FunctionName = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			FuncName = _buf.ReadInt();
		}
		else
		{
			FuncName = null;
		}
		Area = _buf.ReadInt();
		IsOpen = _buf.ReadBool();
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
		OpenTips = _buf.ReadBool();
		Display = _buf.ReadBool();
		UnopenedTips = _buf.ReadInt();
		Icon = _buf.ReadInt();
		UnlockIcon = _buf.ReadInt();
		Order = _buf.ReadInt();
		GuideId = _buf.ReadInt();
	}

	public static FunctionOpenConfig DeserializeFunctionOpenConfig(ByteBuf _buf)
	{
		return new FunctionOpenConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1786570023;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",enum:" + Enum + ",belong:" + Belong + ",functionName:" + FunctionName + ",funcName:" + FuncName + ",area:" + Area + ",isOpen:" + IsOpen + ",condition:" + StringUtil.CollectionToString(Condition) + ",openTips:" + OpenTips + ",display:" + Display + ",unopenedTips:" + UnopenedTips + ",icon:" + Icon + ",unlockIcon:" + UnlockIcon + ",order:" + Order + ",guideId:" + GuideId + ",}";
	}
}
