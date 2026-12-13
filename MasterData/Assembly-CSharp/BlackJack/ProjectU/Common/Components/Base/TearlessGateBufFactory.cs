using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufFactory
{
	public static ITearlessGateBuf _0024Fkc(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1 = null)
	{
		ConfigDataTearlessGateBufInfo configDataTearlessGateBufInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(_1);
		if (configDataTearlessGateBufInfo == null)
		{
			return null;
		}
		switch (configDataTearlessGateBufInfo.FuncType)
		{
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Common:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Mock:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_NotSelectable:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattle:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_BanActiveItem:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattleActiveItem:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_BanFaBao:
		case TearlessGateBufFuncType.TearlessGateBufFuncType_SilencedTag:
			return new TearlessGateBufCommon(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByOpenGridCount:
			return new TearlessGateBufPropertiesByOpenGridCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByItemUseCount:
			return new TearlessGateBufPropertiesByItemUseCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnStage:
			return new TearlessGateBufDropOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnUsedActiveItem:
			return new TearlessGateBufDropOnUsedActiveItem(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnKillAllMonster:
			return new TearlessGateBufDropOnKillAllMonster(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_BattleAssist:
			return new TearlessGateBufMonsterBattleAssist(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_ItemDoubleTrigger:
			return new TearlessGateBufItemDoubleTrigger(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerDamate:
			return new TearlessGateBufTriggerDamage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HpLock:
			return new TearlessGateBufMonster_HpLock(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible:
			return new TearlessGateBufMonster_Invincible(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnEnterLayer:
			return new TearlessGateBufDropOnEnterLayer(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageProtect:
			return new TearlessGateBufMonster_DamageProtect(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpOnStageForOtherMonster:
			return new TearlessGateBufMonster_HealHpOnStageForOtherMonster(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_ReduceHpOnStageForOtherMonster:
			return new TearlessGateBufMonster_ReduceHpOnStageForOtherMonster(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageChange:
			return new TearlessGateBufMonster_DamageChange(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage:
			return new TearlessGateBufTriggerEventOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpMaxOnRevealOtherMonster:
			return new TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_SummonMonsterOnStage:
			return new TearlessGateBufMonster_SummonMonsterOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyCostFix:
			return new TearlessGateBufFaBaoEnergyCostFix(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyMaxFix:
			return new TearlessGateBufFaBaoEnergyMaxFix(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseFaBaoCountOnStage:
			return new TearlessGateBufTriggerEventByUseFaBaoCountOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseItemCountOnStage:
			return new TearlessGateBufTriggerEventByUseItemCountOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByMonsterCount:
			return new TearlessGateBufPropertiesByMonsterCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_AttachLayerBufOnStage:
			return new TearlessGateBufAttachLayerBufOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_SilenceTargetOnStage:
			return new TearlessGateBufSilenceTargetOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyItemCountOnStage:
			return new TearlessGateBufDropByBuyItemCountOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_AttachBufToMonsterOnStage:
			return new TearlessGateBufAttachBufToMonsterOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByItemGroupUseCount:
			return new TearlessGateBufPropertiesByItemGroupUseCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyOpenGridCountOnStage:
			return new TearlessGateBufDropByBuyOpenGridCountOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByBuyOpenGridCountOnStage:
			return new TearlessGateBufTriggerEventByBuyOpenGridCountOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_BattleCostFatigueFix:
			return new TearlessGateBufBattleCostFatigueFix(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByFishCoinCount:
			return new TearlessGateBufPropertiesByFishCoinCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOrTriggerEventByFishCoinCountOnStage:
			return new TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByItemGroupItemCount:
			return new TearlessGateBufPropertiesByItemGroupItemCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropByItemGroupItemCount:
			return new TearlessGateBufDropByItemGroupItemCount(_1, _1, _1);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PlayerBattleAssist:
			return new TearlessGateBufPlayerBattleAssist(_1, _1, _1);
		default:
			_1._0024PIe("TearlessGateBufFactory.CreateTearlessGateBuf funcType not find. type:{0}", configDataTearlessGateBufInfo.FuncType);
			return null;
		}
	}
}
