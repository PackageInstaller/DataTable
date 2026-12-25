using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufFactory
{
	public static ITearlessGateBuf _0024tnc(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3 = null)
	{
		ConfigDataTearlessGateBufInfo configDataTearlessGateBufInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(p1);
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
			return new TearlessGateBufCommon(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByOpenGridCount:
			return new TearlessGateBufPropertiesByOpenGridCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByItemUseCount:
			return new TearlessGateBufPropertiesByItemUseCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnStage:
			return new TearlessGateBufDropOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnUsedActiveItem:
			return new TearlessGateBufDropOnUsedActiveItem(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnKillAllMonster:
			return new TearlessGateBufDropOnKillAllMonster(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_BattleAssist:
			return new TearlessGateBufMonsterBattleAssist(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_ItemDoubleTrigger:
			return new TearlessGateBufItemDoubleTrigger(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerDamate:
			return new TearlessGateBufTriggerDamage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HpLock:
			return new TearlessGateBufMonster_HpLock(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible:
			return new TearlessGateBufMonster_Invincible(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnEnterLayer:
			return new TearlessGateBufDropOnEnterLayer(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageProtect:
			return new TearlessGateBufMonster_DamageProtect(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpOnStageForOtherMonster:
			return new TearlessGateBufMonster_HealHpOnStageForOtherMonster(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_ReduceHpOnStageForOtherMonster:
			return new TearlessGateBufMonster_ReduceHpOnStageForOtherMonster(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageChange:
			return new TearlessGateBufMonster_DamageChange(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage:
			return new TearlessGateBufTriggerEventOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpMaxOnRevealOtherMonster:
			return new TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_SummonMonsterOnStage:
			return new TearlessGateBufMonster_SummonMonsterOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyCostFix:
			return new TearlessGateBufFaBaoEnergyCostFix(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyMaxFix:
			return new TearlessGateBufFaBaoEnergyMaxFix(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseFaBaoCountOnStage:
			return new TearlessGateBufTriggerEventByUseFaBaoCountOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseItemCountOnStage:
			return new TearlessGateBufTriggerEventByUseItemCountOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByMonsterCount:
			return new TearlessGateBufPropertiesByMonsterCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_AttachLayerBufOnStage:
			return new TearlessGateBufAttachLayerBufOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_SilenceTargetOnStage:
			return new TearlessGateBufSilenceTargetOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyItemCountOnStage:
			return new TearlessGateBufDropByBuyItemCountOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_AttachBufToMonsterOnStage:
			return new TearlessGateBufAttachBufToMonsterOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByItemGroupUseCount:
			return new TearlessGateBufPropertiesByItemGroupUseCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyOpenGridCountOnStage:
			return new TearlessGateBufDropByBuyOpenGridCountOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByBuyOpenGridCountOnStage:
			return new TearlessGateBufTriggerEventByBuyOpenGridCountOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_BattleCostFatigueFix:
			return new TearlessGateBufBattleCostFatigueFix(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByFishCoinCount:
			return new TearlessGateBufPropertiesByFishCoinCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropOrTriggerEventByFishCoinCountOnStage:
			return new TearlessGateBufDropOrTriggerEventByFishCoinCountOnStage(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PropertiesByItemGroupItemCount:
			return new TearlessGateBufPropertiesByItemGroupItemCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_DropByItemGroupItemCount:
			return new TearlessGateBufDropByItemGroupItemCount(p1, p2, p3);
		case TearlessGateBufFuncType.TearlessGateBufFuncType_PlayerBattleAssist:
			return new TearlessGateBufPlayerBattleAssist(p1, p2, p3);
		default:
			p2._0024Qqe("TearlessGateBufFactory.CreateTearlessGateBuf funcType not find. type:{0}", configDataTearlessGateBufInfo.FuncType);
			return null;
		}
	}
}
