using GameLogic.Data;
using GameLogic.Helper;
using HttpProto;

namespace App.GameLogic.Controller;

public class GachaCardInfo
{
	public ProtoData_Gacha__gotCard protoData;

	public CardRarity rarity;

	public int characterId;

	public GameData_Item gameData_Item;

	public int pieceId;

	public int pieceNum;

	public int pieceChangeNum;

	public int coinId;

	public int coinNum;

	public int coinRateValue;

	public bool isNew;

	public GachaCardInfo(ProtoData_Gacha__gotCard gacha__GotCard)
	{
		protoData = gacha__GotCard;
		rarity = DataMisc.GetRarity(protoData._mainItem.cItemId);
		gameData_Item = protoData._mainItem.Csv;
	}

	public GachaCardInfo(ProtoData_Item protoData_Item)
	{
		protoData = new ProtoData_Gacha__gotCard
		{
			mainItem = protoData_Item
		};
		gameData_Item = protoData_Item.Csv;
		rarity = DataMisc.GetRarity(protoData_Item.cItemId);
	}
}
