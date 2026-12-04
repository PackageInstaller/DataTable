using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ActivityMould : BeanBase
{
	public readonly int Id;

	public readonly string ScreenId;

	public readonly string EntranceSound;

	public readonly int BackgroundType;

	public readonly string BackgroundParam;

	public readonly int PictureType;

	public readonly string PictureParam;

	public readonly int PicturePos;

	public readonly int TitleType;

	public readonly string TitleParam;

	public readonly int TitlieLocation;

	public readonly string TitleColor;

	public readonly string TitleColor2;

	public readonly int Function;

	public readonly string FunctionParam;

	public readonly List<string> Func1PathParams;

	public readonly List<string> Func1ColorParams;

	public readonly int Func1IntParam;

	public readonly string Func1StringParam;

	public readonly string FunctionColor;

	public readonly string FunctionColor2;

	public readonly int Function2;

	public readonly string Function2Param;

	public readonly List<string> Func2PathParams;

	public readonly List<string> Func2ColorParams;

	public readonly string Function2Color;

	public readonly int Func2IntParam;

	public readonly List<string> FuncStringParams;

	public readonly List<string> FuncStringParams2;

	public const int __ID__ = -1138407655;

	public ActivityMould(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ScreenId = _buf.ReadString();
		EntranceSound = _buf.ReadString();
		BackgroundType = _buf.ReadInt();
		BackgroundParam = _buf.ReadString();
		PictureType = _buf.ReadInt();
		PictureParam = _buf.ReadString();
		PicturePos = _buf.ReadInt();
		TitleType = _buf.ReadInt();
		TitleParam = _buf.ReadString();
		TitlieLocation = _buf.ReadInt();
		TitleColor = _buf.ReadString();
		TitleColor2 = _buf.ReadString();
		Function = _buf.ReadInt();
		FunctionParam = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Func1PathParams = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			Func1PathParams.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Func1ColorParams = new List<string>(num2);
		for (int j = 0; j < num2; j++)
		{
			string item2 = _buf.ReadString();
			Func1ColorParams.Add(item2);
		}
		Func1IntParam = _buf.ReadInt();
		Func1StringParam = _buf.ReadString();
		FunctionColor = _buf.ReadString();
		FunctionColor2 = _buf.ReadString();
		Function2 = _buf.ReadInt();
		Function2Param = _buf.ReadString();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Func2PathParams = new List<string>(num3);
		for (int k = 0; k < num3; k++)
		{
			string item3 = _buf.ReadString();
			Func2PathParams.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Func2ColorParams = new List<string>(num4);
		for (int l = 0; l < num4; l++)
		{
			string item4 = _buf.ReadString();
			Func2ColorParams.Add(item4);
		}
		Function2Color = _buf.ReadString();
		Func2IntParam = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		FuncStringParams = new List<string>(num5);
		for (int m = 0; m < num5; m++)
		{
			string item5 = _buf.ReadString();
			FuncStringParams.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		FuncStringParams2 = new List<string>(num6);
		for (int n = 0; n < num6; n++)
		{
			string item6 = _buf.ReadString();
			FuncStringParams2.Add(item6);
		}
	}

	public static ActivityMould DeserializeActivityMould(ByteBuf _buf)
	{
		return new ActivityMould(_buf);
	}

	public override int GetTypeId()
	{
		return -1138407655;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",screenId:" + ScreenId + ",EntranceSound:" + EntranceSound + ",backgroundType:" + BackgroundType + ",backgroundParam:" + BackgroundParam + ",pictureType:" + PictureType + ",PictureParam:" + PictureParam + ",PicturePos:" + PicturePos + ",TitleType:" + TitleType + ",TitleParam:" + TitleParam + ",TitlieLocation:" + TitlieLocation + ",TitleColor:" + TitleColor + ",TitleColor2:" + TitleColor2 + ",function:" + Function + ",FunctionParam:" + FunctionParam + ",Func1PathParams:" + StringUtil.CollectionToString(Func1PathParams) + ",Func1ColorParams:" + StringUtil.CollectionToString(Func1ColorParams) + ",Func1IntParam:" + Func1IntParam + ",Func1StringParam:" + Func1StringParam + ",FunctionColor:" + FunctionColor + ",FunctionColor2:" + FunctionColor2 + ",function2:" + Function2 + ",Function2Param:" + Function2Param + ",Func2PathParams:" + StringUtil.CollectionToString(Func2PathParams) + ",Func2ColorParams:" + StringUtil.CollectionToString(Func2ColorParams) + ",Function2Color:" + Function2Color + ",Func2IntParam:" + Func2IntParam + ",FuncStringParams:" + StringUtil.CollectionToString(FuncStringParams) + ",FuncStringParams2:" + StringUtil.CollectionToString(FuncStringParams2) + ",}";
	}
}
