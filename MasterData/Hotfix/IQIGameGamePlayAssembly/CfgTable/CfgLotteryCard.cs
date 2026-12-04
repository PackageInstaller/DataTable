using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLotteryCard
{
	private string _CardPrefab_fullPath;

	public int Id { get; private set; }

	public int PackId { get; private set; }

	public int ItemId { get; private set; }

	public int ItemNum { get; private set; }

	public int HeroId { get; private set; }

	public string CardPrefab { get; private set; }

	public IReadOnlyList<string> Resource { get; private set; }

	public string CardPrefab_fullPath => _CardPrefab_fullPath ?? (_CardPrefab_fullPath = "Res/03_Prefabs/UI/Lottery/LotteryRewardList_Icon/" + CardPrefab + ".prefab");

	private CfgLotteryCard(ByteBuf _buf, _TbCommonLotteryCard _commonData)
	{
		Id = _buf.ReadInt();
		PackId = _buf.ReadInt();
		ItemId = _buf.ReadInt();
		ItemNum = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		CardPrefab = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Resource = _commonData._field1.get_Item(index2);
	}

	internal static CfgLotteryCard DeserializeCfgLotteryCard(ByteBuf _buf, _TbCommonLotteryCard _commonData)
	{
		return new CfgLotteryCard(_buf, _commonData);
	}
}
