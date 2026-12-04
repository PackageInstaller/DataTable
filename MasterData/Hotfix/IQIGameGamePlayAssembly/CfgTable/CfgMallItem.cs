using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMallItem
{
	private string _BG_fullPath;

	public int Id { get; private set; }

	public int MallType { get; private set; }

	public int Sort { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public IReadOnlyList<string> Channels { get; private set; }

	public IReadOnlyList<string> InvisibleChannels { get; private set; }

	public MallGoodsType GoodsType { get; private set; }

	public MallShowItemType ShowItem { get; private set; }

	public IReadOnlyList<int> Item { get; private set; }

	public IReadOnlyList<int> ItemNum { get; private set; }

	public int SingleBuyLimits { get; private set; }

	public MallSellType SellType { get; private set; }

	public IReadOnlyList<int> Price { get; private set; }

	public int CostPayPoint { get; private set; }

	public int Discount { get; private set; }

	public MallItemTag Tag { get; private set; }

	public MallLimitBuyCountType LimitType { get; private set; }

	public int LimitTimes { get; private set; }

	public int ShowConditionId { get; private set; }

	public int ConditionId { get; private set; }

	public MallTimeLimitType TimeLimitType { get; private set; }

	public string TimeLimitOpen { get; private set; }

	public string TimeLimitEnd { get; private set; }

	public int SalesTime { get; private set; }

	public int EffectId { get; private set; }

	public int SoundId { get; private set; }

	public string EffectShow { get; private set; }

	public float Duration { get; private set; }

	public int SoulDressID { get; private set; }

	public int BuyLimitShow { get; private set; }

	public string BG { get; private set; }

	public int RandomGroup { get; private set; }

	public int Weight { get; private set; }

	public float Amount { get; private set; }

	public int GetPaypoint { get; private set; }

	public int BonusPaypoint { get; private set; }

	public string BG_fullPath => _BG_fullPath ?? (_BG_fullPath = "Res/05_Images/Texture/UIMallRes/" + BG);

	private CfgMallItem(ByteBuf _buf, _TbCommonMallItem _commonData)
	{
		Id = _buf.ReadInt();
		MallType = _buf.ReadInt();
		Sort = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Channels = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		InvisibleChannels = _commonData._field1.get_Item(index2);
		GoodsType = (MallGoodsType)_buf.ReadInt();
		ShowItem = (MallShowItemType)_buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		Item = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		ItemNum = _commonData._field3.get_Item(index4);
		SingleBuyLimits = _buf.ReadInt();
		SellType = (MallSellType)_buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		Price = _commonData._field4.get_Item(index5);
		CostPayPoint = _buf.ReadInt();
		Discount = _buf.ReadInt();
		Tag = (MallItemTag)_buf.ReadInt();
		LimitType = (MallLimitBuyCountType)_buf.ReadInt();
		LimitTimes = _buf.ReadInt();
		ShowConditionId = _buf.ReadInt();
		ConditionId = _buf.ReadInt();
		TimeLimitType = (MallTimeLimitType)_buf.ReadInt();
		int index6 = _buf.ReadInt() - 1;
		TimeLimitOpen = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		TimeLimitEnd = _commonData._field6.get_Item(index7);
		SalesTime = _buf.ReadInt();
		EffectId = _buf.ReadInt();
		SoundId = _buf.ReadInt();
		int index8 = _buf.ReadInt() - 1;
		EffectShow = _commonData._field7.get_Item(index8);
		Duration = _buf.ReadFloat();
		SoulDressID = _buf.ReadInt();
		BuyLimitShow = _buf.ReadInt();
		int index9 = _buf.ReadInt() - 1;
		BG = _commonData._field8.get_Item(index9);
		RandomGroup = _buf.ReadInt();
		Weight = _buf.ReadInt();
		Amount = _buf.ReadFloat();
		GetPaypoint = _buf.ReadInt();
		BonusPaypoint = _buf.ReadInt();
	}

	internal static CfgMallItem DeserializeCfgMallItem(ByteBuf _buf, _TbCommonMallItem _commonData)
	{
		return new CfgMallItem(_buf, _commonData);
	}
}
