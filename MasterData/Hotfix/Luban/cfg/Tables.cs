using System;
using System.Collections.Generic;
using Luban.Serialization;
using cfg.AI;
using cfg.GamePlay;
using cfg.XGameplay;
using cfg.client;
using cfg.common;

namespace cfg;

public class Tables
{
	private Func<string, ByteBuf> _loader;

	private Dictionary<Type, BaseTable> _tables = new Dictionary<Type, BaseTable>();

	public TbAIPrefabConfig TbAIPrefabConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAIPrefabConfig)))
			{
				TbAIPrefabConfig tbAIPrefabConfig = new TbAIPrefabConfig(_loader("gameplay_tbaiprefabconfig"));
				tbAIPrefabConfig.ResolveRef(this);
				_tables.Add(typeof(TbAIPrefabConfig), tbAIPrefabConfig);
			}
			return (TbAIPrefabConfig)_tables[typeof(TbAIPrefabConfig)];
		}
	}

	public TbWeaponAdditionEnergyBuffConfigData TbWeaponAdditionEnergyBuffConfigData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponAdditionEnergyBuffConfigData)))
			{
				TbWeaponAdditionEnergyBuffConfigData tbWeaponAdditionEnergyBuffConfigData = new TbWeaponAdditionEnergyBuffConfigData(_loader("gameplay_tbweaponadditionenergybuffconfigdata"));
				tbWeaponAdditionEnergyBuffConfigData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponAdditionEnergyBuffConfigData), tbWeaponAdditionEnergyBuffConfigData);
			}
			return (TbWeaponAdditionEnergyBuffConfigData)_tables[typeof(TbWeaponAdditionEnergyBuffConfigData)];
		}
	}

	public TbWeaponAdditionOverheatConfigData TbWeaponAdditionOverheatConfigData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponAdditionOverheatConfigData)))
			{
				TbWeaponAdditionOverheatConfigData tbWeaponAdditionOverheatConfigData = new TbWeaponAdditionOverheatConfigData(_loader("gameplay_tbweaponadditionoverheatconfigdata"));
				tbWeaponAdditionOverheatConfigData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponAdditionOverheatConfigData), tbWeaponAdditionOverheatConfigData);
			}
			return (TbWeaponAdditionOverheatConfigData)_tables[typeof(TbWeaponAdditionOverheatConfigData)];
		}
	}

	public TbWeaponAdditionShootSpecialBulletConfigData TbWeaponAdditionShootSpecialBulletConfigData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponAdditionShootSpecialBulletConfigData)))
			{
				TbWeaponAdditionShootSpecialBulletConfigData tbWeaponAdditionShootSpecialBulletConfigData = new TbWeaponAdditionShootSpecialBulletConfigData(_loader("gameplay_tbweaponadditionshootspecialbulletconfigdata"));
				tbWeaponAdditionShootSpecialBulletConfigData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponAdditionShootSpecialBulletConfigData), tbWeaponAdditionShootSpecialBulletConfigData);
			}
			return (TbWeaponAdditionShootSpecialBulletConfigData)_tables[typeof(TbWeaponAdditionShootSpecialBulletConfigData)];
		}
	}

	public TbWeaponAdditionSpinUpConfigData TbWeaponAdditionSpinUpConfigData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponAdditionSpinUpConfigData)))
			{
				TbWeaponAdditionSpinUpConfigData tbWeaponAdditionSpinUpConfigData = new TbWeaponAdditionSpinUpConfigData(_loader("gameplay_tbweaponadditionspinupconfigdata"));
				tbWeaponAdditionSpinUpConfigData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponAdditionSpinUpConfigData), tbWeaponAdditionSpinUpConfigData);
			}
			return (TbWeaponAdditionSpinUpConfigData)_tables[typeof(TbWeaponAdditionSpinUpConfigData)];
		}
	}

	public TBWeaponDecalAndHitData TBWeaponDecalAndHitData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBWeaponDecalAndHitData)))
			{
				TBWeaponDecalAndHitData tBWeaponDecalAndHitData = new TBWeaponDecalAndHitData(_loader("gameplay_tbweapondecalandhitdata"));
				tBWeaponDecalAndHitData.ResolveRef(this);
				_tables.Add(typeof(TBWeaponDecalAndHitData), tBWeaponDecalAndHitData);
			}
			return (TBWeaponDecalAndHitData)_tables[typeof(TBWeaponDecalAndHitData)];
		}
	}

	public TbWeaponFireLogicInstantConfigData TbWeaponFireLogicInstantConfigData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponFireLogicInstantConfigData)))
			{
				TbWeaponFireLogicInstantConfigData tbWeaponFireLogicInstantConfigData = new TbWeaponFireLogicInstantConfigData(_loader("gameplay_tbweaponfirelogicinstantconfigdata"));
				tbWeaponFireLogicInstantConfigData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponFireLogicInstantConfigData), tbWeaponFireLogicInstantConfigData);
			}
			return (TbWeaponFireLogicInstantConfigData)_tables[typeof(TbWeaponFireLogicInstantConfigData)];
		}
	}

	public TbWeaponPersistenceConfigInstantData TbWeaponPersistenceConfigInstantData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponPersistenceConfigInstantData)))
			{
				TbWeaponPersistenceConfigInstantData tbWeaponPersistenceConfigInstantData = new TbWeaponPersistenceConfigInstantData(_loader("gameplay_tbweaponpersistenceconfiginstantdata"));
				tbWeaponPersistenceConfigInstantData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponPersistenceConfigInstantData), tbWeaponPersistenceConfigInstantData);
			}
			return (TbWeaponPersistenceConfigInstantData)_tables[typeof(TbWeaponPersistenceConfigInstantData)];
		}
	}

	public TbWeaponPersistenceConfigInstantSniperData TbWeaponPersistenceConfigInstantSniperData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponPersistenceConfigInstantSniperData)))
			{
				TbWeaponPersistenceConfigInstantSniperData tbWeaponPersistenceConfigInstantSniperData = new TbWeaponPersistenceConfigInstantSniperData(_loader("gameplay_tbweaponpersistenceconfiginstantsniperdata"));
				tbWeaponPersistenceConfigInstantSniperData.ResolveRef(this);
				_tables.Add(typeof(TbWeaponPersistenceConfigInstantSniperData), tbWeaponPersistenceConfigInstantSniperData);
			}
			return (TbWeaponPersistenceConfigInstantSniperData)_tables[typeof(TbWeaponPersistenceConfigInstantSniperData)];
		}
	}

	public TbBuff TbBuff
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBuff)))
			{
				TbBuff tbBuff = new TbBuff(_loader("common_tbbuff"));
				tbBuff.ResolveRef(this);
				_tables.Add(typeof(TbBuff), tbBuff);
			}
			return (TbBuff)_tables[typeof(TbBuff)];
		}
	}

	public TbPassiveSkill TbPassiveSkill
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPassiveSkill)))
			{
				TbPassiveSkill tbPassiveSkill = new TbPassiveSkill(_loader("common_tbpassiveskill"));
				tbPassiveSkill.ResolveRef(this);
				_tables.Add(typeof(TbPassiveSkill), tbPassiveSkill);
			}
			return (TbPassiveSkill)_tables[typeof(TbPassiveSkill)];
		}
	}

	public TbBaseSceneConfig TbBaseSceneConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBaseSceneConfig)))
			{
				TbBaseSceneConfig tbBaseSceneConfig = new TbBaseSceneConfig(_loader("common_tbbasesceneconfig"));
				tbBaseSceneConfig.ResolveRef(this);
				_tables.Add(typeof(TbBaseSceneConfig), tbBaseSceneConfig);
			}
			return (TbBaseSceneConfig)_tables[typeof(TbBaseSceneConfig)];
		}
	}

	public TbModeSceneConfig TbModeSceneConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbModeSceneConfig)))
			{
				TbModeSceneConfig tbModeSceneConfig = new TbModeSceneConfig(_loader("common_tbmodesceneconfig"));
				tbModeSceneConfig.ResolveRef(this);
				_tables.Add(typeof(TbModeSceneConfig), tbModeSceneConfig);
			}
			return (TbModeSceneConfig)_tables[typeof(TbModeSceneConfig)];
		}
	}

	public TbSceneModeBDConfig TbSceneModeBDConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSceneModeBDConfig)))
			{
				TbSceneModeBDConfig tbSceneModeBDConfig = new TbSceneModeBDConfig(_loader("common_tbscenemodebdconfig"));
				tbSceneModeBDConfig.ResolveRef(this);
				_tables.Add(typeof(TbSceneModeBDConfig), tbSceneModeBDConfig);
			}
			return (TbSceneModeBDConfig)_tables[typeof(TbSceneModeBDConfig)];
		}
	}

	public TbAoe TbAoe
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAoe)))
			{
				TbAoe tbAoe = new TbAoe(_loader("common_tbaoe"));
				tbAoe.ResolveRef(this);
				_tables.Add(typeof(TbAoe), tbAoe);
			}
			return (TbAoe)_tables[typeof(TbAoe)];
		}
	}

	public TbWeaponDataConfig TbWeaponDataConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponDataConfig)))
			{
				TbWeaponDataConfig tbWeaponDataConfig = new TbWeaponDataConfig(_loader("xgameplay_tbweapondataconfig"));
				tbWeaponDataConfig.ResolveRef(this);
				_tables.Add(typeof(TbWeaponDataConfig), tbWeaponDataConfig);
			}
			return (TbWeaponDataConfig)_tables[typeof(TbWeaponDataConfig)];
		}
	}

	public TbMonsterProperty TbMonsterProperty
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterProperty)))
			{
				TbMonsterProperty tbMonsterProperty = new TbMonsterProperty(_loader("ai_tbmonsterproperty"));
				tbMonsterProperty.ResolveRef(this);
				_tables.Add(typeof(TbMonsterProperty), tbMonsterProperty);
			}
			return (TbMonsterProperty)_tables[typeof(TbMonsterProperty)];
		}
	}

	public TbMonsterType TbMonsterType
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterType)))
			{
				TbMonsterType tbMonsterType = new TbMonsterType(_loader("ai_tbmonstertype"));
				tbMonsterType.ResolveRef(this);
				_tables.Add(typeof(TbMonsterType), tbMonsterType);
			}
			return (TbMonsterType)_tables[typeof(TbMonsterType)];
		}
	}

	public TbMonsterSkillGroupItem TbMonsterSkillGroupItem
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterSkillGroupItem)))
			{
				TbMonsterSkillGroupItem tbMonsterSkillGroupItem = new TbMonsterSkillGroupItem(_loader("ai_tbmonsterskillgroupitem"));
				tbMonsterSkillGroupItem.ResolveRef(this);
				_tables.Add(typeof(TbMonsterSkillGroupItem), tbMonsterSkillGroupItem);
			}
			return (TbMonsterSkillGroupItem)_tables[typeof(TbMonsterSkillGroupItem)];
		}
	}

	public TbMonsterInstance TbMonsterInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterInstance)))
			{
				TbMonsterInstance tbMonsterInstance = new TbMonsterInstance(_loader("common_tbmonsterinstance"));
				tbMonsterInstance.ResolveRef(this);
				_tables.Add(typeof(TbMonsterInstance), tbMonsterInstance);
			}
			return (TbMonsterInstance)_tables[typeof(TbMonsterInstance)];
		}
	}

	public TbMonsterGroupData TbMonsterGroupData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterGroupData)))
			{
				TbMonsterGroupData tbMonsterGroupData = new TbMonsterGroupData(_loader("common_tbmonstergroupdata"));
				tbMonsterGroupData.ResolveRef(this);
				_tables.Add(typeof(TbMonsterGroupData), tbMonsterGroupData);
			}
			return (TbMonsterGroupData)_tables[typeof(TbMonsterGroupData)];
		}
	}

	public TbMonsterGroupType TbMonsterGroupType
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterGroupType)))
			{
				TbMonsterGroupType tbMonsterGroupType = new TbMonsterGroupType(_loader("common_tbmonstergrouptype"));
				tbMonsterGroupType.ResolveRef(this);
				_tables.Add(typeof(TbMonsterGroupType), tbMonsterGroupType);
			}
			return (TbMonsterGroupType)_tables[typeof(TbMonsterGroupType)];
		}
	}

	public TbMonsterEffect TbMonsterEffect
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterEffect)))
			{
				TbMonsterEffect tbMonsterEffect = new TbMonsterEffect(_loader("common_tbmonstereffect"));
				tbMonsterEffect.ResolveRef(this);
				_tables.Add(typeof(TbMonsterEffect), tbMonsterEffect);
			}
			return (TbMonsterEffect)_tables[typeof(TbMonsterEffect)];
		}
	}

	public TbMonsterAttribute TbMonsterAttribute
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterAttribute)))
			{
				TbMonsterAttribute tbMonsterAttribute = new TbMonsterAttribute(_loader("common_tbmonsterattribute"));
				tbMonsterAttribute.ResolveRef(this);
				_tables.Add(typeof(TbMonsterAttribute), tbMonsterAttribute);
			}
			return (TbMonsterAttribute)_tables[typeof(TbMonsterAttribute)];
		}
	}

	public TbChaRotate TbChaRotate
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbChaRotate)))
			{
				TbChaRotate tbChaRotate = new TbChaRotate(_loader("common_tbcharotate"));
				tbChaRotate.ResolveRef(this);
				_tables.Add(typeof(TbChaRotate), tbChaRotate);
			}
			return (TbChaRotate)_tables[typeof(TbChaRotate)];
		}
	}

	public TbBullet TbBullet
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBullet)))
			{
				TbBullet tbBullet = new TbBullet(_loader("common_tbbullet"));
				tbBullet.ResolveRef(this);
				_tables.Add(typeof(TbBullet), tbBullet);
			}
			return (TbBullet)_tables[typeof(TbBullet)];
		}
	}

	public TbInstantFireBullet TbInstantFireBullet
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInstantFireBullet)))
			{
				TbInstantFireBullet tbInstantFireBullet = new TbInstantFireBullet(_loader("common_tbinstantfirebullet"));
				tbInstantFireBullet.ResolveRef(this);
				_tables.Add(typeof(TbInstantFireBullet), tbInstantFireBullet);
			}
			return (TbInstantFireBullet)_tables[typeof(TbInstantFireBullet)];
		}
	}

	public TBVFXConfig TBVFXConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBVFXConfig)))
			{
				TBVFXConfig tBVFXConfig = new TBVFXConfig(_loader("common_tbvfxconfig"));
				tBVFXConfig.ResolveRef(this);
				_tables.Add(typeof(TBVFXConfig), tBVFXConfig);
			}
			return (TBVFXConfig)_tables[typeof(TBVFXConfig)];
		}
	}

	public TbRoleCameraEffectConfig TbRoleCameraEffectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleCameraEffectConfig)))
			{
				TbRoleCameraEffectConfig tbRoleCameraEffectConfig = new TbRoleCameraEffectConfig(_loader("client_tbrolecameraeffectconfig"));
				tbRoleCameraEffectConfig.ResolveRef(this);
				_tables.Add(typeof(TbRoleCameraEffectConfig), tbRoleCameraEffectConfig);
			}
			return (TbRoleCameraEffectConfig)_tables[typeof(TbRoleCameraEffectConfig)];
		}
	}

	public TbCondition TbCondition
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbCondition)))
			{
				TbCondition tbCondition = new TbCondition(_loader("common_tbcondition"));
				tbCondition.ResolveRef(this);
				_tables.Add(typeof(TbCondition), tbCondition);
			}
			return (TbCondition)_tables[typeof(TbCondition)];
		}
	}

	public TbFunctionOpen TbFunctionOpen
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbFunctionOpen)))
			{
				TbFunctionOpen tbFunctionOpen = new TbFunctionOpen(_loader("common_tbfunctionopen"));
				tbFunctionOpen.ResolveRef(this);
				_tables.Add(typeof(TbFunctionOpen), tbFunctionOpen);
			}
			return (TbFunctionOpen)_tables[typeof(TbFunctionOpen)];
		}
	}

	public TbGameConst TbGameConst
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameConst)))
			{
				TbGameConst tbGameConst = new TbGameConst(_loader("common_tbgameconst"));
				tbGameConst.ResolveRef(this);
				_tables.Add(typeof(TbGameConst), tbGameConst);
			}
			return (TbGameConst)_tables[typeof(TbGameConst)];
		}
	}

	public TbDamageConst TbDamageConst
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbDamageConst)))
			{
				TbDamageConst tbDamageConst = new TbDamageConst(_loader("common_tbdamageconst"));
				tbDamageConst.ResolveRef(this);
				_tables.Add(typeof(TbDamageConst), tbDamageConst);
			}
			return (TbDamageConst)_tables[typeof(TbDamageConst)];
		}
	}

	public TbItemsBase TbItemsBase
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbItemsBase)))
			{
				TbItemsBase tbItemsBase = new TbItemsBase(_loader("common_tbitemsbase"));
				tbItemsBase.ResolveRef(this);
				_tables.Add(typeof(TbItemsBase), tbItemsBase);
			}
			return (TbItemsBase)_tables[typeof(TbItemsBase)];
		}
	}

	public TbItemType TbItemType
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbItemType)))
			{
				TbItemType tbItemType = new TbItemType(_loader("common_tbitemtype"));
				tbItemType.ResolveRef(this);
				_tables.Add(typeof(TbItemType), tbItemType);
			}
			return (TbItemType)_tables[typeof(TbItemType)];
		}
	}

	public TbNewUserInit TbNewUserInit
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbNewUserInit)))
			{
				TbNewUserInit tbNewUserInit = new TbNewUserInit(_loader("common_tbnewuserinit"));
				tbNewUserInit.ResolveRef(this);
				_tables.Add(typeof(TbNewUserInit), tbNewUserInit);
			}
			return (TbNewUserInit)_tables[typeof(TbNewUserInit)];
		}
	}

	public TbErrorCode TbErrorCode
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbErrorCode)))
			{
				TbErrorCode tbErrorCode = new TbErrorCode(_loader("client_tberrorcode"));
				tbErrorCode.ResolveRef(this);
				_tables.Add(typeof(TbErrorCode), tbErrorCode);
			}
			return (TbErrorCode)_tables[typeof(TbErrorCode)];
		}
	}

	public TbResourceBar TbResourceBar
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbResourceBar)))
			{
				TbResourceBar tbResourceBar = new TbResourceBar(_loader("client_tbresourcebar"));
				tbResourceBar.ResolveRef(this);
				_tables.Add(typeof(TbResourceBar), tbResourceBar);
			}
			return (TbResourceBar)_tables[typeof(TbResourceBar)];
		}
	}

	public TbMoveConfigs TbMoveConfigs
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMoveConfigs)))
			{
				TbMoveConfigs tbMoveConfigs = new TbMoveConfigs(_loader("common_tbmoveconfigs"));
				tbMoveConfigs.ResolveRef(this);
				_tables.Add(typeof(TbMoveConfigs), tbMoveConfigs);
			}
			return (TbMoveConfigs)_tables[typeof(TbMoveConfigs)];
		}
	}

	public TbPawnMoveConfig TbPawnMoveConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPawnMoveConfig)))
			{
				TbPawnMoveConfig tbPawnMoveConfig = new TbPawnMoveConfig(_loader("common_tbpawnmoveconfig"));
				tbPawnMoveConfig.ResolveRef(this);
				_tables.Add(typeof(TbPawnMoveConfig), tbPawnMoveConfig);
			}
			return (TbPawnMoveConfig)_tables[typeof(TbPawnMoveConfig)];
		}
	}

	public TbGameProgressSelectConfig TbGameProgressSelectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameProgressSelectConfig)))
			{
				TbGameProgressSelectConfig tbGameProgressSelectConfig = new TbGameProgressSelectConfig(_loader("common_tbgameprogressselectconfig"));
				tbGameProgressSelectConfig.ResolveRef(this);
				_tables.Add(typeof(TbGameProgressSelectConfig), tbGameProgressSelectConfig);
			}
			return (TbGameProgressSelectConfig)_tables[typeof(TbGameProgressSelectConfig)];
		}
	}

	public TBEnergyProgress TBEnergyProgress
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBEnergyProgress)))
			{
				TBEnergyProgress tBEnergyProgress = new TBEnergyProgress(_loader("common_tbenergyprogress"));
				tBEnergyProgress.ResolveRef(this);
				_tables.Add(typeof(TBEnergyProgress), tBEnergyProgress);
			}
			return (TBEnergyProgress)_tables[typeof(TBEnergyProgress)];
		}
	}

	public TBPlayerInitPropertyConfig TBPlayerInitPropertyConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBPlayerInitPropertyConfig)))
			{
				TBPlayerInitPropertyConfig tBPlayerInitPropertyConfig = new TBPlayerInitPropertyConfig(_loader("common_tbplayerinitpropertyconfig"));
				tBPlayerInitPropertyConfig.ResolveRef(this);
				_tables.Add(typeof(TBPlayerInitPropertyConfig), tBPlayerInitPropertyConfig);
			}
			return (TBPlayerInitPropertyConfig)_tables[typeof(TBPlayerInitPropertyConfig)];
		}
	}

	public TBOutsideDropConfig TBOutsideDropConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBOutsideDropConfig)))
			{
				TBOutsideDropConfig tBOutsideDropConfig = new TBOutsideDropConfig(_loader("common_tboutsidedropconfig"));
				tBOutsideDropConfig.ResolveRef(this);
				_tables.Add(typeof(TBOutsideDropConfig), tBOutsideDropConfig);
			}
			return (TBOutsideDropConfig)_tables[typeof(TBOutsideDropConfig)];
		}
	}

	public TBModeLevelExp TBModeLevelExp
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBModeLevelExp)))
			{
				TBModeLevelExp tBModeLevelExp = new TBModeLevelExp(_loader("common_tbmodelevelexp"));
				tBModeLevelExp.ResolveRef(this);
				_tables.Add(typeof(TBModeLevelExp), tBModeLevelExp);
			}
			return (TBModeLevelExp)_tables[typeof(TBModeLevelExp)];
		}
	}

	public TBFunctionOpenConfig TBFunctionOpenConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBFunctionOpenConfig)))
			{
				TBFunctionOpenConfig tBFunctionOpenConfig = new TBFunctionOpenConfig(_loader("common_tbfunctionopenconfig"));
				tBFunctionOpenConfig.ResolveRef(this);
				_tables.Add(typeof(TBFunctionOpenConfig), tBFunctionOpenConfig);
			}
			return (TBFunctionOpenConfig)_tables[typeof(TBFunctionOpenConfig)];
		}
	}

	public TbFormationCamera TbFormationCamera
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbFormationCamera)))
			{
				TbFormationCamera tbFormationCamera = new TbFormationCamera(_loader("common_tbformationcamera"));
				tbFormationCamera.ResolveRef(this);
				_tables.Add(typeof(TbFormationCamera), tbFormationCamera);
			}
			return (TbFormationCamera)_tables[typeof(TbFormationCamera)];
		}
	}

	public TbMail TbMail
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMail)))
			{
				TbMail tbMail = new TbMail(_loader("common_tbmail"));
				tbMail.ResolveRef(this);
				_tables.Add(typeof(TbMail), tbMail);
			}
			return (TbMail)_tables[typeof(TbMail)];
		}
	}

	public TBPhysicMaterialConfig TBPhysicMaterialConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBPhysicMaterialConfig)))
			{
				TBPhysicMaterialConfig tBPhysicMaterialConfig = new TBPhysicMaterialConfig(_loader("xgameplay_tbphysicmaterialconfig"));
				tBPhysicMaterialConfig.ResolveRef(this);
				_tables.Add(typeof(TBPhysicMaterialConfig), tBPhysicMaterialConfig);
			}
			return (TBPhysicMaterialConfig)_tables[typeof(TBPhysicMaterialConfig)];
		}
	}

	public TBIcon TBIcon
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBIcon)))
			{
				TBIcon tBIcon = new TBIcon(_loader("client_tbicon"));
				tBIcon.ResolveRef(this);
				_tables.Add(typeof(TBIcon), tBIcon);
			}
			return (TBIcon)_tables[typeof(TBIcon)];
		}
	}

	public TbRoleType TbRoleType
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleType)))
			{
				TbRoleType tbRoleType = new TbRoleType(_loader("common_tbroletype"));
				tbRoleType.ResolveRef(this);
				_tables.Add(typeof(TbRoleType), tbRoleType);
			}
			return (TbRoleType)_tables[typeof(TbRoleType)];
		}
	}

	public TbRoleGrade TbRoleGrade
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleGrade)))
			{
				TbRoleGrade tbRoleGrade = new TbRoleGrade(_loader("common_tbrolegrade"));
				tbRoleGrade.ResolveRef(this);
				_tables.Add(typeof(TbRoleGrade), tbRoleGrade);
			}
			return (TbRoleGrade)_tables[typeof(TbRoleGrade)];
		}
	}

	public TbAttribute TbAttribute
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAttribute)))
			{
				TbAttribute tbAttribute = new TbAttribute(_loader("common_tbattribute"));
				tbAttribute.ResolveRef(this);
				_tables.Add(typeof(TbAttribute), tbAttribute);
			}
			return (TbAttribute)_tables[typeof(TbAttribute)];
		}
	}

	public TbWeaponBase TbWeaponBase
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponBase)))
			{
				TbWeaponBase tbWeaponBase = new TbWeaponBase(_loader("common_tbweaponbase"));
				tbWeaponBase.ResolveRef(this);
				_tables.Add(typeof(TbWeaponBase), tbWeaponBase);
			}
			return (TbWeaponBase)_tables[typeof(TbWeaponBase)];
		}
	}

	public TbHitEffectConfig TbHitEffectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbHitEffectConfig)))
			{
				TbHitEffectConfig tbHitEffectConfig = new TbHitEffectConfig(_loader("common_tbhiteffectconfig"));
				tbHitEffectConfig.ResolveRef(this);
				_tables.Add(typeof(TbHitEffectConfig), tbHitEffectConfig);
			}
			return (TbHitEffectConfig)_tables[typeof(TbHitEffectConfig)];
		}
	}

	public TbRoleBase TbRoleBase
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleBase)))
			{
				TbRoleBase tbRoleBase = new TbRoleBase(_loader("common_tbrolebase"));
				tbRoleBase.ResolveRef(this);
				_tables.Add(typeof(TbRoleBase), tbRoleBase);
			}
			return (TbRoleBase)_tables[typeof(TbRoleBase)];
		}
	}

	public TbRoleAvatar TbRoleAvatar
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleAvatar)))
			{
				TbRoleAvatar tbRoleAvatar = new TbRoleAvatar(_loader("common_tbroleavatar"));
				tbRoleAvatar.ResolveRef(this);
				_tables.Add(typeof(TbRoleAvatar), tbRoleAvatar);
			}
			return (TbRoleAvatar)_tables[typeof(TbRoleAvatar)];
		}
	}

	public TbPassiveSkillGroup TbPassiveSkillGroup
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPassiveSkillGroup)))
			{
				TbPassiveSkillGroup tbPassiveSkillGroup = new TbPassiveSkillGroup(_loader("common_tbpassiveskillgroup"));
				tbPassiveSkillGroup.ResolveRef(this);
				_tables.Add(typeof(TbPassiveSkillGroup), tbPassiveSkillGroup);
			}
			return (TbPassiveSkillGroup)_tables[typeof(TbPassiveSkillGroup)];
		}
	}

	public TbModePassiveSkillPickTimes TbModePassiveSkillPickTimes
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbModePassiveSkillPickTimes)))
			{
				TbModePassiveSkillPickTimes tbModePassiveSkillPickTimes = new TbModePassiveSkillPickTimes(_loader("common_tbmodepassiveskillpicktimes"));
				tbModePassiveSkillPickTimes.ResolveRef(this);
				_tables.Add(typeof(TbModePassiveSkillPickTimes), tbModePassiveSkillPickTimes);
			}
			return (TbModePassiveSkillPickTimes)_tables[typeof(TbModePassiveSkillPickTimes)];
		}
	}

	public TbModePassiveSkillGroupGradePick TbModePassiveSkillGroupGradePick
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbModePassiveSkillGroupGradePick)))
			{
				TbModePassiveSkillGroupGradePick tbModePassiveSkillGroupGradePick = new TbModePassiveSkillGroupGradePick(_loader("common_tbmodepassiveskillgroupgradepick"));
				tbModePassiveSkillGroupGradePick.ResolveRef(this);
				_tables.Add(typeof(TbModePassiveSkillGroupGradePick), tbModePassiveSkillGroupGradePick);
			}
			return (TbModePassiveSkillGroupGradePick)_tables[typeof(TbModePassiveSkillGroupGradePick)];
		}
	}

	public TbModePassiveSkillThrow TbModePassiveSkillThrow
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbModePassiveSkillThrow)))
			{
				TbModePassiveSkillThrow tbModePassiveSkillThrow = new TbModePassiveSkillThrow(_loader("common_tbmodepassiveskillthrow"));
				tbModePassiveSkillThrow.ResolveRef(this);
				_tables.Add(typeof(TbModePassiveSkillThrow), tbModePassiveSkillThrow);
			}
			return (TbModePassiveSkillThrow)_tables[typeof(TbModePassiveSkillThrow)];
		}
	}

	public TbModePassiveSkillSlotUnlock TbModePassiveSkillSlotUnlock
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbModePassiveSkillSlotUnlock)))
			{
				TbModePassiveSkillSlotUnlock tbModePassiveSkillSlotUnlock = new TbModePassiveSkillSlotUnlock(_loader("common_tbmodepassiveskillslotunlock"));
				tbModePassiveSkillSlotUnlock.ResolveRef(this);
				_tables.Add(typeof(TbModePassiveSkillSlotUnlock), tbModePassiveSkillSlotUnlock);
			}
			return (TbModePassiveSkillSlotUnlock)_tables[typeof(TbModePassiveSkillSlotUnlock)];
		}
	}

	public TbPassiveSkillGrouping TbPassiveSkillGrouping
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPassiveSkillGrouping)))
			{
				TbPassiveSkillGrouping tbPassiveSkillGrouping = new TbPassiveSkillGrouping(_loader("common_tbpassiveskillgrouping"));
				tbPassiveSkillGrouping.ResolveRef(this);
				_tables.Add(typeof(TbPassiveSkillGrouping), tbPassiveSkillGrouping);
			}
			return (TbPassiveSkillGrouping)_tables[typeof(TbPassiveSkillGrouping)];
		}
	}

	public TbTaskConfig TbTaskConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTaskConfig)))
			{
				TbTaskConfig tbTaskConfig = new TbTaskConfig(_loader("common_tbtaskconfig"));
				tbTaskConfig.ResolveRef(this);
				_tables.Add(typeof(TbTaskConfig), tbTaskConfig);
			}
			return (TbTaskConfig)_tables[typeof(TbTaskConfig)];
		}
	}

	public TbTaskTarget TbTaskTarget
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTaskTarget)))
			{
				TbTaskTarget tbTaskTarget = new TbTaskTarget(_loader("common_tbtasktarget"));
				tbTaskTarget.ResolveRef(this);
				_tables.Add(typeof(TbTaskTarget), tbTaskTarget);
			}
			return (TbTaskTarget)_tables[typeof(TbTaskTarget)];
		}
	}

	public TbGMConfig TbGMConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGMConfig)))
			{
				TbGMConfig tbGMConfig = new TbGMConfig(_loader("common_tbgmconfig"));
				tbGMConfig.ResolveRef(this);
				_tables.Add(typeof(TbGMConfig), tbGMConfig);
			}
			return (TbGMConfig)_tables[typeof(TbGMConfig)];
		}
	}

	public TbBodyPartConfig TbBodyPartConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBodyPartConfig)))
			{
				TbBodyPartConfig tbBodyPartConfig = new TbBodyPartConfig(_loader("common_tbbodypartconfig"));
				tbBodyPartConfig.ResolveRef(this);
				_tables.Add(typeof(TbBodyPartConfig), tbBodyPartConfig);
			}
			return (TbBodyPartConfig)_tables[typeof(TbBodyPartConfig)];
		}
	}

	public TbAccount TbAccount
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAccount)))
			{
				TbAccount tbAccount = new TbAccount(_loader("common_tbaccount"));
				tbAccount.ResolveRef(this);
				_tables.Add(typeof(TbAccount), tbAccount);
			}
			return (TbAccount)_tables[typeof(TbAccount)];
		}
	}

	public TbDecoration TbDecoration
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbDecoration)))
			{
				TbDecoration tbDecoration = new TbDecoration(_loader("common_tbdecoration"));
				tbDecoration.ResolveRef(this);
				_tables.Add(typeof(TbDecoration), tbDecoration);
			}
			return (TbDecoration)_tables[typeof(TbDecoration)];
		}
	}

	public TbNickname TbNickname
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbNickname)))
			{
				TbNickname tbNickname = new TbNickname(_loader("common_tbnickname"));
				tbNickname.ResolveRef(this);
				_tables.Add(typeof(TbNickname), tbNickname);
			}
			return (TbNickname)_tables[typeof(TbNickname)];
		}
	}

	public TbPointDistributionConfig TbPointDistributionConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPointDistributionConfig)))
			{
				TbPointDistributionConfig tbPointDistributionConfig = new TbPointDistributionConfig(_loader("common_tbpointdistributionconfig"));
				tbPointDistributionConfig.ResolveRef(this);
				_tables.Add(typeof(TbPointDistributionConfig), tbPointDistributionConfig);
			}
			return (TbPointDistributionConfig)_tables[typeof(TbPointDistributionConfig)];
		}
	}

	public TbShopList TbShopList
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbShopList)))
			{
				TbShopList tbShopList = new TbShopList(_loader("common_tbshoplist"));
				tbShopList.ResolveRef(this);
				_tables.Add(typeof(TbShopList), tbShopList);
			}
			return (TbShopList)_tables[typeof(TbShopList)];
		}
	}

	public TbProductList TbProductList
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbProductList)))
			{
				TbProductList tbProductList = new TbProductList(_loader("common_tbproductlist"));
				tbProductList.ResolveRef(this);
				_tables.Add(typeof(TbProductList), tbProductList);
			}
			return (TbProductList)_tables[typeof(TbProductList)];
		}
	}

	public TbBulletBehavior TbBulletBehavior
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBulletBehavior)))
			{
				TbBulletBehavior tbBulletBehavior = new TbBulletBehavior(_loader("common_tbbulletbehavior"));
				tbBulletBehavior.ResolveRef(this);
				_tables.Add(typeof(TbBulletBehavior), tbBulletBehavior);
			}
			return (TbBulletBehavior)_tables[typeof(TbBulletBehavior)];
		}
	}

	public TbBulletBehaviorGroup TbBulletBehaviorGroup
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBulletBehaviorGroup)))
			{
				TbBulletBehaviorGroup tbBulletBehaviorGroup = new TbBulletBehaviorGroup(_loader("common_tbbulletbehaviorgroup"));
				tbBulletBehaviorGroup.ResolveRef(this);
				_tables.Add(typeof(TbBulletBehaviorGroup), tbBulletBehaviorGroup);
			}
			return (TbBulletBehaviorGroup)_tables[typeof(TbBulletBehaviorGroup)];
		}
	}

	public TbInstantFireBehavior TbInstantFireBehavior
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInstantFireBehavior)))
			{
				TbInstantFireBehavior tbInstantFireBehavior = new TbInstantFireBehavior(_loader("common_tbinstantfirebehavior"));
				tbInstantFireBehavior.ResolveRef(this);
				_tables.Add(typeof(TbInstantFireBehavior), tbInstantFireBehavior);
			}
			return (TbInstantFireBehavior)_tables[typeof(TbInstantFireBehavior)];
		}
	}

	public TbInstantFireBehaviorGroup TbInstantFireBehaviorGroup
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInstantFireBehaviorGroup)))
			{
				TbInstantFireBehaviorGroup tbInstantFireBehaviorGroup = new TbInstantFireBehaviorGroup(_loader("common_tbinstantfirebehaviorgroup"));
				tbInstantFireBehaviorGroup.ResolveRef(this);
				_tables.Add(typeof(TbInstantFireBehaviorGroup), tbInstantFireBehaviorGroup);
			}
			return (TbInstantFireBehaviorGroup)_tables[typeof(TbInstantFireBehaviorGroup)];
		}
	}

	public TbUICommonItem TbUICommonItem
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbUICommonItem)))
			{
				TbUICommonItem tbUICommonItem = new TbUICommonItem(_loader("client_tbuicommonitem"));
				tbUICommonItem.ResolveRef(this);
				_tables.Add(typeof(TbUICommonItem), tbUICommonItem);
			}
			return (TbUICommonItem)_tables[typeof(TbUICommonItem)];
		}
	}

	public TbDropItemConfig TbDropItemConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbDropItemConfig)))
			{
				TbDropItemConfig tbDropItemConfig = new TbDropItemConfig(_loader("common_tbdropitemconfig"));
				tbDropItemConfig.ResolveRef(this);
				_tables.Add(typeof(TbDropItemConfig), tbDropItemConfig);
			}
			return (TbDropItemConfig)_tables[typeof(TbDropItemConfig)];
		}
	}

	public TbLevelEventItem TbLevelEventItem
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelEventItem)))
			{
				TbLevelEventItem tbLevelEventItem = new TbLevelEventItem(_loader("common_tbleveleventitem"));
				tbLevelEventItem.ResolveRef(this);
				_tables.Add(typeof(TbLevelEventItem), tbLevelEventItem);
			}
			return (TbLevelEventItem)_tables[typeof(TbLevelEventItem)];
		}
	}

	public TbLevelProgress TbLevelProgress
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelProgress)))
			{
				TbLevelProgress tbLevelProgress = new TbLevelProgress(_loader("common_tblevelprogress"));
				tbLevelProgress.ResolveRef(this);
				_tables.Add(typeof(TbLevelProgress), tbLevelProgress);
			}
			return (TbLevelProgress)_tables[typeof(TbLevelProgress)];
		}
	}

	public TbLaserConfig TbLaserConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLaserConfig)))
			{
				TbLaserConfig tbLaserConfig = new TbLaserConfig(_loader("common_tblaserconfig"));
				tbLaserConfig.ResolveRef(this);
				_tables.Add(typeof(TbLaserConfig), tbLaserConfig);
			}
			return (TbLaserConfig)_tables[typeof(TbLaserConfig)];
		}
	}

	public TbTreasureChestSlots TbTreasureChestSlots
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTreasureChestSlots)))
			{
				TbTreasureChestSlots tbTreasureChestSlots = new TbTreasureChestSlots(_loader("common_tbtreasurechestslots"));
				tbTreasureChestSlots.ResolveRef(this);
				_tables.Add(typeof(TbTreasureChestSlots), tbTreasureChestSlots);
			}
			return (TbTreasureChestSlots)_tables[typeof(TbTreasureChestSlots)];
		}
	}

	public TbSummonedInstance TbSummonedInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSummonedInstance)))
			{
				TbSummonedInstance tbSummonedInstance = new TbSummonedInstance(_loader("common_tbsummonedinstance"));
				tbSummonedInstance.ResolveRef(this);
				_tables.Add(typeof(TbSummonedInstance), tbSummonedInstance);
			}
			return (TbSummonedInstance)_tables[typeof(TbSummonedInstance)];
		}
	}

	public TbGameModesConfig TbGameModesConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameModesConfig)))
			{
				TbGameModesConfig tbGameModesConfig = new TbGameModesConfig(_loader("common_tbgamemodesconfig"));
				tbGameModesConfig.ResolveRef(this);
				_tables.Add(typeof(TbGameModesConfig), tbGameModesConfig);
			}
			return (TbGameModesConfig)_tables[typeof(TbGameModesConfig)];
		}
	}

	public TbDropItemGroupData TbDropItemGroupData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbDropItemGroupData)))
			{
				TbDropItemGroupData tbDropItemGroupData = new TbDropItemGroupData(_loader("common_tbdropitemgroupdata"));
				tbDropItemGroupData.ResolveRef(this);
				_tables.Add(typeof(TbDropItemGroupData), tbDropItemGroupData);
			}
			return (TbDropItemGroupData)_tables[typeof(TbDropItemGroupData)];
		}
	}

	public TbLanguage TbLanguage
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLanguage)))
			{
				TbLanguage tbLanguage = new TbLanguage(_loader("client_tblanguage"));
				tbLanguage.ResolveRef(this);
				_tables.Add(typeof(TbLanguage), tbLanguage);
			}
			return (TbLanguage)_tables[typeof(TbLanguage)];
		}
	}

	public TbInteractInstance TbInteractInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInteractInstance)))
			{
				TbInteractInstance tbInteractInstance = new TbInteractInstance(_loader("common_tbinteractinstance"));
				tbInteractInstance.ResolveRef(this);
				_tables.Add(typeof(TbInteractInstance), tbInteractInstance);
			}
			return (TbInteractInstance)_tables[typeof(TbInteractInstance)];
		}
	}

	public TbInteractHandleState TbInteractHandleState
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInteractHandleState)))
			{
				TbInteractHandleState tbInteractHandleState = new TbInteractHandleState(_loader("common_tbinteracthandlestate"));
				tbInteractHandleState.ResolveRef(this);
				_tables.Add(typeof(TbInteractHandleState), tbInteractHandleState);
			}
			return (TbInteractHandleState)_tables[typeof(TbInteractHandleState)];
		}
	}

	public TbInteractStateAttach TbInteractStateAttach
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInteractStateAttach)))
			{
				TbInteractStateAttach tbInteractStateAttach = new TbInteractStateAttach(_loader("common_tbinteractstateattach"));
				tbInteractStateAttach.ResolveRef(this);
				_tables.Add(typeof(TbInteractStateAttach), tbInteractStateAttach);
			}
			return (TbInteractStateAttach)_tables[typeof(TbInteractStateAttach)];
		}
	}

	public TbLiftInstance TbLiftInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLiftInstance)))
			{
				TbLiftInstance tbLiftInstance = new TbLiftInstance(_loader("common_tbliftinstance"));
				tbLiftInstance.ResolveRef(this);
				_tables.Add(typeof(TbLiftInstance), tbLiftInstance);
			}
			return (TbLiftInstance)_tables[typeof(TbLiftInstance)];
		}
	}

	public TbLevelMission TbLevelMission
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelMission)))
			{
				TbLevelMission tbLevelMission = new TbLevelMission(_loader("common_tblevelmission"));
				tbLevelMission.ResolveRef(this);
				_tables.Add(typeof(TbLevelMission), tbLevelMission);
			}
			return (TbLevelMission)_tables[typeof(TbLevelMission)];
		}
	}

	public TbLevelMissionConditionParams TbLevelMissionConditionParams
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelMissionConditionParams)))
			{
				TbLevelMissionConditionParams tbLevelMissionConditionParams = new TbLevelMissionConditionParams(_loader("common_tblevelmissionconditionparams"));
				tbLevelMissionConditionParams.ResolveRef(this);
				_tables.Add(typeof(TbLevelMissionConditionParams), tbLevelMissionConditionParams);
			}
			return (TbLevelMissionConditionParams)_tables[typeof(TbLevelMissionConditionParams)];
		}
	}

	public TbLevelMissionNavigation TbLevelMissionNavigation
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelMissionNavigation)))
			{
				TbLevelMissionNavigation tbLevelMissionNavigation = new TbLevelMissionNavigation(_loader("common_tblevelmissionnavigation"));
				tbLevelMissionNavigation.ResolveRef(this);
				_tables.Add(typeof(TbLevelMissionNavigation), tbLevelMissionNavigation);
			}
			return (TbLevelMissionNavigation)_tables[typeof(TbLevelMissionNavigation)];
		}
	}

	public TbLevelUnitBindInstance TbLevelUnitBindInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelUnitBindInstance)))
			{
				TbLevelUnitBindInstance tbLevelUnitBindInstance = new TbLevelUnitBindInstance(_loader("common_tblevelunitbindinstance"));
				tbLevelUnitBindInstance.ResolveRef(this);
				_tables.Add(typeof(TbLevelUnitBindInstance), tbLevelUnitBindInstance);
			}
			return (TbLevelUnitBindInstance)_tables[typeof(TbLevelUnitBindInstance)];
		}
	}

	public TbPVETowerStageConfig TbPVETowerStageConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPVETowerStageConfig)))
			{
				TbPVETowerStageConfig tbPVETowerStageConfig = new TbPVETowerStageConfig(_loader("common_tbpvetowerstageconfig"));
				tbPVETowerStageConfig.ResolveRef(this);
				_tables.Add(typeof(TbPVETowerStageConfig), tbPVETowerStageConfig);
			}
			return (TbPVETowerStageConfig)_tables[typeof(TbPVETowerStageConfig)];
		}
	}

	public TbPVETowerStageGroupConfig TbPVETowerStageGroupConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPVETowerStageGroupConfig)))
			{
				TbPVETowerStageGroupConfig tbPVETowerStageGroupConfig = new TbPVETowerStageGroupConfig(_loader("common_tbpvetowerstagegroupconfig"));
				tbPVETowerStageGroupConfig.ResolveRef(this);
				_tables.Add(typeof(TbPVETowerStageGroupConfig), tbPVETowerStageGroupConfig);
			}
			return (TbPVETowerStageGroupConfig)_tables[typeof(TbPVETowerStageGroupConfig)];
		}
	}

	public TbPVEPOIStageConfig TbPVEPOIStageConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPVEPOIStageConfig)))
			{
				TbPVEPOIStageConfig tbPVEPOIStageConfig = new TbPVEPOIStageConfig(_loader("common_tbpvepoistageconfig"));
				tbPVEPOIStageConfig.ResolveRef(this);
				_tables.Add(typeof(TbPVEPOIStageConfig), tbPVEPOIStageConfig);
			}
			return (TbPVEPOIStageConfig)_tables[typeof(TbPVEPOIStageConfig)];
		}
	}

	public TbPVEPOIStageGroupConfig TbPVEPOIStageGroupConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPVEPOIStageGroupConfig)))
			{
				TbPVEPOIStageGroupConfig tbPVEPOIStageGroupConfig = new TbPVEPOIStageGroupConfig(_loader("common_tbpvepoistagegroupconfig"));
				tbPVEPOIStageGroupConfig.ResolveRef(this);
				_tables.Add(typeof(TbPVEPOIStageGroupConfig), tbPVEPOIStageGroupConfig);
			}
			return (TbPVEPOIStageGroupConfig)_tables[typeof(TbPVEPOIStageGroupConfig)];
		}
	}

	public TbHudCommonConfig TbHudCommonConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbHudCommonConfig)))
			{
				TbHudCommonConfig tbHudCommonConfig = new TbHudCommonConfig(_loader("common_tbhudcommonconfig"));
				tbHudCommonConfig.ResolveRef(this);
				_tables.Add(typeof(TbHudCommonConfig), tbHudCommonConfig);
			}
			return (TbHudCommonConfig)_tables[typeof(TbHudCommonConfig)];
		}
	}

	public TbAIHatredConfig TbAIHatredConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAIHatredConfig)))
			{
				TbAIHatredConfig tbAIHatredConfig = new TbAIHatredConfig(_loader("ai_tbaihatredconfig"));
				tbAIHatredConfig.ResolveRef(this);
				_tables.Add(typeof(TbAIHatredConfig), tbAIHatredConfig);
			}
			return (TbAIHatredConfig)_tables[typeof(TbAIHatredConfig)];
		}
	}

	public TBGamePlayTagConfig TBGamePlayTagConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TBGamePlayTagConfig)))
			{
				TBGamePlayTagConfig tBGamePlayTagConfig = new TBGamePlayTagConfig(_loader("common_tbgameplaytagconfig"));
				tBGamePlayTagConfig.ResolveRef(this);
				_tables.Add(typeof(TBGamePlayTagConfig), tBGamePlayTagConfig);
			}
			return (TBGamePlayTagConfig)_tables[typeof(TBGamePlayTagConfig)];
		}
	}

	public TbRedDotConfig TbRedDotConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRedDotConfig)))
			{
				TbRedDotConfig tbRedDotConfig = new TbRedDotConfig(_loader("common_tbreddotconfig"));
				tbRedDotConfig.ResolveRef(this);
				_tables.Add(typeof(TbRedDotConfig), tbRedDotConfig);
			}
			return (TbRedDotConfig)_tables[typeof(TbRedDotConfig)];
		}
	}

	public TbRoleSkin TbRoleSkin
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleSkin)))
			{
				TbRoleSkin tbRoleSkin = new TbRoleSkin(_loader("common_tbroleskin"));
				tbRoleSkin.ResolveRef(this);
				_tables.Add(typeof(TbRoleSkin), tbRoleSkin);
			}
			return (TbRoleSkin)_tables[typeof(TbRoleSkin)];
		}
	}

	public TbWeaponSkin TbWeaponSkin
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponSkin)))
			{
				TbWeaponSkin tbWeaponSkin = new TbWeaponSkin(_loader("common_tbweaponskin"));
				tbWeaponSkin.ResolveRef(this);
				_tables.Add(typeof(TbWeaponSkin), tbWeaponSkin);
			}
			return (TbWeaponSkin)_tables[typeof(TbWeaponSkin)];
		}
	}

	public TbAoeBehaviorConfig TbAoeBehaviorConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAoeBehaviorConfig)))
			{
				TbAoeBehaviorConfig tbAoeBehaviorConfig = new TbAoeBehaviorConfig(_loader("common_tbaoebehaviorconfig"));
				tbAoeBehaviorConfig.ResolveRef(this);
				_tables.Add(typeof(TbAoeBehaviorConfig), tbAoeBehaviorConfig);
			}
			return (TbAoeBehaviorConfig)_tables[typeof(TbAoeBehaviorConfig)];
		}
	}

	public TbAoeBehaviorGroupConfig TbAoeBehaviorGroupConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAoeBehaviorGroupConfig)))
			{
				TbAoeBehaviorGroupConfig tbAoeBehaviorGroupConfig = new TbAoeBehaviorGroupConfig(_loader("common_tbaoebehaviorgroupconfig"));
				tbAoeBehaviorGroupConfig.ResolveRef(this);
				_tables.Add(typeof(TbAoeBehaviorGroupConfig), tbAoeBehaviorGroupConfig);
			}
			return (TbAoeBehaviorGroupConfig)_tables[typeof(TbAoeBehaviorGroupConfig)];
		}
	}

	public TbMatchPveConfig TbMatchPveConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMatchPveConfig)))
			{
				TbMatchPveConfig tbMatchPveConfig = new TbMatchPveConfig(_loader("common_tbmatchpveconfig"));
				tbMatchPveConfig.ResolveRef(this);
				_tables.Add(typeof(TbMatchPveConfig), tbMatchPveConfig);
			}
			return (TbMatchPveConfig)_tables[typeof(TbMatchPveConfig)];
		}
	}

	public TbResultScore TbResultScore
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbResultScore)))
			{
				TbResultScore tbResultScore = new TbResultScore(_loader("common_tbresultscore"));
				tbResultScore.ResolveRef(this);
				_tables.Add(typeof(TbResultScore), tbResultScore);
			}
			return (TbResultScore)_tables[typeof(TbResultScore)];
		}
	}

	public TbSURectified TbSURectified
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSURectified)))
			{
				TbSURectified tbSURectified = new TbSURectified(_loader("common_tbsurectified"));
				tbSURectified.ResolveRef(this);
				_tables.Add(typeof(TbSURectified), tbSURectified);
			}
			return (TbSURectified)_tables[typeof(TbSURectified)];
		}
	}

	public TbTestMatchGroup TbTestMatchGroup
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTestMatchGroup)))
			{
				TbTestMatchGroup tbTestMatchGroup = new TbTestMatchGroup(_loader("common_tbtestmatchgroup"));
				tbTestMatchGroup.ResolveRef(this);
				_tables.Add(typeof(TbTestMatchGroup), tbTestMatchGroup);
			}
			return (TbTestMatchGroup)_tables[typeof(TbTestMatchGroup)];
		}
	}

	public TbTestMatchUser TbTestMatchUser
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTestMatchUser)))
			{
				TbTestMatchUser tbTestMatchUser = new TbTestMatchUser(_loader("common_tbtestmatchuser"));
				tbTestMatchUser.ResolveRef(this);
				_tables.Add(typeof(TbTestMatchUser), tbTestMatchUser);
			}
			return (TbTestMatchUser)_tables[typeof(TbTestMatchUser)];
		}
	}

	public TbMonsterSoundEffectConfig TbMonsterSoundEffectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterSoundEffectConfig)))
			{
				TbMonsterSoundEffectConfig tbMonsterSoundEffectConfig = new TbMonsterSoundEffectConfig(_loader("common_tbmonstersoundeffectconfig"));
				tbMonsterSoundEffectConfig.ResolveRef(this);
				_tables.Add(typeof(TbMonsterSoundEffectConfig), tbMonsterSoundEffectConfig);
			}
			return (TbMonsterSoundEffectConfig)_tables[typeof(TbMonsterSoundEffectConfig)];
		}
	}

	public TbPlayerSoundEffectConfig TbPlayerSoundEffectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPlayerSoundEffectConfig)))
			{
				TbPlayerSoundEffectConfig tbPlayerSoundEffectConfig = new TbPlayerSoundEffectConfig(_loader("common_tbplayersoundeffectconfig"));
				tbPlayerSoundEffectConfig.ResolveRef(this);
				_tables.Add(typeof(TbPlayerSoundEffectConfig), tbPlayerSoundEffectConfig);
			}
			return (TbPlayerSoundEffectConfig)_tables[typeof(TbPlayerSoundEffectConfig)];
		}
	}

	public TbSettingDefaultConfig TbSettingDefaultConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSettingDefaultConfig)))
			{
				TbSettingDefaultConfig tbSettingDefaultConfig = new TbSettingDefaultConfig(_loader("common_tbsettingdefaultconfig"));
				tbSettingDefaultConfig.ResolveRef(this);
				_tables.Add(typeof(TbSettingDefaultConfig), tbSettingDefaultConfig);
			}
			return (TbSettingDefaultConfig)_tables[typeof(TbSettingDefaultConfig)];
		}
	}

	public TbSettingLayoutConfig TbSettingLayoutConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSettingLayoutConfig)))
			{
				TbSettingLayoutConfig tbSettingLayoutConfig = new TbSettingLayoutConfig(_loader("common_tbsettinglayoutconfig"));
				tbSettingLayoutConfig.ResolveRef(this);
				_tables.Add(typeof(TbSettingLayoutConfig), tbSettingLayoutConfig);
			}
			return (TbSettingLayoutConfig)_tables[typeof(TbSettingLayoutConfig)];
		}
	}

	public TbSettingCustomizeConfig TbSettingCustomizeConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSettingCustomizeConfig)))
			{
				TbSettingCustomizeConfig tbSettingCustomizeConfig = new TbSettingCustomizeConfig(_loader("common_tbsettingcustomizeconfig"));
				tbSettingCustomizeConfig.ResolveRef(this);
				_tables.Add(typeof(TbSettingCustomizeConfig), tbSettingCustomizeConfig);
			}
			return (TbSettingCustomizeConfig)_tables[typeof(TbSettingCustomizeConfig)];
		}
	}

	public TbIntToSocketNameConfig TbIntToSocketNameConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbIntToSocketNameConfig)))
			{
				TbIntToSocketNameConfig tbIntToSocketNameConfig = new TbIntToSocketNameConfig(_loader("common_tbinttosocketnameconfig"));
				tbIntToSocketNameConfig.ResolveRef(this);
				_tables.Add(typeof(TbIntToSocketNameConfig), tbIntToSocketNameConfig);
			}
			return (TbIntToSocketNameConfig)_tables[typeof(TbIntToSocketNameConfig)];
		}
	}

	public TbVoiceConfig TbVoiceConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbVoiceConfig)))
			{
				TbVoiceConfig tbVoiceConfig = new TbVoiceConfig(_loader("common_tbvoiceconfig"));
				tbVoiceConfig.ResolveRef(this);
				_tables.Add(typeof(TbVoiceConfig), tbVoiceConfig);
			}
			return (TbVoiceConfig)_tables[typeof(TbVoiceConfig)];
		}
	}

	public TbGameRewardConfig TbGameRewardConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameRewardConfig)))
			{
				TbGameRewardConfig tbGameRewardConfig = new TbGameRewardConfig(_loader("common_tbgamerewardconfig"));
				tbGameRewardConfig.ResolveRef(this);
				_tables.Add(typeof(TbGameRewardConfig), tbGameRewardConfig);
			}
			return (TbGameRewardConfig)_tables[typeof(TbGameRewardConfig)];
		}
	}

	public TbTipsConfig TbTipsConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTipsConfig)))
			{
				TbTipsConfig tbTipsConfig = new TbTipsConfig(_loader("client_tbtipsconfig"));
				tbTipsConfig.ResolveRef(this);
				_tables.Add(typeof(TbTipsConfig), tbTipsConfig);
			}
			return (TbTipsConfig)_tables[typeof(TbTipsConfig)];
		}
	}

	public TbThinkingAnalyticsData TbThinkingAnalyticsData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbThinkingAnalyticsData)))
			{
				TbThinkingAnalyticsData tbThinkingAnalyticsData = new TbThinkingAnalyticsData(_loader("common_tbthinkinganalyticsdata"));
				tbThinkingAnalyticsData.ResolveRef(this);
				_tables.Add(typeof(TbThinkingAnalyticsData), tbThinkingAnalyticsData);
			}
			return (TbThinkingAnalyticsData)_tables[typeof(TbThinkingAnalyticsData)];
		}
	}

	public TbPhysicsMaterialEffectConfig TbPhysicsMaterialEffectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPhysicsMaterialEffectConfig)))
			{
				TbPhysicsMaterialEffectConfig tbPhysicsMaterialEffectConfig = new TbPhysicsMaterialEffectConfig(_loader("common_tbphysicsmaterialeffectconfig"));
				tbPhysicsMaterialEffectConfig.ResolveRef(this);
				_tables.Add(typeof(TbPhysicsMaterialEffectConfig), tbPhysicsMaterialEffectConfig);
			}
			return (TbPhysicsMaterialEffectConfig)_tables[typeof(TbPhysicsMaterialEffectConfig)];
		}
	}

	public TbWeaponPrefabConfig TbWeaponPrefabConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponPrefabConfig)))
			{
				TbWeaponPrefabConfig tbWeaponPrefabConfig = new TbWeaponPrefabConfig(_loader("client_tbweaponprefabconfig"));
				tbWeaponPrefabConfig.ResolveRef(this);
				_tables.Add(typeof(TbWeaponPrefabConfig), tbWeaponPrefabConfig);
			}
			return (TbWeaponPrefabConfig)_tables[typeof(TbWeaponPrefabConfig)];
		}
	}

	public TbRolePrefabConfig TbRolePrefabConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRolePrefabConfig)))
			{
				TbRolePrefabConfig tbRolePrefabConfig = new TbRolePrefabConfig(_loader("client_tbroleprefabconfig"));
				tbRolePrefabConfig.ResolveRef(this);
				_tables.Add(typeof(TbRolePrefabConfig), tbRolePrefabConfig);
			}
			return (TbRolePrefabConfig)_tables[typeof(TbRolePrefabConfig)];
		}
	}

	public TbMonsterActiveSkillConfig TbMonsterActiveSkillConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonsterActiveSkillConfig)))
			{
				TbMonsterActiveSkillConfig tbMonsterActiveSkillConfig = new TbMonsterActiveSkillConfig(_loader("ai_tbmonsteractiveskillconfig"));
				tbMonsterActiveSkillConfig.ResolveRef(this);
				_tables.Add(typeof(TbMonsterActiveSkillConfig), tbMonsterActiveSkillConfig);
			}
			return (TbMonsterActiveSkillConfig)_tables[typeof(TbMonsterActiveSkillConfig)];
		}
	}

	public TbPVEModeConfig TbPVEModeConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPVEModeConfig)))
			{
				TbPVEModeConfig tbPVEModeConfig = new TbPVEModeConfig(_loader("common_tbpvemodeconfig"));
				tbPVEModeConfig.ResolveRef(this);
				_tables.Add(typeof(TbPVEModeConfig), tbPVEModeConfig);
			}
			return (TbPVEModeConfig)_tables[typeof(TbPVEModeConfig)];
		}
	}

	public TbSignIn TbSignIn
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSignIn)))
			{
				TbSignIn tbSignIn = new TbSignIn(_loader("common_tbsignin"));
				tbSignIn.ResolveRef(this);
				_tables.Add(typeof(TbSignIn), tbSignIn);
			}
			return (TbSignIn)_tables[typeof(TbSignIn)];
		}
	}

	public TbdialogueConfig TbdialogueConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbdialogueConfig)))
			{
				TbdialogueConfig tbdialogueConfig = new TbdialogueConfig(_loader("common_tbdialogueconfig"));
				tbdialogueConfig.ResolveRef(this);
				_tables.Add(typeof(TbdialogueConfig), tbdialogueConfig);
			}
			return (TbdialogueConfig)_tables[typeof(TbdialogueConfig)];
		}
	}

	public TbTowerMain TbTowerMain
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTowerMain)))
			{
				TbTowerMain tbTowerMain = new TbTowerMain(_loader("common_tbtowermain"));
				tbTowerMain.ResolveRef(this);
				_tables.Add(typeof(TbTowerMain), tbTowerMain);
			}
			return (TbTowerMain)_tables[typeof(TbTowerMain)];
		}
	}

	public TbTowerFloor TbTowerFloor
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTowerFloor)))
			{
				TbTowerFloor tbTowerFloor = new TbTowerFloor(_loader("common_tbtowerfloor"));
				tbTowerFloor.ResolveRef(this);
				_tables.Add(typeof(TbTowerFloor), tbTowerFloor);
			}
			return (TbTowerFloor)_tables[typeof(TbTowerFloor)];
		}
	}

	public TbTowerRewardPool TbTowerRewardPool
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTowerRewardPool)))
			{
				TbTowerRewardPool tbTowerRewardPool = new TbTowerRewardPool(_loader("common_tbtowerrewardpool"));
				tbTowerRewardPool.ResolveRef(this);
				_tables.Add(typeof(TbTowerRewardPool), tbTowerRewardPool);
			}
			return (TbTowerRewardPool)_tables[typeof(TbTowerRewardPool)];
		}
	}

	public TbMatchPool TbMatchPool
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMatchPool)))
			{
				TbMatchPool tbMatchPool = new TbMatchPool(_loader("common_tbmatchpool"));
				tbMatchPool.ResolveRef(this);
				_tables.Add(typeof(TbMatchPool), tbMatchPool);
			}
			return (TbMatchPool)_tables[typeof(TbMatchPool)];
		}
	}

	public TbAbilityPhaseConfig TbAbilityPhaseConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAbilityPhaseConfig)))
			{
				TbAbilityPhaseConfig tbAbilityPhaseConfig = new TbAbilityPhaseConfig(_loader("common_tbabilityphaseconfig"));
				tbAbilityPhaseConfig.ResolveRef(this);
				_tables.Add(typeof(TbAbilityPhaseConfig), tbAbilityPhaseConfig);
			}
			return (TbAbilityPhaseConfig)_tables[typeof(TbAbilityPhaseConfig)];
		}
	}

	public TbAbilityConfig TbAbilityConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAbilityConfig)))
			{
				TbAbilityConfig tbAbilityConfig = new TbAbilityConfig(_loader("common_tbabilityconfig"));
				tbAbilityConfig.ResolveRef(this);
				_tables.Add(typeof(TbAbilityConfig), tbAbilityConfig);
			}
			return (TbAbilityConfig)_tables[typeof(TbAbilityConfig)];
		}
	}

	public TbAchievement TbAchievement
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAchievement)))
			{
				TbAchievement tbAchievement = new TbAchievement(_loader("common_tbachievement"));
				tbAchievement.ResolveRef(this);
				_tables.Add(typeof(TbAchievement), tbAchievement);
			}
			return (TbAchievement)_tables[typeof(TbAchievement)];
		}
	}

	public TbUI3dCommonConfig TbUI3dCommonConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbUI3dCommonConfig)))
			{
				TbUI3dCommonConfig tbUI3dCommonConfig = new TbUI3dCommonConfig(_loader("common_tbui3dcommonconfig"));
				tbUI3dCommonConfig.ResolveRef(this);
				_tables.Add(typeof(TbUI3dCommonConfig), tbUI3dCommonConfig);
			}
			return (TbUI3dCommonConfig)_tables[typeof(TbUI3dCommonConfig)];
		}
	}

	public TbRankRule TbRankRule
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRankRule)))
			{
				TbRankRule tbRankRule = new TbRankRule(_loader("common_tbrankrule"));
				tbRankRule.ResolveRef(this);
				_tables.Add(typeof(TbRankRule), tbRankRule);
			}
			return (TbRankRule)_tables[typeof(TbRankRule)];
		}
	}

	public TbTargetFilterConfig TbTargetFilterConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTargetFilterConfig)))
			{
				TbTargetFilterConfig tbTargetFilterConfig = new TbTargetFilterConfig(_loader("common_tbtargetfilterconfig"));
				tbTargetFilterConfig.ResolveRef(this);
				_tables.Add(typeof(TbTargetFilterConfig), tbTargetFilterConfig);
			}
			return (TbTargetFilterConfig)_tables[typeof(TbTargetFilterConfig)];
		}
	}

	public TbSkillActionConfig TbSkillActionConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkillActionConfig)))
			{
				TbSkillActionConfig tbSkillActionConfig = new TbSkillActionConfig(_loader("common_tbskillactionconfig"));
				tbSkillActionConfig.ResolveRef(this);
				_tables.Add(typeof(TbSkillActionConfig), tbSkillActionConfig);
			}
			return (TbSkillActionConfig)_tables[typeof(TbSkillActionConfig)];
		}
	}

	public TbTowerRewardRes TbTowerRewardRes
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTowerRewardRes)))
			{
				TbTowerRewardRes tbTowerRewardRes = new TbTowerRewardRes(_loader("common_tbtowerrewardres"));
				tbTowerRewardRes.ResolveRef(this);
				_tables.Add(typeof(TbTowerRewardRes), tbTowerRewardRes);
			}
			return (TbTowerRewardRes)_tables[typeof(TbTowerRewardRes)];
		}
	}

	public TbWeaponSkinVariant TbWeaponSkinVariant
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponSkinVariant)))
			{
				TbWeaponSkinVariant tbWeaponSkinVariant = new TbWeaponSkinVariant(_loader("common_tbweaponskinvariant"));
				tbWeaponSkinVariant.ResolveRef(this);
				_tables.Add(typeof(TbWeaponSkinVariant), tbWeaponSkinVariant);
			}
			return (TbWeaponSkinVariant)_tables[typeof(TbWeaponSkinVariant)];
		}
	}

	public TbLoadTipRes TbLoadTipRes
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLoadTipRes)))
			{
				TbLoadTipRes tbLoadTipRes = new TbLoadTipRes(_loader("common_tbloadtipres"));
				tbLoadTipRes.ResolveRef(this);
				_tables.Add(typeof(TbLoadTipRes), tbLoadTipRes);
			}
			return (TbLoadTipRes)_tables[typeof(TbLoadTipRes)];
		}
	}

	public TbLoadTipSet TbLoadTipSet
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLoadTipSet)))
			{
				TbLoadTipSet tbLoadTipSet = new TbLoadTipSet(_loader("common_tbloadtipset"));
				tbLoadTipSet.ResolveRef(this);
				_tables.Add(typeof(TbLoadTipSet), tbLoadTipSet);
			}
			return (TbLoadTipSet)_tables[typeof(TbLoadTipSet)];
		}
	}

	public TbTimeLineInstance TbTimeLineInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTimeLineInstance)))
			{
				TbTimeLineInstance tbTimeLineInstance = new TbTimeLineInstance(_loader("common_tbtimelineinstance"));
				tbTimeLineInstance.ResolveRef(this);
				_tables.Add(typeof(TbTimeLineInstance), tbTimeLineInstance);
			}
			return (TbTimeLineInstance)_tables[typeof(TbTimeLineInstance)];
		}
	}

	public TbSceneLightGroupConfig TbSceneLightGroupConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSceneLightGroupConfig)))
			{
				TbSceneLightGroupConfig tbSceneLightGroupConfig = new TbSceneLightGroupConfig(_loader("common_tbscenelightgroupconfig"));
				tbSceneLightGroupConfig.ResolveRef(this);
				_tables.Add(typeof(TbSceneLightGroupConfig), tbSceneLightGroupConfig);
			}
			return (TbSceneLightGroupConfig)_tables[typeof(TbSceneLightGroupConfig)];
		}
	}

	public TbLightEffectConfig TbLightEffectConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLightEffectConfig)))
			{
				TbLightEffectConfig tbLightEffectConfig = new TbLightEffectConfig(_loader("common_tblighteffectconfig"));
				tbLightEffectConfig.ResolveRef(this);
				_tables.Add(typeof(TbLightEffectConfig), tbLightEffectConfig);
			}
			return (TbLightEffectConfig)_tables[typeof(TbLightEffectConfig)];
		}
	}

	public TbAugmentedRealityViewConfig TbAugmentedRealityViewConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAugmentedRealityViewConfig)))
			{
				TbAugmentedRealityViewConfig tbAugmentedRealityViewConfig = new TbAugmentedRealityViewConfig(_loader("common_tbaugmentedrealityviewconfig"));
				tbAugmentedRealityViewConfig.ResolveRef(this);
				_tables.Add(typeof(TbAugmentedRealityViewConfig), tbAugmentedRealityViewConfig);
			}
			return (TbAugmentedRealityViewConfig)_tables[typeof(TbAugmentedRealityViewConfig)];
		}
	}

	public TbAugmentedRealityViewDescribeLevelMission TbAugmentedRealityViewDescribeLevelMission
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAugmentedRealityViewDescribeLevelMission)))
			{
				TbAugmentedRealityViewDescribeLevelMission tbAugmentedRealityViewDescribeLevelMission = new TbAugmentedRealityViewDescribeLevelMission(_loader("common_tbaugmentedrealityviewdescribelevelmission"));
				tbAugmentedRealityViewDescribeLevelMission.ResolveRef(this);
				_tables.Add(typeof(TbAugmentedRealityViewDescribeLevelMission), tbAugmentedRealityViewDescribeLevelMission);
			}
			return (TbAugmentedRealityViewDescribeLevelMission)_tables[typeof(TbAugmentedRealityViewDescribeLevelMission)];
		}
	}

	public TbAugmentedRealityViewDescribeBuild TbAugmentedRealityViewDescribeBuild
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAugmentedRealityViewDescribeBuild)))
			{
				TbAugmentedRealityViewDescribeBuild tbAugmentedRealityViewDescribeBuild = new TbAugmentedRealityViewDescribeBuild(_loader("common_tbaugmentedrealityviewdescribebuild"));
				tbAugmentedRealityViewDescribeBuild.ResolveRef(this);
				_tables.Add(typeof(TbAugmentedRealityViewDescribeBuild), tbAugmentedRealityViewDescribeBuild);
			}
			return (TbAugmentedRealityViewDescribeBuild)_tables[typeof(TbAugmentedRealityViewDescribeBuild)];
		}
	}

	public TbAugmentedRealityViewDescribeInteract TbAugmentedRealityViewDescribeInteract
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAugmentedRealityViewDescribeInteract)))
			{
				TbAugmentedRealityViewDescribeInteract tbAugmentedRealityViewDescribeInteract = new TbAugmentedRealityViewDescribeInteract(_loader("common_tbaugmentedrealityviewdescribeinteract"));
				tbAugmentedRealityViewDescribeInteract.ResolveRef(this);
				_tables.Add(typeof(TbAugmentedRealityViewDescribeInteract), tbAugmentedRealityViewDescribeInteract);
			}
			return (TbAugmentedRealityViewDescribeInteract)_tables[typeof(TbAugmentedRealityViewDescribeInteract)];
		}
	}

	public TbAugmentedRealityViewDescribeMonster TbAugmentedRealityViewDescribeMonster
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAugmentedRealityViewDescribeMonster)))
			{
				TbAugmentedRealityViewDescribeMonster tbAugmentedRealityViewDescribeMonster = new TbAugmentedRealityViewDescribeMonster(_loader("common_tbaugmentedrealityviewdescribemonster"));
				tbAugmentedRealityViewDescribeMonster.ResolveRef(this);
				_tables.Add(typeof(TbAugmentedRealityViewDescribeMonster), tbAugmentedRealityViewDescribeMonster);
			}
			return (TbAugmentedRealityViewDescribeMonster)_tables[typeof(TbAugmentedRealityViewDescribeMonster)];
		}
	}

	public TbVariantTexture TbVariantTexture
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbVariantTexture)))
			{
				TbVariantTexture tbVariantTexture = new TbVariantTexture(_loader("common_tbvarianttexture"));
				tbVariantTexture.ResolveRef(this);
				_tables.Add(typeof(TbVariantTexture), tbVariantTexture);
			}
			return (TbVariantTexture)_tables[typeof(TbVariantTexture)];
		}
	}

	public TbVariantTextureLibrary TbVariantTextureLibrary
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbVariantTextureLibrary)))
			{
				TbVariantTextureLibrary tbVariantTextureLibrary = new TbVariantTextureLibrary(_loader("common_tbvarianttexturelibrary"));
				tbVariantTextureLibrary.ResolveRef(this);
				_tables.Add(typeof(TbVariantTextureLibrary), tbVariantTextureLibrary);
			}
			return (TbVariantTextureLibrary)_tables[typeof(TbVariantTextureLibrary)];
		}
	}

	public TbBPConfig TbBPConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBPConfig)))
			{
				TbBPConfig tbBPConfig = new TbBPConfig(_loader("common_tbbpconfig"));
				tbBPConfig.ResolveRef(this);
				_tables.Add(typeof(TbBPConfig), tbBPConfig);
			}
			return (TbBPConfig)_tables[typeof(TbBPConfig)];
		}
	}

	public TbBPLevel TbBPLevel
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBPLevel)))
			{
				TbBPLevel tbBPLevel = new TbBPLevel(_loader("common_tbbplevel"));
				tbBPLevel.ResolveRef(this);
				_tables.Add(typeof(TbBPLevel), tbBPLevel);
			}
			return (TbBPLevel)_tables[typeof(TbBPLevel)];
		}
	}

	public TbBPReward TbBPReward
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBPReward)))
			{
				TbBPReward tbBPReward = new TbBPReward(_loader("common_tbbpreward"));
				tbBPReward.ResolveRef(this);
				_tables.Add(typeof(TbBPReward), tbBPReward);
			}
			return (TbBPReward)_tables[typeof(TbBPReward)];
		}
	}

	public TbDriftPlatformInstance TbDriftPlatformInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbDriftPlatformInstance)))
			{
				TbDriftPlatformInstance tbDriftPlatformInstance = new TbDriftPlatformInstance(_loader("common_tbdriftplatforminstance"));
				tbDriftPlatformInstance.ResolveRef(this);
				_tables.Add(typeof(TbDriftPlatformInstance), tbDriftPlatformInstance);
			}
			return (TbDriftPlatformInstance)_tables[typeof(TbDriftPlatformInstance)];
		}
	}

	public TbAutoAimConfig TbAutoAimConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAutoAimConfig)))
			{
				TbAutoAimConfig tbAutoAimConfig = new TbAutoAimConfig(_loader("common_tbautoaimconfig"));
				tbAutoAimConfig.ResolveRef(this);
				_tables.Add(typeof(TbAutoAimConfig), tbAutoAimConfig);
			}
			return (TbAutoAimConfig)_tables[typeof(TbAutoAimConfig)];
		}
	}

	public TbAimAssistConfig TbAimAssistConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAimAssistConfig)))
			{
				TbAimAssistConfig tbAimAssistConfig = new TbAimAssistConfig(_loader("common_tbaimassistconfig"));
				tbAimAssistConfig.ResolveRef(this);
				_tables.Add(typeof(TbAimAssistConfig), tbAimAssistConfig);
			}
			return (TbAimAssistConfig)_tables[typeof(TbAimAssistConfig)];
		}
	}

	public TbStrongHoldInstance TbStrongHoldInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbStrongHoldInstance)))
			{
				TbStrongHoldInstance tbStrongHoldInstance = new TbStrongHoldInstance(_loader("common_tbstrongholdinstance"));
				tbStrongHoldInstance.ResolveRef(this);
				_tables.Add(typeof(TbStrongHoldInstance), tbStrongHoldInstance);
			}
			return (TbStrongHoldInstance)_tables[typeof(TbStrongHoldInstance)];
		}
	}

	public TbAbilityInformation TbAbilityInformation
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAbilityInformation)))
			{
				TbAbilityInformation tbAbilityInformation = new TbAbilityInformation(_loader("common_tbabilityinformation"));
				tbAbilityInformation.ResolveRef(this);
				_tables.Add(typeof(TbAbilityInformation), tbAbilityInformation);
			}
			return (TbAbilityInformation)_tables[typeof(TbAbilityInformation)];
		}
	}

	public TbMatchRegionsIndex TbMatchRegionsIndex
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMatchRegionsIndex)))
			{
				TbMatchRegionsIndex tbMatchRegionsIndex = new TbMatchRegionsIndex(_loader("common_tbmatchregionsindex"));
				tbMatchRegionsIndex.ResolveRef(this);
				_tables.Add(typeof(TbMatchRegionsIndex), tbMatchRegionsIndex);
			}
			return (TbMatchRegionsIndex)_tables[typeof(TbMatchRegionsIndex)];
		}
	}

	public TbMatchRegionsConfig TbMatchRegionsConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMatchRegionsConfig)))
			{
				TbMatchRegionsConfig tbMatchRegionsConfig = new TbMatchRegionsConfig(_loader("common_tbmatchregionsconfig"));
				tbMatchRegionsConfig.ResolveRef(this);
				_tables.Add(typeof(TbMatchRegionsConfig), tbMatchRegionsConfig);
			}
			return (TbMatchRegionsConfig)_tables[typeof(TbMatchRegionsConfig)];
		}
	}

	public TbPlayerPawnPersistenceConfig TbPlayerPawnPersistenceConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPlayerPawnPersistenceConfig)))
			{
				TbPlayerPawnPersistenceConfig tbPlayerPawnPersistenceConfig = new TbPlayerPawnPersistenceConfig(_loader("common_tbplayerpawnpersistenceconfig"));
				tbPlayerPawnPersistenceConfig.ResolveRef(this);
				_tables.Add(typeof(TbPlayerPawnPersistenceConfig), tbPlayerPawnPersistenceConfig);
			}
			return (TbPlayerPawnPersistenceConfig)_tables[typeof(TbPlayerPawnPersistenceConfig)];
		}
	}

	public TbResultRank TbResultRank
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbResultRank)))
			{
				TbResultRank tbResultRank = new TbResultRank(_loader("common_tbresultrank"));
				tbResultRank.ResolveRef(this);
				_tables.Add(typeof(TbResultRank), tbResultRank);
			}
			return (TbResultRank)_tables[typeof(TbResultRank)];
		}
	}

	public TbWeaponSkinsPerformance TbWeaponSkinsPerformance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponSkinsPerformance)))
			{
				TbWeaponSkinsPerformance tbWeaponSkinsPerformance = new TbWeaponSkinsPerformance(_loader("common_tbweaponskinsperformance"));
				tbWeaponSkinsPerformance.ResolveRef(this);
				_tables.Add(typeof(TbWeaponSkinsPerformance), tbWeaponSkinsPerformance);
			}
			return (TbWeaponSkinsPerformance)_tables[typeof(TbWeaponSkinsPerformance)];
		}
	}

	public TbTurret TbTurret
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTurret)))
			{
				TbTurret tbTurret = new TbTurret(_loader("common_tbturret"));
				tbTurret.ResolveRef(this);
				_tables.Add(typeof(TbTurret), tbTurret);
			}
			return (TbTurret)_tables[typeof(TbTurret)];
		}
	}

	public TbActivity TbActivity
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivity)))
			{
				TbActivity tbActivity = new TbActivity(_loader("common_tbactivity"));
				tbActivity.ResolveRef(this);
				_tables.Add(typeof(TbActivity), tbActivity);
			}
			return (TbActivity)_tables[typeof(TbActivity)];
		}
	}

	public TbActivityTask TbActivityTask
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivityTask)))
			{
				TbActivityTask tbActivityTask = new TbActivityTask(_loader("common_tbactivitytask"));
				tbActivityTask.ResolveRef(this);
				_tables.Add(typeof(TbActivityTask), tbActivityTask);
			}
			return (TbActivityTask)_tables[typeof(TbActivityTask)];
		}
	}

	public TbActivityTaskGroup TbActivityTaskGroup
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivityTaskGroup)))
			{
				TbActivityTaskGroup tbActivityTaskGroup = new TbActivityTaskGroup(_loader("common_tbactivitytaskgroup"));
				tbActivityTaskGroup.ResolveRef(this);
				_tables.Add(typeof(TbActivityTaskGroup), tbActivityTaskGroup);
			}
			return (TbActivityTaskGroup)_tables[typeof(TbActivityTaskGroup)];
		}
	}

	public TbGameModeConst TbGameModeConst
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameModeConst)))
			{
				TbGameModeConst tbGameModeConst = new TbGameModeConst(_loader("common_tbgamemodeconst"));
				tbGameModeConst.ResolveRef(this);
				_tables.Add(typeof(TbGameModeConst), tbGameModeConst);
			}
			return (TbGameModeConst)_tables[typeof(TbGameModeConst)];
		}
	}

	public TbInfoHintWindow TbInfoHintWindow
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInfoHintWindow)))
			{
				TbInfoHintWindow tbInfoHintWindow = new TbInfoHintWindow(_loader("client_tbinfohintwindow"));
				tbInfoHintWindow.ResolveRef(this);
				_tables.Add(typeof(TbInfoHintWindow), tbInfoHintWindow);
			}
			return (TbInfoHintWindow)_tables[typeof(TbInfoHintWindow)];
		}
	}

	public TbLevelAtmosphereConfig TbLevelAtmosphereConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelAtmosphereConfig)))
			{
				TbLevelAtmosphereConfig tbLevelAtmosphereConfig = new TbLevelAtmosphereConfig(_loader("common_tblevelatmosphereconfig"));
				tbLevelAtmosphereConfig.ResolveRef(this);
				_tables.Add(typeof(TbLevelAtmosphereConfig), tbLevelAtmosphereConfig);
			}
			return (TbLevelAtmosphereConfig)_tables[typeof(TbLevelAtmosphereConfig)];
		}
	}

	public TbCompositeOrganInstance TbCompositeOrganInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbCompositeOrganInstance)))
			{
				TbCompositeOrganInstance tbCompositeOrganInstance = new TbCompositeOrganInstance(_loader("common_tbcompositeorganinstance"));
				tbCompositeOrganInstance.ResolveRef(this);
				_tables.Add(typeof(TbCompositeOrganInstance), tbCompositeOrganInstance);
			}
			return (TbCompositeOrganInstance)_tables[typeof(TbCompositeOrganInstance)];
		}
	}

	public TbActivityRankReward TbActivityRankReward
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivityRankReward)))
			{
				TbActivityRankReward tbActivityRankReward = new TbActivityRankReward(_loader("common_tbactivityrankreward"));
				tbActivityRankReward.ResolveRef(this);
				_tables.Add(typeof(TbActivityRankReward), tbActivityRankReward);
			}
			return (TbActivityRankReward)_tables[typeof(TbActivityRankReward)];
		}
	}

	public TbActivityRankControl TbActivityRankControl
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivityRankControl)))
			{
				TbActivityRankControl tbActivityRankControl = new TbActivityRankControl(_loader("common_tbactivityrankcontrol"));
				tbActivityRankControl.ResolveRef(this);
				_tables.Add(typeof(TbActivityRankControl), tbActivityRankControl);
			}
			return (TbActivityRankControl)_tables[typeof(TbActivityRankControl)];
		}
	}

	public TbWeaponSkinsLocation TbWeaponSkinsLocation
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponSkinsLocation)))
			{
				TbWeaponSkinsLocation tbWeaponSkinsLocation = new TbWeaponSkinsLocation(_loader("common_tbweaponskinslocation"));
				tbWeaponSkinsLocation.ResolveRef(this);
				_tables.Add(typeof(TbWeaponSkinsLocation), tbWeaponSkinsLocation);
			}
			return (TbWeaponSkinsLocation)_tables[typeof(TbWeaponSkinsLocation)];
		}
	}

	public TbBodyPartData TbBodyPartData
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBodyPartData)))
			{
				TbBodyPartData tbBodyPartData = new TbBodyPartData(_loader("common_tbbodypartdata"));
				tbBodyPartData.ResolveRef(this);
				_tables.Add(typeof(TbBodyPartData), tbBodyPartData);
			}
			return (TbBodyPartData)_tables[typeof(TbBodyPartData)];
		}
	}

	public TbSceneMoveCurveCfg TbSceneMoveCurveCfg
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSceneMoveCurveCfg)))
			{
				TbSceneMoveCurveCfg tbSceneMoveCurveCfg = new TbSceneMoveCurveCfg(_loader("common_tbscenemovecurvecfg"));
				tbSceneMoveCurveCfg.ResolveRef(this);
				_tables.Add(typeof(TbSceneMoveCurveCfg), tbSceneMoveCurveCfg);
			}
			return (TbSceneMoveCurveCfg)_tables[typeof(TbSceneMoveCurveCfg)];
		}
	}

	public TbRoleSkinsPerformance TbRoleSkinsPerformance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRoleSkinsPerformance)))
			{
				TbRoleSkinsPerformance tbRoleSkinsPerformance = new TbRoleSkinsPerformance(_loader("common_tbroleskinsperformance"));
				tbRoleSkinsPerformance.ResolveRef(this);
				_tables.Add(typeof(TbRoleSkinsPerformance), tbRoleSkinsPerformance);
			}
			return (TbRoleSkinsPerformance)_tables[typeof(TbRoleSkinsPerformance)];
		}
	}

	public TbOnlineReward TbOnlineReward
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbOnlineReward)))
			{
				TbOnlineReward tbOnlineReward = new TbOnlineReward(_loader("common_tbonlinereward"));
				tbOnlineReward.ResolveRef(this);
				_tables.Add(typeof(TbOnlineReward), tbOnlineReward);
			}
			return (TbOnlineReward)_tables[typeof(TbOnlineReward)];
		}
	}

	public TbChainLightningConfig TbChainLightningConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbChainLightningConfig)))
			{
				TbChainLightningConfig tbChainLightningConfig = new TbChainLightningConfig(_loader("common_tbchainlightningconfig"));
				tbChainLightningConfig.ResolveRef(this);
				_tables.Add(typeof(TbChainLightningConfig), tbChainLightningConfig);
			}
			return (TbChainLightningConfig)_tables[typeof(TbChainLightningConfig)];
		}
	}

	public TbSkillDamageCfg TbSkillDamageCfg
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkillDamageCfg)))
			{
				TbSkillDamageCfg tbSkillDamageCfg = new TbSkillDamageCfg(_loader("common_tbskilldamagecfg"));
				tbSkillDamageCfg.ResolveRef(this);
				_tables.Add(typeof(TbSkillDamageCfg), tbSkillDamageCfg);
			}
			return (TbSkillDamageCfg)_tables[typeof(TbSkillDamageCfg)];
		}
	}

	public TbNavigate TbNavigate
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbNavigate)))
			{
				TbNavigate tbNavigate = new TbNavigate(_loader("client_tbnavigate"));
				tbNavigate.ResolveRef(this);
				_tables.Add(typeof(TbNavigate), tbNavigate);
			}
			return (TbNavigate)_tables[typeof(TbNavigate)];
		}
	}

	public TbGuide TbGuide
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGuide)))
			{
				TbGuide tbGuide = new TbGuide(_loader("client_tbguide"));
				tbGuide.ResolveRef(this);
				_tables.Add(typeof(TbGuide), tbGuide);
			}
			return (TbGuide)_tables[typeof(TbGuide)];
		}
	}

	public TbLotteryTable TbLotteryTable
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLotteryTable)))
			{
				TbLotteryTable tbLotteryTable = new TbLotteryTable(_loader("common_tblotterytable"));
				tbLotteryTable.ResolveRef(this);
				_tables.Add(typeof(TbLotteryTable), tbLotteryTable);
			}
			return (TbLotteryTable)_tables[typeof(TbLotteryTable)];
		}
	}

	public TbImageLocalization TbImageLocalization
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbImageLocalization)))
			{
				TbImageLocalization tbImageLocalization = new TbImageLocalization(_loader("client_tbimagelocalization"));
				tbImageLocalization.ResolveRef(this);
				_tables.Add(typeof(TbImageLocalization), tbImageLocalization);
			}
			return (TbImageLocalization)_tables[typeof(TbImageLocalization)];
		}
	}

	public TbPropertyConfig TbPropertyConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPropertyConfig)))
			{
				TbPropertyConfig tbPropertyConfig = new TbPropertyConfig(_loader("common_tbpropertyconfig"));
				tbPropertyConfig.ResolveRef(this);
				_tables.Add(typeof(TbPropertyConfig), tbPropertyConfig);
			}
			return (TbPropertyConfig)_tables[typeof(TbPropertyConfig)];
		}
	}

	public TbPropertyClamp TbPropertyClamp
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPropertyClamp)))
			{
				TbPropertyClamp tbPropertyClamp = new TbPropertyClamp(_loader("common_tbpropertyclamp"));
				tbPropertyClamp.ResolveRef(this);
				_tables.Add(typeof(TbPropertyClamp), tbPropertyClamp);
			}
			return (TbPropertyClamp)_tables[typeof(TbPropertyClamp)];
		}
	}

	public TbSkillGroupingLevel TbSkillGroupingLevel
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkillGroupingLevel)))
			{
				TbSkillGroupingLevel tbSkillGroupingLevel = new TbSkillGroupingLevel(_loader("common_tbskillgroupinglevel"));
				tbSkillGroupingLevel.ResolveRef(this);
				_tables.Add(typeof(TbSkillGroupingLevel), tbSkillGroupingLevel);
			}
			return (TbSkillGroupingLevel)_tables[typeof(TbSkillGroupingLevel)];
		}
	}

	public TbVehicleInstance TbVehicleInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbVehicleInstance)))
			{
				TbVehicleInstance tbVehicleInstance = new TbVehicleInstance(_loader("common_tbvehicleinstance"));
				tbVehicleInstance.ResolveRef(this);
				_tables.Add(typeof(TbVehicleInstance), tbVehicleInstance);
			}
			return (TbVehicleInstance)_tables[typeof(TbVehicleInstance)];
		}
	}

	public TbRegisterRegions TbRegisterRegions
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRegisterRegions)))
			{
				TbRegisterRegions tbRegisterRegions = new TbRegisterRegions(_loader("common_tbregisterregions"));
				tbRegisterRegions.ResolveRef(this);
				_tables.Add(typeof(TbRegisterRegions), tbRegisterRegions);
			}
			return (TbRegisterRegions)_tables[typeof(TbRegisterRegions)];
		}
	}

	public TbSettingStaticConfig TbSettingStaticConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSettingStaticConfig)))
			{
				TbSettingStaticConfig tbSettingStaticConfig = new TbSettingStaticConfig(_loader("client_tbsettingstaticconfig"));
				tbSettingStaticConfig.ResolveRef(this);
				_tables.Add(typeof(TbSettingStaticConfig), tbSettingStaticConfig);
			}
			return (TbSettingStaticConfig)_tables[typeof(TbSettingStaticConfig)];
		}
	}

	public TbShopDropBlack TbShopDropBlack
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbShopDropBlack)))
			{
				TbShopDropBlack tbShopDropBlack = new TbShopDropBlack(_loader("common_tbshopdropblack"));
				tbShopDropBlack.ResolveRef(this);
				_tables.Add(typeof(TbShopDropBlack), tbShopDropBlack);
			}
			return (TbShopDropBlack)_tables[typeof(TbShopDropBlack)];
		}
	}

	public TbInfinityModeMain TbInfinityModeMain
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInfinityModeMain)))
			{
				TbInfinityModeMain tbInfinityModeMain = new TbInfinityModeMain(_loader("common_tbinfinitymodemain"));
				tbInfinityModeMain.ResolveRef(this);
				_tables.Add(typeof(TbInfinityModeMain), tbInfinityModeMain);
			}
			return (TbInfinityModeMain)_tables[typeof(TbInfinityModeMain)];
		}
	}

	public TbInfinityModeLevel TbInfinityModeLevel
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInfinityModeLevel)))
			{
				TbInfinityModeLevel tbInfinityModeLevel = new TbInfinityModeLevel(_loader("common_tbinfinitymodelevel"));
				tbInfinityModeLevel.ResolveRef(this);
				_tables.Add(typeof(TbInfinityModeLevel), tbInfinityModeLevel);
			}
			return (TbInfinityModeLevel)_tables[typeof(TbInfinityModeLevel)];
		}
	}

	public TbInfinityModeRewardPool TbInfinityModeRewardPool
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInfinityModeRewardPool)))
			{
				TbInfinityModeRewardPool tbInfinityModeRewardPool = new TbInfinityModeRewardPool(_loader("common_tbinfinitymoderewardpool"));
				tbInfinityModeRewardPool.ResolveRef(this);
				_tables.Add(typeof(TbInfinityModeRewardPool), tbInfinityModeRewardPool);
			}
			return (TbInfinityModeRewardPool)_tables[typeof(TbInfinityModeRewardPool)];
		}
	}

	public TbSubPackageTags TbSubPackageTags
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSubPackageTags)))
			{
				TbSubPackageTags tbSubPackageTags = new TbSubPackageTags(_loader("client_tbsubpackagetags"));
				tbSubPackageTags.ResolveRef(this);
				_tables.Add(typeof(TbSubPackageTags), tbSubPackageTags);
			}
			return (TbSubPackageTags)_tables[typeof(TbSubPackageTags)];
		}
	}

	public TbSubPackageAssetGroups TbSubPackageAssetGroups
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSubPackageAssetGroups)))
			{
				TbSubPackageAssetGroups tbSubPackageAssetGroups = new TbSubPackageAssetGroups(_loader("client_tbsubpackageassetgroups"));
				tbSubPackageAssetGroups.ResolveRef(this);
				_tables.Add(typeof(TbSubPackageAssetGroups), tbSubPackageAssetGroups);
			}
			return (TbSubPackageAssetGroups)_tables[typeof(TbSubPackageAssetGroups)];
		}
	}

	public TbSubPackageAllAssets TbSubPackageAllAssets
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSubPackageAllAssets)))
			{
				TbSubPackageAllAssets tbSubPackageAllAssets = new TbSubPackageAllAssets(_loader("client_tbsubpackageallassets"));
				tbSubPackageAllAssets.ResolveRef(this);
				_tables.Add(typeof(TbSubPackageAllAssets), tbSubPackageAllAssets);
			}
			return (TbSubPackageAllAssets)_tables[typeof(TbSubPackageAllAssets)];
		}
	}

	public TbShopShow TbShopShow
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbShopShow)))
			{
				TbShopShow tbShopShow = new TbShopShow(_loader("client_tbshopshow"));
				tbShopShow.ResolveRef(this);
				_tables.Add(typeof(TbShopShow), tbShopShow);
			}
			return (TbShopShow)_tables[typeof(TbShopShow)];
		}
	}

	public TbGameStoreMode TbGameStoreMode
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameStoreMode)))
			{
				TbGameStoreMode tbGameStoreMode = new TbGameStoreMode(_loader("client_tbgamestoremode"));
				tbGameStoreMode.ResolveRef(this);
				_tables.Add(typeof(TbGameStoreMode), tbGameStoreMode);
			}
			return (TbGameStoreMode)_tables[typeof(TbGameStoreMode)];
		}
	}

	public TbGameStoreGroup TbGameStoreGroup
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameStoreGroup)))
			{
				TbGameStoreGroup tbGameStoreGroup = new TbGameStoreGroup(_loader("client_tbgamestoregroup"));
				tbGameStoreGroup.ResolveRef(this);
				_tables.Add(typeof(TbGameStoreGroup), tbGameStoreGroup);
			}
			return (TbGameStoreGroup)_tables[typeof(TbGameStoreGroup)];
		}
	}

	public TbGameStore TbGameStore
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameStore)))
			{
				TbGameStore tbGameStore = new TbGameStore(_loader("client_tbgamestore"));
				tbGameStore.ResolveRef(this);
				_tables.Add(typeof(TbGameStore), tbGameStore);
			}
			return (TbGameStore)_tables[typeof(TbGameStore)];
		}
	}

	public TbGameModeLogicSystemConfig TbGameModeLogicSystemConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameModeLogicSystemConfig)))
			{
				TbGameModeLogicSystemConfig tbGameModeLogicSystemConfig = new TbGameModeLogicSystemConfig(_loader("common_tbgamemodelogicsystemconfig"));
				tbGameModeLogicSystemConfig.ResolveRef(this);
				_tables.Add(typeof(TbGameModeLogicSystemConfig), tbGameModeLogicSystemConfig);
			}
			return (TbGameModeLogicSystemConfig)_tables[typeof(TbGameModeLogicSystemConfig)];
		}
	}

	public TbValueGetterConfig TbValueGetterConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbValueGetterConfig)))
			{
				TbValueGetterConfig tbValueGetterConfig = new TbValueGetterConfig(_loader("common_tbvaluegetterconfig"));
				tbValueGetterConfig.ResolveRef(this);
				_tables.Add(typeof(TbValueGetterConfig), tbValueGetterConfig);
			}
			return (TbValueGetterConfig)_tables[typeof(TbValueGetterConfig)];
		}
	}

	public TbGuideMap TbGuideMap
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGuideMap)))
			{
				TbGuideMap tbGuideMap = new TbGuideMap(_loader("client_tbguidemap"));
				tbGuideMap.ResolveRef(this);
				_tables.Add(typeof(TbGuideMap), tbGuideMap);
			}
			return (TbGuideMap)_tables[typeof(TbGuideMap)];
		}
	}

	public TbAIRoleConfig TbAIRoleConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAIRoleConfig)))
			{
				TbAIRoleConfig tbAIRoleConfig = new TbAIRoleConfig(_loader("common_tbairoleconfig"));
				tbAIRoleConfig.ResolveRef(this);
				_tables.Add(typeof(TbAIRoleConfig), tbAIRoleConfig);
			}
			return (TbAIRoleConfig)_tables[typeof(TbAIRoleConfig)];
		}
	}

	public TbAITeamConfig TbAITeamConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAITeamConfig)))
			{
				TbAITeamConfig tbAITeamConfig = new TbAITeamConfig(_loader("common_tbaiteamconfig"));
				tbAITeamConfig.ResolveRef(this);
				_tables.Add(typeof(TbAITeamConfig), tbAITeamConfig);
			}
			return (TbAITeamConfig)_tables[typeof(TbAITeamConfig)];
		}
	}

	public TbAvatarDecoration TbAvatarDecoration
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAvatarDecoration)))
			{
				TbAvatarDecoration tbAvatarDecoration = new TbAvatarDecoration(_loader("common_tbavatardecoration"));
				tbAvatarDecoration.ResolveRef(this);
				_tables.Add(typeof(TbAvatarDecoration), tbAvatarDecoration);
			}
			return (TbAvatarDecoration)_tables[typeof(TbAvatarDecoration)];
		}
	}

	public TbAvatarDecorationLocation TbAvatarDecorationLocation
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAvatarDecorationLocation)))
			{
				TbAvatarDecorationLocation tbAvatarDecorationLocation = new TbAvatarDecorationLocation(_loader("common_tbavatardecorationlocation"));
				tbAvatarDecorationLocation.ResolveRef(this);
				_tables.Add(typeof(TbAvatarDecorationLocation), tbAvatarDecorationLocation);
			}
			return (TbAvatarDecorationLocation)_tables[typeof(TbAvatarDecorationLocation)];
		}
	}

	public TbMediaSubscribe TbMediaSubscribe
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMediaSubscribe)))
			{
				TbMediaSubscribe tbMediaSubscribe = new TbMediaSubscribe(_loader("common_tbmediasubscribe"));
				tbMediaSubscribe.ResolveRef(this);
				_tables.Add(typeof(TbMediaSubscribe), tbMediaSubscribe);
			}
			return (TbMediaSubscribe)_tables[typeof(TbMediaSubscribe)];
		}
	}

	public TbAIGameMode TbAIGameMode
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAIGameMode)))
			{
				TbAIGameMode tbAIGameMode = new TbAIGameMode(_loader("common_tbaigamemode"));
				tbAIGameMode.ResolveRef(this);
				_tables.Add(typeof(TbAIGameMode), tbAIGameMode);
			}
			return (TbAIGameMode)_tables[typeof(TbAIGameMode)];
		}
	}

	public TbAiAttr TbAiAttr
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAiAttr)))
			{
				TbAiAttr tbAiAttr = new TbAiAttr(_loader("common_tbaiattr"));
				tbAiAttr.ResolveRef(this);
				_tables.Add(typeof(TbAiAttr), tbAiAttr);
			}
			return (TbAiAttr)_tables[typeof(TbAiAttr)];
		}
	}

	public TbSkillPassiveTag TbSkillPassiveTag
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkillPassiveTag)))
			{
				TbSkillPassiveTag tbSkillPassiveTag = new TbSkillPassiveTag(_loader("common_tbskillpassivetag"));
				tbSkillPassiveTag.ResolveRef(this);
				_tables.Add(typeof(TbSkillPassiveTag), tbSkillPassiveTag);
			}
			return (TbSkillPassiveTag)_tables[typeof(TbSkillPassiveTag)];
		}
	}

	public TbWeaponSkinsHUD TbWeaponSkinsHUD
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponSkinsHUD)))
			{
				TbWeaponSkinsHUD tbWeaponSkinsHUD = new TbWeaponSkinsHUD(_loader("common_tbweaponskinshud"));
				tbWeaponSkinsHUD.ResolveRef(this);
				_tables.Add(typeof(TbWeaponSkinsHUD), tbWeaponSkinsHUD);
			}
			return (TbWeaponSkinsHUD)_tables[typeof(TbWeaponSkinsHUD)];
		}
	}

	public TbObstacleItem TbObstacleItem
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbObstacleItem)))
			{
				TbObstacleItem tbObstacleItem = new TbObstacleItem(_loader("common_tbobstacleitem"));
				tbObstacleItem.ResolveRef(this);
				_tables.Add(typeof(TbObstacleItem), tbObstacleItem);
			}
			return (TbObstacleItem)_tables[typeof(TbObstacleItem)];
		}
	}

	public TbPlayerRoleCreateConfig TbPlayerRoleCreateConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPlayerRoleCreateConfig)))
			{
				TbPlayerRoleCreateConfig tbPlayerRoleCreateConfig = new TbPlayerRoleCreateConfig(_loader("common_tbplayerrolecreateconfig"));
				tbPlayerRoleCreateConfig.ResolveRef(this);
				_tables.Add(typeof(TbPlayerRoleCreateConfig), tbPlayerRoleCreateConfig);
			}
			return (TbPlayerRoleCreateConfig)_tables[typeof(TbPlayerRoleCreateConfig)];
		}
	}

	public TbRecharge TbRecharge
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRecharge)))
			{
				TbRecharge tbRecharge = new TbRecharge(_loader("common_tbrecharge"));
				tbRecharge.ResolveRef(this);
				_tables.Add(typeof(TbRecharge), tbRecharge);
			}
			return (TbRecharge)_tables[typeof(TbRecharge)];
		}
	}

	public TbClientInteractInstance TbClientInteractInstance
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbClientInteractInstance)))
			{
				TbClientInteractInstance tbClientInteractInstance = new TbClientInteractInstance(_loader("client_tbclientinteractinstance"));
				tbClientInteractInstance.ResolveRef(this);
				_tables.Add(typeof(TbClientInteractInstance), tbClientInteractInstance);
			}
			return (TbClientInteractInstance)_tables[typeof(TbClientInteractInstance)];
		}
	}

	public TbMonthlyWeeklyCard TbMonthlyWeeklyCard
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbMonthlyWeeklyCard)))
			{
				TbMonthlyWeeklyCard tbMonthlyWeeklyCard = new TbMonthlyWeeklyCard(_loader("common_tbmonthlyweeklycard"));
				tbMonthlyWeeklyCard.ResolveRef(this);
				_tables.Add(typeof(TbMonthlyWeeklyCard), tbMonthlyWeeklyCard);
			}
			return (TbMonthlyWeeklyCard)_tables[typeof(TbMonthlyWeeklyCard)];
		}
	}

	public TbRechargeRebate TbRechargeRebate
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbRechargeRebate)))
			{
				TbRechargeRebate tbRechargeRebate = new TbRechargeRebate(_loader("common_tbrechargerebate"));
				tbRechargeRebate.ResolveRef(this);
				_tables.Add(typeof(TbRechargeRebate), tbRechargeRebate);
			}
			return (TbRechargeRebate)_tables[typeof(TbRechargeRebate)];
		}
	}

	public TbVaultMove TbVaultMove
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbVaultMove)))
			{
				TbVaultMove tbVaultMove = new TbVaultMove(_loader("common_tbvaultmove"));
				tbVaultMove.ResolveRef(this);
				_tables.Add(typeof(TbVaultMove), tbVaultMove);
			}
			return (TbVaultMove)_tables[typeof(TbVaultMove)];
		}
	}

	public TbConditionCheck TbConditionCheck
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbConditionCheck)))
			{
				TbConditionCheck tbConditionCheck = new TbConditionCheck(_loader("common_tbconditioncheck"));
				tbConditionCheck.ResolveRef(this);
				_tables.Add(typeof(TbConditionCheck), tbConditionCheck);
			}
			return (TbConditionCheck)_tables[typeof(TbConditionCheck)];
		}
	}

	public TbExchangeFunction TbExchangeFunction
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbExchangeFunction)))
			{
				TbExchangeFunction tbExchangeFunction = new TbExchangeFunction(_loader("common_tbexchangefunction"));
				tbExchangeFunction.ResolveRef(this);
				_tables.Add(typeof(TbExchangeFunction), tbExchangeFunction);
			}
			return (TbExchangeFunction)_tables[typeof(TbExchangeFunction)];
		}
	}

	public TbUserParam TbUserParam
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbUserParam)))
			{
				TbUserParam tbUserParam = new TbUserParam(_loader("common_tbuserparam"));
				tbUserParam.ResolveRef(this);
				_tables.Add(typeof(TbUserParam), tbUserParam);
			}
			return (TbUserParam)_tables[typeof(TbUserParam)];
		}
	}

	public TbGameModeLobby TbGameModeLobby
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameModeLobby)))
			{
				TbGameModeLobby tbGameModeLobby = new TbGameModeLobby(_loader("common_tbgamemodelobby"));
				tbGameModeLobby.ResolveRef(this);
				_tables.Add(typeof(TbGameModeLobby), tbGameModeLobby);
			}
			return (TbGameModeLobby)_tables[typeof(TbGameModeLobby)];
		}
	}

	public TbInfinityModeExporeLevel TbInfinityModeExporeLevel
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInfinityModeExporeLevel)))
			{
				TbInfinityModeExporeLevel tbInfinityModeExporeLevel = new TbInfinityModeExporeLevel(_loader("common_tbinfinitymodeexporelevel"));
				tbInfinityModeExporeLevel.ResolveRef(this);
				_tables.Add(typeof(TbInfinityModeExporeLevel), tbInfinityModeExporeLevel);
			}
			return (TbInfinityModeExporeLevel)_tables[typeof(TbInfinityModeExporeLevel)];
		}
	}

	public TbSceneVideo TbSceneVideo
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSceneVideo)))
			{
				TbSceneVideo tbSceneVideo = new TbSceneVideo(_loader("client_tbscenevideo"));
				tbSceneVideo.ResolveRef(this);
				_tables.Add(typeof(TbSceneVideo), tbSceneVideo);
			}
			return (TbSceneVideo)_tables[typeof(TbSceneVideo)];
		}
	}

	public TbScreenVideoConfig TbScreenVideoConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbScreenVideoConfig)))
			{
				TbScreenVideoConfig tbScreenVideoConfig = new TbScreenVideoConfig(_loader("client_tbscreenvideoconfig"));
				tbScreenVideoConfig.ResolveRef(this);
				_tables.Add(typeof(TbScreenVideoConfig), tbScreenVideoConfig);
			}
			return (TbScreenVideoConfig)_tables[typeof(TbScreenVideoConfig)];
		}
	}

	public TbChatQuickMsgConfig TbChatQuickMsgConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbChatQuickMsgConfig)))
			{
				TbChatQuickMsgConfig tbChatQuickMsgConfig = new TbChatQuickMsgConfig(_loader("client_tbchatquickmsgconfig"));
				tbChatQuickMsgConfig.ResolveRef(this);
				_tables.Add(typeof(TbChatQuickMsgConfig), tbChatQuickMsgConfig);
			}
			return (TbChatQuickMsgConfig)_tables[typeof(TbChatQuickMsgConfig)];
		}
	}

	public TbChatEmojiConfig TbChatEmojiConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbChatEmojiConfig)))
			{
				TbChatEmojiConfig tbChatEmojiConfig = new TbChatEmojiConfig(_loader("common_tbchatemojiconfig"));
				tbChatEmojiConfig.ResolveRef(this);
				_tables.Add(typeof(TbChatEmojiConfig), tbChatEmojiConfig);
			}
			return (TbChatEmojiConfig)_tables[typeof(TbChatEmojiConfig)];
		}
	}

	public TbLadderTier TbLadderTier
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLadderTier)))
			{
				TbLadderTier tbLadderTier = new TbLadderTier(_loader("common_tbladdertier"));
				tbLadderTier.ResolveRef(this);
				_tables.Add(typeof(TbLadderTier), tbLadderTier);
			}
			return (TbLadderTier)_tables[typeof(TbLadderTier)];
		}
	}

	public TbLadderTime TbLadderTime
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLadderTime)))
			{
				TbLadderTime tbLadderTime = new TbLadderTime(_loader("common_tbladdertime"));
				tbLadderTime.ResolveRef(this);
				_tables.Add(typeof(TbLadderTime), tbLadderTime);
			}
			return (TbLadderTime)_tables[typeof(TbLadderTime)];
		}
	}

	public TbAiAutoPlayMode TbAiAutoPlayMode
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAiAutoPlayMode)))
			{
				TbAiAutoPlayMode tbAiAutoPlayMode = new TbAiAutoPlayMode(_loader("common_tbaiautoplaymode"));
				tbAiAutoPlayMode.ResolveRef(this);
				_tables.Add(typeof(TbAiAutoPlayMode), tbAiAutoPlayMode);
			}
			return (TbAiAutoPlayMode)_tables[typeof(TbAiAutoPlayMode)];
		}
	}

	public TbGameRating TbGameRating
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameRating)))
			{
				TbGameRating tbGameRating = new TbGameRating(_loader("common_tbgamerating"));
				tbGameRating.ResolveRef(this);
				_tables.Add(typeof(TbGameRating), tbGameRating);
			}
			return (TbGameRating)_tables[typeof(TbGameRating)];
		}
	}

	public TbTierRes TbTierRes
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbTierRes)))
			{
				TbTierRes tbTierRes = new TbTierRes(_loader("common_tbtierres"));
				tbTierRes.ResolveRef(this);
				_tables.Add(typeof(TbTierRes), tbTierRes);
			}
			return (TbTierRes)_tables[typeof(TbTierRes)];
		}
	}

	public TbGachaBox TbGachaBox
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGachaBox)))
			{
				TbGachaBox tbGachaBox = new TbGachaBox(_loader("common_tbgachabox"));
				tbGachaBox.ResolveRef(this);
				_tables.Add(typeof(TbGachaBox), tbGachaBox);
			}
			return (TbGachaBox)_tables[typeof(TbGachaBox)];
		}
	}

	public TbregisterDs TbregisterDs
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbregisterDs)))
			{
				TbregisterDs tbregisterDs = new TbregisterDs(_loader("common_tbregisterds"));
				tbregisterDs.ResolveRef(this);
				_tables.Add(typeof(TbregisterDs), tbregisterDs);
			}
			return (TbregisterDs)_tables[typeof(TbregisterDs)];
		}
	}

	public TbAvatarTrailingEffect TbAvatarTrailingEffect
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAvatarTrailingEffect)))
			{
				TbAvatarTrailingEffect tbAvatarTrailingEffect = new TbAvatarTrailingEffect(_loader("common_tbavatartrailingeffect"));
				tbAvatarTrailingEffect.ResolveRef(this);
				_tables.Add(typeof(TbAvatarTrailingEffect), tbAvatarTrailingEffect);
			}
			return (TbAvatarTrailingEffect)_tables[typeof(TbAvatarTrailingEffect)];
		}
	}

	public TbEmotesAnimations TbEmotesAnimations
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbEmotesAnimations)))
			{
				TbEmotesAnimations tbEmotesAnimations = new TbEmotesAnimations(_loader("common_tbemotesanimations"));
				tbEmotesAnimations.ResolveRef(this);
				_tables.Add(typeof(TbEmotesAnimations), tbEmotesAnimations);
			}
			return (TbEmotesAnimations)_tables[typeof(TbEmotesAnimations)];
		}
	}

	public TbPopUpPackage TbPopUpPackage
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPopUpPackage)))
			{
				TbPopUpPackage tbPopUpPackage = new TbPopUpPackage(_loader("common_tbpopuppackage"));
				tbPopUpPackage.ResolveRef(this);
				_tables.Add(typeof(TbPopUpPackage), tbPopUpPackage);
			}
			return (TbPopUpPackage)_tables[typeof(TbPopUpPackage)];
		}
	}

	public TbDecisionMakingBehavior TbDecisionMakingBehavior
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbDecisionMakingBehavior)))
			{
				TbDecisionMakingBehavior tbDecisionMakingBehavior = new TbDecisionMakingBehavior(_loader("common_tbdecisionmakingbehavior"));
				tbDecisionMakingBehavior.ResolveRef(this);
				_tables.Add(typeof(TbDecisionMakingBehavior), tbDecisionMakingBehavior);
			}
			return (TbDecisionMakingBehavior)_tables[typeof(TbDecisionMakingBehavior)];
		}
	}

	public TbWeaponType TbWeaponType
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbWeaponType)))
			{
				TbWeaponType tbWeaponType = new TbWeaponType(_loader("common_tbweapontype"));
				tbWeaponType.ResolveRef(this);
				_tables.Add(typeof(TbWeaponType), tbWeaponType);
			}
			return (TbWeaponType)_tables[typeof(TbWeaponType)];
		}
	}

	public TbLotteryCollectReward TbLotteryCollectReward
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLotteryCollectReward)))
			{
				TbLotteryCollectReward tbLotteryCollectReward = new TbLotteryCollectReward(_loader("common_tblotterycollectreward"));
				tbLotteryCollectReward.ResolveRef(this);
				_tables.Add(typeof(TbLotteryCollectReward), tbLotteryCollectReward);
			}
			return (TbLotteryCollectReward)_tables[typeof(TbLotteryCollectReward)];
		}
	}

	public TbSocialMediaDefine TbSocialMediaDefine
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSocialMediaDefine)))
			{
				TbSocialMediaDefine tbSocialMediaDefine = new TbSocialMediaDefine(_loader("common_tbsocialmediadefine"));
				tbSocialMediaDefine.ResolveRef(this);
				_tables.Add(typeof(TbSocialMediaDefine), tbSocialMediaDefine);
			}
			return (TbSocialMediaDefine)_tables[typeof(TbSocialMediaDefine)];
		}
	}

	public TbAntiCheatSwitch TbAntiCheatSwitch
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAntiCheatSwitch)))
			{
				TbAntiCheatSwitch tbAntiCheatSwitch = new TbAntiCheatSwitch(_loader("common_tbanticheatswitch"));
				tbAntiCheatSwitch.ResolveRef(this);
				_tables.Add(typeof(TbAntiCheatSwitch), tbAntiCheatSwitch);
			}
			return (TbAntiCheatSwitch)_tables[typeof(TbAntiCheatSwitch)];
		}
	}

	public TbAntiCheatConfig TbAntiCheatConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAntiCheatConfig)))
			{
				TbAntiCheatConfig tbAntiCheatConfig = new TbAntiCheatConfig(_loader("common_tbanticheatconfig"));
				tbAntiCheatConfig.ResolveRef(this);
				_tables.Add(typeof(TbAntiCheatConfig), tbAntiCheatConfig);
			}
			return (TbAntiCheatConfig)_tables[typeof(TbAntiCheatConfig)];
		}
	}

	public TbBanPickConfig TbBanPickConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbBanPickConfig)))
			{
				TbBanPickConfig tbBanPickConfig = new TbBanPickConfig(_loader("common_tbbanpickconfig"));
				tbBanPickConfig.ResolveRef(this);
				_tables.Add(typeof(TbBanPickConfig), tbBanPickConfig);
			}
			return (TbBanPickConfig)_tables[typeof(TbBanPickConfig)];
		}
	}

	public TbSocialFission TbSocialFission
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSocialFission)))
			{
				TbSocialFission tbSocialFission = new TbSocialFission(_loader("common_tbsocialfission"));
				tbSocialFission.ResolveRef(this);
				_tables.Add(typeof(TbSocialFission), tbSocialFission);
			}
			return (TbSocialFission)_tables[typeof(TbSocialFission)];
		}
	}

	public TbOpenServerCelebration TbOpenServerCelebration
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbOpenServerCelebration)))
			{
				TbOpenServerCelebration tbOpenServerCelebration = new TbOpenServerCelebration(_loader("common_tbopenservercelebration"));
				tbOpenServerCelebration.ResolveRef(this);
				_tables.Add(typeof(TbOpenServerCelebration), tbOpenServerCelebration);
			}
			return (TbOpenServerCelebration)_tables[typeof(TbOpenServerCelebration)];
		}
	}

	public TbUserBuff TbUserBuff
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbUserBuff)))
			{
				TbUserBuff tbUserBuff = new TbUserBuff(_loader("common_tbuserbuff"));
				tbUserBuff.ResolveRef(this);
				_tables.Add(typeof(TbUserBuff), tbUserBuff);
			}
			return (TbUserBuff)_tables[typeof(TbUserBuff)];
		}
	}

	public TbInputConfig TbInputConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbInputConfig)))
			{
				TbInputConfig tbInputConfig = new TbInputConfig(_loader("common_tbinputconfig"));
				tbInputConfig.ResolveRef(this);
				_tables.Add(typeof(TbInputConfig), tbInputConfig);
			}
			return (TbInputConfig)_tables[typeof(TbInputConfig)];
		}
	}

	public TbGameModeRules TbGameModeRules
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGameModeRules)))
			{
				TbGameModeRules tbGameModeRules = new TbGameModeRules(_loader("common_tbgamemoderules"));
				tbGameModeRules.ResolveRef(this);
				_tables.Add(typeof(TbGameModeRules), tbGameModeRules);
			}
			return (TbGameModeRules)_tables[typeof(TbGameModeRules)];
		}
	}

	public TbAccountSkillPassive TbAccountSkillPassive
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAccountSkillPassive)))
			{
				TbAccountSkillPassive tbAccountSkillPassive = new TbAccountSkillPassive(_loader("common_tbaccountskillpassive"));
				tbAccountSkillPassive.ResolveRef(this);
				_tables.Add(typeof(TbAccountSkillPassive), tbAccountSkillPassive);
			}
			return (TbAccountSkillPassive)_tables[typeof(TbAccountSkillPassive)];
		}
	}

	public TbActivityBattleLimitExtraDrop TbActivityBattleLimitExtraDrop
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivityBattleLimitExtraDrop)))
			{
				TbActivityBattleLimitExtraDrop tbActivityBattleLimitExtraDrop = new TbActivityBattleLimitExtraDrop(_loader("common_tbactivitybattlelimitextradrop"));
				tbActivityBattleLimitExtraDrop.ResolveRef(this);
				_tables.Add(typeof(TbActivityBattleLimitExtraDrop), tbActivityBattleLimitExtraDrop);
			}
			return (TbActivityBattleLimitExtraDrop)_tables[typeof(TbActivityBattleLimitExtraDrop)];
		}
	}

	public TbActivityMould TbActivityMould
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbActivityMould)))
			{
				TbActivityMould tbActivityMould = new TbActivityMould(_loader("common_tbactivitymould"));
				tbActivityMould.ResolveRef(this);
				_tables.Add(typeof(TbActivityMould), tbActivityMould);
			}
			return (TbActivityMould)_tables[typeof(TbActivityMould)];
		}
	}

	public TbSkillPassiveSet TbSkillPassiveSet
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkillPassiveSet)))
			{
				TbSkillPassiveSet tbSkillPassiveSet = new TbSkillPassiveSet(_loader("common_tbskillpassiveset"));
				tbSkillPassiveSet.ResolveRef(this);
				_tables.Add(typeof(TbSkillPassiveSet), tbSkillPassiveSet);
			}
			return (TbSkillPassiveSet)_tables[typeof(TbSkillPassiveSet)];
		}
	}

	public TbSkillPassiveCollocation TbSkillPassiveCollocation
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkillPassiveCollocation)))
			{
				TbSkillPassiveCollocation tbSkillPassiveCollocation = new TbSkillPassiveCollocation(_loader("common_tbskillpassivecollocation"));
				tbSkillPassiveCollocation.ResolveRef(this);
				_tables.Add(typeof(TbSkillPassiveCollocation), tbSkillPassiveCollocation);
			}
			return (TbSkillPassiveCollocation)_tables[typeof(TbSkillPassiveCollocation)];
		}
	}

	public TbLevelPVEMonsterKill TbLevelPVEMonsterKill
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLevelPVEMonsterKill)))
			{
				TbLevelPVEMonsterKill tbLevelPVEMonsterKill = new TbLevelPVEMonsterKill(_loader("common_tblevelpvemonsterkill"));
				tbLevelPVEMonsterKill.ResolveRef(this);
				_tables.Add(typeof(TbLevelPVEMonsterKill), tbLevelPVEMonsterKill);
			}
			return (TbLevelPVEMonsterKill)_tables[typeof(TbLevelPVEMonsterKill)];
		}
	}

	public TbAudioConfig TbAudioConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbAudioConfig)))
			{
				TbAudioConfig tbAudioConfig = new TbAudioConfig(_loader("client_tbaudioconfig"));
				tbAudioConfig.ResolveRef(this);
				_tables.Add(typeof(TbAudioConfig), tbAudioConfig);
			}
			return (TbAudioConfig)_tables[typeof(TbAudioConfig)];
		}
	}

	public TbGuideNode TbGuideNode
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbGuideNode)))
			{
				TbGuideNode tbGuideNode = new TbGuideNode(_loader("client_tbguidenode"));
				tbGuideNode.ResolveRef(this);
				_tables.Add(typeof(TbGuideNode), tbGuideNode);
			}
			return (TbGuideNode)_tables[typeof(TbGuideNode)];
		}
	}

	public TbScoreBasedSpawnConfig TbScoreBasedSpawnConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbScoreBasedSpawnConfig)))
			{
				TbScoreBasedSpawnConfig tbScoreBasedSpawnConfig = new TbScoreBasedSpawnConfig(_loader("common_tbscorebasedspawnconfig"));
				tbScoreBasedSpawnConfig.ResolveRef(this);
				_tables.Add(typeof(TbScoreBasedSpawnConfig), tbScoreBasedSpawnConfig);
			}
			return (TbScoreBasedSpawnConfig)_tables[typeof(TbScoreBasedSpawnConfig)];
		}
	}

	public TbSkinQualityLabel TbSkinQualityLabel
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbSkinQualityLabel)))
			{
				TbSkinQualityLabel tbSkinQualityLabel = new TbSkinQualityLabel(_loader("client_tbskinqualitylabel"));
				tbSkinQualityLabel.ResolveRef(this);
				_tables.Add(typeof(TbSkinQualityLabel), tbSkinQualityLabel);
			}
			return (TbSkinQualityLabel)_tables[typeof(TbSkinQualityLabel)];
		}
	}

	public TbPrologueVideoConfig TbPrologueVideoConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPrologueVideoConfig)))
			{
				TbPrologueVideoConfig tbPrologueVideoConfig = new TbPrologueVideoConfig(_loader("client_tbprologuevideoconfig"));
				tbPrologueVideoConfig.ResolveRef(this);
				_tables.Add(typeof(TbPrologueVideoConfig), tbPrologueVideoConfig);
			}
			return (TbPrologueVideoConfig)_tables[typeof(TbPrologueVideoConfig)];
		}
	}

	public TbLotteryMould TbLotteryMould
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLotteryMould)))
			{
				TbLotteryMould tbLotteryMould = new TbLotteryMould(_loader("common_tblotterymould"));
				tbLotteryMould.ResolveRef(this);
				_tables.Add(typeof(TbLotteryMould), tbLotteryMould);
			}
			return (TbLotteryMould)_tables[typeof(TbLotteryMould)];
		}
	}

	public TbLocalizationOpen TbLocalizationOpen
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLocalizationOpen)))
			{
				TbLocalizationOpen tbLocalizationOpen = new TbLocalizationOpen(_loader("common_tblocalizationopen"));
				tbLocalizationOpen.ResolveRef(this);
				_tables.Add(typeof(TbLocalizationOpen), tbLocalizationOpen);
			}
			return (TbLocalizationOpen)_tables[typeof(TbLocalizationOpen)];
		}
	}

	public TbPveSurvivalMode TbPveSurvivalMode
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPveSurvivalMode)))
			{
				TbPveSurvivalMode tbPveSurvivalMode = new TbPveSurvivalMode(_loader("common_tbpvesurvivalmode"));
				tbPveSurvivalMode.ResolveRef(this);
				_tables.Add(typeof(TbPveSurvivalMode), tbPveSurvivalMode);
			}
			return (TbPveSurvivalMode)_tables[typeof(TbPveSurvivalMode)];
		}
	}

	public TbLockOnConfig TbLockOnConfig
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbLockOnConfig)))
			{
				TbLockOnConfig tbLockOnConfig = new TbLockOnConfig(_loader("common_tblockonconfig"));
				tbLockOnConfig.ResolveRef(this);
				_tables.Add(typeof(TbLockOnConfig), tbLockOnConfig);
			}
			return (TbLockOnConfig)_tables[typeof(TbLockOnConfig)];
		}
	}

	public TbPassiveSkillGroupWeight TbPassiveSkillGroupWeight
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbPassiveSkillGroupWeight)))
			{
				TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = new TbPassiveSkillGroupWeight(_loader("common_tbpassiveskillgroupweight"));
				tbPassiveSkillGroupWeight.ResolveRef(this);
				_tables.Add(typeof(TbPassiveSkillGroupWeight), tbPassiveSkillGroupWeight);
			}
			return (TbPassiveSkillGroupWeight)_tables[typeof(TbPassiveSkillGroupWeight)];
		}
	}

	public TbHpBarStatus TbHpBarStatus
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbHpBarStatus)))
			{
				TbHpBarStatus tbHpBarStatus = new TbHpBarStatus(_loader("common_tbhpbarstatus"));
				tbHpBarStatus.ResolveRef(this);
				_tables.Add(typeof(TbHpBarStatus), tbHpBarStatus);
			}
			return (TbHpBarStatus)_tables[typeof(TbHpBarStatus)];
		}
	}

	public TbCreditReward TbCreditReward
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbCreditReward)))
			{
				TbCreditReward tbCreditReward = new TbCreditReward(_loader("common_tbcreditreward"));
				tbCreditReward.ResolveRef(this);
				_tables.Add(typeof(TbCreditReward), tbCreditReward);
			}
			return (TbCreditReward)_tables[typeof(TbCreditReward)];
		}
	}

	public TbCreditBehaviorEvent TbCreditBehaviorEvent
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbCreditBehaviorEvent)))
			{
				TbCreditBehaviorEvent tbCreditBehaviorEvent = new TbCreditBehaviorEvent(_loader("common_tbcreditbehaviorevent"));
				tbCreditBehaviorEvent.ResolveRef(this);
				_tables.Add(typeof(TbCreditBehaviorEvent), tbCreditBehaviorEvent);
			}
			return (TbCreditBehaviorEvent)_tables[typeof(TbCreditBehaviorEvent)];
		}
	}

	public TbCreditBehaviorLimit TbCreditBehaviorLimit
	{
		get
		{
			if (!_tables.ContainsKey(typeof(TbCreditBehaviorLimit)))
			{
				TbCreditBehaviorLimit tbCreditBehaviorLimit = new TbCreditBehaviorLimit(_loader("common_tbcreditbehaviorlimit"));
				tbCreditBehaviorLimit.ResolveRef(this);
				_tables.Add(typeof(TbCreditBehaviorLimit), tbCreditBehaviorLimit);
			}
			return (TbCreditBehaviorLimit)_tables[typeof(TbCreditBehaviorLimit)];
		}
	}

	public Tables(Func<string, ByteBuf> loader)
	{
		_loader = loader;
	}

	public void Release<T>() where T : class
	{
		if (_tables.ContainsKey(typeof(T)))
		{
			_tables[typeof(T)].Release();
			_tables.Remove(typeof(T));
		}
	}
}
