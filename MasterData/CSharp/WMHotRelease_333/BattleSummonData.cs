using System.Collections.Generic;
using UnityEngine;

public class BattleSummonData : BattlePerformData
{
	private GridVector _pos = GridVector.zero;

	private int _cardId;

	private bool _isMonster;

	private int _elite;

	private int _lv;

	private int _skinId = 1;

	private BaseUnitCtrl _tempUnit;

	private Dictionary<AttributeType, int> _setAttribute;

	public void Init(GridVector pos, int cardId, bool isMonster, int elite, int lv, Dictionary<AttributeType, int> setAttribute, int skinId = 1)
	{
		_pos.x = pos.x;
		_pos.y = pos.y;
		_cardId = cardId;
		_skinId = skinId;
		_isMonster = isMonster;
		_elite = ((!_isMonster || elite != -1) ? elite : 0);
		_lv = ((!_isMonster || lv != -1) ? lv : 0);
		_setAttribute = setAttribute;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		int unitDynamicId = UnitManager.CreateNewDynamicId();
		if (_isMonster)
		{
			MapPointUnitData mapPointUnitData = new MapPointUnitData();
			mapPointUnitData.pos = _pos;
			mapPointUnitData.faceTo = FaceTo.Left;
			mapPointUnitData.gridsPos.Add(_pos);
			mapPointUnitData.cardId = _cardId;
			mapPointUnitData.skinId = _skinId;
			mapPointUnitData.aiType = AIType.EnemyAI_Normal;
			mapPointUnitData.corpsIndex = 1;
			UnitInfo unitInfo = UnitInfo.CreateFromMonster(new MonsterStaticModel(_cardId, _elite, _lv), _pos, unitDynamicId);
			SetAttribute(unitInfo);
			_tempUnit = UnitFactory.CreateSummonUnit(unitInfo.ResPath, unitInfo, mapPointUnitData);
		}
		else
		{
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(_cardId);
			if (_skinId != 1)
			{
				cardByCardId.ChangeSkin(_skinId);
			}
			UnitInfo unitInfo = UnitInfo.CreateFromCard(cardByCardId, _pos, unitDynamicId);
			if (_elite != -1)
			{
				unitInfo.SetElite(_elite);
			}
			if (_lv != -1)
			{
				unitInfo.SetLevel(_lv);
			}
			SetAttribute(unitInfo);
			_tempUnit = GameCtrl.inst.CreateSelfCharacter(unitInfo);
		}
		_tempUnit.view.HideContent();
	}

	private void SetAttribute(UnitInfo info)
	{
		if (_setAttribute == null)
		{
			return;
		}
		foreach (KeyValuePair<AttributeType, int> item in _setAttribute)
		{
			switch (item.Key)
			{
			case AttributeType.Hp:
				info.SetHp(item.Value);
				break;
			case AttributeType.WeaponForce:
				info.SetWeaponForce(item.Value);
				break;
			case AttributeType.Defense:
				info.SetDefense(item.Value);
				break;
			case AttributeType.MoveValue:
				info.SetMoveValue(item.Value);
				break;
			case AttributeType.MotorValue:
				info.SetMotor(item.Value);
				break;
			case AttributeType.Destroy:
				info.SetDestroy(item.Value);
				break;
			case AttributeType.FireCtrl:
				info.SetFireCtrl(item.Value);
				break;
			default:
				Debug.LogError("未处理的属性类型：" + item.Key);
				return;
			}
		}
	}

	public override void OnPerform()
	{
		_tempUnit.model.OnEnterBattle();
		_tempUnit.view.OnEnterBattle(null);
		_tempUnit.view.SetBottomBarState(show: true);
		BattleEventParam.BattleRoleEnterEvtPerformParam.DynamicId = _tempUnit.model.dynamicId;
		BattleEventParam.BattleRoleEnterEvtPerformParam.Force = _tempUnit.model.unitForce;
		BattleEventParam.BattleRoleEnterEvtPerformParam.CardId = _tempUnit.model.cardId;
		BattleEventSystem.Inst.DispatchEvent(118, BattleEventParam.BattleRoleEnterEvtPerformParam);
		if (!UnitForcesManager.Inst.IsPlayerFriend(_tempUnit.model.unitForce))
		{
			BattleUI.inst.UpdateShowEnemyCount(newEnemyEntry: true);
		}
	}

	public override void Undo()
	{
		base.Undo();
		_tempUnit.Remove(needDestroy: true);
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
		_cardId = -1;
		_isMonster = false;
		_elite = 0;
		_lv = 1;
		_tempUnit = null;
		_setAttribute = null;
	}

	public BaseUnitCtrl GetSummonUnit()
	{
		return _tempUnit;
	}
}
