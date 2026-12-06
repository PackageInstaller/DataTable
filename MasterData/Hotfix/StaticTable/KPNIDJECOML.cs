using Google.Protobuf.Reflection;

public enum KPNIDJECOML
{
	[OriginalName("DarkovAttributeType_none")]
	None = 0,
	[OriginalName("Hp")]
	Hp = 1001,
	[OriginalName("UnitHeat")]
	UnitHeat = 1002,
	[OriginalName("UnitDur")]
	UnitDur = 1003,
	[OriginalName("UnitSignal")]
	UnitSignal = 1004,
	[OriginalName("Energy")]
	Energy = 1005,
	[OriginalName("PhysicalProgress")]
	PhysicalProgress = 1010,
	[OriginalName("FireProgress")]
	FireProgress = 1011,
	[OriginalName("ElectricProgress")]
	ElectricProgress = 1012,
	[OriginalName("IceProgress")]
	IceProgress = 1013,
	[OriginalName("PoisonProgress")]
	PoisonProgress = 1014,
	[OriginalName("WaterProgress")]
	WaterProgress = 1015,
	[OriginalName("BodyArmorCurrent")]
	BodyArmorCurrent = 1016,
	[OriginalName("HeadArmorCurrent")]
	HeadArmorCurrent = 1017,
	[OriginalName("BodyArmorLevelCurrentRate")]
	BodyArmorLevelCurrentRate = 1018,
	[OriginalName("HeadArmorLevelCurrentRate")]
	HeadArmorLevelCurrentRate = 1019,
	[OriginalName("BodyArmorDamageReductionCurrentRate")]
	BodyArmorDamageReductionCurrentRate = 1020,
	[OriginalName("HeadArmorDamageReductionCurrentRate")]
	HeadArmorDamageReductionCurrentRate = 1021,
	[OriginalName("SheildCurrent")]
	SheildCurrent = 1022,
	[OriginalName("SheildCurrentRate")]
	SheildCurrentRate = 1023,
	[OriginalName("HpNaturalTick")]
	HpNaturalTick = 2001,
	[OriginalName("HpRecoveryRatio")]
	HpRecoveryRatio = 2002,
	[OriginalName("UnitHeatNaturalTick")]
	UnitHeatNaturalTick = 2003,
	[OriginalName("UnitHeatRecoveryRatio")]
	UnitHeatRecoveryRatio = 2004,
	[OriginalName("UnitDurNaturalTick")]
	UnitDurNaturalTick = 2005,
	[OriginalName("UnitDurRecoveryRatio")]
	UnitDurRecoveryRatio = 2006,
	[OriginalName("UnitSignalNaturalTick")]
	UnitSignalNaturalTick = 2007,
	[OriginalName("UnitSignalRecoveryRatio")]
	UnitSignalRecoveryRatio = 2008,
	[OriginalName("EnergyNaturalTick")]
	EnergyNaturalTick = 2009,
	[OriginalName("EnergyRecoveryRatio")]
	EnergyRecoveryRatio = 2010,
	[OriginalName("UnitHeatNaturalTickWalk")]
	UnitHeatNaturalTickWalk = 2011,
	[OriginalName("UnitHeatNaturalTickOver")]
	UnitHeatNaturalTickOver = 2012,
	[OriginalName("MaxHp")]
	MaxHp = 3001,
	[OriginalName("MaxBodyArmor")]
	MaxBodyArmor = 3002,
	[OriginalName("MaxHeadArmor")]
	MaxHeadArmor = 3003,
	[OriginalName("CritChance")]
	CritChance = 3004,
	[OriginalName("CritMult")]
	CritMult = 3005,
	[OriginalName("CritResistChance")]
	CritResistChance = 3006,
	[OriginalName("CritResistMult")]
	CritResistMult = 3007,
	[OriginalName("Damage")]
	Damage = 3008,
	[OriginalName("DamageCoefficient")]
	DamageCoefficient = 3009,
	[OriginalName("ArmorPiercingLevel")]
	ArmorPiercingLevel = 3010,
	[OriginalName("BluntDamageCoefficient")]
	BluntDamageCoefficient = 3011,
	[OriginalName("ArmorDamage")]
	ArmorDamage = 3012,
	[OriginalName("BodyArmorLevel")]
	BodyArmorLevel = 3013,
	[OriginalName("HeadArmorLevel")]
	HeadArmorLevel = 3014,
	[OriginalName("ArmorDamageTakenRatio")]
	ArmorDamageTakenRatio = 3015,
	[OriginalName("BodyArmorDamageReduction")]
	BodyArmorDamageReduction = 3016,
	[OriginalName("BodyBluntDamageReduction")]
	BodyBluntDamageReduction = 3017,
	[OriginalName("HeadArmorDamageReduction")]
	HeadArmorDamageReduction = 3018,
	[OriginalName("HeadBluntDamageReduction")]
	HeadBluntDamageReduction = 3019,
	[OriginalName("MaxHpBoostRatio")]
	MaxHpBoostRatio = 3020,
	[OriginalName("BodyArmorBoostRatio")]
	BodyArmorBoostRatio = 3021,
	[OriginalName("HeadArmorBoostRatio")]
	HeadArmorBoostRatio = 3022,
	[OriginalName("DamageBoostRatio")]
	DamageBoostRatio = 3023,
	[OriginalName("DamageCoefficientAddRatio")]
	DamageCoefficientAddRatio = 3024,
	[OriginalName("ArmorPiercingLevelBoostRatio")]
	ArmorPiercingLevelBoostRatio = 3025,
	[OriginalName("BluntDamageCoefficientAddRatio")]
	BluntDamageCoefficientAddRatio = 3026,
	[OriginalName("ArmorDamageAddRatio")]
	ArmorDamageAddRatio = 3027,
	[OriginalName("BodyArmorLevelBoostRatio")]
	BodyArmorLevelBoostRatio = 3028,
	[OriginalName("HeadArmorLevelBoostRatio")]
	HeadArmorLevelBoostRatio = 3029,
	[OriginalName("PhysicalDamage")]
	PhysicalDamage = 3030,
	[OriginalName("FireDamage")]
	FireDamage = 3031,
	[OriginalName("ElectricDamage")]
	ElectricDamage = 3032,
	[OriginalName("IceDamage")]
	IceDamage = 3033,
	[OriginalName("PoisonDamage")]
	PoisonDamage = 3034,
	[OriginalName("WaterDamage")]
	WaterDamage = 3035,
	[OriginalName("PhysicalDamageBoostRatio")]
	PhysicalDamageBoostRatio = 3036,
	[OriginalName("FireDamageBoostRatio")]
	FireDamageBoostRatio = 3037,
	[OriginalName("ElectricDamageBoostRatio")]
	ElectricDamageBoostRatio = 3038,
	[OriginalName("IceDamageBoostRatio")]
	IceDamageBoostRatio = 3039,
	[OriginalName("PoisonDamageBoostRatio")]
	PoisonDamageBoostRatio = 3040,
	[OriginalName("WaterDamageBoostRatio")]
	WaterDamageBoostRatio = 3041,
	[OriginalName("MaxSheild")]
	MaxSheild = 3042,
	[OriginalName("MaxSheildBoostRatio")]
	MaxSheildBoostRatio = 3043,
	[OriginalName("DodgeRate")]
	DodgeRate = 3044,
	[OriginalName("DamageDealtRate")]
	DamageDealtRate = 4001,
	[OriginalName("DamageTakenRate")]
	DamageTakenRate = 4002,
	[OriginalName("AllElementalDamageDealtRate")]
	AllElementalDamageDealtRate = 4011,
	[OriginalName("AllElementalDamageTakenRate")]
	AllElementalDamageTakenRate = 4012,
	[OriginalName("PhysicalDamageDealtRate")]
	PhysicalDamageDealtRate = 4013,
	[OriginalName("FireDamageDealtRate")]
	FireDamageDealtRate = 4014,
	[OriginalName("ElectricDamageDealtRate")]
	ElectricDamageDealtRate = 4015,
	[OriginalName("IceDamageDealtRate")]
	IceDamageDealtRate = 4016,
	[OriginalName("PoisonDamageDealtRate")]
	PoisonDamageDealtRate = 4017,
	[OriginalName("WaterDamageDealtRate")]
	WaterDamageDealtRate = 4018,
	[OriginalName("PhysicalDamageTakenRate")]
	PhysicalDamageTakenRate = 4019,
	[OriginalName("FireDamageTakenRate")]
	FireDamageTakenRate = 4020,
	[OriginalName("ElectricDamageTakenRate")]
	ElectricDamageTakenRate = 4021,
	[OriginalName("IceDamageTakenRate")]
	IceDamageTakenRate = 4022,
	[OriginalName("PoisonDamageTakenRate")]
	PoisonDamageTakenRate = 4023,
	[OriginalName("WaterDamageTakenRate")]
	WaterDamageTakenRate = 4024,
	[OriginalName("ImmuneBulletDamageRange")]
	ImmuneBulletDamageRange = 4025,
	[OriginalName("WeaponCritChanceAddRatio")]
	WeaponCritChanceAddRatio = 4026,
	[OriginalName("WeaponCritMultAddRatio")]
	WeaponCritMultAddRatio = 4027,
	[OriginalName("SkillCritChanceAddRatio")]
	SkillCritChanceAddRatio = 4028,
	[OriginalName("SkillCritMultAddRatio")]
	SkillCritMultAddRatio = 4029,
	[OriginalName("WeaponDamageBoostRatio")]
	WeaponDamageBoostRatio = 4030,
	[OriginalName("SkillDamageBoostRatio")]
	SkillDamageBoostRatio = 4031,
	[OriginalName("UnitHeatMax")]
	UnitHeatMax = 5001,
	[OriginalName("UnitDurMax")]
	UnitDurMax = 5002,
	[OriginalName("UnitSignalMax")]
	UnitSignalMax = 5003,
	[OriginalName("EnergyMax")]
	EnergyMax = 5004,
	[OriginalName("AimWalkSpeed")]
	AimWalkSpeed = 5005,
	[OriginalName("HipFireMoveSpeed")]
	HipFireMoveSpeed = 5006,
	[OriginalName("WalkSpeed")]
	WalkSpeed = 5007,
	[OriginalName("RunSpeed")]
	RunSpeed = 5008,
	[OriginalName("RollSpeed")]
	RollSpeed = 5009,
	[OriginalName("RollRange")]
	RollRange = 5010,
	[OriginalName("WalkSoundIntensity")]
	WalkSoundIntensity = 5011,
	[OriginalName("RunSoundIntensity")]
	RunSoundIntensity = 5012,
	[OriginalName("HealItemUseSpeedMult")]
	HealItemUseSpeedMult = 5013,
	[OriginalName("UnitHeatConsumeSpeedMult")]
	UnitHeatConsumeSpeedMult = 5014,
	[OriginalName("AttackActionSpeedMult")]
	AttackActionSpeedMult = 5015,
	[OriginalName("CastRangeBoostRatio")]
	CastRangeBoostRatio = 5016,
	[OriginalName("UnitHeatMaxBoostRatio")]
	UnitHeatMaxBoostRatio = 5017,
	[OriginalName("UnitDurMaxBoostRatio")]
	UnitDurMaxBoostRatio = 5018,
	[OriginalName("UnitSignalMaxBoostRatio")]
	UnitSignalMaxBoostRatio = 5019,
	[OriginalName("EnergyMaxBoostRatio")]
	EnergyMaxBoostRatio = 5020,
	[OriginalName("AimWalkSpeedBoostRatio")]
	AimWalkSpeedBoostRatio = 5021,
	[OriginalName("HipFireMoveSpeedBoostRatio")]
	HipFireMoveSpeedBoostRatio = 5022,
	[OriginalName("WalkSpeedBoostRatio")]
	WalkSpeedBoostRatio = 5023,
	[OriginalName("MaxPhysicalProgress")]
	MaxPhysicalProgress = 5024,
	[OriginalName("MaxFireProgress")]
	MaxFireProgress = 5025,
	[OriginalName("MaxElectricProgress")]
	MaxElectricProgress = 5026,
	[OriginalName("MaxIceProgress")]
	MaxIceProgress = 5027,
	[OriginalName("MaxPoisonProgress")]
	MaxPoisonProgress = 5028,
	[OriginalName("MaxWaterProgress")]
	MaxWaterProgress = 5029,
	[OriginalName("MoveSpeedBoostRatio")]
	MoveSpeedBoostRatio = 5030,
	[OriginalName("RollSoundRange")]
	RollSoundRange = 5031,
	[OriginalName("WeightLevel")]
	WeightLevel = 5032,
	[OriginalName("RunHeatGenerate")]
	RunHeatGenerate = 5033,
	[OriginalName("RollHeatGenerate")]
	RollHeatGenerate = 5034,
	[OriginalName("CoverHitExtraCount")]
	CoverHitExtraCount = 5035,
	[OriginalName("CoverHitScaleRatio")]
	CoverHitScaleRatio = 5036,
	[OriginalName("PhysicalProgressDealtBoostRatio")]
	PhysicalProgressDealtBoostRatio = 5037,
	[OriginalName("FireProgressDealtBoostRatio")]
	FireProgressDealtBoostRatio = 5038,
	[OriginalName("ElectricProgressDealtBoostRatio")]
	ElectricProgressDealtBoostRatio = 5039,
	[OriginalName("IceProgressDealtBoostRatio")]
	IceProgressDealtBoostRatio = 5040,
	[OriginalName("PoisonProgressDealtBoostRatio")]
	PoisonProgressDealtBoostRatio = 5041,
	[OriginalName("WaterProgressDealtBoostRatio")]
	WaterProgressDealtBoostRatio = 5042,
	[OriginalName("PhysicalProgressTakenBoostRatio")]
	PhysicalProgressTakenBoostRatio = 5043,
	[OriginalName("FireProgressTakenBoostRatio")]
	FireProgressTakenBoostRatio = 5044,
	[OriginalName("ElectricProgressTakenBoostRatio")]
	ElectricProgressTakenBoostRatio = 5045,
	[OriginalName("IceProgressTakenBoostRatio")]
	IceProgressTakenBoostRatio = 5046,
	[OriginalName("PoisonProgressTakenBoostRatio")]
	PoisonProgressTakenBoostRatio = 5047,
	[OriginalName("WaterProgressTakenBoostRatio")]
	WaterProgressTakenBoostRatio = 5048,
	[OriginalName("BehitMoveSpeedBoostRatio")]
	BehitMoveSpeedBoostRatio = 5049,
	[OriginalName("AddAmmoByKill")]
	AddAmmoByKill = 5050,
	[OriginalName("HurtRecoverEnergyRate")]
	HurtRecoverEnergyRate = 5051,
	[OriginalName("AttackRecoverEnergyRate")]
	AttackRecoverEnergyRate = 5052,
	[OriginalName("PiercedAddRatio")]
	PiercedAddRatio = 5053,
	[OriginalName("ElementProgressCooldown")]
	ElementProgressCooldown = 5054,
	[OriginalName("LowestHp")]
	LowestHp = 5055,
	[OriginalName("BuffTimeBoostRatio")]
	BuffTimeBoostRatio = 5056,
	[OriginalName("CellTimeBoostRatio")]
	CellTimeBoostRatio = 5057,
	[OriginalName("CellRangeBoostRatio")]
	CellRangeBoostRatio = 5058,
	[OriginalName("SkillRangeBoostRatio")]
	SkillRangeBoostRatio = 5059,
	[OriginalName("ElementProgressDealtBoostRatio")]
	ElementProgressDealtBoostRatio = 5060,
	[OriginalName("ElementProgressTakenBoostRatio")]
	ElementProgressTakenBoostRatio = 5061,
	[OriginalName("LoadWeight")]
	LoadWeight = 6001,
	[OriginalName("OverloadWeight")]
	OverloadWeight = 6002,
	[OriginalName("InventoryCapacity")]
	InventoryCapacity = 6003,
	[OriginalName("FieldOfView")]
	FieldOfView = 6004,
	[OriginalName("ViewRange")]
	ViewRange = 6005,
	[OriginalName("ViewRangeBoostRatio")]
	ViewRangeBoostRatio = 6006,
	[OriginalName("ViewRoundRange")]
	ViewRoundRange = 6007,
	[OriginalName("HearRange")]
	HearRange = 6008,
	[OriginalName("HearRangeBoostRatio")]
	HearRangeBoostRatio = 6009,
	[OriginalName("BulletWeightBoostRatio")]
	BulletWeightBoostRatio = 6010,
	[OriginalName("EquipWeightBoostRatio")]
	EquipWeightBoostRatio = 6011,
	[OriginalName("ModWeightBoostRatio")]
	ModWeightBoostRatio = 6012,
	[OriginalName("RecoverWeightBoostRatio")]
	RecoverWeightBoostRatio = 6013,
	[OriginalName("CameraZoomRatio")]
	CameraZoomRatio = 6014,
	[OriginalName("Fusillade")]
	Fusillade = 7001,
	[OriginalName("BulletOneShot")]
	BulletOneShot = 7002,
	[OriginalName("BulletSpeed")]
	BulletSpeed = 7003,
	[OriginalName("MagazineSize")]
	MagazineSize = 7004,
	[OriginalName("ReloadTime")]
	ReloadTime = 7005,
	[OriginalName("GunRaisingTime")]
	GunRaisingTime = 7006,
	[OriginalName("FireRate")]
	FireRate = 7007,
	[OriginalName("FireRange")]
	FireRange = 7008,
	[OriginalName("FireFallRange")]
	FireFallRange = 7009,
	[OriginalName("DamageFallRange")]
	DamageFallRange = 7010,
	[OriginalName("AimSpeed")]
	AimSpeed = 7011,
	[OriginalName("SpreadType")]
	SpreadType = 7012,
	[OriginalName("HipFireSpeedCor")]
	HipFireSpeedCor = 7013,
	[OriginalName("HipFireFirstSpread")]
	HipFireFirstSpread = 7014,
	[OriginalName("HipFireSpreadIni")]
	HipFireSpreadIni = 7015,
	[OriginalName("HipFireSpreadMax")]
	HipFireSpreadMax = 7016,
	[OriginalName("AdsFireSpeedCor")]
	AdsFireSpeedCor = 7017,
	[OriginalName("AdsFireFirstSpread")]
	AdsFireFirstSpread = 7018,
	[OriginalName("AdsFireSpreadIni")]
	AdsFireSpreadIni = 7019,
	[OriginalName("AdsFireSpreadMax")]
	AdsFireSpreadMax = 7020,
	[OriginalName("AdsFireRecoilHorizontalCor")]
	AdsFireRecoilHorizontalCor = 7021,
	[OriginalName("AdsFireRecoilVerticalCor")]
	AdsFireRecoilVerticalCor = 7022,
	[OriginalName("AdsCameraOffsetCor")]
	AdsCameraOffsetCor = 7023,
	[OriginalName("RecoilVerticalOffset")]
	RecoilVerticalOffset = 7024,
	[OriginalName("RecoilHorizontalOffset")]
	RecoilHorizontalOffset = 7025,
	[OriginalName("CrosshairsSpread")]
	CrosshairsSpread = 7026,
	[OriginalName("CrosshairsShrinkSpeed")]
	CrosshairsShrinkSpeed = 7027,
	[OriginalName("CrosshairsJumpPower")]
	CrosshairsJumpPower = 7028,
	[OriginalName("CrosshairsRecenterSpeed")]
	CrosshairsRecenterSpeed = 7029,
	[OriginalName("CrosshairsSwayBias")]
	CrosshairsSwayBias = 7030,
	[OriginalName("CrosshairsSway")]
	CrosshairsSway = 7031,
	[OriginalName("CrosshairsSwayDuration")]
	CrosshairsSwayDuration = 7032,
	[OriginalName("CrosshairsAdsSpeedCor")]
	CrosshairsAdsSpeedCor = 7033,
	[OriginalName("CrosshairsStyle")]
	CrosshairsStyle = 7034,
	[OriginalName("AmplitudeGain")]
	AmplitudeGain = 7035,
	[OriginalName("GunAttrition")]
	GunAttrition = 7036,
	[OriginalName("AttackRange")]
	AttackRange = 7037,
	[OriginalName("AttackSpeed")]
	AttackSpeed = 7038,
	[OriginalName("MeleeSpeedCor")]
	MeleeSpeedCor = 7039,
	[OriginalName("MeleeUnitHeatConsume")]
	MeleeUnitHeatConsume = 7040,
	[OriginalName("BulletSpeedBoostRatio")]
	BulletSpeedBoostRatio = 7041,
	[OriginalName("MagazineSizeBoostRatio")]
	MagazineSizeBoostRatio = 7042,
	[OriginalName("ReloadTimeBoostRatio")]
	ReloadTimeBoostRatio = 7043,
	[OriginalName("GunRaisingTimeBoostRatio")]
	GunRaisingTimeBoostRatio = 7044,
	[OriginalName("FireRateBoostRatio")]
	FireRateBoostRatio = 7045,
	[OriginalName("FireRangeBoostRatio")]
	FireRangeBoostRatio = 7046,
	[OriginalName("FireFallRangeBoostRatio")]
	FireFallRangeBoostRatio = 7047,
	[OriginalName("AimSpeedBoostRatio")]
	AimSpeedBoostRatio = 7048,
	[OriginalName("HipFireFirstSpreadBoostRatio")]
	HipFireFirstSpreadBoostRatio = 7049,
	[OriginalName("HipFireSpreadIniBoostRatio")]
	HipFireSpreadIniBoostRatio = 7050,
	[OriginalName("HipFireSpreadMaxBoostRatio")]
	HipFireSpreadMaxBoostRatio = 7051,
	[OriginalName("AdsFireFirstSpreadBoostRatio")]
	AdsFireFirstSpreadBoostRatio = 7052,
	[OriginalName("AdsFireSpreadIniBoostRatio")]
	AdsFireSpreadIniBoostRatio = 7053,
	[OriginalName("AdsFireSpreadMaxBoostRatio")]
	AdsFireSpreadMaxBoostRatio = 7054,
	[OriginalName("AdsCameraOffsetCorBoostRatio")]
	AdsCameraOffsetCorBoostRatio = 7055,
	[OriginalName("RecoilVerticalOffsetBoostRatio")]
	RecoilVerticalOffsetBoostRatio = 7056,
	[OriginalName("RecoilHorizontalOffsetBoostRatio")]
	RecoilHorizontalOffsetBoostRatio = 7057,
	[OriginalName("CrosshairsAdsSpeedCorBoostRatio")]
	CrosshairsAdsSpeedCorBoostRatio = 7058,
	[OriginalName("AmplitudeGainBoostRatio")]
	AmplitudeGainBoostRatio = 7059,
	[OriginalName("GunAttritionBoostRatio")]
	GunAttritionBoostRatio = 7060,
	[OriginalName("AttackSpeedBoostRatio")]
	AttackSpeedBoostRatio = 7061,
	[OriginalName("ShootSoundIntensity")]
	ShootSoundIntensity = 7062,
	[OriginalName("AdsCameraZoom")]
	AdsCameraZoom = 7063,
	[OriginalName("Unheal")]
	Unheal = 8001,
	[OriginalName("Exposed")]
	Exposed = 8002,
	[OriginalName("AttackForbidden")]
	AttackForbidden = 8003,
	[OriginalName("MoveForbidden")]
	MoveForbidden = 8004,
	[OriginalName("Blind")]
	Blind = 8005,
	[OriginalName("Stun")]
	Stun = 8006,
	[OriginalName("ImmuneDamage")]
	ImmuneDamage = 8007,
	[OriginalName("UnTarget")]
	UnTarget = 8008,
	[OriginalName("UnCollide")]
	UnCollide = 8009,
	[OriginalName("NoHpUi")]
	NoHpUi = 8010,
	[OriginalName("NoModel")]
	NoModel = 8011,
	[OriginalName("NoHint")]
	NoHint = 8012,
	[OriginalName("Blur")]
	Blur = 8013,
	[OriginalName("PiercedBullet")]
	PiercedBullet = 8014,
	[OriginalName("VoicePrint")]
	VoicePrint = 8015,
	[OriginalName("AutoReload")]
	AutoReload = 8016,
	[OriginalName("NoRollGenerate")]
	NoRollGenerate = 8017,
	[OriginalName("ImmuneWeaponDamage")]
	ImmuneWeaponDamage = 8018,
	[OriginalName("ImmuneSkillDamage")]
	ImmuneSkillDamage = 8019,
	[OriginalName("BePierced")]
	BePierced = 8020,
	[OriginalName("OpticalCamouflage")]
	OpticalCamouflage = 8021,
	[OriginalName("NoEnergyCost")]
	NoEnergyCost = 8022,
	[OriginalName("ImmuneElementProgress")]
	ImmuneElementProgress = 8023,
	[OriginalName("NoHitEffect")]
	NoHitEffect = 8024,
	[OriginalName("ActionStop")]
	ActionStop = 8025,
	[OriginalName("LightingChain")]
	LightingChain = 8026,
	[OriginalName("UnGenerateAggro")]
	UnGenerateAggro = 8027,
	[OriginalName("DisableXray")]
	DisableXray = 8028
}
