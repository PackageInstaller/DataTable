using System.Collections.Generic;

public class CheckTargetTypeLogic : BaseSkillLogic
{
	private int _cardId = -1;

	private bool _useAndCheck = true;

	private bool _checkAttacker;

	private bool _isBlock;

	private List<ArmyType> _armyType = new List<ArmyType>();

	private List<ArmySoldier> _armySoldier = new List<ArmySoldier>();

	private List<ArmySpecify> _armySpecify = new List<ArmySpecify>();

	private List<DefenceArea> _defenceArea = new List<DefenceArea>();

	private List<BattleGroup> _battleGroup = new List<BattleGroup>();

	private List<ArmyFamily> _armyFamily = new List<ArmyFamily>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_useAndCheck = data.SkillParamDic.get_Item("use_and_check").ToString() == "1";
		if (data.SkillParamDic.ContainsKey("check_attacker"))
		{
			_checkAttacker = data.SkillParamDic.get_Item("check_attacker").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("army_type"))
		{
			string[] array = data.SkillParamDic.get_Item("army_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_armyType.Add((ArmyType)int.Parse(array[i]));
			}
		}
		if (data.SkillParamDic.ContainsKey("army_soldier"))
		{
			string[] array2 = data.SkillParamDic.get_Item("army_soldier").ToString().Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				_armySoldier.Add((ArmySoldier)int.Parse(array2[j]));
			}
		}
		if (data.SkillParamDic.ContainsKey("army_specify"))
		{
			string[] array3 = data.SkillParamDic.get_Item("army_specify").ToString().Split(',');
			for (int k = 0; k < array3.Length; k++)
			{
				_armySpecify.Add((ArmySpecify)int.Parse(array3[k]));
			}
		}
		if (data.SkillParamDic.ContainsKey("defence_area"))
		{
			string[] array4 = data.SkillParamDic.get_Item("defence_area").ToString().Split(',');
			for (int l = 0; l < array4.Length; l++)
			{
				_defenceArea.Add((DefenceArea)int.Parse(array4[l]));
			}
		}
		if (data.SkillParamDic.ContainsKey("battle_group"))
		{
			string[] array5 = data.SkillParamDic.get_Item("battle_group").ToString().Split(',');
			for (int m = 0; m < array5.Length; m++)
			{
				_battleGroup.Add((BattleGroup)int.Parse(array5[m]));
			}
		}
		if (data.SkillParamDic.ContainsKey("army_family"))
		{
			string[] array6 = data.SkillParamDic.get_Item("army_family").ToString().Split(',');
			for (int n = 0; n < array6.Length; n++)
			{
				_armyFamily.Add((ArmyFamily)int.Parse(array6[n]));
			}
		}
		if (data.SkillParamDic.ContainsKey("is_block"))
		{
			_isBlock = data.SkillParamDic.get_Item("is_block").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("card_id"))
		{
			_cardId = int.Parse(data.SkillParamDic.get_Item("card_id").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl baseUnitCtrl = ((!_checkAttacker) ? inputData.Target : inputData.Attacker);
		bool flag = _useAndCheck;
		if (_armyType.Count > 0)
		{
			bool flag2 = false;
			for (int i = 0; i < baseUnitCtrl.model.ArmyTypes.Count; i++)
			{
				ArmyType item = baseUnitCtrl.model.ArmyTypes.get_Item(i);
				if (_armyType.Contains(item))
				{
					flag2 = true;
					break;
				}
			}
			flag = ((!_useAndCheck) ? (flag2 || flag) : (flag2 && flag));
		}
		if (_armySoldier.Count > 0)
		{
			bool flag3 = _armySoldier.Contains(baseUnitCtrl.model.ArmySoldier);
			flag = ((!_useAndCheck) ? (flag3 || flag) : (flag3 && flag));
		}
		if (_armySpecify.Count > 0)
		{
			bool flag4 = _armySpecify.Contains(baseUnitCtrl.model.ArmySpecify);
			flag = ((!_useAndCheck) ? (flag4 || flag) : (flag4 && flag));
		}
		if (_defenceArea.Count > 0)
		{
			bool flag5 = _defenceArea.Contains(baseUnitCtrl.model.DefenceArea);
			flag = ((!_useAndCheck) ? (flag5 || flag) : (flag5 && flag));
		}
		if (_battleGroup.Count > 0)
		{
			bool flag6 = _battleGroup.Contains(baseUnitCtrl.model.BattleGroup);
			flag = ((!_useAndCheck) ? (flag6 || flag) : (flag6 && flag));
		}
		if (_armyFamily.Count > 0)
		{
			bool flag7 = false;
			for (int j = 0; j < baseUnitCtrl.model.ArmyFamilys.Count; j++)
			{
				ArmyFamily item2 = baseUnitCtrl.model.ArmyFamilys.get_Item(j);
				if (_armyFamily.Contains(item2))
				{
					flag7 = true;
					break;
				}
			}
			flag = ((!_useAndCheck) ? (flag7 || flag) : (flag7 && flag));
		}
		if (_isBlock)
		{
			bool isBlock = baseUnitCtrl.model.isBlock;
			flag = ((!_useAndCheck) ? (isBlock || flag) : (isBlock && flag));
		}
		if (_cardId != -1)
		{
			bool flag8 = _cardId == baseUnitCtrl.model.cardId;
			flag = ((!_useAndCheck) ? (flag8 || flag) : (flag8 && flag));
		}
		if (flag)
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_useAndCheck = true;
		_armyType.Clear();
		_armySoldier.Clear();
		_armySpecify.Clear();
		_defenceArea.Clear();
		_battleGroup.Clear();
	}
}
