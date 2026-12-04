using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LotteryMould : BeanBase
{
	public readonly int Id;

	public readonly string ScreenId;

	public readonly string TabSelectPrefab;

	public readonly string BgPrefab;

	public readonly string OpenPrefab;

	public readonly string LimitPrefab;

	public readonly string BgTexture;

	public readonly string RolePrefab;

	public readonly string TitlePrefab;

	public readonly string PreviewBtnPrefab;

	public readonly List<int> PreviewBtnPos1;

	public readonly List<int> PreviewBtnPos2;

	public readonly int ProgressPositon;

	public readonly string ProgressBgColor;

	public readonly string ProgressFillColor;

	public readonly string DescBgIcon;

	public readonly string DescBgColor;

	public readonly string DescIcon;

	public readonly string RewardIcon;

	public readonly string ShopIcon;

	public readonly int ShopPosition;

	public readonly string TenpuchaBtnPrefab;

	public readonly string SinglepuchaBtnPrefab;

	public const int __ID__ = 470263109;

	public LotteryMould(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ScreenId = _buf.ReadString();
		TabSelectPrefab = _buf.ReadString();
		BgPrefab = _buf.ReadString();
		OpenPrefab = _buf.ReadString();
		LimitPrefab = _buf.ReadString();
		BgTexture = _buf.ReadString();
		RolePrefab = _buf.ReadString();
		TitlePrefab = _buf.ReadString();
		PreviewBtnPrefab = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PreviewBtnPos1 = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			PreviewBtnPos1.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		PreviewBtnPos2 = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			PreviewBtnPos2.Add(item2);
		}
		ProgressPositon = _buf.ReadInt();
		ProgressBgColor = _buf.ReadString();
		ProgressFillColor = _buf.ReadString();
		DescBgIcon = _buf.ReadString();
		DescBgColor = _buf.ReadString();
		DescIcon = _buf.ReadString();
		RewardIcon = _buf.ReadString();
		ShopIcon = _buf.ReadString();
		ShopPosition = _buf.ReadInt();
		TenpuchaBtnPrefab = _buf.ReadString();
		SinglepuchaBtnPrefab = _buf.ReadString();
	}

	public static LotteryMould DeserializeLotteryMould(ByteBuf _buf)
	{
		return new LotteryMould(_buf);
	}

	public override int GetTypeId()
	{
		return 470263109;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",screenId:" + ScreenId + ",tabSelectPrefab:" + TabSelectPrefab + ",bgPrefab:" + BgPrefab + ",openPrefab:" + OpenPrefab + ",limitPrefab:" + LimitPrefab + ",bgTexture:" + BgTexture + ",RolePrefab:" + RolePrefab + ",titlePrefab:" + TitlePrefab + ",previewBtnPrefab:" + PreviewBtnPrefab + ",previewBtnPos1:" + StringUtil.CollectionToString(PreviewBtnPos1) + ",previewBtnPos2:" + StringUtil.CollectionToString(PreviewBtnPos2) + ",progressPositon:" + ProgressPositon + ",progressBgColor:" + ProgressBgColor + ",progressFillColor:" + ProgressFillColor + ",descBgIcon:" + DescBgIcon + ",descBgColor:" + DescBgColor + ",descIcon:" + DescIcon + ",rewardIcon:" + RewardIcon + ",shopIcon:" + ShopIcon + ",shopPosition:" + ShopPosition + ",tenpuchaBtnPrefab:" + TenpuchaBtnPrefab + ",singlepuchaBtnPrefab:" + SinglepuchaBtnPrefab + ",}";
	}
}
