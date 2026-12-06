using System.Collections.Generic;

public class SupportCardSort : CardSort
{
	private delegate int CheckCallBack(SupportCardData card1Info, SupportCardData card2Info);

	private Dictionary<int, CheckCallBack> _checkCallBackDic = new Dictionary<int, CheckCallBack>();

	public SupportCardSort()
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
		_checkCallBackDic.Add(14, CheckCardUid);
		_checkCallBackDic.Add(15, CheckSpecial);
		_checkCallBackDic.Add(16, CheckArmyType);
		_checkCallBackDic.Add(17, CheckCardId);
	}

	public void SortCard(List<SupportCardData> cards, List<int> conditionId)
	{
		cards.Sort((SupportCardData card1Info, SupportCardData card2Info) => GetRst(card1Info, card2Info, conditionId));
	}

	private int GetRst(SupportCardData card1Info, SupportCardData card2Info, List<int> conditionId)
	{
		for (int i = 0; i < conditionId.Count; i++)
		{
			int num = _checkCallBackDic.get_Item(conditionId.get_Item(i))(card1Info, card2Info);
			if (num != 0)
			{
				return num;
			}
		}
		return 0;
	}

	private int CheckLevel(SupportCardData card1Info, SupportCardData card2Info)
	{
		if (LvReversal)
		{
			if (card1Info.CardModel.Elite == card2Info.CardModel.Elite)
			{
				return CheckCardNumParamSmall(card1Info.CardModel.Level, card2Info.CardModel.Level);
			}
			return CheckCardNumParamSmall(card1Info.CardModel.Elite, card2Info.CardModel.Elite);
		}
		if (card1Info.CardModel.Elite == card2Info.CardModel.Elite)
		{
			return CheckCardNumParamMax(card1Info.CardModel.Level, card2Info.CardModel.Level);
		}
		return CheckCardNumParamMax(card1Info.CardModel.Elite, card2Info.CardModel.Elite);
	}

	private int CheckStar(SupportCardData card1Info, SupportCardData card2Info)
	{
		if (StarsReversal)
		{
			return CheckCardNumParamSmall(card1Info.CardModel.Stars, card2Info.CardModel.Stars);
		}
		return CheckCardNumParamMax(card1Info.CardModel.Stars, card2Info.CardModel.Stars);
	}

	private int CheckSpecial(SupportCardData card1Info, SupportCardData card2Info)
	{
		return CheckCardNumParamSmall((int)card1Info.CardModel.ArmySpecify, (int)card2Info.CardModel.ArmySpecify);
	}

	private int CheckHp(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_Hp(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Hp(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckArmor(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_Armor(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Armor(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckWeapon1Force(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_MainWeaponForce(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_MainWeaponForce(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckDefense(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_Defense(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Defense(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckCausal(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_Causal(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_Causal(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckDestory(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_Destroy(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0);
		int num2 = CardFormulaManager.Calc_Destroy(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckFireCtrl(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_FireCtrl(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_FireCtrl(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckMove(SupportCardData card1Info, SupportCardData card2Info)
	{
		float newCardNum = card1Info.CardModel.EliteStaticInfo.MoveValue;
		float oldCardNum = card2Info.CardModel.EliteStaticInfo.MoveValue;
		return CheckCardNumParamMax(newCardNum, oldCardNum);
	}

	private int CheckCardCarryCapacity(SupportCardData card1Info, SupportCardData card2Info)
	{
		string[] array = card1Info.CardModel.CargoTalent.Split(';');
		int num = int.Parse(array[1]);
		if (int.Parse(array[0]) != 0)
		{
			num = 0;
		}
		string[] array2 = card2Info.CardModel.CargoTalent.Split(';');
		int num2 = int.Parse(array2[1]);
		if (int.Parse(array2[0]) != 0)
		{
			num2 = 0;
		}
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckMotor(SupportCardData card1Info, SupportCardData card2Info)
	{
		int num = CardFormulaManager.Calc_MotorValue(card1Info.CardModel.EliteStaticInfo, card1Info.CardModel.Level, 0, 0);
		int num2 = CardFormulaManager.Calc_MotorValue(card2Info.CardModel.EliteStaticInfo, card2Info.CardModel.Level, 0, 0);
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckArmyType(SupportCardData card1Info, SupportCardData card2Info)
	{
		return CheckCardNumParamMax(float.Parse(((int)card1Info.CardModel.ArmySoldier/*cast due to constrained. prefix*/).ToString()), float.Parse(((int)card2Info.CardModel.ArmySoldier/*cast due to constrained. prefix*/).ToString()));
	}

	private int CheckCardSafety(SupportCardData card1Info, SupportCardData card2Info)
	{
		string[] array = card1Info.CardModel.CargoTalent.Split(';');
		int num = int.Parse(array[1]);
		if (int.Parse(array[0]) != 1)
		{
			num = 0;
		}
		string[] array2 = card2Info.CardModel.CargoTalent.Split(';');
		int num2 = int.Parse(array2[1]);
		if (int.Parse(array2[0]) != 1)
		{
			num2 = 0;
		}
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckCardReconnaissance(SupportCardData card1Info, SupportCardData card2Info)
	{
		string[] array = card1Info.CardModel.CargoTalent.Split(';');
		int num = int.Parse(array[1]);
		if (int.Parse(array[0]) != 2)
		{
			num = 0;
		}
		string[] array2 = card2Info.CardModel.CargoTalent.Split(';');
		int num2 = int.Parse(array2[1]);
		if (int.Parse(array2[0]) != 2)
		{
			num2 = 0;
		}
		return CheckCardNumParamMax(num, num2);
	}

	private int CheckCardUid(SupportCardData card1Info, SupportCardData card2Info)
	{
		return CheckCardNumParamSmall(int.Parse(card1Info.Uid), int.Parse(card2Info.Uid));
	}

	private int CheckCardId(SupportCardData card1Info, SupportCardData card2Info)
	{
		return CheckCardNumParamSmall(card1Info.CardModel.CardId, card2Info.CardModel.CardId);
	}
}
