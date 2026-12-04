using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgLottery
{
	private string _AdvertisingBoard_fullPath;

	private string _LotteryImage_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Type { get; private set; }

	public int InsureId { get; private set; }

	public int PoolId { get; private set; }

	public int UpCardId { get; private set; }

	public IReadOnlyList<int> Cost { get; private set; }

	public string AdvertisingBoard { get; private set; }

	public string BeginTime { get; private set; }

	public string EndTime { get; private set; }

	public int GuidePoolIdCount { get; private set; }

	public int GuidePoolId { get; private set; }

	public int DailyCount { get; private set; }

	public string LotteryImage { get; private set; }

	public string RuleDesc { get; private set; }

	public string PosibilityDesc { get; private set; }

	public string ToggleTagLabel { get; private set; }

	public string ToggleTagBg { get; private set; }

	public string InsureName { get; private set; }

	public string AdvertisingBoard_fullPath => _AdvertisingBoard_fullPath ?? (_AdvertisingBoard_fullPath = "Res/03_Prefabs/UI/Lottery/AdvertisingBoard/" + AdvertisingBoard + ".prefab");

	public string LotteryImage_fullPath => _LotteryImage_fullPath ?? (_LotteryImage_fullPath = "Res/05_Images/Sprite/UIlottery/Lottery_Icon/" + LotteryImage + ".png");

	private CfgLottery(ByteBuf _buf, _TbCommonLottery _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		InsureId = _buf.ReadInt();
		PoolId = _buf.ReadInt();
		UpCardId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Cost = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AdvertisingBoard = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		BeginTime = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		EndTime = _commonData._field3.get_Item(index4);
		GuidePoolIdCount = _buf.ReadInt();
		GuidePoolId = _buf.ReadInt();
		DailyCount = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		LotteryImage = _commonData._field4.get_Item(index5);
		RuleDesc = TableCenter.GetI18NText(_buf.ReadInt());
		PosibilityDesc = TableCenter.GetI18NText(_buf.ReadInt());
		ToggleTagLabel = TableCenter.GetI18NText(_buf.ReadInt());
		int index6 = _buf.ReadInt() - 1;
		ToggleTagBg = _commonData._field5.get_Item(index6);
		InsureName = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgLottery DeserializeCfgLottery(ByteBuf _buf, _TbCommonLottery _commonData)
	{
		return new CfgLottery(_buf, _commonData);
	}
}
