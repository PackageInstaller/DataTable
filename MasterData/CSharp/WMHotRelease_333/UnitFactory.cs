using System.Collections.Generic;
using UnityEngine;

public class UnitFactory
{
	public static BaseUnitCtrl CreateCardCorpUnit(UnitInfo info, bool addToUnitManager)
	{
		return CreateUnitByInfo(info, UnitForcesManager.Inst.playerForcesData, addToUnitManager);
	}

	public static BaseUnitCtrl CreateMonsterUnit(UnitInfo info, bool addToUnitManager)
	{
		return CreateUnitByInfo(info, UnitForcesManager.Inst.defaultMonsterForcesData, addToUnitManager);
	}

	private static BaseUnitCtrl CreateUnitByInfo(UnitInfo info, UnitForcesData unitForcesData, bool addToUnitManager)
	{
		GameObject go = CreateUnitGameObject(info.ResPath);
		BaseUnitModel baseUnitModel = new BaseUnitModel(unitForcesData, info.unitDynamicId, info);
		baseUnitModel.UpdateOriginPosition();
		if (UnitForcesManager.Inst.IsPlayerFriend(unitForcesData.forces))
		{
			SetPlayerUnitAIType(baseUnitModel);
		}
		else
		{
			baseUnitModel.SetAIType(BattleEditUtils.GetDefaultAI(info.cardId));
		}
		if (addToUnitManager)
		{
			UnitManager.Inst.AddUnitModel(baseUnitModel);
		}
		BaseUnitCtrl baseUnitCtrl = go.RequireHotComponent<BaseUnitCtrl>();
		baseUnitCtrl.Init(MapCtrl.inst.DynamicObjsAnchor, baseUnitModel);
		if (addToUnitManager)
		{
			UnitManager.Inst.AddUnitCtrl(baseUnitCtrl);
		}
		baseUnitCtrl.skillCtrl.InitSkill();
		return baseUnitCtrl;
	}

	public static BaseUnitCtrl CreateMapSetUnit(string resPath, UnitInfo info, MapPointUnitData mapData)
	{
		if (MapCtrl.inst.mapData.isSkillFromMapEditor)
		{
			info.SwitchSkill(mapData.skillId, mapData.skillLv, mapData.skillId2, mapData.skillLv2, mapData.passiveId, mapData.passiveLv, mapData.appendSkillId, mapData.appendSkillLv, mapData.specialitySkillId, mapData.specialitySkillLv);
		}
		else
		{
			int result = 0;
			int.TryParse(mapData.specialitySkillLv, out result);
			info.InitSkillFromConfig(mapData.skillLv, mapData.skillLv2, mapData.appendSkillLv, mapData.passiveLv, result);
		}
		return CreateMapPointUnit(resPath, info, mapData);
	}

	public static BaseUnitCtrl CreateSummonUnit(string resPath, UnitInfo info, MapPointUnitData mapData)
	{
		int.TryParse(mapData.specialitySkillLv, out var result);
		info.InitSkillFromConfig(mapData.skillLv, mapData.skillLv2, mapData.appendSkillLv, mapData.passiveLv, result);
		return CreateMapPointUnit(resPath, info, mapData);
	}

	private static BaseUnitCtrl CreateMapPointUnit(string resPath, UnitInfo info, MapPointUnitData mapData)
	{
		GameObject go = CreateUnitGameObject(resPath);
		BaseUnitModel baseUnitModel = new BaseUnitModel(UnitForcesManager.Inst.GetForcesDataByCorpsIndex(mapData.corpsIndex), info.unitDynamicId, info);
		baseUnitModel.UpdateOriginPosition();
		baseUnitModel.SetAIType(mapData.aiType);
		baseUnitModel.SetAttackTendency(mapData.attackTendency);
		baseUnitModel.SetFirstTargetForces(mapData.firstTargetCorpsIndex);
		baseUnitModel.SetDelaySwitchToAttack(mapData.delaySwitchToAttack);
		baseUnitModel.SetCounterInfo(mapData.counterGroupId, mapData.isEnableCounter);
		baseUnitModel.SetMarkId(mapData.markId);
		baseUnitModel.SetMoveOrder(mapData.moveOrder);
		baseUnitModel.SetWinPoint(mapData.winPoint);
		baseUnitModel.ChangeFaceTo(mapData.faceTo);
		baseUnitModel.UpdateOriginFaceTo();
		baseUnitModel.UpdateOriginFaceTo();
		baseUnitModel.SetDeadFinishType(mapData.deadFinishType);
		baseUnitModel.SetFromMapSign(isFromMap: true);
		baseUnitModel.SetMapEditAddVal(mapData.hpAddVal, mapData.armorAddVal, mapData.forceAddVal, mapData.destroyAddVal, mapData.defenseAddVal, mapData.fireCtrlAddVal, mapData.motorAddVal, mapData.causalAddVal);
		baseUnitModel.SetInitHpAndArmor(mapData.initHpPercent, mapData.initArmorPercent);
		if (Define.CardIdIsMonster(baseUnitModel.cardId))
		{
			baseUnitModel.SetAttributeModifyByMapConfig(MapCtrl.inst.mapData);
		}
		baseUnitModel.isShowHead = mapData.needUnitIcon;
		UnitManager.Inst.AddUnitModel(baseUnitModel);
		BaseUnitCtrl baseUnitCtrl = go.RequireHotComponent<BaseUnitCtrl>();
		baseUnitCtrl.Init(MapCtrl.inst.DynamicObjsAnchor, baseUnitModel);
		UnitManager.Inst.AddUnitCtrl(baseUnitCtrl);
		baseUnitCtrl.skillCtrl.InitSkill();
		return baseUnitCtrl;
	}

	public static BlockUnitCtrl CreateBlock(string resPath, UnitInfo info, MapPointBlockData blockData)
	{
		GameObject gameObject = CreateUnitGameObject(resPath);
		BlockUnitModel blockUnitModel = new BlockUnitModel(blockData, info.unitDynamicId, info);
		blockUnitModel.SetMarkId(blockData.markId);
		blockUnitModel.OnEnterBattle();
		UnitManager.Inst.AddUnitModel(blockUnitModel);
		if (blockData.is2D)
		{
			GameObject gameObject2 = new GameObject("collider");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.AddComponent<BoxCollider>();
		}
		else if (gameObject.GetComponent<BoxCollider>() == null)
		{
			BoxCollider componentInChildren = gameObject.GetComponentInChildren<BoxCollider>();
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			if (componentInChildren != null)
			{
				boxCollider.size = componentInChildren.size;
				boxCollider.center = componentInChildren.center;
				Object.Destroy(componentInChildren);
			}
		}
		BlockUnitCtrl blockUnitCtrl = gameObject.RequireHotComponent<BlockUnitCtrl>();
		blockUnitCtrl.Init(MapCtrl.inst.DynamicObjsAnchor, blockUnitModel);
		UnitManager.Inst.AddUnitCtrl(blockUnitCtrl);
		return blockUnitCtrl;
	}

	public static void CreateBlockOfWZD(PerformData performData, GridVector pos, string param)
	{
		int num = int.Parse(param);
		if (num != -1 && (MapCtrl.inst.mapData.WZDCanReGet(num) || !MapData.wzdServerRecord.Contains(num)))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(GridEffect.DX54, param);
			RawSummonBlockCommand.CreateAndExcute(performData, 100011, pos, dictionary);
		}
	}

	private static GameObject CreateUnitGameObject(string resPath)
	{
		float num = WMUtils.Tick;
		GameObject gameObject = null;
		try
		{
			gameObject = Common.CreateObj<GameObject>(resPath);
		}
		catch
		{
			gameObject = new GameObject("NLLL");
		}
		if (AppOptions.inst.showLoadTime)
		{
			Debug.LogError("模型（" + resPath + "）创建耗时：" + ((float)WMUtils.Tick - num) + " ms");
			num = WMUtils.Tick;
		}
		return gameObject;
	}

	private static void SetPlayerUnitAIType(BaseUnitModel model)
	{
		if (model.aiType != AIType.None)
		{
			return;
		}
		ArmySoldier armySoldier = model.Info.ArmySoldier;
		switch (armySoldier)
		{
		case ArmySoldier.LandSelfGun:
			model.SetAIType(AIType.SelfPropelledArtilleryAI);
			return;
		case ArmySoldier.AirBomber:
			model.SetAIType(AIType.AirBomberAI);
			return;
		case ArmySoldier.RepairVehicle:
		case ArmySoldier.AirTransport:
			model.SetAIType(AIType.RepairVehicleAI);
			return;
		}
		if (AIHelper.IsSpecialFlakCannon(model))
		{
			model.SetAIType(AIType.FlakCannonAI);
		}
		else if (armySoldier == ArmySoldier.Barbette)
		{
			model.SetAIType(AIType.BarbetteAI);
		}
		else
		{
			model.SetAIType(AIType.BaseAI);
		}
	}
}
