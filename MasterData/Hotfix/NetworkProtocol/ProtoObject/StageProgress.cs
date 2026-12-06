using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class StageProgress : IMessage<StageProgress>, IMessage, IEquatable<StageProgress>, IDeepCloneable<StageProgress>, IBufferMessage
{
	private static readonly MessageParser<StageProgress> _parser = new MessageParser<StageProgress>(() => new StageProgress());

	private UnknownFieldSet _unknownFields;

	public const int StageInfoFieldNumber = 1;

	private PCBMBKGOMAO stageInfo_;

	public const int GunsFieldNumber = 2;

	private static readonly FieldCodec<HBDBFMFMAHC> _repeated_guns_codec = FieldCodec.ForMessage(18u, HBDBFMFMAHC.IDHIIDONIOL);

	private readonly RepeatedField<HBDBFMFMAHC> guns_ = new RepeatedField<HBDBFMFMAHC>();

	public const int ObjectsFieldNumber = 6;

	private static readonly MapField<uint, NJPCDBNMGCA>.Codec _map_objects_codec = new MapField<uint, NJPCDBNMGCA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NJPCDBNMGCA.IDHIIDONIOL), 50u);

	private readonly MapField<uint, NJPCDBNMGCA> objects_ = new MapField<uint, NJPCDBNMGCA>();

	public const int GunActionsFieldNumber = 7;

	private static readonly FieldCodec<ENJMNIGJNJA> _repeated_gunActions_codec = FieldCodec.ForMessage(58u, ENJMNIGJNJA.IDHIIDONIOL);

	private readonly RepeatedField<ENJMNIGJNJA> gunActions_ = new RepeatedField<ENJMNIGJNJA>();

	public const int UavFieldNumber = 12;

	private NBELJDGCHIN uav_;

	public const int TacticSkillsFieldNumber = 9;

	private static readonly FieldCodec<uint> _repeated_tacticSkills_codec = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> tacticSkills_ = new RepeatedField<uint>();

	public const int AutoNumFieldNumber = 22;

	private uint autoNum_;

	public const int BattleBossFieldNumber = 20;

	private static readonly FieldCodec<KBDGBJNMAJK> _repeated_battleBoss_codec = FieldCodec.ForMessage(162u, KBDGBJNMAJK.IDHIIDONIOL);

	private readonly RepeatedField<KBDGBJNMAJK> battleBoss_ = new RepeatedField<KBDGBJNMAJK>();

	public const int StrongholdFieldNumber = 21;

	private static readonly FieldCodec<HIAEGCDBENB> _repeated_stronghold_codec = FieldCodec.ForMessage(170u, HIAEGCDBENB.IDHIIDONIOL);

	private readonly RepeatedField<HIAEGCDBENB> stronghold_ = new RepeatedField<HIAEGCDBENB>();

	public const int ChallengesFieldNumber = 10;

	private static readonly FieldCodec<uint> _repeated_challenges_codec = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> challenges_ = new RepeatedField<uint>();

	public const int PointsFieldNumber = 11;

	private uint points_;

	public const int TransferInfoFieldNumber = 13;

	private ABJEDIEEDJO transferInfo_;

	public const int DzPropertyValueFieldNumber = 14;

	private static readonly MapField<uint, uint>.Codec _map_dzPropertyValue_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 114u);

	private readonly MapField<uint, uint> dzPropertyValue_ = new MapField<uint, uint>();

	public const int FailedReasonFieldNumber = 15;

	private LADHFFOBIHB failedReason_;

	public const int OpenChestFieldNumber = 16;

	private bool openChest_;

	public const int MonopolyGunStatusFieldNumber = 17;

	private static readonly MapField<uint, KKHIALHCCFB>.Codec _map_monopolyGunStatus_codec = new MapField<uint, KKHIALHCCFB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KKHIALHCCFB.IDHIIDONIOL), 138u);

	private readonly MapField<uint, KKHIALHCCFB> monopolyGunStatus_ = new MapField<uint, KKHIALHCCFB>();

	public const int EnemyWaveFieldNumber = 18;

	private uint enemyWave_;

	public const int SimweekSkillTriggerCountFieldNumber = 19;

	private static readonly MapField<uint, uint>.Codec _map_simweekSkillTriggerCount_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 154u);

	private readonly MapField<uint, uint> simweekSkillTriggerCount_ = new MapField<uint, uint>();

	public const int NonRepeatAchievementsFieldNumber = 23;

	private static readonly FieldCodec<uint> _repeated_nonRepeatAchievements_codec = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> nonRepeatAchievements_ = new RepeatedField<uint>();

	public const int KillChestMonsterFieldNumber = 24;

	private bool killChestMonster_;

	public const int EnergyValueFieldNumber = 25;

	private static readonly MapField<uint, uint>.Codec _map_energyValue_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 202u);

	private readonly MapField<uint, uint> energyValue_ = new MapField<uint, uint>();

	public const int EnemyHpPercentFieldNumber = 26;

	private uint enemyHpPercent_;

	public const int AllEnemyHpPercentFieldNumber = 27;

	private static readonly MapField<uint, uint>.Codec _map_allEnemyHpPercent_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 218u);

	private readonly MapField<uint, uint> allEnemyHpPercent_ = new MapField<uint, uint>();

	public const int InheritEnemysFieldNumber = 28;

	private static readonly FieldCodec<AKDHKEJHJKH> _repeated_inheritEnemys_codec = FieldCodec.ForMessage(226u, AKDHKEJHJKH.IDHIIDONIOL);

	private readonly RepeatedField<AKDHKEJHJKH> inheritEnemys_ = new RepeatedField<AKDHKEJHJKH>();

	public const int RegretNumFieldNumber = 29;

	private uint regretNum_;

	public const int GunBladeInfoFieldNumber = 32;

	private static readonly MapField<uint, IAFLLAANEHK>.Codec _map_gunBladeInfo_codec = new MapField<uint, IAFLLAANEHK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IAFLLAANEHK.IDHIIDONIOL), 258u);

	private readonly MapField<uint, IAFLLAANEHK> gunBladeInfo_ = new MapField<uint, IAFLLAANEHK>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<StageProgress> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCBMBKGOMAO StageInfo
	{
		get
		{
			return stageInfo_;
		}
		set
		{
			stageInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HBDBFMFMAHC> Guns => guns_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NJPCDBNMGCA> Objects => objects_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ENJMNIGJNJA> GunActions => gunActions_;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBELJDGCHIN Uav
	{
		get
		{
			return uav_;
		}
		set
		{
			uav_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> TacticSkills => tacticSkills_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AutoNum
	{
		get
		{
			return autoNum_;
		}
		set
		{
			autoNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KBDGBJNMAJK> BattleBoss => battleBoss_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HIAEGCDBENB> Stronghold => stronghold_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> Challenges => challenges_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Points
	{
		get
		{
			return points_;
		}
		set
		{
			points_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABJEDIEEDJO TransferInfo
	{
		get
		{
			return transferInfo_;
		}
		set
		{
			transferInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DzPropertyValue => dzPropertyValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LADHFFOBIHB FailedReason
	{
		get
		{
			return failedReason_;
		}
		set
		{
			failedReason_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool OpenChest
	{
		get
		{
			return openChest_;
		}
		set
		{
			openChest_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KKHIALHCCFB> MonopolyGunStatus => monopolyGunStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EnemyWave
	{
		get
		{
			return enemyWave_;
		}
		set
		{
			enemyWave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> SimweekSkillTriggerCount => simweekSkillTriggerCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NonRepeatAchievements => nonRepeatAchievements_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KillChestMonster
	{
		get
		{
			return killChestMonster_;
		}
		set
		{
			killChestMonster_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> EnergyValue => energyValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EnemyHpPercent
	{
		get
		{
			return enemyHpPercent_;
		}
		set
		{
			enemyHpPercent_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AllEnemyHpPercent => allEnemyHpPercent_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<AKDHKEJHJKH> InheritEnemys => inheritEnemys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint RegretNum
	{
		get
		{
			return regretNum_;
		}
		set
		{
			regretNum_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, IAFLLAANEHK> GunBladeInfo => gunBladeInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageProgress()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageProgress(StageProgress other)
		: this()
	{
		stageInfo_ = ((other.stageInfo_ != null) ? other.stageInfo_.Clone() : null);
		guns_ = other.guns_.Clone();
		objects_ = other.objects_.Clone();
		gunActions_ = other.gunActions_.Clone();
		uav_ = ((other.uav_ != null) ? other.uav_.Clone() : null);
		tacticSkills_ = other.tacticSkills_.Clone();
		autoNum_ = other.autoNum_;
		battleBoss_ = other.battleBoss_.Clone();
		stronghold_ = other.stronghold_.Clone();
		challenges_ = other.challenges_.Clone();
		points_ = other.points_;
		transferInfo_ = ((other.transferInfo_ != null) ? other.transferInfo_.Clone() : null);
		dzPropertyValue_ = other.dzPropertyValue_.Clone();
		failedReason_ = other.failedReason_;
		openChest_ = other.openChest_;
		monopolyGunStatus_ = other.monopolyGunStatus_.Clone();
		enemyWave_ = other.enemyWave_;
		simweekSkillTriggerCount_ = other.simweekSkillTriggerCount_.Clone();
		nonRepeatAchievements_ = other.nonRepeatAchievements_.Clone();
		killChestMonster_ = other.killChestMonster_;
		energyValue_ = other.energyValue_.Clone();
		enemyHpPercent_ = other.enemyHpPercent_;
		allEnemyHpPercent_ = other.allEnemyHpPercent_.Clone();
		inheritEnemys_ = other.inheritEnemys_.Clone();
		regretNum_ = other.regretNum_;
		gunBladeInfo_ = other.gunBladeInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageProgress Clone()
	{
		return new StageProgress(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StageProgress);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(StageProgress other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(StageInfo, other.StageInfo))
		{
			return false;
		}
		if (!guns_.Equals(other.guns_))
		{
			return false;
		}
		if (!Objects.Equals(other.Objects))
		{
			return false;
		}
		if (!gunActions_.Equals(other.gunActions_))
		{
			return false;
		}
		if (!object.Equals(Uav, other.Uav))
		{
			return false;
		}
		if (!tacticSkills_.Equals(other.tacticSkills_))
		{
			return false;
		}
		if (AutoNum != other.AutoNum)
		{
			return false;
		}
		if (!battleBoss_.Equals(other.battleBoss_))
		{
			return false;
		}
		if (!stronghold_.Equals(other.stronghold_))
		{
			return false;
		}
		if (!challenges_.Equals(other.challenges_))
		{
			return false;
		}
		if (Points != other.Points)
		{
			return false;
		}
		if (!object.Equals(TransferInfo, other.TransferInfo))
		{
			return false;
		}
		if (!DzPropertyValue.Equals(other.DzPropertyValue))
		{
			return false;
		}
		if (FailedReason != other.FailedReason)
		{
			return false;
		}
		if (OpenChest != other.OpenChest)
		{
			return false;
		}
		if (!MonopolyGunStatus.Equals(other.MonopolyGunStatus))
		{
			return false;
		}
		if (EnemyWave != other.EnemyWave)
		{
			return false;
		}
		if (!SimweekSkillTriggerCount.Equals(other.SimweekSkillTriggerCount))
		{
			return false;
		}
		if (!nonRepeatAchievements_.Equals(other.nonRepeatAchievements_))
		{
			return false;
		}
		if (KillChestMonster != other.KillChestMonster)
		{
			return false;
		}
		if (!EnergyValue.Equals(other.EnergyValue))
		{
			return false;
		}
		if (EnemyHpPercent != other.EnemyHpPercent)
		{
			return false;
		}
		if (!AllEnemyHpPercent.Equals(other.AllEnemyHpPercent))
		{
			return false;
		}
		if (!inheritEnemys_.Equals(other.inheritEnemys_))
		{
			return false;
		}
		if (RegretNum != other.RegretNum)
		{
			return false;
		}
		if (!GunBladeInfo.Equals(other.GunBladeInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (stageInfo_ != null)
		{
			num ^= StageInfo.GetHashCode();
		}
		num ^= guns_.GetHashCode();
		num ^= Objects.GetHashCode();
		num ^= gunActions_.GetHashCode();
		if (uav_ != null)
		{
			num ^= Uav.GetHashCode();
		}
		num ^= tacticSkills_.GetHashCode();
		if (AutoNum != 0)
		{
			num ^= AutoNum.GetHashCode();
		}
		num ^= battleBoss_.GetHashCode();
		num ^= stronghold_.GetHashCode();
		num ^= challenges_.GetHashCode();
		if (Points != 0)
		{
			num ^= Points.GetHashCode();
		}
		if (transferInfo_ != null)
		{
			num ^= TransferInfo.GetHashCode();
		}
		num ^= DzPropertyValue.GetHashCode();
		if (FailedReason != LADHFFOBIHB.None)
		{
			num ^= FailedReason.GetHashCode();
		}
		if (OpenChest)
		{
			num ^= OpenChest.GetHashCode();
		}
		num ^= MonopolyGunStatus.GetHashCode();
		if (EnemyWave != 0)
		{
			num ^= EnemyWave.GetHashCode();
		}
		num ^= SimweekSkillTriggerCount.GetHashCode();
		num ^= nonRepeatAchievements_.GetHashCode();
		if (KillChestMonster)
		{
			num ^= KillChestMonster.GetHashCode();
		}
		num ^= EnergyValue.GetHashCode();
		if (EnemyHpPercent != 0)
		{
			num ^= EnemyHpPercent.GetHashCode();
		}
		num ^= AllEnemyHpPercent.GetHashCode();
		num ^= inheritEnemys_.GetHashCode();
		if (RegretNum != 0)
		{
			num ^= RegretNum.GetHashCode();
		}
		num ^= GunBladeInfo.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (stageInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(StageInfo);
		}
		guns_.WriteTo(ref output, _repeated_guns_codec);
		objects_.WriteTo(ref output, _map_objects_codec);
		gunActions_.WriteTo(ref output, _repeated_gunActions_codec);
		tacticSkills_.WriteTo(ref output, _repeated_tacticSkills_codec);
		challenges_.WriteTo(ref output, _repeated_challenges_codec);
		if (Points != 0)
		{
			output.WriteRawTag(88);
			output.WriteUInt32(Points);
		}
		if (uav_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(Uav);
		}
		if (transferInfo_ != null)
		{
			output.WriteRawTag(106);
			output.WriteMessage(TransferInfo);
		}
		dzPropertyValue_.WriteTo(ref output, _map_dzPropertyValue_codec);
		if (FailedReason != LADHFFOBIHB.None)
		{
			output.WriteRawTag(120);
			output.WriteEnum((int)FailedReason);
		}
		if (OpenChest)
		{
			output.WriteRawTag(128, 1);
			output.WriteBool(OpenChest);
		}
		monopolyGunStatus_.WriteTo(ref output, _map_monopolyGunStatus_codec);
		if (EnemyWave != 0)
		{
			output.WriteRawTag(144, 1);
			output.WriteUInt32(EnemyWave);
		}
		simweekSkillTriggerCount_.WriteTo(ref output, _map_simweekSkillTriggerCount_codec);
		battleBoss_.WriteTo(ref output, _repeated_battleBoss_codec);
		stronghold_.WriteTo(ref output, _repeated_stronghold_codec);
		if (AutoNum != 0)
		{
			output.WriteRawTag(176, 1);
			output.WriteUInt32(AutoNum);
		}
		nonRepeatAchievements_.WriteTo(ref output, _repeated_nonRepeatAchievements_codec);
		if (KillChestMonster)
		{
			output.WriteRawTag(192, 1);
			output.WriteBool(KillChestMonster);
		}
		energyValue_.WriteTo(ref output, _map_energyValue_codec);
		if (EnemyHpPercent != 0)
		{
			output.WriteRawTag(208, 1);
			output.WriteUInt32(EnemyHpPercent);
		}
		allEnemyHpPercent_.WriteTo(ref output, _map_allEnemyHpPercent_codec);
		inheritEnemys_.WriteTo(ref output, _repeated_inheritEnemys_codec);
		if (RegretNum != 0)
		{
			output.WriteRawTag(232, 1);
			output.WriteUInt32(RegretNum);
		}
		gunBladeInfo_.WriteTo(ref output, _map_gunBladeInfo_codec);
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
		if (stageInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StageInfo);
		}
		num += guns_.CalculateSize(_repeated_guns_codec);
		num += objects_.CalculateSize(_map_objects_codec);
		num += gunActions_.CalculateSize(_repeated_gunActions_codec);
		if (uav_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Uav);
		}
		num += tacticSkills_.CalculateSize(_repeated_tacticSkills_codec);
		if (AutoNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AutoNum);
		}
		num += battleBoss_.CalculateSize(_repeated_battleBoss_codec);
		num += stronghold_.CalculateSize(_repeated_stronghold_codec);
		num += challenges_.CalculateSize(_repeated_challenges_codec);
		if (Points != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Points);
		}
		if (transferInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TransferInfo);
		}
		num += dzPropertyValue_.CalculateSize(_map_dzPropertyValue_codec);
		if (FailedReason != LADHFFOBIHB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FailedReason);
		}
		if (OpenChest)
		{
			num += 3;
		}
		num += monopolyGunStatus_.CalculateSize(_map_monopolyGunStatus_codec);
		if (EnemyWave != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EnemyWave);
		}
		num += simweekSkillTriggerCount_.CalculateSize(_map_simweekSkillTriggerCount_codec);
		num += nonRepeatAchievements_.CalculateSize(_repeated_nonRepeatAchievements_codec);
		if (KillChestMonster)
		{
			num += 3;
		}
		num += energyValue_.CalculateSize(_map_energyValue_codec);
		if (EnemyHpPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EnemyHpPercent);
		}
		num += allEnemyHpPercent_.CalculateSize(_map_allEnemyHpPercent_codec);
		num += inheritEnemys_.CalculateSize(_repeated_inheritEnemys_codec);
		if (RegretNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(RegretNum);
		}
		num += gunBladeInfo_.CalculateSize(_map_gunBladeInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(StageProgress other)
	{
		if (other == null)
		{
			return;
		}
		if (other.stageInfo_ != null)
		{
			if (stageInfo_ == null)
			{
				StageInfo = new PCBMBKGOMAO();
			}
			StageInfo.MergeFrom(other.StageInfo);
		}
		guns_.Add(other.guns_);
		objects_.Add(other.objects_);
		gunActions_.Add(other.gunActions_);
		if (other.uav_ != null)
		{
			if (uav_ == null)
			{
				Uav = new NBELJDGCHIN();
			}
			Uav.MergeFrom(other.Uav);
		}
		tacticSkills_.Add(other.tacticSkills_);
		if (other.AutoNum != 0)
		{
			AutoNum = other.AutoNum;
		}
		battleBoss_.Add(other.battleBoss_);
		stronghold_.Add(other.stronghold_);
		challenges_.Add(other.challenges_);
		if (other.Points != 0)
		{
			Points = other.Points;
		}
		if (other.transferInfo_ != null)
		{
			if (transferInfo_ == null)
			{
				TransferInfo = new ABJEDIEEDJO();
			}
			TransferInfo.MergeFrom(other.TransferInfo);
		}
		dzPropertyValue_.Add(other.dzPropertyValue_);
		if (other.FailedReason != LADHFFOBIHB.None)
		{
			FailedReason = other.FailedReason;
		}
		if (other.OpenChest)
		{
			OpenChest = other.OpenChest;
		}
		monopolyGunStatus_.Add(other.monopolyGunStatus_);
		if (other.EnemyWave != 0)
		{
			EnemyWave = other.EnemyWave;
		}
		simweekSkillTriggerCount_.Add(other.simweekSkillTriggerCount_);
		nonRepeatAchievements_.Add(other.nonRepeatAchievements_);
		if (other.KillChestMonster)
		{
			KillChestMonster = other.KillChestMonster;
		}
		energyValue_.Add(other.energyValue_);
		if (other.EnemyHpPercent != 0)
		{
			EnemyHpPercent = other.EnemyHpPercent;
		}
		allEnemyHpPercent_.Add(other.allEnemyHpPercent_);
		inheritEnemys_.Add(other.inheritEnemys_);
		if (other.RegretNum != 0)
		{
			RegretNum = other.RegretNum;
		}
		gunBladeInfo_.Add(other.gunBladeInfo_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				if (stageInfo_ == null)
				{
					StageInfo = new PCBMBKGOMAO();
				}
				input.ReadMessage(StageInfo);
				break;
			case 18u:
				guns_.AddEntriesFrom(ref input, _repeated_guns_codec);
				break;
			case 50u:
				objects_.AddEntriesFrom(ref input, _map_objects_codec);
				break;
			case 58u:
				gunActions_.AddEntriesFrom(ref input, _repeated_gunActions_codec);
				break;
			case 72u:
			case 74u:
				tacticSkills_.AddEntriesFrom(ref input, _repeated_tacticSkills_codec);
				break;
			case 80u:
			case 82u:
				challenges_.AddEntriesFrom(ref input, _repeated_challenges_codec);
				break;
			case 88u:
				Points = input.ReadUInt32();
				break;
			case 98u:
				if (uav_ == null)
				{
					Uav = new NBELJDGCHIN();
				}
				input.ReadMessage(Uav);
				break;
			case 106u:
				if (transferInfo_ == null)
				{
					TransferInfo = new ABJEDIEEDJO();
				}
				input.ReadMessage(TransferInfo);
				break;
			case 114u:
				dzPropertyValue_.AddEntriesFrom(ref input, _map_dzPropertyValue_codec);
				break;
			case 120u:
				FailedReason = (LADHFFOBIHB)input.ReadEnum();
				break;
			case 128u:
				OpenChest = input.ReadBool();
				break;
			case 138u:
				monopolyGunStatus_.AddEntriesFrom(ref input, _map_monopolyGunStatus_codec);
				break;
			case 144u:
				EnemyWave = input.ReadUInt32();
				break;
			case 154u:
				simweekSkillTriggerCount_.AddEntriesFrom(ref input, _map_simweekSkillTriggerCount_codec);
				break;
			case 162u:
				battleBoss_.AddEntriesFrom(ref input, _repeated_battleBoss_codec);
				break;
			case 170u:
				stronghold_.AddEntriesFrom(ref input, _repeated_stronghold_codec);
				break;
			case 176u:
				AutoNum = input.ReadUInt32();
				break;
			case 184u:
			case 186u:
				nonRepeatAchievements_.AddEntriesFrom(ref input, _repeated_nonRepeatAchievements_codec);
				break;
			case 192u:
				KillChestMonster = input.ReadBool();
				break;
			case 202u:
				energyValue_.AddEntriesFrom(ref input, _map_energyValue_codec);
				break;
			case 208u:
				EnemyHpPercent = input.ReadUInt32();
				break;
			case 218u:
				allEnemyHpPercent_.AddEntriesFrom(ref input, _map_allEnemyHpPercent_codec);
				break;
			case 226u:
				inheritEnemys_.AddEntriesFrom(ref input, _repeated_inheritEnemys_codec);
				break;
			case 232u:
				RegretNum = input.ReadUInt32();
				break;
			case 258u:
				gunBladeInfo_.AddEntriesFrom(ref input, _map_gunBladeInfo_codec);
				break;
			}
		}
	}
}
