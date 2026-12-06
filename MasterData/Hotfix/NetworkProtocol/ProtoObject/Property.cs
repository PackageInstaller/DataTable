using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class Property : IMessage<Property>, IMessage, IEquatable<Property>, IDeepCloneable<Property>, IBufferMessage
{
	private static readonly MessageParser<Property> _parser = new MessageParser<Property>(() => new Property());

	private UnknownFieldSet _unknownFields;

	public const int PowFieldNumber = 1;

	private int pow_;

	public const int MaxHpFieldNumber = 2;

	private int maxHp_;

	public const int MaxShieldHpFieldNumber = 3;

	private int maxShieldHp_;

	public const int ShieldArmorFieldNumber = 4;

	private int shieldArmor_;

	public const int MaxApFieldNumber = 6;

	private int maxAp_;

	public const int SuppressValueFieldNumber = 7;

	private int suppressValue_;

	public const int MaxWillValueFieldNumber = 8;

	private int maxWillValue_;

	public const int CritFieldNumber = 9;

	private int crit_;

	public const int CritMultFieldNumber = 10;

	private int critMult_;

	public const int HitFieldNumber = 11;

	private int hit_;

	public const int DodgeFieldNumber = 12;

	private int dodge_;

	public const int ScratchFieldNumber = 15;

	private int scratch_;

	public const int ScratchReductionFieldNumber = 16;

	private int scratchReduction_;

	public const int HitDamageFieldNumber = 17;

	private int hitDamage_;

	public const int BehitDamageFieldNumber = 18;

	private int behitDamage_;

	public const int ReleaseHealFieldNumber = 19;

	private int releaseHeal_;

	public const int AcceptHealFieldNumber = 20;

	private int acceptHeal_;

	public const int LifeStealFieldNumber = 21;

	private int lifeSteal_;

	public const int PotentialGainFieldNumber = 22;

	private int potentialGain_;

	public const int PotentialCostFieldNumber = 23;

	private int potentialCost_;

	public const int WeightFieldNumber = 24;

	private int weight_;

	public const int SuppressDamageFieldNumber = 25;

	private int suppressDamage_;

	public const int BeSuppressedDamageFieldNumber = 26;

	private int beSuppressedDamage_;

	public const int ReleaseWillHealFieldNumber = 27;

	private int releaseWillHeal_;

	public const int AcceptWillHealFieldNumber = 28;

	private int acceptWillHeal_;

	public const int PowPercentFieldNumber = 29;

	private int powPercent_;

	public const int MaxHpPercentFieldNumber = 30;

	private int maxHpPercent_;

	public const int MaxWillValuePercentFieldNumber = 31;

	private int maxWillValuePercent_;

	public const int SuppressValuePercentFieldNumber = 32;

	private int suppressValuePercent_;

	public const int ShieldArmorPercentFieldNumber = 33;

	private int shieldArmorPercent_;

	public const int MaxShieldHpPercentFieldNumber = 34;

	private int maxShieldHpPercent_;

	public const int SuppressDefendFieldNumber = 35;

	private int suppressDefend_;

	public const int ElementAddFireFieldNumber = 36;

	private int elementAddFire_;

	public const int ElementAddElectricFieldNumber = 37;

	private int elementAddElectric_;

	public const int ElementAddIceFieldNumber = 38;

	private int elementAddIce_;

	public const int ElementAddPoisonFieldNumber = 39;

	private int elementAddPoison_;

	public const int ElementAddPhysicsFieldNumber = 40;

	private int elementAddPhysics_;

	public const int ElementAddSoilFieldNumber = 41;

	private int elementAddSoil_;

	public const int ElementAddGrassFieldNumber = 42;

	private int elementAddGrass_;

	public const int ElementAddWaterFieldNumber = 43;

	private int elementAddWater_;

	public const int ElementAgainstFireFieldNumber = 44;

	private int elementAgainstFire_;

	public const int ElementAgainstElectricFieldNumber = 45;

	private int elementAgainstElectric_;

	public const int ElementAgainstIceFieldNumber = 46;

	private int elementAgainstIce_;

	public const int ElementAgainstPoisonFieldNumber = 47;

	private int elementAgainstPoison_;

	public const int ElementAgainstPhysicsFieldNumber = 48;

	private int elementAgainstPhysics_;

	public const int ElementAgainstSoilFieldNumber = 49;

	private int elementAgainstSoil_;

	public const int ElementAgainstGrassFieldNumber = 50;

	private int elementAgainstGrass_;

	public const int ElementAgainstWaterFieldNumber = 51;

	private int elementAgainstWater_;

	public const int RoundPotentialFieldNumber = 53;

	private int roundPotential_;

	public const int DarkzoneLevelFieldNumber = 54;

	private int darkzoneLevel_;

	public const int StartPotentialFieldNumber = 55;

	private int startPotential_;

	public const int MaxPotentialFieldNumber = 56;

	private int maxPotential_;

	public const int BeginDamagepercentFieldNumber = 57;

	private int beginDamagepercent_;

	public const int OutroundDamFieldNumber = 58;

	private int outroundDam_;

	public const int PotentialDamFieldNumber = 59;

	private int potentialDam_;

	public const int AoeDamFieldNumber = 60;

	private int aoeDam_;

	public const int SingleDamFieldNumber = 61;

	private int singleDam_;

	public const int CdDamFieldNumber = 62;

	private int cdDam_;

	public const int PotentialBehitDamFieldNumber = 63;

	private int potentialBehitDam_;

	public const int AoeBehitDamFieldNumber = 64;

	private int aoeBehitDam_;

	public const int SingleBehitDamFieldNumber = 65;

	private int singleBehitDam_;

	public const int CdBehitDamFieldNumber = 66;

	private int cdBehitDam_;

	public const int HealReverseFieldNumber = 67;

	private int healReverse_;

	public const int OutroundBehitDamFieldNumber = 68;

	private int outroundBehitDam_;

	public const int SuppressDamAddrateFieldNumber = 69;

	private int suppressDamAddrate_;

	public const int SuppressDamTimesFieldNumber = 70;

	private int suppressDamTimes_;

	public const int SuppressResistFieldNumber = 71;

	private int suppressResist_;

	public const int SuppressResistRateFieldNumber = 72;

	private int suppressResistRate_;

	public const int SuppressResistIgnoreFieldNumber = 73;

	private int suppressResistIgnore_;

	public const int CoverResistRateFieldNumber = 74;

	private int coverResistRate_;

	public const int CoverResistIgnoreFieldNumber = 75;

	private int coverResistIgnore_;

	public const int CritResistFieldNumber = 76;

	private int critResist_;

	public const int FixedEffectBaseFieldNumber = 77;

	private int fixedEffectBase_;

	public const int FixedDamAddFieldNumber = 78;

	private int fixedDamAdd_;

	public const int FixedDamResistFieldNumber = 79;

	private int fixedDamResist_;

	public const int AssistAtknumFieldNumber = 80;

	private int assistAtknum_;

	public const int CounterAtknumFieldNumber = 81;

	private int counterAtknum_;

	public const int ShieldEffectRateFieldNumber = 82;

	private int shieldEffectRate_;

	public const int MinHpFieldNumber = 83;

	private int minHp_;

	public const int MinWillValueFieldNumber = 84;

	private int minWillValue_;

	public const int FinalBehitDamageFieldNumber = 85;

	private int finalBehitDamage_;

	public const int ShieldPenetrationRateFieldNumber = 86;

	private int shieldPenetrationRate_;

	public const int DevelopPropertyMasteryFireFieldNumber = 87;

	private int developPropertyMasteryFire_;

	public const int DevelopPropertyMasteryElectricFieldNumber = 88;

	private int developPropertyMasteryElectric_;

	public const int DevelopPropertyMasteryIceFieldNumber = 89;

	private int developPropertyMasteryIce_;

	public const int DevelopPropertyMasteryPoisonFieldNumber = 90;

	private int developPropertyMasteryPoison_;

	public const int DevelopPropertyMasteryWaterFieldNumber = 91;

	private int developPropertyMasteryWater_;

	public const int DevelopPropertySuppressionFireFieldNumber = 92;

	private int developPropertySuppressionFire_;

	public const int DevelopPropertySuppressionElectricFieldNumber = 93;

	private int developPropertySuppressionElectric_;

	public const int DevelopPropertySuppressionIceFieldNumber = 94;

	private int developPropertySuppressionIce_;

	public const int DevelopPropertySuppressionPoisonFieldNumber = 95;

	private int developPropertySuppressionPoison_;

	public const int DevelopPropertySuppressionWaterFieldNumber = 96;

	private int developPropertySuppressionWater_;

	public const int DevelopPropertyReleaseWillHealPercentFieldNumber = 97;

	private int developPropertyReleaseWillHealPercent_;

	public const int DevelopPropertyAcceptWillHealPercentFieldNumber = 98;

	private int developPropertyAcceptWillHealPercent_;

	public const int GuardPowFieldNumber = 201;

	private int guardPow_;

	public const int GuardPow1FieldNumber = 202;

	private int guardPow1_;

	public const int ScoutPowFieldNumber = 203;

	private int scoutPow_;

	public const int ScoutPow1FieldNumber = 204;

	private int scoutPow1_;

	public const int AssistPowFieldNumber = 205;

	private int assistPow_;

	public const int AssistPow1FieldNumber = 206;

	private int assistPow1_;

	public const int SuppressPowFieldNumber = 207;

	private int suppressPow_;

	public const int SuppressPow1FieldNumber = 208;

	private int suppressPow1_;

	public const int GuardMaxHpFieldNumber = 209;

	private int guardMaxHp_;

	public const int GuardMaxHp1FieldNumber = 210;

	private int guardMaxHp1_;

	public const int ScoutMaxHpFieldNumber = 211;

	private int scoutMaxHp_;

	public const int ScoutMaxHp1FieldNumber = 212;

	private int scoutMaxHp1_;

	public const int AssistMaxHpFieldNumber = 213;

	private int assistMaxHp_;

	public const int AssistMaxHp1FieldNumber = 214;

	private int assistMaxHp1_;

	public const int SuppressMaxHpFieldNumber = 215;

	private int suppressMaxHp_;

	public const int SuppressMaxHp1FieldNumber = 216;

	private int suppressMaxHp1_;

	public const int GuardShieldArmorFieldNumber = 217;

	private int guardShieldArmor_;

	public const int GuardShieldArmor1FieldNumber = 218;

	private int guardShieldArmor1_;

	public const int ScoutShieldArmorFieldNumber = 219;

	private int scoutShieldArmor_;

	public const int ScoutShieldArmor1FieldNumber = 220;

	private int scoutShieldArmor1_;

	public const int AssistShieldArmorFieldNumber = 221;

	private int assistShieldArmor_;

	public const int AssistShieldArmor1FieldNumber = 222;

	private int assistShieldArmor1_;

	public const int SuppressShieldArmorFieldNumber = 223;

	private int suppressShieldArmor_;

	public const int SuppressShieldArmor1FieldNumber = 224;

	private int suppressShieldArmor1_;

	public const int AllAddPowFieldNumber = 225;

	private int allAddPow_;

	public const int AllAddMaxHpFieldNumber = 226;

	private int allAddMaxHp_;

	public const int AllAddShieldArmorFieldNumber = 227;

	private int allAddShieldArmor_;

	public const int MasteryAllElementFieldNumber = 301;

	private int masteryAllElement_;

	public const int SuppressionAllElementFieldNumber = 302;

	private int suppressionAllElement_;

	public const int ElementAddAllFieldNumber = 313;

	private int elementAddAll_;

	public const int MaxSpecialEnergyFieldNumber = 314;

	private int maxSpecialEnergy_;

	public const int SpecialEnergyRecoverFieldNumber = 315;

	private int specialEnergyRecover_;

	public const int CurrFieldNumber = 100;

	private HDDMDFIBCDE curr_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<Property> Parser => _parser;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GunReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int Pow
	{
		get
		{
			return pow_;
		}
		set
		{
			pow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxHp
	{
		get
		{
			return maxHp_;
		}
		set
		{
			maxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxShieldHp
	{
		get
		{
			return maxShieldHp_;
		}
		set
		{
			maxShieldHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldArmor
	{
		get
		{
			return shieldArmor_;
		}
		set
		{
			shieldArmor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxAp
	{
		get
		{
			return maxAp_;
		}
		set
		{
			maxAp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressValue
	{
		get
		{
			return suppressValue_;
		}
		set
		{
			suppressValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxWillValue
	{
		get
		{
			return maxWillValue_;
		}
		set
		{
			maxWillValue_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int Crit
	{
		get
		{
			return crit_;
		}
		set
		{
			crit_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CritMult
	{
		get
		{
			return critMult_;
		}
		set
		{
			critMult_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int Hit
	{
		get
		{
			return hit_;
		}
		set
		{
			hit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Dodge
	{
		get
		{
			return dodge_;
		}
		set
		{
			dodge_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Scratch
	{
		get
		{
			return scratch_;
		}
		set
		{
			scratch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScratchReduction
	{
		get
		{
			return scratchReduction_;
		}
		set
		{
			scratchReduction_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HitDamage
	{
		get
		{
			return hitDamage_;
		}
		set
		{
			hitDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BehitDamage
	{
		get
		{
			return behitDamage_;
		}
		set
		{
			behitDamage_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ReleaseHeal
	{
		get
		{
			return releaseHeal_;
		}
		set
		{
			releaseHeal_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AcceptHeal
	{
		get
		{
			return acceptHeal_;
		}
		set
		{
			acceptHeal_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LifeSteal
	{
		get
		{
			return lifeSteal_;
		}
		set
		{
			lifeSteal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PotentialGain
	{
		get
		{
			return potentialGain_;
		}
		set
		{
			potentialGain_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PotentialCost
	{
		get
		{
			return potentialCost_;
		}
		set
		{
			potentialCost_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return weight_;
		}
		set
		{
			weight_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SuppressDamage
	{
		get
		{
			return suppressDamage_;
		}
		set
		{
			suppressDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeSuppressedDamage
	{
		get
		{
			return beSuppressedDamage_;
		}
		set
		{
			beSuppressedDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReleaseWillHeal
	{
		get
		{
			return releaseWillHeal_;
		}
		set
		{
			releaseWillHeal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AcceptWillHeal
	{
		get
		{
			return acceptWillHeal_;
		}
		set
		{
			acceptWillHeal_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PowPercent
	{
		get
		{
			return powPercent_;
		}
		set
		{
			powPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxHpPercent
	{
		get
		{
			return maxHpPercent_;
		}
		set
		{
			maxHpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxWillValuePercent
	{
		get
		{
			return maxWillValuePercent_;
		}
		set
		{
			maxWillValuePercent_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SuppressValuePercent
	{
		get
		{
			return suppressValuePercent_;
		}
		set
		{
			suppressValuePercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldArmorPercent
	{
		get
		{
			return shieldArmorPercent_;
		}
		set
		{
			shieldArmorPercent_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MaxShieldHpPercent
	{
		get
		{
			return maxShieldHpPercent_;
		}
		set
		{
			maxShieldHpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressDefend
	{
		get
		{
			return suppressDefend_;
		}
		set
		{
			suppressDefend_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddFire
	{
		get
		{
			return elementAddFire_;
		}
		set
		{
			elementAddFire_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddElectric
	{
		get
		{
			return elementAddElectric_;
		}
		set
		{
			elementAddElectric_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddIce
	{
		get
		{
			return elementAddIce_;
		}
		set
		{
			elementAddIce_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddPoison
	{
		get
		{
			return elementAddPoison_;
		}
		set
		{
			elementAddPoison_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddPhysics
	{
		get
		{
			return elementAddPhysics_;
		}
		set
		{
			elementAddPhysics_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementAddSoil
	{
		get
		{
			return elementAddSoil_;
		}
		set
		{
			elementAddSoil_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementAddGrass
	{
		get
		{
			return elementAddGrass_;
		}
		set
		{
			elementAddGrass_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddWater
	{
		get
		{
			return elementAddWater_;
		}
		set
		{
			elementAddWater_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAgainstFire
	{
		get
		{
			return elementAgainstFire_;
		}
		set
		{
			elementAgainstFire_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAgainstElectric
	{
		get
		{
			return elementAgainstElectric_;
		}
		set
		{
			elementAgainstElectric_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAgainstIce
	{
		get
		{
			return elementAgainstIce_;
		}
		set
		{
			elementAgainstIce_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAgainstPoison
	{
		get
		{
			return elementAgainstPoison_;
		}
		set
		{
			elementAgainstPoison_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementAgainstPhysics
	{
		get
		{
			return elementAgainstPhysics_;
		}
		set
		{
			elementAgainstPhysics_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAgainstSoil
	{
		get
		{
			return elementAgainstSoil_;
		}
		set
		{
			elementAgainstSoil_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAgainstGrass
	{
		get
		{
			return elementAgainstGrass_;
		}
		set
		{
			elementAgainstGrass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementAgainstWater
	{
		get
		{
			return elementAgainstWater_;
		}
		set
		{
			elementAgainstWater_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundPotential
	{
		get
		{
			return roundPotential_;
		}
		set
		{
			roundPotential_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DarkzoneLevel
	{
		get
		{
			return darkzoneLevel_;
		}
		set
		{
			darkzoneLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartPotential
	{
		get
		{
			return startPotential_;
		}
		set
		{
			startPotential_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MaxPotential
	{
		get
		{
			return maxPotential_;
		}
		set
		{
			maxPotential_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeginDamagepercent
	{
		get
		{
			return beginDamagepercent_;
		}
		set
		{
			beginDamagepercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutroundDam
	{
		get
		{
			return outroundDam_;
		}
		set
		{
			outroundDam_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PotentialDam
	{
		get
		{
			return potentialDam_;
		}
		set
		{
			potentialDam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AoeDam
	{
		get
		{
			return aoeDam_;
		}
		set
		{
			aoeDam_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SingleDam
	{
		get
		{
			return singleDam_;
		}
		set
		{
			singleDam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CdDam
	{
		get
		{
			return cdDam_;
		}
		set
		{
			cdDam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PotentialBehitDam
	{
		get
		{
			return potentialBehitDam_;
		}
		set
		{
			potentialBehitDam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AoeBehitDam
	{
		get
		{
			return aoeBehitDam_;
		}
		set
		{
			aoeBehitDam_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SingleBehitDam
	{
		get
		{
			return singleBehitDam_;
		}
		set
		{
			singleBehitDam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CdBehitDam
	{
		get
		{
			return cdBehitDam_;
		}
		set
		{
			cdBehitDam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HealReverse
	{
		get
		{
			return healReverse_;
		}
		set
		{
			healReverse_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OutroundBehitDam
	{
		get
		{
			return outroundBehitDam_;
		}
		set
		{
			outroundBehitDam_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SuppressDamAddrate
	{
		get
		{
			return suppressDamAddrate_;
		}
		set
		{
			suppressDamAddrate_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SuppressDamTimes
	{
		get
		{
			return suppressDamTimes_;
		}
		set
		{
			suppressDamTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressResist
	{
		get
		{
			return suppressResist_;
		}
		set
		{
			suppressResist_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressResistRate
	{
		get
		{
			return suppressResistRate_;
		}
		set
		{
			suppressResistRate_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SuppressResistIgnore
	{
		get
		{
			return suppressResistIgnore_;
		}
		set
		{
			suppressResistIgnore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CoverResistRate
	{
		get
		{
			return coverResistRate_;
		}
		set
		{
			coverResistRate_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CoverResistIgnore
	{
		get
		{
			return coverResistIgnore_;
		}
		set
		{
			coverResistIgnore_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CritResist
	{
		get
		{
			return critResist_;
		}
		set
		{
			critResist_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FixedEffectBase
	{
		get
		{
			return fixedEffectBase_;
		}
		set
		{
			fixedEffectBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FixedDamAdd
	{
		get
		{
			return fixedDamAdd_;
		}
		set
		{
			fixedDamAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FixedDamResist
	{
		get
		{
			return fixedDamResist_;
		}
		set
		{
			fixedDamResist_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AssistAtknum
	{
		get
		{
			return assistAtknum_;
		}
		set
		{
			assistAtknum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CounterAtknum
	{
		get
		{
			return counterAtknum_;
		}
		set
		{
			counterAtknum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldEffectRate
	{
		get
		{
			return shieldEffectRate_;
		}
		set
		{
			shieldEffectRate_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MinHp
	{
		get
		{
			return minHp_;
		}
		set
		{
			minHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinWillValue
	{
		get
		{
			return minWillValue_;
		}
		set
		{
			minWillValue_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FinalBehitDamage
	{
		get
		{
			return finalBehitDamage_;
		}
		set
		{
			finalBehitDamage_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ShieldPenetrationRate
	{
		get
		{
			return shieldPenetrationRate_;
		}
		set
		{
			shieldPenetrationRate_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DevelopPropertyMasteryFire
	{
		get
		{
			return developPropertyMasteryFire_;
		}
		set
		{
			developPropertyMasteryFire_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevelopPropertyMasteryElectric
	{
		get
		{
			return developPropertyMasteryElectric_;
		}
		set
		{
			developPropertyMasteryElectric_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevelopPropertyMasteryIce
	{
		get
		{
			return developPropertyMasteryIce_;
		}
		set
		{
			developPropertyMasteryIce_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevelopPropertyMasteryPoison
	{
		get
		{
			return developPropertyMasteryPoison_;
		}
		set
		{
			developPropertyMasteryPoison_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DevelopPropertyMasteryWater
	{
		get
		{
			return developPropertyMasteryWater_;
		}
		set
		{
			developPropertyMasteryWater_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevelopPropertySuppressionFire
	{
		get
		{
			return developPropertySuppressionFire_;
		}
		set
		{
			developPropertySuppressionFire_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DevelopPropertySuppressionElectric
	{
		get
		{
			return developPropertySuppressionElectric_;
		}
		set
		{
			developPropertySuppressionElectric_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevelopPropertySuppressionIce
	{
		get
		{
			return developPropertySuppressionIce_;
		}
		set
		{
			developPropertySuppressionIce_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevelopPropertySuppressionPoison
	{
		get
		{
			return developPropertySuppressionPoison_;
		}
		set
		{
			developPropertySuppressionPoison_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DevelopPropertySuppressionWater
	{
		get
		{
			return developPropertySuppressionWater_;
		}
		set
		{
			developPropertySuppressionWater_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DevelopPropertyReleaseWillHealPercent
	{
		get
		{
			return developPropertyReleaseWillHealPercent_;
		}
		set
		{
			developPropertyReleaseWillHealPercent_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int DevelopPropertyAcceptWillHealPercent
	{
		get
		{
			return developPropertyAcceptWillHealPercent_;
		}
		set
		{
			developPropertyAcceptWillHealPercent_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GuardPow
	{
		get
		{
			return guardPow_;
		}
		set
		{
			guardPow_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GuardPow1
	{
		get
		{
			return guardPow1_;
		}
		set
		{
			guardPow1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScoutPow
	{
		get
		{
			return scoutPow_;
		}
		set
		{
			scoutPow_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ScoutPow1
	{
		get
		{
			return scoutPow1_;
		}
		set
		{
			scoutPow1_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AssistPow
	{
		get
		{
			return assistPow_;
		}
		set
		{
			assistPow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AssistPow1
	{
		get
		{
			return assistPow1_;
		}
		set
		{
			assistPow1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressPow
	{
		get
		{
			return suppressPow_;
		}
		set
		{
			suppressPow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressPow1
	{
		get
		{
			return suppressPow1_;
		}
		set
		{
			suppressPow1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GuardMaxHp
	{
		get
		{
			return guardMaxHp_;
		}
		set
		{
			guardMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GuardMaxHp1
	{
		get
		{
			return guardMaxHp1_;
		}
		set
		{
			guardMaxHp1_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ScoutMaxHp
	{
		get
		{
			return scoutMaxHp_;
		}
		set
		{
			scoutMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScoutMaxHp1
	{
		get
		{
			return scoutMaxHp1_;
		}
		set
		{
			scoutMaxHp1_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AssistMaxHp
	{
		get
		{
			return assistMaxHp_;
		}
		set
		{
			assistMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AssistMaxHp1
	{
		get
		{
			return assistMaxHp1_;
		}
		set
		{
			assistMaxHp1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressMaxHp
	{
		get
		{
			return suppressMaxHp_;
		}
		set
		{
			suppressMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressMaxHp1
	{
		get
		{
			return suppressMaxHp1_;
		}
		set
		{
			suppressMaxHp1_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GuardShieldArmor
	{
		get
		{
			return guardShieldArmor_;
		}
		set
		{
			guardShieldArmor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GuardShieldArmor1
	{
		get
		{
			return guardShieldArmor1_;
		}
		set
		{
			guardShieldArmor1_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ScoutShieldArmor
	{
		get
		{
			return scoutShieldArmor_;
		}
		set
		{
			scoutShieldArmor_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ScoutShieldArmor1
	{
		get
		{
			return scoutShieldArmor1_;
		}
		set
		{
			scoutShieldArmor1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AssistShieldArmor
	{
		get
		{
			return assistShieldArmor_;
		}
		set
		{
			assistShieldArmor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AssistShieldArmor1
	{
		get
		{
			return assistShieldArmor1_;
		}
		set
		{
			assistShieldArmor1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressShieldArmor
	{
		get
		{
			return suppressShieldArmor_;
		}
		set
		{
			suppressShieldArmor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressShieldArmor1
	{
		get
		{
			return suppressShieldArmor1_;
		}
		set
		{
			suppressShieldArmor1_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AllAddPow
	{
		get
		{
			return allAddPow_;
		}
		set
		{
			allAddPow_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AllAddMaxHp
	{
		get
		{
			return allAddMaxHp_;
		}
		set
		{
			allAddMaxHp_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AllAddShieldArmor
	{
		get
		{
			return allAddShieldArmor_;
		}
		set
		{
			allAddShieldArmor_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MasteryAllElement
	{
		get
		{
			return masteryAllElement_;
		}
		set
		{
			masteryAllElement_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuppressionAllElement
	{
		get
		{
			return suppressionAllElement_;
		}
		set
		{
			suppressionAllElement_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ElementAddAll
	{
		get
		{
			return elementAddAll_;
		}
		set
		{
			elementAddAll_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MaxSpecialEnergy
	{
		get
		{
			return maxSpecialEnergy_;
		}
		set
		{
			maxSpecialEnergy_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int SpecialEnergyRecover
	{
		get
		{
			return specialEnergyRecover_;
		}
		set
		{
			specialEnergyRecover_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDDMDFIBCDE Curr
	{
		get
		{
			return curr_;
		}
		set
		{
			curr_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Property()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Property(Property other)
		: this()
	{
		pow_ = other.pow_;
		maxHp_ = other.maxHp_;
		maxShieldHp_ = other.maxShieldHp_;
		shieldArmor_ = other.shieldArmor_;
		maxAp_ = other.maxAp_;
		suppressValue_ = other.suppressValue_;
		maxWillValue_ = other.maxWillValue_;
		crit_ = other.crit_;
		critMult_ = other.critMult_;
		hit_ = other.hit_;
		dodge_ = other.dodge_;
		scratch_ = other.scratch_;
		scratchReduction_ = other.scratchReduction_;
		hitDamage_ = other.hitDamage_;
		behitDamage_ = other.behitDamage_;
		releaseHeal_ = other.releaseHeal_;
		acceptHeal_ = other.acceptHeal_;
		lifeSteal_ = other.lifeSteal_;
		potentialGain_ = other.potentialGain_;
		potentialCost_ = other.potentialCost_;
		weight_ = other.weight_;
		suppressDamage_ = other.suppressDamage_;
		beSuppressedDamage_ = other.beSuppressedDamage_;
		releaseWillHeal_ = other.releaseWillHeal_;
		acceptWillHeal_ = other.acceptWillHeal_;
		powPercent_ = other.powPercent_;
		maxHpPercent_ = other.maxHpPercent_;
		maxWillValuePercent_ = other.maxWillValuePercent_;
		suppressValuePercent_ = other.suppressValuePercent_;
		shieldArmorPercent_ = other.shieldArmorPercent_;
		maxShieldHpPercent_ = other.maxShieldHpPercent_;
		suppressDefend_ = other.suppressDefend_;
		elementAddFire_ = other.elementAddFire_;
		elementAddElectric_ = other.elementAddElectric_;
		elementAddIce_ = other.elementAddIce_;
		elementAddPoison_ = other.elementAddPoison_;
		elementAddPhysics_ = other.elementAddPhysics_;
		elementAddSoil_ = other.elementAddSoil_;
		elementAddGrass_ = other.elementAddGrass_;
		elementAddWater_ = other.elementAddWater_;
		elementAgainstFire_ = other.elementAgainstFire_;
		elementAgainstElectric_ = other.elementAgainstElectric_;
		elementAgainstIce_ = other.elementAgainstIce_;
		elementAgainstPoison_ = other.elementAgainstPoison_;
		elementAgainstPhysics_ = other.elementAgainstPhysics_;
		elementAgainstSoil_ = other.elementAgainstSoil_;
		elementAgainstGrass_ = other.elementAgainstGrass_;
		elementAgainstWater_ = other.elementAgainstWater_;
		roundPotential_ = other.roundPotential_;
		darkzoneLevel_ = other.darkzoneLevel_;
		startPotential_ = other.startPotential_;
		maxPotential_ = other.maxPotential_;
		beginDamagepercent_ = other.beginDamagepercent_;
		outroundDam_ = other.outroundDam_;
		potentialDam_ = other.potentialDam_;
		aoeDam_ = other.aoeDam_;
		singleDam_ = other.singleDam_;
		cdDam_ = other.cdDam_;
		potentialBehitDam_ = other.potentialBehitDam_;
		aoeBehitDam_ = other.aoeBehitDam_;
		singleBehitDam_ = other.singleBehitDam_;
		cdBehitDam_ = other.cdBehitDam_;
		healReverse_ = other.healReverse_;
		outroundBehitDam_ = other.outroundBehitDam_;
		suppressDamAddrate_ = other.suppressDamAddrate_;
		suppressDamTimes_ = other.suppressDamTimes_;
		suppressResist_ = other.suppressResist_;
		suppressResistRate_ = other.suppressResistRate_;
		suppressResistIgnore_ = other.suppressResistIgnore_;
		coverResistRate_ = other.coverResistRate_;
		coverResistIgnore_ = other.coverResistIgnore_;
		critResist_ = other.critResist_;
		fixedEffectBase_ = other.fixedEffectBase_;
		fixedDamAdd_ = other.fixedDamAdd_;
		fixedDamResist_ = other.fixedDamResist_;
		assistAtknum_ = other.assistAtknum_;
		counterAtknum_ = other.counterAtknum_;
		shieldEffectRate_ = other.shieldEffectRate_;
		minHp_ = other.minHp_;
		minWillValue_ = other.minWillValue_;
		finalBehitDamage_ = other.finalBehitDamage_;
		shieldPenetrationRate_ = other.shieldPenetrationRate_;
		developPropertyMasteryFire_ = other.developPropertyMasteryFire_;
		developPropertyMasteryElectric_ = other.developPropertyMasteryElectric_;
		developPropertyMasteryIce_ = other.developPropertyMasteryIce_;
		developPropertyMasteryPoison_ = other.developPropertyMasteryPoison_;
		developPropertyMasteryWater_ = other.developPropertyMasteryWater_;
		developPropertySuppressionFire_ = other.developPropertySuppressionFire_;
		developPropertySuppressionElectric_ = other.developPropertySuppressionElectric_;
		developPropertySuppressionIce_ = other.developPropertySuppressionIce_;
		developPropertySuppressionPoison_ = other.developPropertySuppressionPoison_;
		developPropertySuppressionWater_ = other.developPropertySuppressionWater_;
		developPropertyReleaseWillHealPercent_ = other.developPropertyReleaseWillHealPercent_;
		developPropertyAcceptWillHealPercent_ = other.developPropertyAcceptWillHealPercent_;
		guardPow_ = other.guardPow_;
		guardPow1_ = other.guardPow1_;
		scoutPow_ = other.scoutPow_;
		scoutPow1_ = other.scoutPow1_;
		assistPow_ = other.assistPow_;
		assistPow1_ = other.assistPow1_;
		suppressPow_ = other.suppressPow_;
		suppressPow1_ = other.suppressPow1_;
		guardMaxHp_ = other.guardMaxHp_;
		guardMaxHp1_ = other.guardMaxHp1_;
		scoutMaxHp_ = other.scoutMaxHp_;
		scoutMaxHp1_ = other.scoutMaxHp1_;
		assistMaxHp_ = other.assistMaxHp_;
		assistMaxHp1_ = other.assistMaxHp1_;
		suppressMaxHp_ = other.suppressMaxHp_;
		suppressMaxHp1_ = other.suppressMaxHp1_;
		guardShieldArmor_ = other.guardShieldArmor_;
		guardShieldArmor1_ = other.guardShieldArmor1_;
		scoutShieldArmor_ = other.scoutShieldArmor_;
		scoutShieldArmor1_ = other.scoutShieldArmor1_;
		assistShieldArmor_ = other.assistShieldArmor_;
		assistShieldArmor1_ = other.assistShieldArmor1_;
		suppressShieldArmor_ = other.suppressShieldArmor_;
		suppressShieldArmor1_ = other.suppressShieldArmor1_;
		allAddPow_ = other.allAddPow_;
		allAddMaxHp_ = other.allAddMaxHp_;
		allAddShieldArmor_ = other.allAddShieldArmor_;
		masteryAllElement_ = other.masteryAllElement_;
		suppressionAllElement_ = other.suppressionAllElement_;
		elementAddAll_ = other.elementAddAll_;
		maxSpecialEnergy_ = other.maxSpecialEnergy_;
		specialEnergyRecover_ = other.specialEnergyRecover_;
		curr_ = ((other.curr_ != null) ? other.curr_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Property Clone()
	{
		return new Property(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Property);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Property other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Pow != other.Pow)
		{
			return false;
		}
		if (MaxHp != other.MaxHp)
		{
			return false;
		}
		if (MaxShieldHp != other.MaxShieldHp)
		{
			return false;
		}
		if (ShieldArmor != other.ShieldArmor)
		{
			return false;
		}
		if (MaxAp != other.MaxAp)
		{
			return false;
		}
		if (SuppressValue != other.SuppressValue)
		{
			return false;
		}
		if (MaxWillValue != other.MaxWillValue)
		{
			return false;
		}
		if (Crit != other.Crit)
		{
			return false;
		}
		if (CritMult != other.CritMult)
		{
			return false;
		}
		if (Hit != other.Hit)
		{
			return false;
		}
		if (Dodge != other.Dodge)
		{
			return false;
		}
		if (Scratch != other.Scratch)
		{
			return false;
		}
		if (ScratchReduction != other.ScratchReduction)
		{
			return false;
		}
		if (HitDamage != other.HitDamage)
		{
			return false;
		}
		if (BehitDamage != other.BehitDamage)
		{
			return false;
		}
		if (ReleaseHeal != other.ReleaseHeal)
		{
			return false;
		}
		if (AcceptHeal != other.AcceptHeal)
		{
			return false;
		}
		if (LifeSteal != other.LifeSteal)
		{
			return false;
		}
		if (PotentialGain != other.PotentialGain)
		{
			return false;
		}
		if (PotentialCost != other.PotentialCost)
		{
			return false;
		}
		if (Weight != other.Weight)
		{
			return false;
		}
		if (SuppressDamage != other.SuppressDamage)
		{
			return false;
		}
		if (BeSuppressedDamage != other.BeSuppressedDamage)
		{
			return false;
		}
		if (ReleaseWillHeal != other.ReleaseWillHeal)
		{
			return false;
		}
		if (AcceptWillHeal != other.AcceptWillHeal)
		{
			return false;
		}
		if (PowPercent != other.PowPercent)
		{
			return false;
		}
		if (MaxHpPercent != other.MaxHpPercent)
		{
			return false;
		}
		if (MaxWillValuePercent != other.MaxWillValuePercent)
		{
			return false;
		}
		if (SuppressValuePercent != other.SuppressValuePercent)
		{
			return false;
		}
		if (ShieldArmorPercent != other.ShieldArmorPercent)
		{
			return false;
		}
		if (MaxShieldHpPercent != other.MaxShieldHpPercent)
		{
			return false;
		}
		if (SuppressDefend != other.SuppressDefend)
		{
			return false;
		}
		if (ElementAddFire != other.ElementAddFire)
		{
			return false;
		}
		if (ElementAddElectric != other.ElementAddElectric)
		{
			return false;
		}
		if (ElementAddIce != other.ElementAddIce)
		{
			return false;
		}
		if (ElementAddPoison != other.ElementAddPoison)
		{
			return false;
		}
		if (ElementAddPhysics != other.ElementAddPhysics)
		{
			return false;
		}
		if (ElementAddSoil != other.ElementAddSoil)
		{
			return false;
		}
		if (ElementAddGrass != other.ElementAddGrass)
		{
			return false;
		}
		if (ElementAddWater != other.ElementAddWater)
		{
			return false;
		}
		if (ElementAgainstFire != other.ElementAgainstFire)
		{
			return false;
		}
		if (ElementAgainstElectric != other.ElementAgainstElectric)
		{
			return false;
		}
		if (ElementAgainstIce != other.ElementAgainstIce)
		{
			return false;
		}
		if (ElementAgainstPoison != other.ElementAgainstPoison)
		{
			return false;
		}
		if (ElementAgainstPhysics != other.ElementAgainstPhysics)
		{
			return false;
		}
		if (ElementAgainstSoil != other.ElementAgainstSoil)
		{
			return false;
		}
		if (ElementAgainstGrass != other.ElementAgainstGrass)
		{
			return false;
		}
		if (ElementAgainstWater != other.ElementAgainstWater)
		{
			return false;
		}
		if (RoundPotential != other.RoundPotential)
		{
			return false;
		}
		if (DarkzoneLevel != other.DarkzoneLevel)
		{
			return false;
		}
		if (StartPotential != other.StartPotential)
		{
			return false;
		}
		if (MaxPotential != other.MaxPotential)
		{
			return false;
		}
		if (BeginDamagepercent != other.BeginDamagepercent)
		{
			return false;
		}
		if (OutroundDam != other.OutroundDam)
		{
			return false;
		}
		if (PotentialDam != other.PotentialDam)
		{
			return false;
		}
		if (AoeDam != other.AoeDam)
		{
			return false;
		}
		if (SingleDam != other.SingleDam)
		{
			return false;
		}
		if (CdDam != other.CdDam)
		{
			return false;
		}
		if (PotentialBehitDam != other.PotentialBehitDam)
		{
			return false;
		}
		if (AoeBehitDam != other.AoeBehitDam)
		{
			return false;
		}
		if (SingleBehitDam != other.SingleBehitDam)
		{
			return false;
		}
		if (CdBehitDam != other.CdBehitDam)
		{
			return false;
		}
		if (HealReverse != other.HealReverse)
		{
			return false;
		}
		if (OutroundBehitDam != other.OutroundBehitDam)
		{
			return false;
		}
		if (SuppressDamAddrate != other.SuppressDamAddrate)
		{
			return false;
		}
		if (SuppressDamTimes != other.SuppressDamTimes)
		{
			return false;
		}
		if (SuppressResist != other.SuppressResist)
		{
			return false;
		}
		if (SuppressResistRate != other.SuppressResistRate)
		{
			return false;
		}
		if (SuppressResistIgnore != other.SuppressResistIgnore)
		{
			return false;
		}
		if (CoverResistRate != other.CoverResistRate)
		{
			return false;
		}
		if (CoverResistIgnore != other.CoverResistIgnore)
		{
			return false;
		}
		if (CritResist != other.CritResist)
		{
			return false;
		}
		if (FixedEffectBase != other.FixedEffectBase)
		{
			return false;
		}
		if (FixedDamAdd != other.FixedDamAdd)
		{
			return false;
		}
		if (FixedDamResist != other.FixedDamResist)
		{
			return false;
		}
		if (AssistAtknum != other.AssistAtknum)
		{
			return false;
		}
		if (CounterAtknum != other.CounterAtknum)
		{
			return false;
		}
		if (ShieldEffectRate != other.ShieldEffectRate)
		{
			return false;
		}
		if (MinHp != other.MinHp)
		{
			return false;
		}
		if (MinWillValue != other.MinWillValue)
		{
			return false;
		}
		if (FinalBehitDamage != other.FinalBehitDamage)
		{
			return false;
		}
		if (ShieldPenetrationRate != other.ShieldPenetrationRate)
		{
			return false;
		}
		if (DevelopPropertyMasteryFire != other.DevelopPropertyMasteryFire)
		{
			return false;
		}
		if (DevelopPropertyMasteryElectric != other.DevelopPropertyMasteryElectric)
		{
			return false;
		}
		if (DevelopPropertyMasteryIce != other.DevelopPropertyMasteryIce)
		{
			return false;
		}
		if (DevelopPropertyMasteryPoison != other.DevelopPropertyMasteryPoison)
		{
			return false;
		}
		if (DevelopPropertyMasteryWater != other.DevelopPropertyMasteryWater)
		{
			return false;
		}
		if (DevelopPropertySuppressionFire != other.DevelopPropertySuppressionFire)
		{
			return false;
		}
		if (DevelopPropertySuppressionElectric != other.DevelopPropertySuppressionElectric)
		{
			return false;
		}
		if (DevelopPropertySuppressionIce != other.DevelopPropertySuppressionIce)
		{
			return false;
		}
		if (DevelopPropertySuppressionPoison != other.DevelopPropertySuppressionPoison)
		{
			return false;
		}
		if (DevelopPropertySuppressionWater != other.DevelopPropertySuppressionWater)
		{
			return false;
		}
		if (DevelopPropertyReleaseWillHealPercent != other.DevelopPropertyReleaseWillHealPercent)
		{
			return false;
		}
		if (DevelopPropertyAcceptWillHealPercent != other.DevelopPropertyAcceptWillHealPercent)
		{
			return false;
		}
		if (GuardPow != other.GuardPow)
		{
			return false;
		}
		if (GuardPow1 != other.GuardPow1)
		{
			return false;
		}
		if (ScoutPow != other.ScoutPow)
		{
			return false;
		}
		if (ScoutPow1 != other.ScoutPow1)
		{
			return false;
		}
		if (AssistPow != other.AssistPow)
		{
			return false;
		}
		if (AssistPow1 != other.AssistPow1)
		{
			return false;
		}
		if (SuppressPow != other.SuppressPow)
		{
			return false;
		}
		if (SuppressPow1 != other.SuppressPow1)
		{
			return false;
		}
		if (GuardMaxHp != other.GuardMaxHp)
		{
			return false;
		}
		if (GuardMaxHp1 != other.GuardMaxHp1)
		{
			return false;
		}
		if (ScoutMaxHp != other.ScoutMaxHp)
		{
			return false;
		}
		if (ScoutMaxHp1 != other.ScoutMaxHp1)
		{
			return false;
		}
		if (AssistMaxHp != other.AssistMaxHp)
		{
			return false;
		}
		if (AssistMaxHp1 != other.AssistMaxHp1)
		{
			return false;
		}
		if (SuppressMaxHp != other.SuppressMaxHp)
		{
			return false;
		}
		if (SuppressMaxHp1 != other.SuppressMaxHp1)
		{
			return false;
		}
		if (GuardShieldArmor != other.GuardShieldArmor)
		{
			return false;
		}
		if (GuardShieldArmor1 != other.GuardShieldArmor1)
		{
			return false;
		}
		if (ScoutShieldArmor != other.ScoutShieldArmor)
		{
			return false;
		}
		if (ScoutShieldArmor1 != other.ScoutShieldArmor1)
		{
			return false;
		}
		if (AssistShieldArmor != other.AssistShieldArmor)
		{
			return false;
		}
		if (AssistShieldArmor1 != other.AssistShieldArmor1)
		{
			return false;
		}
		if (SuppressShieldArmor != other.SuppressShieldArmor)
		{
			return false;
		}
		if (SuppressShieldArmor1 != other.SuppressShieldArmor1)
		{
			return false;
		}
		if (AllAddPow != other.AllAddPow)
		{
			return false;
		}
		if (AllAddMaxHp != other.AllAddMaxHp)
		{
			return false;
		}
		if (AllAddShieldArmor != other.AllAddShieldArmor)
		{
			return false;
		}
		if (MasteryAllElement != other.MasteryAllElement)
		{
			return false;
		}
		if (SuppressionAllElement != other.SuppressionAllElement)
		{
			return false;
		}
		if (ElementAddAll != other.ElementAddAll)
		{
			return false;
		}
		if (MaxSpecialEnergy != other.MaxSpecialEnergy)
		{
			return false;
		}
		if (SpecialEnergyRecover != other.SpecialEnergyRecover)
		{
			return false;
		}
		if (!object.Equals(Curr, other.Curr))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Pow != 0)
		{
			num ^= Pow.GetHashCode();
		}
		if (MaxHp != 0)
		{
			num ^= MaxHp.GetHashCode();
		}
		if (MaxShieldHp != 0)
		{
			num ^= MaxShieldHp.GetHashCode();
		}
		if (ShieldArmor != 0)
		{
			num ^= ShieldArmor.GetHashCode();
		}
		if (MaxAp != 0)
		{
			num ^= MaxAp.GetHashCode();
		}
		if (SuppressValue != 0)
		{
			num ^= SuppressValue.GetHashCode();
		}
		if (MaxWillValue != 0)
		{
			num ^= MaxWillValue.GetHashCode();
		}
		if (Crit != 0)
		{
			num ^= Crit.GetHashCode();
		}
		if (CritMult != 0)
		{
			num ^= CritMult.GetHashCode();
		}
		if (Hit != 0)
		{
			num ^= Hit.GetHashCode();
		}
		if (Dodge != 0)
		{
			num ^= Dodge.GetHashCode();
		}
		if (Scratch != 0)
		{
			num ^= Scratch.GetHashCode();
		}
		if (ScratchReduction != 0)
		{
			num ^= ScratchReduction.GetHashCode();
		}
		if (HitDamage != 0)
		{
			num ^= HitDamage.GetHashCode();
		}
		if (BehitDamage != 0)
		{
			num ^= BehitDamage.GetHashCode();
		}
		if (ReleaseHeal != 0)
		{
			num ^= ReleaseHeal.GetHashCode();
		}
		if (AcceptHeal != 0)
		{
			num ^= AcceptHeal.GetHashCode();
		}
		if (LifeSteal != 0)
		{
			num ^= LifeSteal.GetHashCode();
		}
		if (PotentialGain != 0)
		{
			num ^= PotentialGain.GetHashCode();
		}
		if (PotentialCost != 0)
		{
			num ^= PotentialCost.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (SuppressDamage != 0)
		{
			num ^= SuppressDamage.GetHashCode();
		}
		if (BeSuppressedDamage != 0)
		{
			num ^= BeSuppressedDamage.GetHashCode();
		}
		if (ReleaseWillHeal != 0)
		{
			num ^= ReleaseWillHeal.GetHashCode();
		}
		if (AcceptWillHeal != 0)
		{
			num ^= AcceptWillHeal.GetHashCode();
		}
		if (PowPercent != 0)
		{
			num ^= PowPercent.GetHashCode();
		}
		if (MaxHpPercent != 0)
		{
			num ^= MaxHpPercent.GetHashCode();
		}
		if (MaxWillValuePercent != 0)
		{
			num ^= MaxWillValuePercent.GetHashCode();
		}
		if (SuppressValuePercent != 0)
		{
			num ^= SuppressValuePercent.GetHashCode();
		}
		if (ShieldArmorPercent != 0)
		{
			num ^= ShieldArmorPercent.GetHashCode();
		}
		if (MaxShieldHpPercent != 0)
		{
			num ^= MaxShieldHpPercent.GetHashCode();
		}
		if (SuppressDefend != 0)
		{
			num ^= SuppressDefend.GetHashCode();
		}
		if (ElementAddFire != 0)
		{
			num ^= ElementAddFire.GetHashCode();
		}
		if (ElementAddElectric != 0)
		{
			num ^= ElementAddElectric.GetHashCode();
		}
		if (ElementAddIce != 0)
		{
			num ^= ElementAddIce.GetHashCode();
		}
		if (ElementAddPoison != 0)
		{
			num ^= ElementAddPoison.GetHashCode();
		}
		if (ElementAddPhysics != 0)
		{
			num ^= ElementAddPhysics.GetHashCode();
		}
		if (ElementAddSoil != 0)
		{
			num ^= ElementAddSoil.GetHashCode();
		}
		if (ElementAddGrass != 0)
		{
			num ^= ElementAddGrass.GetHashCode();
		}
		if (ElementAddWater != 0)
		{
			num ^= ElementAddWater.GetHashCode();
		}
		if (ElementAgainstFire != 0)
		{
			num ^= ElementAgainstFire.GetHashCode();
		}
		if (ElementAgainstElectric != 0)
		{
			num ^= ElementAgainstElectric.GetHashCode();
		}
		if (ElementAgainstIce != 0)
		{
			num ^= ElementAgainstIce.GetHashCode();
		}
		if (ElementAgainstPoison != 0)
		{
			num ^= ElementAgainstPoison.GetHashCode();
		}
		if (ElementAgainstPhysics != 0)
		{
			num ^= ElementAgainstPhysics.GetHashCode();
		}
		if (ElementAgainstSoil != 0)
		{
			num ^= ElementAgainstSoil.GetHashCode();
		}
		if (ElementAgainstGrass != 0)
		{
			num ^= ElementAgainstGrass.GetHashCode();
		}
		if (ElementAgainstWater != 0)
		{
			num ^= ElementAgainstWater.GetHashCode();
		}
		if (RoundPotential != 0)
		{
			num ^= RoundPotential.GetHashCode();
		}
		if (DarkzoneLevel != 0)
		{
			num ^= DarkzoneLevel.GetHashCode();
		}
		if (StartPotential != 0)
		{
			num ^= StartPotential.GetHashCode();
		}
		if (MaxPotential != 0)
		{
			num ^= MaxPotential.GetHashCode();
		}
		if (BeginDamagepercent != 0)
		{
			num ^= BeginDamagepercent.GetHashCode();
		}
		if (OutroundDam != 0)
		{
			num ^= OutroundDam.GetHashCode();
		}
		if (PotentialDam != 0)
		{
			num ^= PotentialDam.GetHashCode();
		}
		if (AoeDam != 0)
		{
			num ^= AoeDam.GetHashCode();
		}
		if (SingleDam != 0)
		{
			num ^= SingleDam.GetHashCode();
		}
		if (CdDam != 0)
		{
			num ^= CdDam.GetHashCode();
		}
		if (PotentialBehitDam != 0)
		{
			num ^= PotentialBehitDam.GetHashCode();
		}
		if (AoeBehitDam != 0)
		{
			num ^= AoeBehitDam.GetHashCode();
		}
		if (SingleBehitDam != 0)
		{
			num ^= SingleBehitDam.GetHashCode();
		}
		if (CdBehitDam != 0)
		{
			num ^= CdBehitDam.GetHashCode();
		}
		if (HealReverse != 0)
		{
			num ^= HealReverse.GetHashCode();
		}
		if (OutroundBehitDam != 0)
		{
			num ^= OutroundBehitDam.GetHashCode();
		}
		if (SuppressDamAddrate != 0)
		{
			num ^= SuppressDamAddrate.GetHashCode();
		}
		if (SuppressDamTimes != 0)
		{
			num ^= SuppressDamTimes.GetHashCode();
		}
		if (SuppressResist != 0)
		{
			num ^= SuppressResist.GetHashCode();
		}
		if (SuppressResistRate != 0)
		{
			num ^= SuppressResistRate.GetHashCode();
		}
		if (SuppressResistIgnore != 0)
		{
			num ^= SuppressResistIgnore.GetHashCode();
		}
		if (CoverResistRate != 0)
		{
			num ^= CoverResistRate.GetHashCode();
		}
		if (CoverResistIgnore != 0)
		{
			num ^= CoverResistIgnore.GetHashCode();
		}
		if (CritResist != 0)
		{
			num ^= CritResist.GetHashCode();
		}
		if (FixedEffectBase != 0)
		{
			num ^= FixedEffectBase.GetHashCode();
		}
		if (FixedDamAdd != 0)
		{
			num ^= FixedDamAdd.GetHashCode();
		}
		if (FixedDamResist != 0)
		{
			num ^= FixedDamResist.GetHashCode();
		}
		if (AssistAtknum != 0)
		{
			num ^= AssistAtknum.GetHashCode();
		}
		if (CounterAtknum != 0)
		{
			num ^= CounterAtknum.GetHashCode();
		}
		if (ShieldEffectRate != 0)
		{
			num ^= ShieldEffectRate.GetHashCode();
		}
		if (MinHp != 0)
		{
			num ^= MinHp.GetHashCode();
		}
		if (MinWillValue != 0)
		{
			num ^= MinWillValue.GetHashCode();
		}
		if (FinalBehitDamage != 0)
		{
			num ^= FinalBehitDamage.GetHashCode();
		}
		if (ShieldPenetrationRate != 0)
		{
			num ^= ShieldPenetrationRate.GetHashCode();
		}
		if (DevelopPropertyMasteryFire != 0)
		{
			num ^= DevelopPropertyMasteryFire.GetHashCode();
		}
		if (DevelopPropertyMasteryElectric != 0)
		{
			num ^= DevelopPropertyMasteryElectric.GetHashCode();
		}
		if (DevelopPropertyMasteryIce != 0)
		{
			num ^= DevelopPropertyMasteryIce.GetHashCode();
		}
		if (DevelopPropertyMasteryPoison != 0)
		{
			num ^= DevelopPropertyMasteryPoison.GetHashCode();
		}
		if (DevelopPropertyMasteryWater != 0)
		{
			num ^= DevelopPropertyMasteryWater.GetHashCode();
		}
		if (DevelopPropertySuppressionFire != 0)
		{
			num ^= DevelopPropertySuppressionFire.GetHashCode();
		}
		if (DevelopPropertySuppressionElectric != 0)
		{
			num ^= DevelopPropertySuppressionElectric.GetHashCode();
		}
		if (DevelopPropertySuppressionIce != 0)
		{
			num ^= DevelopPropertySuppressionIce.GetHashCode();
		}
		if (DevelopPropertySuppressionPoison != 0)
		{
			num ^= DevelopPropertySuppressionPoison.GetHashCode();
		}
		if (DevelopPropertySuppressionWater != 0)
		{
			num ^= DevelopPropertySuppressionWater.GetHashCode();
		}
		if (DevelopPropertyReleaseWillHealPercent != 0)
		{
			num ^= DevelopPropertyReleaseWillHealPercent.GetHashCode();
		}
		if (DevelopPropertyAcceptWillHealPercent != 0)
		{
			num ^= DevelopPropertyAcceptWillHealPercent.GetHashCode();
		}
		if (GuardPow != 0)
		{
			num ^= GuardPow.GetHashCode();
		}
		if (GuardPow1 != 0)
		{
			num ^= GuardPow1.GetHashCode();
		}
		if (ScoutPow != 0)
		{
			num ^= ScoutPow.GetHashCode();
		}
		if (ScoutPow1 != 0)
		{
			num ^= ScoutPow1.GetHashCode();
		}
		if (AssistPow != 0)
		{
			num ^= AssistPow.GetHashCode();
		}
		if (AssistPow1 != 0)
		{
			num ^= AssistPow1.GetHashCode();
		}
		if (SuppressPow != 0)
		{
			num ^= SuppressPow.GetHashCode();
		}
		if (SuppressPow1 != 0)
		{
			num ^= SuppressPow1.GetHashCode();
		}
		if (GuardMaxHp != 0)
		{
			num ^= GuardMaxHp.GetHashCode();
		}
		if (GuardMaxHp1 != 0)
		{
			num ^= GuardMaxHp1.GetHashCode();
		}
		if (ScoutMaxHp != 0)
		{
			num ^= ScoutMaxHp.GetHashCode();
		}
		if (ScoutMaxHp1 != 0)
		{
			num ^= ScoutMaxHp1.GetHashCode();
		}
		if (AssistMaxHp != 0)
		{
			num ^= AssistMaxHp.GetHashCode();
		}
		if (AssistMaxHp1 != 0)
		{
			num ^= AssistMaxHp1.GetHashCode();
		}
		if (SuppressMaxHp != 0)
		{
			num ^= SuppressMaxHp.GetHashCode();
		}
		if (SuppressMaxHp1 != 0)
		{
			num ^= SuppressMaxHp1.GetHashCode();
		}
		if (GuardShieldArmor != 0)
		{
			num ^= GuardShieldArmor.GetHashCode();
		}
		if (GuardShieldArmor1 != 0)
		{
			num ^= GuardShieldArmor1.GetHashCode();
		}
		if (ScoutShieldArmor != 0)
		{
			num ^= ScoutShieldArmor.GetHashCode();
		}
		if (ScoutShieldArmor1 != 0)
		{
			num ^= ScoutShieldArmor1.GetHashCode();
		}
		if (AssistShieldArmor != 0)
		{
			num ^= AssistShieldArmor.GetHashCode();
		}
		if (AssistShieldArmor1 != 0)
		{
			num ^= AssistShieldArmor1.GetHashCode();
		}
		if (SuppressShieldArmor != 0)
		{
			num ^= SuppressShieldArmor.GetHashCode();
		}
		if (SuppressShieldArmor1 != 0)
		{
			num ^= SuppressShieldArmor1.GetHashCode();
		}
		if (AllAddPow != 0)
		{
			num ^= AllAddPow.GetHashCode();
		}
		if (AllAddMaxHp != 0)
		{
			num ^= AllAddMaxHp.GetHashCode();
		}
		if (AllAddShieldArmor != 0)
		{
			num ^= AllAddShieldArmor.GetHashCode();
		}
		if (MasteryAllElement != 0)
		{
			num ^= MasteryAllElement.GetHashCode();
		}
		if (SuppressionAllElement != 0)
		{
			num ^= SuppressionAllElement.GetHashCode();
		}
		if (ElementAddAll != 0)
		{
			num ^= ElementAddAll.GetHashCode();
		}
		if (MaxSpecialEnergy != 0)
		{
			num ^= MaxSpecialEnergy.GetHashCode();
		}
		if (SpecialEnergyRecover != 0)
		{
			num ^= SpecialEnergyRecover.GetHashCode();
		}
		if (curr_ != null)
		{
			num ^= Curr.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Pow != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Pow);
		}
		if (MaxHp != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(MaxHp);
		}
		if (MaxShieldHp != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(MaxShieldHp);
		}
		if (ShieldArmor != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ShieldArmor);
		}
		if (MaxAp != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(MaxAp);
		}
		if (SuppressValue != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(SuppressValue);
		}
		if (MaxWillValue != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(MaxWillValue);
		}
		if (Crit != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(Crit);
		}
		if (CritMult != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(CritMult);
		}
		if (Hit != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(Hit);
		}
		if (Dodge != 0)
		{
			output.WriteRawTag(96);
			output.WriteInt32(Dodge);
		}
		if (Scratch != 0)
		{
			output.WriteRawTag(120);
			output.WriteInt32(Scratch);
		}
		if (ScratchReduction != 0)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt32(ScratchReduction);
		}
		if (HitDamage != 0)
		{
			output.WriteRawTag(136, 1);
			output.WriteInt32(HitDamage);
		}
		if (BehitDamage != 0)
		{
			output.WriteRawTag(144, 1);
			output.WriteInt32(BehitDamage);
		}
		if (ReleaseHeal != 0)
		{
			output.WriteRawTag(152, 1);
			output.WriteInt32(ReleaseHeal);
		}
		if (AcceptHeal != 0)
		{
			output.WriteRawTag(160, 1);
			output.WriteInt32(AcceptHeal);
		}
		if (LifeSteal != 0)
		{
			output.WriteRawTag(168, 1);
			output.WriteInt32(LifeSteal);
		}
		if (PotentialGain != 0)
		{
			output.WriteRawTag(176, 1);
			output.WriteInt32(PotentialGain);
		}
		if (PotentialCost != 0)
		{
			output.WriteRawTag(184, 1);
			output.WriteInt32(PotentialCost);
		}
		if (Weight != 0)
		{
			output.WriteRawTag(192, 1);
			output.WriteInt32(Weight);
		}
		if (SuppressDamage != 0)
		{
			output.WriteRawTag(200, 1);
			output.WriteInt32(SuppressDamage);
		}
		if (BeSuppressedDamage != 0)
		{
			output.WriteRawTag(208, 1);
			output.WriteInt32(BeSuppressedDamage);
		}
		if (ReleaseWillHeal != 0)
		{
			output.WriteRawTag(216, 1);
			output.WriteInt32(ReleaseWillHeal);
		}
		if (AcceptWillHeal != 0)
		{
			output.WriteRawTag(224, 1);
			output.WriteInt32(AcceptWillHeal);
		}
		if (PowPercent != 0)
		{
			output.WriteRawTag(232, 1);
			output.WriteInt32(PowPercent);
		}
		if (MaxHpPercent != 0)
		{
			output.WriteRawTag(240, 1);
			output.WriteInt32(MaxHpPercent);
		}
		if (MaxWillValuePercent != 0)
		{
			output.WriteRawTag(248, 1);
			output.WriteInt32(MaxWillValuePercent);
		}
		if (SuppressValuePercent != 0)
		{
			output.WriteRawTag(128, 2);
			output.WriteInt32(SuppressValuePercent);
		}
		if (ShieldArmorPercent != 0)
		{
			output.WriteRawTag(136, 2);
			output.WriteInt32(ShieldArmorPercent);
		}
		if (MaxShieldHpPercent != 0)
		{
			output.WriteRawTag(144, 2);
			output.WriteInt32(MaxShieldHpPercent);
		}
		if (SuppressDefend != 0)
		{
			output.WriteRawTag(152, 2);
			output.WriteInt32(SuppressDefend);
		}
		if (ElementAddFire != 0)
		{
			output.WriteRawTag(160, 2);
			output.WriteInt32(ElementAddFire);
		}
		if (ElementAddElectric != 0)
		{
			output.WriteRawTag(168, 2);
			output.WriteInt32(ElementAddElectric);
		}
		if (ElementAddIce != 0)
		{
			output.WriteRawTag(176, 2);
			output.WriteInt32(ElementAddIce);
		}
		if (ElementAddPoison != 0)
		{
			output.WriteRawTag(184, 2);
			output.WriteInt32(ElementAddPoison);
		}
		if (ElementAddPhysics != 0)
		{
			output.WriteRawTag(192, 2);
			output.WriteInt32(ElementAddPhysics);
		}
		if (ElementAddSoil != 0)
		{
			output.WriteRawTag(200, 2);
			output.WriteInt32(ElementAddSoil);
		}
		if (ElementAddGrass != 0)
		{
			output.WriteRawTag(208, 2);
			output.WriteInt32(ElementAddGrass);
		}
		if (ElementAddWater != 0)
		{
			output.WriteRawTag(216, 2);
			output.WriteInt32(ElementAddWater);
		}
		if (ElementAgainstFire != 0)
		{
			output.WriteRawTag(224, 2);
			output.WriteInt32(ElementAgainstFire);
		}
		if (ElementAgainstElectric != 0)
		{
			output.WriteRawTag(232, 2);
			output.WriteInt32(ElementAgainstElectric);
		}
		if (ElementAgainstIce != 0)
		{
			output.WriteRawTag(240, 2);
			output.WriteInt32(ElementAgainstIce);
		}
		if (ElementAgainstPoison != 0)
		{
			output.WriteRawTag(248, 2);
			output.WriteInt32(ElementAgainstPoison);
		}
		if (ElementAgainstPhysics != 0)
		{
			output.WriteRawTag(128, 3);
			output.WriteInt32(ElementAgainstPhysics);
		}
		if (ElementAgainstSoil != 0)
		{
			output.WriteRawTag(136, 3);
			output.WriteInt32(ElementAgainstSoil);
		}
		if (ElementAgainstGrass != 0)
		{
			output.WriteRawTag(144, 3);
			output.WriteInt32(ElementAgainstGrass);
		}
		if (ElementAgainstWater != 0)
		{
			output.WriteRawTag(152, 3);
			output.WriteInt32(ElementAgainstWater);
		}
		if (RoundPotential != 0)
		{
			output.WriteRawTag(168, 3);
			output.WriteInt32(RoundPotential);
		}
		if (DarkzoneLevel != 0)
		{
			output.WriteRawTag(176, 3);
			output.WriteInt32(DarkzoneLevel);
		}
		if (StartPotential != 0)
		{
			output.WriteRawTag(184, 3);
			output.WriteInt32(StartPotential);
		}
		if (MaxPotential != 0)
		{
			output.WriteRawTag(192, 3);
			output.WriteInt32(MaxPotential);
		}
		if (BeginDamagepercent != 0)
		{
			output.WriteRawTag(200, 3);
			output.WriteInt32(BeginDamagepercent);
		}
		if (OutroundDam != 0)
		{
			output.WriteRawTag(208, 3);
			output.WriteInt32(OutroundDam);
		}
		if (PotentialDam != 0)
		{
			output.WriteRawTag(216, 3);
			output.WriteInt32(PotentialDam);
		}
		if (AoeDam != 0)
		{
			output.WriteRawTag(224, 3);
			output.WriteInt32(AoeDam);
		}
		if (SingleDam != 0)
		{
			output.WriteRawTag(232, 3);
			output.WriteInt32(SingleDam);
		}
		if (CdDam != 0)
		{
			output.WriteRawTag(240, 3);
			output.WriteInt32(CdDam);
		}
		if (PotentialBehitDam != 0)
		{
			output.WriteRawTag(248, 3);
			output.WriteInt32(PotentialBehitDam);
		}
		if (AoeBehitDam != 0)
		{
			output.WriteRawTag(128, 4);
			output.WriteInt32(AoeBehitDam);
		}
		if (SingleBehitDam != 0)
		{
			output.WriteRawTag(136, 4);
			output.WriteInt32(SingleBehitDam);
		}
		if (CdBehitDam != 0)
		{
			output.WriteRawTag(144, 4);
			output.WriteInt32(CdBehitDam);
		}
		if (HealReverse != 0)
		{
			output.WriteRawTag(152, 4);
			output.WriteInt32(HealReverse);
		}
		if (OutroundBehitDam != 0)
		{
			output.WriteRawTag(160, 4);
			output.WriteInt32(OutroundBehitDam);
		}
		if (SuppressDamAddrate != 0)
		{
			output.WriteRawTag(168, 4);
			output.WriteInt32(SuppressDamAddrate);
		}
		if (SuppressDamTimes != 0)
		{
			output.WriteRawTag(176, 4);
			output.WriteInt32(SuppressDamTimes);
		}
		if (SuppressResist != 0)
		{
			output.WriteRawTag(184, 4);
			output.WriteInt32(SuppressResist);
		}
		if (SuppressResistRate != 0)
		{
			output.WriteRawTag(192, 4);
			output.WriteInt32(SuppressResistRate);
		}
		if (SuppressResistIgnore != 0)
		{
			output.WriteRawTag(200, 4);
			output.WriteInt32(SuppressResistIgnore);
		}
		if (CoverResistRate != 0)
		{
			output.WriteRawTag(208, 4);
			output.WriteInt32(CoverResistRate);
		}
		if (CoverResistIgnore != 0)
		{
			output.WriteRawTag(216, 4);
			output.WriteInt32(CoverResistIgnore);
		}
		if (CritResist != 0)
		{
			output.WriteRawTag(224, 4);
			output.WriteInt32(CritResist);
		}
		if (FixedEffectBase != 0)
		{
			output.WriteRawTag(232, 4);
			output.WriteInt32(FixedEffectBase);
		}
		if (FixedDamAdd != 0)
		{
			output.WriteRawTag(240, 4);
			output.WriteInt32(FixedDamAdd);
		}
		if (FixedDamResist != 0)
		{
			output.WriteRawTag(248, 4);
			output.WriteInt32(FixedDamResist);
		}
		if (AssistAtknum != 0)
		{
			output.WriteRawTag(128, 5);
			output.WriteInt32(AssistAtknum);
		}
		if (CounterAtknum != 0)
		{
			output.WriteRawTag(136, 5);
			output.WriteInt32(CounterAtknum);
		}
		if (ShieldEffectRate != 0)
		{
			output.WriteRawTag(144, 5);
			output.WriteInt32(ShieldEffectRate);
		}
		if (MinHp != 0)
		{
			output.WriteRawTag(152, 5);
			output.WriteInt32(MinHp);
		}
		if (MinWillValue != 0)
		{
			output.WriteRawTag(160, 5);
			output.WriteInt32(MinWillValue);
		}
		if (FinalBehitDamage != 0)
		{
			output.WriteRawTag(168, 5);
			output.WriteInt32(FinalBehitDamage);
		}
		if (ShieldPenetrationRate != 0)
		{
			output.WriteRawTag(176, 5);
			output.WriteInt32(ShieldPenetrationRate);
		}
		if (DevelopPropertyMasteryFire != 0)
		{
			output.WriteRawTag(184, 5);
			output.WriteInt32(DevelopPropertyMasteryFire);
		}
		if (DevelopPropertyMasteryElectric != 0)
		{
			output.WriteRawTag(192, 5);
			output.WriteInt32(DevelopPropertyMasteryElectric);
		}
		if (DevelopPropertyMasteryIce != 0)
		{
			output.WriteRawTag(200, 5);
			output.WriteInt32(DevelopPropertyMasteryIce);
		}
		if (DevelopPropertyMasteryPoison != 0)
		{
			output.WriteRawTag(208, 5);
			output.WriteInt32(DevelopPropertyMasteryPoison);
		}
		if (DevelopPropertyMasteryWater != 0)
		{
			output.WriteRawTag(216, 5);
			output.WriteInt32(DevelopPropertyMasteryWater);
		}
		if (DevelopPropertySuppressionFire != 0)
		{
			output.WriteRawTag(224, 5);
			output.WriteInt32(DevelopPropertySuppressionFire);
		}
		if (DevelopPropertySuppressionElectric != 0)
		{
			output.WriteRawTag(232, 5);
			output.WriteInt32(DevelopPropertySuppressionElectric);
		}
		if (DevelopPropertySuppressionIce != 0)
		{
			output.WriteRawTag(240, 5);
			output.WriteInt32(DevelopPropertySuppressionIce);
		}
		if (DevelopPropertySuppressionPoison != 0)
		{
			output.WriteRawTag(248, 5);
			output.WriteInt32(DevelopPropertySuppressionPoison);
		}
		if (DevelopPropertySuppressionWater != 0)
		{
			output.WriteRawTag(128, 6);
			output.WriteInt32(DevelopPropertySuppressionWater);
		}
		if (DevelopPropertyReleaseWillHealPercent != 0)
		{
			output.WriteRawTag(136, 6);
			output.WriteInt32(DevelopPropertyReleaseWillHealPercent);
		}
		if (DevelopPropertyAcceptWillHealPercent != 0)
		{
			output.WriteRawTag(144, 6);
			output.WriteInt32(DevelopPropertyAcceptWillHealPercent);
		}
		if (curr_ != null)
		{
			output.WriteRawTag(162, 6);
			output.WriteMessage(Curr);
		}
		if (GuardPow != 0)
		{
			output.WriteRawTag(200, 12);
			output.WriteInt32(GuardPow);
		}
		if (GuardPow1 != 0)
		{
			output.WriteRawTag(208, 12);
			output.WriteInt32(GuardPow1);
		}
		if (ScoutPow != 0)
		{
			output.WriteRawTag(216, 12);
			output.WriteInt32(ScoutPow);
		}
		if (ScoutPow1 != 0)
		{
			output.WriteRawTag(224, 12);
			output.WriteInt32(ScoutPow1);
		}
		if (AssistPow != 0)
		{
			output.WriteRawTag(232, 12);
			output.WriteInt32(AssistPow);
		}
		if (AssistPow1 != 0)
		{
			output.WriteRawTag(240, 12);
			output.WriteInt32(AssistPow1);
		}
		if (SuppressPow != 0)
		{
			output.WriteRawTag(248, 12);
			output.WriteInt32(SuppressPow);
		}
		if (SuppressPow1 != 0)
		{
			output.WriteRawTag(128, 13);
			output.WriteInt32(SuppressPow1);
		}
		if (GuardMaxHp != 0)
		{
			output.WriteRawTag(136, 13);
			output.WriteInt32(GuardMaxHp);
		}
		if (GuardMaxHp1 != 0)
		{
			output.WriteRawTag(144, 13);
			output.WriteInt32(GuardMaxHp1);
		}
		if (ScoutMaxHp != 0)
		{
			output.WriteRawTag(152, 13);
			output.WriteInt32(ScoutMaxHp);
		}
		if (ScoutMaxHp1 != 0)
		{
			output.WriteRawTag(160, 13);
			output.WriteInt32(ScoutMaxHp1);
		}
		if (AssistMaxHp != 0)
		{
			output.WriteRawTag(168, 13);
			output.WriteInt32(AssistMaxHp);
		}
		if (AssistMaxHp1 != 0)
		{
			output.WriteRawTag(176, 13);
			output.WriteInt32(AssistMaxHp1);
		}
		if (SuppressMaxHp != 0)
		{
			output.WriteRawTag(184, 13);
			output.WriteInt32(SuppressMaxHp);
		}
		if (SuppressMaxHp1 != 0)
		{
			output.WriteRawTag(192, 13);
			output.WriteInt32(SuppressMaxHp1);
		}
		if (GuardShieldArmor != 0)
		{
			output.WriteRawTag(200, 13);
			output.WriteInt32(GuardShieldArmor);
		}
		if (GuardShieldArmor1 != 0)
		{
			output.WriteRawTag(208, 13);
			output.WriteInt32(GuardShieldArmor1);
		}
		if (ScoutShieldArmor != 0)
		{
			output.WriteRawTag(216, 13);
			output.WriteInt32(ScoutShieldArmor);
		}
		if (ScoutShieldArmor1 != 0)
		{
			output.WriteRawTag(224, 13);
			output.WriteInt32(ScoutShieldArmor1);
		}
		if (AssistShieldArmor != 0)
		{
			output.WriteRawTag(232, 13);
			output.WriteInt32(AssistShieldArmor);
		}
		if (AssistShieldArmor1 != 0)
		{
			output.WriteRawTag(240, 13);
			output.WriteInt32(AssistShieldArmor1);
		}
		if (SuppressShieldArmor != 0)
		{
			output.WriteRawTag(248, 13);
			output.WriteInt32(SuppressShieldArmor);
		}
		if (SuppressShieldArmor1 != 0)
		{
			output.WriteRawTag(128, 14);
			output.WriteInt32(SuppressShieldArmor1);
		}
		if (AllAddPow != 0)
		{
			output.WriteRawTag(136, 14);
			output.WriteInt32(AllAddPow);
		}
		if (AllAddMaxHp != 0)
		{
			output.WriteRawTag(144, 14);
			output.WriteInt32(AllAddMaxHp);
		}
		if (AllAddShieldArmor != 0)
		{
			output.WriteRawTag(152, 14);
			output.WriteInt32(AllAddShieldArmor);
		}
		if (MasteryAllElement != 0)
		{
			output.WriteRawTag(232, 18);
			output.WriteInt32(MasteryAllElement);
		}
		if (SuppressionAllElement != 0)
		{
			output.WriteRawTag(240, 18);
			output.WriteInt32(SuppressionAllElement);
		}
		if (ElementAddAll != 0)
		{
			output.WriteRawTag(200, 19);
			output.WriteInt32(ElementAddAll);
		}
		if (MaxSpecialEnergy != 0)
		{
			output.WriteRawTag(208, 19);
			output.WriteInt32(MaxSpecialEnergy);
		}
		if (SpecialEnergyRecover != 0)
		{
			output.WriteRawTag(216, 19);
			output.WriteInt32(SpecialEnergyRecover);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Pow != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Pow);
		}
		if (MaxHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxHp);
		}
		if (MaxShieldHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxShieldHp);
		}
		if (ShieldArmor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldArmor);
		}
		if (MaxAp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxAp);
		}
		if (SuppressValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuppressValue);
		}
		if (MaxWillValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxWillValue);
		}
		if (Crit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Crit);
		}
		if (CritMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CritMult);
		}
		if (Hit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hit);
		}
		if (Dodge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dodge);
		}
		if (Scratch != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Scratch);
		}
		if (ScratchReduction != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScratchReduction);
		}
		if (HitDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HitDamage);
		}
		if (BehitDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BehitDamage);
		}
		if (ReleaseHeal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReleaseHeal);
		}
		if (AcceptHeal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AcceptHeal);
		}
		if (LifeSteal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LifeSteal);
		}
		if (PotentialGain != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PotentialGain);
		}
		if (PotentialCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PotentialCost);
		}
		if (Weight != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (SuppressDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressDamage);
		}
		if (BeSuppressedDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BeSuppressedDamage);
		}
		if (ReleaseWillHeal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReleaseWillHeal);
		}
		if (AcceptWillHeal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AcceptWillHeal);
		}
		if (PowPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PowPercent);
		}
		if (MaxHpPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxHpPercent);
		}
		if (MaxWillValuePercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxWillValuePercent);
		}
		if (SuppressValuePercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressValuePercent);
		}
		if (ShieldArmorPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldArmorPercent);
		}
		if (MaxShieldHpPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxShieldHpPercent);
		}
		if (SuppressDefend != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressDefend);
		}
		if (ElementAddFire != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddFire);
		}
		if (ElementAddElectric != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddElectric);
		}
		if (ElementAddIce != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddIce);
		}
		if (ElementAddPoison != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddPoison);
		}
		if (ElementAddPhysics != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddPhysics);
		}
		if (ElementAddSoil != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddSoil);
		}
		if (ElementAddGrass != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddGrass);
		}
		if (ElementAddWater != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddWater);
		}
		if (ElementAgainstFire != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstFire);
		}
		if (ElementAgainstElectric != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstElectric);
		}
		if (ElementAgainstIce != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstIce);
		}
		if (ElementAgainstPoison != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstPoison);
		}
		if (ElementAgainstPhysics != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstPhysics);
		}
		if (ElementAgainstSoil != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstSoil);
		}
		if (ElementAgainstGrass != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstGrass);
		}
		if (ElementAgainstWater != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAgainstWater);
		}
		if (RoundPotential != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoundPotential);
		}
		if (DarkzoneLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DarkzoneLevel);
		}
		if (StartPotential != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StartPotential);
		}
		if (MaxPotential != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxPotential);
		}
		if (BeginDamagepercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BeginDamagepercent);
		}
		if (OutroundDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OutroundDam);
		}
		if (PotentialDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PotentialDam);
		}
		if (AoeDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AoeDam);
		}
		if (SingleDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SingleDam);
		}
		if (CdDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CdDam);
		}
		if (PotentialBehitDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PotentialBehitDam);
		}
		if (AoeBehitDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AoeBehitDam);
		}
		if (SingleBehitDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SingleBehitDam);
		}
		if (CdBehitDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CdBehitDam);
		}
		if (HealReverse != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HealReverse);
		}
		if (OutroundBehitDam != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OutroundBehitDam);
		}
		if (SuppressDamAddrate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressDamAddrate);
		}
		if (SuppressDamTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressDamTimes);
		}
		if (SuppressResist != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressResist);
		}
		if (SuppressResistRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressResistRate);
		}
		if (SuppressResistIgnore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressResistIgnore);
		}
		if (CoverResistRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CoverResistRate);
		}
		if (CoverResistIgnore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CoverResistIgnore);
		}
		if (CritResist != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CritResist);
		}
		if (FixedEffectBase != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FixedEffectBase);
		}
		if (FixedDamAdd != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FixedDamAdd);
		}
		if (FixedDamResist != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FixedDamResist);
		}
		if (AssistAtknum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistAtknum);
		}
		if (CounterAtknum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CounterAtknum);
		}
		if (ShieldEffectRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldEffectRate);
		}
		if (MinHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MinHp);
		}
		if (MinWillValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MinWillValue);
		}
		if (FinalBehitDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FinalBehitDamage);
		}
		if (ShieldPenetrationRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldPenetrationRate);
		}
		if (DevelopPropertyMasteryFire != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyMasteryFire);
		}
		if (DevelopPropertyMasteryElectric != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyMasteryElectric);
		}
		if (DevelopPropertyMasteryIce != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyMasteryIce);
		}
		if (DevelopPropertyMasteryPoison != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyMasteryPoison);
		}
		if (DevelopPropertyMasteryWater != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyMasteryWater);
		}
		if (DevelopPropertySuppressionFire != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertySuppressionFire);
		}
		if (DevelopPropertySuppressionElectric != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertySuppressionElectric);
		}
		if (DevelopPropertySuppressionIce != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertySuppressionIce);
		}
		if (DevelopPropertySuppressionPoison != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertySuppressionPoison);
		}
		if (DevelopPropertySuppressionWater != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertySuppressionWater);
		}
		if (DevelopPropertyReleaseWillHealPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyReleaseWillHealPercent);
		}
		if (DevelopPropertyAcceptWillHealPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DevelopPropertyAcceptWillHealPercent);
		}
		if (GuardPow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuardPow);
		}
		if (GuardPow1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuardPow1);
		}
		if (ScoutPow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScoutPow);
		}
		if (ScoutPow1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScoutPow1);
		}
		if (AssistPow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistPow);
		}
		if (AssistPow1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistPow1);
		}
		if (SuppressPow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressPow);
		}
		if (SuppressPow1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressPow1);
		}
		if (GuardMaxHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuardMaxHp);
		}
		if (GuardMaxHp1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuardMaxHp1);
		}
		if (ScoutMaxHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScoutMaxHp);
		}
		if (ScoutMaxHp1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScoutMaxHp1);
		}
		if (AssistMaxHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistMaxHp);
		}
		if (AssistMaxHp1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistMaxHp1);
		}
		if (SuppressMaxHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressMaxHp);
		}
		if (SuppressMaxHp1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressMaxHp1);
		}
		if (GuardShieldArmor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuardShieldArmor);
		}
		if (GuardShieldArmor1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GuardShieldArmor1);
		}
		if (ScoutShieldArmor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScoutShieldArmor);
		}
		if (ScoutShieldArmor1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScoutShieldArmor1);
		}
		if (AssistShieldArmor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistShieldArmor);
		}
		if (AssistShieldArmor1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AssistShieldArmor1);
		}
		if (SuppressShieldArmor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressShieldArmor);
		}
		if (SuppressShieldArmor1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressShieldArmor1);
		}
		if (AllAddPow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AllAddPow);
		}
		if (AllAddMaxHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AllAddMaxHp);
		}
		if (AllAddShieldArmor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AllAddShieldArmor);
		}
		if (MasteryAllElement != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MasteryAllElement);
		}
		if (SuppressionAllElement != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SuppressionAllElement);
		}
		if (ElementAddAll != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementAddAll);
		}
		if (MaxSpecialEnergy != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxSpecialEnergy);
		}
		if (SpecialEnergyRecover != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpecialEnergyRecover);
		}
		if (curr_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(Curr);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Property other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Pow != 0)
		{
			Pow = other.Pow;
		}
		if (other.MaxHp != 0)
		{
			MaxHp = other.MaxHp;
		}
		if (other.MaxShieldHp != 0)
		{
			MaxShieldHp = other.MaxShieldHp;
		}
		if (other.ShieldArmor != 0)
		{
			ShieldArmor = other.ShieldArmor;
		}
		if (other.MaxAp != 0)
		{
			MaxAp = other.MaxAp;
		}
		if (other.SuppressValue != 0)
		{
			SuppressValue = other.SuppressValue;
		}
		if (other.MaxWillValue != 0)
		{
			MaxWillValue = other.MaxWillValue;
		}
		if (other.Crit != 0)
		{
			Crit = other.Crit;
		}
		if (other.CritMult != 0)
		{
			CritMult = other.CritMult;
		}
		if (other.Hit != 0)
		{
			Hit = other.Hit;
		}
		if (other.Dodge != 0)
		{
			Dodge = other.Dodge;
		}
		if (other.Scratch != 0)
		{
			Scratch = other.Scratch;
		}
		if (other.ScratchReduction != 0)
		{
			ScratchReduction = other.ScratchReduction;
		}
		if (other.HitDamage != 0)
		{
			HitDamage = other.HitDamage;
		}
		if (other.BehitDamage != 0)
		{
			BehitDamage = other.BehitDamage;
		}
		if (other.ReleaseHeal != 0)
		{
			ReleaseHeal = other.ReleaseHeal;
		}
		if (other.AcceptHeal != 0)
		{
			AcceptHeal = other.AcceptHeal;
		}
		if (other.LifeSteal != 0)
		{
			LifeSteal = other.LifeSteal;
		}
		if (other.PotentialGain != 0)
		{
			PotentialGain = other.PotentialGain;
		}
		if (other.PotentialCost != 0)
		{
			PotentialCost = other.PotentialCost;
		}
		if (other.Weight != 0)
		{
			Weight = other.Weight;
		}
		if (other.SuppressDamage != 0)
		{
			SuppressDamage = other.SuppressDamage;
		}
		if (other.BeSuppressedDamage != 0)
		{
			BeSuppressedDamage = other.BeSuppressedDamage;
		}
		if (other.ReleaseWillHeal != 0)
		{
			ReleaseWillHeal = other.ReleaseWillHeal;
		}
		if (other.AcceptWillHeal != 0)
		{
			AcceptWillHeal = other.AcceptWillHeal;
		}
		if (other.PowPercent != 0)
		{
			PowPercent = other.PowPercent;
		}
		if (other.MaxHpPercent != 0)
		{
			MaxHpPercent = other.MaxHpPercent;
		}
		if (other.MaxWillValuePercent != 0)
		{
			MaxWillValuePercent = other.MaxWillValuePercent;
		}
		if (other.SuppressValuePercent != 0)
		{
			SuppressValuePercent = other.SuppressValuePercent;
		}
		if (other.ShieldArmorPercent != 0)
		{
			ShieldArmorPercent = other.ShieldArmorPercent;
		}
		if (other.MaxShieldHpPercent != 0)
		{
			MaxShieldHpPercent = other.MaxShieldHpPercent;
		}
		if (other.SuppressDefend != 0)
		{
			SuppressDefend = other.SuppressDefend;
		}
		if (other.ElementAddFire != 0)
		{
			ElementAddFire = other.ElementAddFire;
		}
		if (other.ElementAddElectric != 0)
		{
			ElementAddElectric = other.ElementAddElectric;
		}
		if (other.ElementAddIce != 0)
		{
			ElementAddIce = other.ElementAddIce;
		}
		if (other.ElementAddPoison != 0)
		{
			ElementAddPoison = other.ElementAddPoison;
		}
		if (other.ElementAddPhysics != 0)
		{
			ElementAddPhysics = other.ElementAddPhysics;
		}
		if (other.ElementAddSoil != 0)
		{
			ElementAddSoil = other.ElementAddSoil;
		}
		if (other.ElementAddGrass != 0)
		{
			ElementAddGrass = other.ElementAddGrass;
		}
		if (other.ElementAddWater != 0)
		{
			ElementAddWater = other.ElementAddWater;
		}
		if (other.ElementAgainstFire != 0)
		{
			ElementAgainstFire = other.ElementAgainstFire;
		}
		if (other.ElementAgainstElectric != 0)
		{
			ElementAgainstElectric = other.ElementAgainstElectric;
		}
		if (other.ElementAgainstIce != 0)
		{
			ElementAgainstIce = other.ElementAgainstIce;
		}
		if (other.ElementAgainstPoison != 0)
		{
			ElementAgainstPoison = other.ElementAgainstPoison;
		}
		if (other.ElementAgainstPhysics != 0)
		{
			ElementAgainstPhysics = other.ElementAgainstPhysics;
		}
		if (other.ElementAgainstSoil != 0)
		{
			ElementAgainstSoil = other.ElementAgainstSoil;
		}
		if (other.ElementAgainstGrass != 0)
		{
			ElementAgainstGrass = other.ElementAgainstGrass;
		}
		if (other.ElementAgainstWater != 0)
		{
			ElementAgainstWater = other.ElementAgainstWater;
		}
		if (other.RoundPotential != 0)
		{
			RoundPotential = other.RoundPotential;
		}
		if (other.DarkzoneLevel != 0)
		{
			DarkzoneLevel = other.DarkzoneLevel;
		}
		if (other.StartPotential != 0)
		{
			StartPotential = other.StartPotential;
		}
		if (other.MaxPotential != 0)
		{
			MaxPotential = other.MaxPotential;
		}
		if (other.BeginDamagepercent != 0)
		{
			BeginDamagepercent = other.BeginDamagepercent;
		}
		if (other.OutroundDam != 0)
		{
			OutroundDam = other.OutroundDam;
		}
		if (other.PotentialDam != 0)
		{
			PotentialDam = other.PotentialDam;
		}
		if (other.AoeDam != 0)
		{
			AoeDam = other.AoeDam;
		}
		if (other.SingleDam != 0)
		{
			SingleDam = other.SingleDam;
		}
		if (other.CdDam != 0)
		{
			CdDam = other.CdDam;
		}
		if (other.PotentialBehitDam != 0)
		{
			PotentialBehitDam = other.PotentialBehitDam;
		}
		if (other.AoeBehitDam != 0)
		{
			AoeBehitDam = other.AoeBehitDam;
		}
		if (other.SingleBehitDam != 0)
		{
			SingleBehitDam = other.SingleBehitDam;
		}
		if (other.CdBehitDam != 0)
		{
			CdBehitDam = other.CdBehitDam;
		}
		if (other.HealReverse != 0)
		{
			HealReverse = other.HealReverse;
		}
		if (other.OutroundBehitDam != 0)
		{
			OutroundBehitDam = other.OutroundBehitDam;
		}
		if (other.SuppressDamAddrate != 0)
		{
			SuppressDamAddrate = other.SuppressDamAddrate;
		}
		if (other.SuppressDamTimes != 0)
		{
			SuppressDamTimes = other.SuppressDamTimes;
		}
		if (other.SuppressResist != 0)
		{
			SuppressResist = other.SuppressResist;
		}
		if (other.SuppressResistRate != 0)
		{
			SuppressResistRate = other.SuppressResistRate;
		}
		if (other.SuppressResistIgnore != 0)
		{
			SuppressResistIgnore = other.SuppressResistIgnore;
		}
		if (other.CoverResistRate != 0)
		{
			CoverResistRate = other.CoverResistRate;
		}
		if (other.CoverResistIgnore != 0)
		{
			CoverResistIgnore = other.CoverResistIgnore;
		}
		if (other.CritResist != 0)
		{
			CritResist = other.CritResist;
		}
		if (other.FixedEffectBase != 0)
		{
			FixedEffectBase = other.FixedEffectBase;
		}
		if (other.FixedDamAdd != 0)
		{
			FixedDamAdd = other.FixedDamAdd;
		}
		if (other.FixedDamResist != 0)
		{
			FixedDamResist = other.FixedDamResist;
		}
		if (other.AssistAtknum != 0)
		{
			AssistAtknum = other.AssistAtknum;
		}
		if (other.CounterAtknum != 0)
		{
			CounterAtknum = other.CounterAtknum;
		}
		if (other.ShieldEffectRate != 0)
		{
			ShieldEffectRate = other.ShieldEffectRate;
		}
		if (other.MinHp != 0)
		{
			MinHp = other.MinHp;
		}
		if (other.MinWillValue != 0)
		{
			MinWillValue = other.MinWillValue;
		}
		if (other.FinalBehitDamage != 0)
		{
			FinalBehitDamage = other.FinalBehitDamage;
		}
		if (other.ShieldPenetrationRate != 0)
		{
			ShieldPenetrationRate = other.ShieldPenetrationRate;
		}
		if (other.DevelopPropertyMasteryFire != 0)
		{
			DevelopPropertyMasteryFire = other.DevelopPropertyMasteryFire;
		}
		if (other.DevelopPropertyMasteryElectric != 0)
		{
			DevelopPropertyMasteryElectric = other.DevelopPropertyMasteryElectric;
		}
		if (other.DevelopPropertyMasteryIce != 0)
		{
			DevelopPropertyMasteryIce = other.DevelopPropertyMasteryIce;
		}
		if (other.DevelopPropertyMasteryPoison != 0)
		{
			DevelopPropertyMasteryPoison = other.DevelopPropertyMasteryPoison;
		}
		if (other.DevelopPropertyMasteryWater != 0)
		{
			DevelopPropertyMasteryWater = other.DevelopPropertyMasteryWater;
		}
		if (other.DevelopPropertySuppressionFire != 0)
		{
			DevelopPropertySuppressionFire = other.DevelopPropertySuppressionFire;
		}
		if (other.DevelopPropertySuppressionElectric != 0)
		{
			DevelopPropertySuppressionElectric = other.DevelopPropertySuppressionElectric;
		}
		if (other.DevelopPropertySuppressionIce != 0)
		{
			DevelopPropertySuppressionIce = other.DevelopPropertySuppressionIce;
		}
		if (other.DevelopPropertySuppressionPoison != 0)
		{
			DevelopPropertySuppressionPoison = other.DevelopPropertySuppressionPoison;
		}
		if (other.DevelopPropertySuppressionWater != 0)
		{
			DevelopPropertySuppressionWater = other.DevelopPropertySuppressionWater;
		}
		if (other.DevelopPropertyReleaseWillHealPercent != 0)
		{
			DevelopPropertyReleaseWillHealPercent = other.DevelopPropertyReleaseWillHealPercent;
		}
		if (other.DevelopPropertyAcceptWillHealPercent != 0)
		{
			DevelopPropertyAcceptWillHealPercent = other.DevelopPropertyAcceptWillHealPercent;
		}
		if (other.GuardPow != 0)
		{
			GuardPow = other.GuardPow;
		}
		if (other.GuardPow1 != 0)
		{
			GuardPow1 = other.GuardPow1;
		}
		if (other.ScoutPow != 0)
		{
			ScoutPow = other.ScoutPow;
		}
		if (other.ScoutPow1 != 0)
		{
			ScoutPow1 = other.ScoutPow1;
		}
		if (other.AssistPow != 0)
		{
			AssistPow = other.AssistPow;
		}
		if (other.AssistPow1 != 0)
		{
			AssistPow1 = other.AssistPow1;
		}
		if (other.SuppressPow != 0)
		{
			SuppressPow = other.SuppressPow;
		}
		if (other.SuppressPow1 != 0)
		{
			SuppressPow1 = other.SuppressPow1;
		}
		if (other.GuardMaxHp != 0)
		{
			GuardMaxHp = other.GuardMaxHp;
		}
		if (other.GuardMaxHp1 != 0)
		{
			GuardMaxHp1 = other.GuardMaxHp1;
		}
		if (other.ScoutMaxHp != 0)
		{
			ScoutMaxHp = other.ScoutMaxHp;
		}
		if (other.ScoutMaxHp1 != 0)
		{
			ScoutMaxHp1 = other.ScoutMaxHp1;
		}
		if (other.AssistMaxHp != 0)
		{
			AssistMaxHp = other.AssistMaxHp;
		}
		if (other.AssistMaxHp1 != 0)
		{
			AssistMaxHp1 = other.AssistMaxHp1;
		}
		if (other.SuppressMaxHp != 0)
		{
			SuppressMaxHp = other.SuppressMaxHp;
		}
		if (other.SuppressMaxHp1 != 0)
		{
			SuppressMaxHp1 = other.SuppressMaxHp1;
		}
		if (other.GuardShieldArmor != 0)
		{
			GuardShieldArmor = other.GuardShieldArmor;
		}
		if (other.GuardShieldArmor1 != 0)
		{
			GuardShieldArmor1 = other.GuardShieldArmor1;
		}
		if (other.ScoutShieldArmor != 0)
		{
			ScoutShieldArmor = other.ScoutShieldArmor;
		}
		if (other.ScoutShieldArmor1 != 0)
		{
			ScoutShieldArmor1 = other.ScoutShieldArmor1;
		}
		if (other.AssistShieldArmor != 0)
		{
			AssistShieldArmor = other.AssistShieldArmor;
		}
		if (other.AssistShieldArmor1 != 0)
		{
			AssistShieldArmor1 = other.AssistShieldArmor1;
		}
		if (other.SuppressShieldArmor != 0)
		{
			SuppressShieldArmor = other.SuppressShieldArmor;
		}
		if (other.SuppressShieldArmor1 != 0)
		{
			SuppressShieldArmor1 = other.SuppressShieldArmor1;
		}
		if (other.AllAddPow != 0)
		{
			AllAddPow = other.AllAddPow;
		}
		if (other.AllAddMaxHp != 0)
		{
			AllAddMaxHp = other.AllAddMaxHp;
		}
		if (other.AllAddShieldArmor != 0)
		{
			AllAddShieldArmor = other.AllAddShieldArmor;
		}
		if (other.MasteryAllElement != 0)
		{
			MasteryAllElement = other.MasteryAllElement;
		}
		if (other.SuppressionAllElement != 0)
		{
			SuppressionAllElement = other.SuppressionAllElement;
		}
		if (other.ElementAddAll != 0)
		{
			ElementAddAll = other.ElementAddAll;
		}
		if (other.MaxSpecialEnergy != 0)
		{
			MaxSpecialEnergy = other.MaxSpecialEnergy;
		}
		if (other.SpecialEnergyRecover != 0)
		{
			SpecialEnergyRecover = other.SpecialEnergyRecover;
		}
		if (other.curr_ != null)
		{
			if (curr_ == null)
			{
				Curr = new HDDMDFIBCDE();
			}
			Curr.MergeFrom(other.Curr);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Pow = input.ReadInt32();
				break;
			case 16u:
				MaxHp = input.ReadInt32();
				break;
			case 24u:
				MaxShieldHp = input.ReadInt32();
				break;
			case 32u:
				ShieldArmor = input.ReadInt32();
				break;
			case 48u:
				MaxAp = input.ReadInt32();
				break;
			case 56u:
				SuppressValue = input.ReadInt32();
				break;
			case 64u:
				MaxWillValue = input.ReadInt32();
				break;
			case 72u:
				Crit = input.ReadInt32();
				break;
			case 80u:
				CritMult = input.ReadInt32();
				break;
			case 88u:
				Hit = input.ReadInt32();
				break;
			case 96u:
				Dodge = input.ReadInt32();
				break;
			case 120u:
				Scratch = input.ReadInt32();
				break;
			case 128u:
				ScratchReduction = input.ReadInt32();
				break;
			case 136u:
				HitDamage = input.ReadInt32();
				break;
			case 144u:
				BehitDamage = input.ReadInt32();
				break;
			case 152u:
				ReleaseHeal = input.ReadInt32();
				break;
			case 160u:
				AcceptHeal = input.ReadInt32();
				break;
			case 168u:
				LifeSteal = input.ReadInt32();
				break;
			case 176u:
				PotentialGain = input.ReadInt32();
				break;
			case 184u:
				PotentialCost = input.ReadInt32();
				break;
			case 192u:
				Weight = input.ReadInt32();
				break;
			case 200u:
				SuppressDamage = input.ReadInt32();
				break;
			case 208u:
				BeSuppressedDamage = input.ReadInt32();
				break;
			case 216u:
				ReleaseWillHeal = input.ReadInt32();
				break;
			case 224u:
				AcceptWillHeal = input.ReadInt32();
				break;
			case 232u:
				PowPercent = input.ReadInt32();
				break;
			case 240u:
				MaxHpPercent = input.ReadInt32();
				break;
			case 248u:
				MaxWillValuePercent = input.ReadInt32();
				break;
			case 256u:
				SuppressValuePercent = input.ReadInt32();
				break;
			case 264u:
				ShieldArmorPercent = input.ReadInt32();
				break;
			case 272u:
				MaxShieldHpPercent = input.ReadInt32();
				break;
			case 280u:
				SuppressDefend = input.ReadInt32();
				break;
			case 288u:
				ElementAddFire = input.ReadInt32();
				break;
			case 296u:
				ElementAddElectric = input.ReadInt32();
				break;
			case 304u:
				ElementAddIce = input.ReadInt32();
				break;
			case 312u:
				ElementAddPoison = input.ReadInt32();
				break;
			case 320u:
				ElementAddPhysics = input.ReadInt32();
				break;
			case 328u:
				ElementAddSoil = input.ReadInt32();
				break;
			case 336u:
				ElementAddGrass = input.ReadInt32();
				break;
			case 344u:
				ElementAddWater = input.ReadInt32();
				break;
			case 352u:
				ElementAgainstFire = input.ReadInt32();
				break;
			case 360u:
				ElementAgainstElectric = input.ReadInt32();
				break;
			case 368u:
				ElementAgainstIce = input.ReadInt32();
				break;
			case 376u:
				ElementAgainstPoison = input.ReadInt32();
				break;
			case 384u:
				ElementAgainstPhysics = input.ReadInt32();
				break;
			case 392u:
				ElementAgainstSoil = input.ReadInt32();
				break;
			case 400u:
				ElementAgainstGrass = input.ReadInt32();
				break;
			case 408u:
				ElementAgainstWater = input.ReadInt32();
				break;
			case 424u:
				RoundPotential = input.ReadInt32();
				break;
			case 432u:
				DarkzoneLevel = input.ReadInt32();
				break;
			case 440u:
				StartPotential = input.ReadInt32();
				break;
			case 448u:
				MaxPotential = input.ReadInt32();
				break;
			case 456u:
				BeginDamagepercent = input.ReadInt32();
				break;
			case 464u:
				OutroundDam = input.ReadInt32();
				break;
			case 472u:
				PotentialDam = input.ReadInt32();
				break;
			case 480u:
				AoeDam = input.ReadInt32();
				break;
			case 488u:
				SingleDam = input.ReadInt32();
				break;
			case 496u:
				CdDam = input.ReadInt32();
				break;
			case 504u:
				PotentialBehitDam = input.ReadInt32();
				break;
			case 512u:
				AoeBehitDam = input.ReadInt32();
				break;
			case 520u:
				SingleBehitDam = input.ReadInt32();
				break;
			case 528u:
				CdBehitDam = input.ReadInt32();
				break;
			case 536u:
				HealReverse = input.ReadInt32();
				break;
			case 544u:
				OutroundBehitDam = input.ReadInt32();
				break;
			case 552u:
				SuppressDamAddrate = input.ReadInt32();
				break;
			case 560u:
				SuppressDamTimes = input.ReadInt32();
				break;
			case 568u:
				SuppressResist = input.ReadInt32();
				break;
			case 576u:
				SuppressResistRate = input.ReadInt32();
				break;
			case 584u:
				SuppressResistIgnore = input.ReadInt32();
				break;
			case 592u:
				CoverResistRate = input.ReadInt32();
				break;
			case 600u:
				CoverResistIgnore = input.ReadInt32();
				break;
			case 608u:
				CritResist = input.ReadInt32();
				break;
			case 616u:
				FixedEffectBase = input.ReadInt32();
				break;
			case 624u:
				FixedDamAdd = input.ReadInt32();
				break;
			case 632u:
				FixedDamResist = input.ReadInt32();
				break;
			case 640u:
				AssistAtknum = input.ReadInt32();
				break;
			case 648u:
				CounterAtknum = input.ReadInt32();
				break;
			case 656u:
				ShieldEffectRate = input.ReadInt32();
				break;
			case 664u:
				MinHp = input.ReadInt32();
				break;
			case 672u:
				MinWillValue = input.ReadInt32();
				break;
			case 680u:
				FinalBehitDamage = input.ReadInt32();
				break;
			case 688u:
				ShieldPenetrationRate = input.ReadInt32();
				break;
			case 696u:
				DevelopPropertyMasteryFire = input.ReadInt32();
				break;
			case 704u:
				DevelopPropertyMasteryElectric = input.ReadInt32();
				break;
			case 712u:
				DevelopPropertyMasteryIce = input.ReadInt32();
				break;
			case 720u:
				DevelopPropertyMasteryPoison = input.ReadInt32();
				break;
			case 728u:
				DevelopPropertyMasteryWater = input.ReadInt32();
				break;
			case 736u:
				DevelopPropertySuppressionFire = input.ReadInt32();
				break;
			case 744u:
				DevelopPropertySuppressionElectric = input.ReadInt32();
				break;
			case 752u:
				DevelopPropertySuppressionIce = input.ReadInt32();
				break;
			case 760u:
				DevelopPropertySuppressionPoison = input.ReadInt32();
				break;
			case 768u:
				DevelopPropertySuppressionWater = input.ReadInt32();
				break;
			case 776u:
				DevelopPropertyReleaseWillHealPercent = input.ReadInt32();
				break;
			case 784u:
				DevelopPropertyAcceptWillHealPercent = input.ReadInt32();
				break;
			case 802u:
				if (curr_ == null)
				{
					Curr = new HDDMDFIBCDE();
				}
				input.ReadMessage(Curr);
				break;
			case 1608u:
				GuardPow = input.ReadInt32();
				break;
			case 1616u:
				GuardPow1 = input.ReadInt32();
				break;
			case 1624u:
				ScoutPow = input.ReadInt32();
				break;
			case 1632u:
				ScoutPow1 = input.ReadInt32();
				break;
			case 1640u:
				AssistPow = input.ReadInt32();
				break;
			case 1648u:
				AssistPow1 = input.ReadInt32();
				break;
			case 1656u:
				SuppressPow = input.ReadInt32();
				break;
			case 1664u:
				SuppressPow1 = input.ReadInt32();
				break;
			case 1672u:
				GuardMaxHp = input.ReadInt32();
				break;
			case 1680u:
				GuardMaxHp1 = input.ReadInt32();
				break;
			case 1688u:
				ScoutMaxHp = input.ReadInt32();
				break;
			case 1696u:
				ScoutMaxHp1 = input.ReadInt32();
				break;
			case 1704u:
				AssistMaxHp = input.ReadInt32();
				break;
			case 1712u:
				AssistMaxHp1 = input.ReadInt32();
				break;
			case 1720u:
				SuppressMaxHp = input.ReadInt32();
				break;
			case 1728u:
				SuppressMaxHp1 = input.ReadInt32();
				break;
			case 1736u:
				GuardShieldArmor = input.ReadInt32();
				break;
			case 1744u:
				GuardShieldArmor1 = input.ReadInt32();
				break;
			case 1752u:
				ScoutShieldArmor = input.ReadInt32();
				break;
			case 1760u:
				ScoutShieldArmor1 = input.ReadInt32();
				break;
			case 1768u:
				AssistShieldArmor = input.ReadInt32();
				break;
			case 1776u:
				AssistShieldArmor1 = input.ReadInt32();
				break;
			case 1784u:
				SuppressShieldArmor = input.ReadInt32();
				break;
			case 1792u:
				SuppressShieldArmor1 = input.ReadInt32();
				break;
			case 1800u:
				AllAddPow = input.ReadInt32();
				break;
			case 1808u:
				AllAddMaxHp = input.ReadInt32();
				break;
			case 1816u:
				AllAddShieldArmor = input.ReadInt32();
				break;
			case 2408u:
				MasteryAllElement = input.ReadInt32();
				break;
			case 2416u:
				SuppressionAllElement = input.ReadInt32();
				break;
			case 2504u:
				ElementAddAll = input.ReadInt32();
				break;
			case 2512u:
				MaxSpecialEnergy = input.ReadInt32();
				break;
			case 2520u:
				SpecialEnergyRecover = input.ReadInt32();
				break;
			}
		}
	}
}
