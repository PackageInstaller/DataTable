using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public static class UnitViewFactory
{
	public static UnitView CreateBattleUnitView(BattleUnitViewPOD rPOD, int nTeamIndex)
	{
		UnitView unitView = new UnitView
		{
			guid = rPOD.guid,
			configID = rPOD.configID,
			teamIndex = nTeamIndex,
			formationIndex = rPOD.formationIndex,
			unitType = (EUnitType)rPOD.unitType,
			skinID = rPOD.skinID,
			equips = rPOD.equip,
			accessories = new List<int>(rPOD.accessory)
		};
		UnitViewProperty unitViewProperty = new UnitViewProperty();
		if (unitView.unitType == EUnitType.Hero)
		{
			CfgHero cfgHero = TableCenter.hero.Get(unitView.configID);
			unitViewProperty.radius = (float)cfgHero.Radius / 100f;
			if (unitView.skinID == 0)
			{
				unitView.skinID = cfgHero.DefaultSkin;
			}
			int skinID = unitView.skinID;
			CfgSkin cfgSkin = TableCenter.skin.Get(skinID);
			unitViewProperty.roleName = cfgSkin.BattleModel;
			unitViewProperty.resPath = cfgSkin.BattleModel_fullPath;
			unitViewProperty.entityType = 0;
			unitViewProperty.actionBarHead = (string.IsNullOrEmpty(cfgSkin.ActionBarHeadPrefab) ? "" : cfgSkin.ActionBarHeadPrefab_fullPath);
			unitViewProperty.inActiveIconPath = cfgSkin.InActionHeadIcon_fullPath;
			unitViewProperty.name = cfgHero.Name;
			unitViewProperty.widgetPath = PathConstant.GetHeroWidgetPath(unitViewProperty.roleName, cfgSkin.WidgetEntityAsset);
			unitViewProperty.bornTimeline = cfgSkin.BornTL;
			unitViewProperty.effectScale = cfgSkin.EffectScale;
		}
		else
		{
			CfgMonster cfgMonster = TableCenter.monster.Get(unitView.configID);
			unitViewProperty.roleName = cfgMonster.EntityAsset;
			unitViewProperty.resPath = cfgMonster.EntityAsset_fullPath;
			unitViewProperty.entityType = 1;
			unitViewProperty.radius = (float)cfgMonster.Radius / 100f;
			unitViewProperty.weaknessTypeList = cfgMonster.WeakType;
			unitViewProperty.actionBarHead = (string.IsNullOrEmpty(cfgMonster.ActionBarHeadPrefab) ? "" : cfgMonster.ActionBarHeadPrefab_fullPath);
			unitViewProperty.inActiveIconPath = cfgMonster.InActionHeadIcon_fullPath;
			unitViewProperty.name = cfgMonster.Name;
			unitViewProperty.bornTimeline = cfgMonster.BornTL;
			unitViewProperty.deadTimeline = cfgMonster.DieTL;
			unitViewProperty.effectScale = cfgMonster.EffectScale;
		}
		unitView.property = unitViewProperty;
		AttributeViewComponent attributeViewComponent = unitView.AddComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
		unitView.AddComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		unitView.AddComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent);
		unitView.AddComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent);
		unitView.AddComponent<EffectComponent>(ETComponentType.EffectComponent);
		SkillViewComponent skillViewComponent = unitView.AddComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		unitView.AddComponentWithPool<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		unitView.AddComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
		unitView.AddComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		unitView.AddComponent<HaloViewComponent>(ETComponentType.HaloViewComponent);
		unitView.AddComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		unitView.AddComponent<BulletComponent>(ETComponentType.BulletComponent);
		CollisionViewComponent collisionViewComponent = unitView.AddComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent);
		unitView.AddComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
		unitView.AddComponent<ChargeViewComponent>(ETComponentType.ChargeViewComponent);
		unitView.AddComponent<BattleImpactComponent>(ETComponentType.BattleImpactComponent);
		PetViewComponent petViewComponent = unitView.AddComponent<PetViewComponent>(ETComponentType.PetViewComponent);
		unitView.AddComponent<UnitAccessoryViewComponent>(ETComponentType.UnitAccessoryViewComponent);
		unitView.AddComponent<SelectionViewComponent>(ETComponentType.SelectionViewComponent);
		unitView.AddComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent);
		skillViewComponent.Initialize(rPOD.skills);
		attributeViewComponent.Initialize(rPOD.attr);
		collisionViewComponent.Initialize(ECollisionType.Circle, unitView.radius.ToLFloat(), LFloat.zero);
		petViewComponent.Initialize(rPOD.pet);
		unitView.pos = rPOD.pos.ToLV2();
		unitView.forward = rPOD.forward.ToLV2();
		BattleUtil.InitializeBackstabRange(unitView.backstabRange, rPOD.flankAngle, rPOD.backAngle);
		unitView.maxWeaknessPoint = rPOD.weaknessPoint;
		unitView.weaknessPoint = unitView.maxWeaknessPoint;
		unitView.weaknessType = EDamageType.None;
		if (unitView.property.weaknessTypeList != null)
		{
			for (int i = 0; i < unitView.property.weaknessTypeList.Count; i++)
			{
				unitView.weaknessType |= (EDamageType)(1 << unitView.property.weaknessTypeList.get_Item(i));
			}
		}
		return unitView;
	}

	public static TotemView CreateBattleTotemView(TotemResponse resp, int teamIndex, UnitView summoner)
	{
		BattleUnitViewPOD unit = resp.unit;
		TotemView totemView = new TotemView
		{
			guid = unit.guid,
			teamIndex = teamIndex,
			unitType = EUnitType.Totem,
			summonerUnit = summoner
		};
		TotemViewComponent totemViewComponent = totemView.AddComponent<TotemViewComponent>(ETComponentType.TotemViewComponent);
		totemView.AddComponent<EffectComponent>(ETComponentType.EffectComponent);
		totemView.AddComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		totemView.AddComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		totemView.AddComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent);
		totemView.pos = unit.pos.ToLV2();
		totemView.forward = LVector2.zero;
		totemViewComponent.Initialize(resp.effectName);
		return totemView;
	}
}
