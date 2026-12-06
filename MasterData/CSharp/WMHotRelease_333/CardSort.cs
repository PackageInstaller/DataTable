using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CardSort
{
	private delegate int CheckCallBack(CardBaseModel card1Info, CardBaseModel card2Info);

	private static string[] conditionName = new string[11]
	{
		WMClientLanguage.GetString("Key20"),
		WMClientLanguage.GetString("Key21"),
		WMClientLanguage.GetString("Key31"),
		WMClientLanguage.GetString("Key344"),
		WMClientLanguage.GetString("Key30"),
		WMClientLanguage.GetString("Key35"),
		WMClientLanguage.GetString("Key36"),
		WMClientLanguage.GetString("Key345"),
		WMClientLanguage.GetString("Key238"),
		WMClientLanguage.GetString("Key877"),
		WMClientLanguage.GetString("Key393")
	};

	private Dictionary<ArmyType, int> _armyTypeSortWeight = new Dictionary<ArmyType, int>
	{
		{
			ArmyType.Land,
			2
		},
		{
			ArmyType.Air,
			1
		},
		{
			ArmyType.Sea,
			0
		}
	};

	private Dictionary<int, CheckCallBack> _checkCallBackDic = new Dictionary<int, CheckCallBack>();

	private bool _lvReversal;

	private bool _starsReversal;

	public bool LvReversal
	{
		[CompilerGenerated]
		get
		{
			return _lvReversal;
		}
	}

	public bool StarsReversal
	{
		[CompilerGenerated]
		get
		{
			return _starsReversal;
		}
	}

	public CardSort()
	{
		_checkCallBackDic.Add(0, CheckLevel);
		_checkCallBackDic.Add(1, CheckStar);
		_checkCallBackDic.Add(2, CheckHp);
		_checkCallBackDic.Add(3, CheckArmor);
		_checkCallBackDic.Add(4, CheckWeapon1Force);
		_checkCallBackDic.Add(5, CheckDefense);
		_checkCallBackDic.Add(6, CheckMotor);
		_checkCallBackDic.Add(7, CheckCausal);
		_checkCallBackDic.Add(8, CheckDestory);
		_checkCallBackDic.Add(9, CheckFireCtrl);
		_checkCallBackDic.Add(10, CheckMove);
		_checkCallBackDic.Add(11, CheckCardCarryCapacity);
		_checkCallBackDic.Add(12, CheckCardSafety);
		_checkCallBackDic.Add(13, CheckCardReconnaissance);
		_checkCallBackDic.Add(14, CheckCardId);
		_checkCallBackDic.Add(15, CheckSpecial);
		_checkCallBackDic.Add(16, CheckArmyType);
	}

	public static string GetConditionNameById(int id)
	{
		return conditionName[id];
	}

	public void SortCardId(List<int> cardId, List<int> conditionId, List<int> fixedCardIds = null, List<int> fixedCardElite = null, List<int> fixedCardLv = null)
	{
		cardId.Sort((int card1, int card2) => GetRst(card1, card2, conditionId, fixedCardIds, fixedCardElite, fixedCardLv));
	}

	public void SetLvReversal(bool isReversal)
	{
		_lvReversal = isReversal;
		_starsReversal = false;
	}

	public void SetStarsReversal(bool isReversal)
	{
		_starsReversal = isReversal;
		_lvReversal = false;
	}

	private int GetRst(int card1, int card2, List<int> conditionId, List<int> fixedCardIds, List<int> fixedCardElite, List<int> fixedCardLv)
	{
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(card1);
		cardByCardId = CardFieldCtrl.UseFixedCardDataIfContainsAndBetter(card1, cardByCardId, fixedCardIds, fixedCardElite, fixedCardLv);
		CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(card2);
		cardByCardId2 = CardFieldCtrl.UseFixedCardDataIfContainsAndBetter(card2, cardByCardId2, fixedCardIds, fixedCardElite, fixedCardLv);
		for (int i = 0; i < conditionId.Count; i++)
		{
			int num = _checkCallBackDic.get_Item(conditionId.get_Item(i))(cardByCardId, cardByCardId2);
			if (num != 0)
			{
				return num;
			}
		}
		return 0;
	}

	private int CheckLevel(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		if (LvReversal)
		{
			if (card1Info.Elite == card2Info.Elite)
			{
				return CheckCardNumParamSmall(card1Info.Level, card2Info.Level);
			}
			return CheckCardNumParamSmall(card1Info.Elite, card2Info.Elite);
		}
		if (card1Info.Elite == card2Info.Elite)
		{
			return CheckCardNumParamMax(card1Info.Level, card2Info.Level);
		}
		return CheckCardNumParamMax(card1Info.Elite, card2Info.Elite);
	}

	private int CheckStar(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		if (StarsReversal)
		{
			return CheckCardNumParamSmall(card1Info.Stars, card2Info.Stars);
		}
		return CheckCardNumParamMax(card1Info.Stars, card2Info.Stars);
	}

	private int CheckSpecial(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		return CheckCardNumParamSmall((int)card1Info.ArmySpecify, (int)card2Info.ArmySpecify);
	}

	private int CheckArmyType(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		return CheckCardNumParamMax(float.Parse(((int)card1Info.ArmySoldier/*cast due to constrained. prefix*/).ToString()), float.Parse(((int)card2Info.ArmySoldier/*cast due to constrained. prefix*/).ToString()));
	}

	private int CheckWeapon1Force(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_MainWeaponForce(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_MainWeaponForce(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckMove(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		float newCardNum = card1Info.EliteStaticInfo.MoveValue;
		float oldCardNum = card2Info.EliteStaticInfo.MoveValue;
		return CheckCardNumParamMax(newCardNum, oldCardNum);
	}

	private int CheckCost(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		return 0;
	}

	private int CheckHp(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_Hp(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Hp(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckArmor(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_Armor(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Armor(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckDefense(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_Defense(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Defense(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckCausal(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_Causal(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Causal(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckDestory(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_Destroy(card1Info.EliteStaticInfo, card1Info.Level, 0);
		int num2 = CardFormulaManager.Calc_Destroy(card2Info.EliteStaticInfo, card2Info.Level, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckFireCtrl(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_FireCtrl(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_FireCtrl(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckMotor(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		int num = CardFormulaManager.Calc_MotorValue(card1Info.EliteStaticInfo, card1Info.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_MotorValue(card2Info.EliteStaticInfo, card2Info.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckFit(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		if (card1Info.FitInfo.Level == card2Info.FitInfo.Level)
		{
			return CheckCardNumParamMax(card1Info.FitInfo.Exp, card2Info.FitInfo.Exp);
		}
		return CheckCardNumParamMax(card1Info.FitInfo.Level, card2Info.FitInfo.Level);
	}

	private int CheckCardId(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		return CheckCardNumParamSmall(card1Info.CardId, card2Info.CardId);
	}

	private int CheckCardCarryCapacity(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		string[] array = card1Info.CargoTalent.Split(';');
		int num = int.Parse(array[1]);
		if (int.Parse(array[0]) != 0)
		{
			num = 0;
		}
		string[] array2 = card2Info.CargoTalent.Split(';');
		int num2 = int.Parse(array2[1]);
		if (int.Parse(array2[0]) != 0)
		{
			num2 = 0;
		}
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckCardSafety(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		string[] array = card1Info.CargoTalent.Split(';');
		int num = int.Parse(array[1]);
		if (int.Parse(array[0]) != 1)
		{
			num = 0;
		}
		string[] array2 = card2Info.CargoTalent.Split(';');
		int num2 = int.Parse(array2[1]);
		if (int.Parse(array2[0]) != 1)
		{
			num2 = 0;
		}
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckCardReconnaissance(CardBaseModel card1Info, CardBaseModel card2Info)
	{
		string[] array = card1Info.CargoTalent.Split(';');
		int num = int.Parse(array[1]);
		if (int.Parse(array[0]) != 2)
		{
			num = 0;
		}
		string[] array2 = card2Info.CargoTalent.Split(';');
		int num2 = int.Parse(array2[1]);
		if (int.Parse(array2[0]) != 2)
		{
			num2 = 0;
		}
		return CheckCardNumParamMax(num, num2);
	}

	protected int CheckCardNumParamMax(float newCardNum, float oldCardNum)
	{
		if (newCardNum == oldCardNum)
		{
			return 0;
		}
		if (newCardNum > oldCardNum)
		{
			return -1;
		}
		return 1;
	}

	protected int CheckCardNumParamSmall(int newCardNum, int oldCardNum)
	{
		if (newCardNum == oldCardNum)
		{
			return 0;
		}
		if (newCardNum < oldCardNum)
		{
			return -1;
		}
		return 1;
	}
}
