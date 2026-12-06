using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CardGroupManager
{
	private static CardGroupManager _inst;

	private static Dictionary<ArmyType, List<ArmySoldier>> _typeSoldiersDic = new Dictionary<ArmyType, List<ArmySoldier>>
	{
		{
			ArmyType.Land,
			new List<ArmySoldier>
			{
				ArmySoldier.LandTanks,
				ArmySoldier.LandCar,
				ArmySoldier.LandSelfGun,
				ArmySoldier.LandAntiAirGun,
				ArmySoldier.RepairVehicle
			}
		},
		{
			ArmyType.Air,
			new List<ArmySoldier>
			{
				ArmySoldier.AirFighter,
				ArmySoldier.AirAttacker,
				ArmySoldier.AirBomber,
				ArmySoldier.AirTransport
			}
		}
	};

	public static CardGroupManager Inst => _inst ?? (_inst = new CardGroupManager());

	public Dictionary<int, CardGroupModel> DicNormalGroups { get; private set; }

	public static Dictionary<ArmyType, List<ArmySoldier>> TypeSoldiersDic
	{
		[CompilerGenerated]
		get
		{
			return _typeSoldiersDic;
		}
	}

	public void Startup(Dictionary<string, object> netNormalGroups, Dictionary<string, object> netSupportGroups)
	{
		DicNormalGroups = new Dictionary<int, CardGroupModel>();
		foreach (KeyValuePair<string, object> netNormalGroup in netNormalGroups)
		{
			CardGroupModel value = CardGroupModel.InitCardGroup(int.Parse(netNormalGroup.Key), netNormalGroup.Value as Dictionary<string, object>);
			DicNormalGroups.set_Item(int.Parse(netNormalGroup.Key), value);
		}
	}

	public void UpdateNormalGroup(int key, Dictionary<string, object> groupData)
	{
		CardGroupModel cardGroupModel = DicNormalGroups.get_Item(key);
		cardGroupModel.UpdateCardGroupModel(groupData);
	}

	public static CardBaseModel UseFixedCardDataIfContainsAndBetter(int cardId, CardBaseModel cardData, List<int> fixedCardIds, List<int> fixedCardElite, List<int> fixedCardLv, List<int> fixedCardSkinIds)
	{
		if (fixedCardIds != null && fixedCardIds.Contains(cardId))
		{
			int num = fixedCardIds.IndexOf(cardId);
			int num2 = ((num != -1) ? fixedCardElite.get_Item(num) : 0);
			int num3 = ((num == -1) ? 1 : fixedCardLv.get_Item(num));
			int skin = ((num == -1) ? (-1) : fixedCardSkinIds.get_Item(num));
			if (cardData.Elite < num2 || (cardData.Elite == num2 && cardData.Level < num3))
			{
				return CardManager.Inst.GetCardByCardId(cardId, num2, num3, initNew: true, skin);
			}
			return cardData;
		}
		return cardData;
	}
}
