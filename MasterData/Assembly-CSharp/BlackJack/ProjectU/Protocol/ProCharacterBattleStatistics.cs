using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterBattleStatistics : IMessage<ProCharacterBattleStatistics>, IMessage, IEquatable<ProCharacterBattleStatistics>, IDeepCloneable<ProCharacterBattleStatistics>
{
	private static readonly MessageParser<ProCharacterBattleStatistics> _parser = new MessageParser<ProCharacterBattleStatistics>(() => new ProCharacterBattleStatistics());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int GuardFieldNumber = 2;

	private int Guard_;

	public const int DoubleAttackFieldNumber = 3;

	private int DoubleAttack_;

	public const int ChasingStrikeFieldNumber = 4;

	private int ChasingStrike_;

	public const int AttackFastFieldNumber = 5;

	private int AttackFast_;

	public const int DodgeFieldNumber = 6;

	private int Dodge_;

	public const int CriticalFieldNumber = 7;

	private int Critical_;

	public const int CooperateAttackFieldNumber = 8;

	private int CooperateAttack_;

	public const int DamageFieldNumber = 9;

	private int Damage_;

	public const int BeDamagedFieldNumber = 10;

	private int BeDamaged_;

	public const int HealFieldNumber = 11;

	private int Heal_;

	public const int TreasureBoxesFieldNumber = 12;

	private int TreasureBoxes_;

	public const int UseSkillFieldNumber = 13;

	private static readonly MapField<int, int>.Codec _map_UseSkill_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 106u);

	private readonly MapField<int, int> UseSkill_ = new MapField<int, int>();

	public const int DeadTurnFieldNumber = 14;

	private int DeadTurn_;

	public const int KillEnemiesFieldNumber = 15;

	private int KillEnemies_;

	public const int KillerIdFieldNumber = 16;

	private int KillerId_;

	public const int ActorIdFieldNumber = 17;

	private int ActorId_;

	public const int BossDamageFieldNumber = 18;

	private int BossDamage_;

	public const int CurTurnBeDamagedFieldNumber = 19;

	private int CurTurnBeDamaged_;

	public const int LastTurnBeDamagedFieldNumber = 20;

	private int LastTurnBeDamaged_;

	public const int MaxDamageFieldNumber = 21;

	private int MaxDamage_;

	public const int MaxDamageSourceFieldNumber = 22;

	private ProDamageSourceInfo MaxDamageSource_;

	public const int HealNumFieldNumber = 23;

	private int HealNum_;

	public const int Turn2KillEnemyCountFieldNumber = 24;

	private static readonly MapField<int, int>.Codec _map_Turn2KillEnemyCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 194u);

	private readonly MapField<int, int> Turn2KillEnemyCount_ = new MapField<int, int>();

	public const int SkinIdFieldNumber = 25;

	private int SkinId_;

	public const int StarFieldNumber = 26;

	private int Star_;

	public const int LevelFieldNumber = 27;

	private int Level_;

	public const int MasterCharIdFieldNumber = 28;

	private int MasterCharId_;

	public const int KillCharacterEnemiesFieldNumber = 29;

	private int KillCharacterEnemies_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterBattleStatistics> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(185);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Guard
	{
		get
		{
			return Guard_;
		}
		set
		{
			Guard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DoubleAttack
	{
		get
		{
			return DoubleAttack_;
		}
		set
		{
			DoubleAttack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChasingStrike
	{
		get
		{
			return ChasingStrike_;
		}
		set
		{
			ChasingStrike_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackFast
	{
		get
		{
			return AttackFast_;
		}
		set
		{
			AttackFast_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Dodge
	{
		get
		{
			return Dodge_;
		}
		set
		{
			Dodge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Critical
	{
		get
		{
			return Critical_;
		}
		set
		{
			Critical_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CooperateAttack
	{
		get
		{
			return CooperateAttack_;
		}
		set
		{
			CooperateAttack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Damage
	{
		get
		{
			return Damage_;
		}
		set
		{
			Damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BeDamaged
	{
		get
		{
			return BeDamaged_;
		}
		set
		{
			BeDamaged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Heal
	{
		get
		{
			return Heal_;
		}
		set
		{
			Heal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TreasureBoxes
	{
		get
		{
			return TreasureBoxes_;
		}
		set
		{
			TreasureBoxes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> UseSkill => UseSkill_;

	[DebuggerNonUserCode]
	public int DeadTurn
	{
		get
		{
			return DeadTurn_;
		}
		set
		{
			DeadTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillEnemies
	{
		get
		{
			return KillEnemies_;
		}
		set
		{
			KillEnemies_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillerId
	{
		get
		{
			return KillerId_;
		}
		set
		{
			KillerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossDamage
	{
		get
		{
			return BossDamage_;
		}
		set
		{
			BossDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurTurnBeDamaged
	{
		get
		{
			return CurTurnBeDamaged_;
		}
		set
		{
			CurTurnBeDamaged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastTurnBeDamaged
	{
		get
		{
			return LastTurnBeDamaged_;
		}
		set
		{
			LastTurnBeDamaged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxDamage
	{
		get
		{
			return MaxDamage_;
		}
		set
		{
			MaxDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDamageSourceInfo MaxDamageSource
	{
		get
		{
			return MaxDamageSource_;
		}
		set
		{
			MaxDamageSource_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HealNum
	{
		get
		{
			return HealNum_;
		}
		set
		{
			HealNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Turn2KillEnemyCount => Turn2KillEnemyCount_;

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MasterCharId
	{
		get
		{
			return MasterCharId_;
		}
		set
		{
			MasterCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillCharacterEnemies
	{
		get
		{
			return KillCharacterEnemies_;
		}
		set
		{
			KillCharacterEnemies_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterBattleStatistics()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterBattleStatistics(ProCharacterBattleStatistics p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Guard_ = p1.Guard_;
		DoubleAttack_ = p1.DoubleAttack_;
		ChasingStrike_ = p1.ChasingStrike_;
		AttackFast_ = p1.AttackFast_;
		Dodge_ = p1.Dodge_;
		Critical_ = p1.Critical_;
		CooperateAttack_ = p1.CooperateAttack_;
		Damage_ = p1.Damage_;
		BeDamaged_ = p1.BeDamaged_;
		Heal_ = p1.Heal_;
		TreasureBoxes_ = p1.TreasureBoxes_;
		UseSkill_ = p1.UseSkill_.Clone();
		DeadTurn_ = p1.DeadTurn_;
		KillEnemies_ = p1.KillEnemies_;
		KillerId_ = p1.KillerId_;
		ActorId_ = p1.ActorId_;
		BossDamage_ = p1.BossDamage_;
		CurTurnBeDamaged_ = p1.CurTurnBeDamaged_;
		LastTurnBeDamaged_ = p1.LastTurnBeDamaged_;
		MaxDamage_ = p1.MaxDamage_;
		MaxDamageSource_ = ((p1.MaxDamageSource_ != null) ? p1.MaxDamageSource_.Clone() : null);
		HealNum_ = p1.HealNum_;
		Turn2KillEnemyCount_ = p1.Turn2KillEnemyCount_.Clone();
		SkinId_ = p1.SkinId_;
		Star_ = p1.Star_;
		Level_ = p1.Level_;
		MasterCharId_ = p1.MasterCharId_;
		KillCharacterEnemies_ = p1.KillCharacterEnemies_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterBattleStatistics Clone()
	{
		return new ProCharacterBattleStatistics(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterBattleStatistics);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterBattleStatistics p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Guard != p1.Guard)
		{
			return false;
		}
		if (DoubleAttack != p1.DoubleAttack)
		{
			return false;
		}
		if (ChasingStrike != p1.ChasingStrike)
		{
			return false;
		}
		if (AttackFast != p1.AttackFast)
		{
			return false;
		}
		if (Dodge != p1.Dodge)
		{
			return false;
		}
		if (Critical != p1.Critical)
		{
			return false;
		}
		if (CooperateAttack != p1.CooperateAttack)
		{
			return false;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (BeDamaged != p1.BeDamaged)
		{
			return false;
		}
		if (Heal != p1.Heal)
		{
			return false;
		}
		if (TreasureBoxes != p1.TreasureBoxes)
		{
			return false;
		}
		if (!UseSkill.Equals(p1.UseSkill))
		{
			return false;
		}
		if (DeadTurn != p1.DeadTurn)
		{
			return false;
		}
		if (KillEnemies != p1.KillEnemies)
		{
			return false;
		}
		if (KillerId != p1.KillerId)
		{
			return false;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (BossDamage != p1.BossDamage)
		{
			return false;
		}
		if (CurTurnBeDamaged != p1.CurTurnBeDamaged)
		{
			return false;
		}
		if (LastTurnBeDamaged != p1.LastTurnBeDamaged)
		{
			return false;
		}
		if (MaxDamage != p1.MaxDamage)
		{
			return false;
		}
		if (!object.Equals(MaxDamageSource, p1.MaxDamageSource))
		{
			return false;
		}
		if (HealNum != p1.HealNum)
		{
			return false;
		}
		if (!Turn2KillEnemyCount.Equals(p1.Turn2KillEnemyCount))
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (MasterCharId != p1.MasterCharId)
		{
			return false;
		}
		if (KillCharacterEnemies != p1.KillCharacterEnemies)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Guard != 0)
		{
			num ^= Guard.GetHashCode();
		}
		if (DoubleAttack != 0)
		{
			num ^= DoubleAttack.GetHashCode();
		}
		if (ChasingStrike != 0)
		{
			num ^= ChasingStrike.GetHashCode();
		}
		if (AttackFast != 0)
		{
			num ^= AttackFast.GetHashCode();
		}
		if (Dodge != 0)
		{
			num ^= Dodge.GetHashCode();
		}
		if (Critical != 0)
		{
			num ^= Critical.GetHashCode();
		}
		if (CooperateAttack != 0)
		{
			num ^= CooperateAttack.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (BeDamaged != 0)
		{
			num ^= BeDamaged.GetHashCode();
		}
		if (Heal != 0)
		{
			num ^= Heal.GetHashCode();
		}
		if (TreasureBoxes != 0)
		{
			num ^= TreasureBoxes.GetHashCode();
		}
		num ^= UseSkill.GetHashCode();
		if (DeadTurn != 0)
		{
			num ^= DeadTurn.GetHashCode();
		}
		if (KillEnemies != 0)
		{
			num ^= KillEnemies.GetHashCode();
		}
		if (KillerId != 0)
		{
			num ^= KillerId.GetHashCode();
		}
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (BossDamage != 0)
		{
			num ^= BossDamage.GetHashCode();
		}
		if (CurTurnBeDamaged != 0)
		{
			num ^= CurTurnBeDamaged.GetHashCode();
		}
		if (LastTurnBeDamaged != 0)
		{
			num ^= LastTurnBeDamaged.GetHashCode();
		}
		if (MaxDamage != 0)
		{
			num ^= MaxDamage.GetHashCode();
		}
		if (MaxDamageSource_ != null)
		{
			num ^= MaxDamageSource.GetHashCode();
		}
		if (HealNum != 0)
		{
			num ^= HealNum.GetHashCode();
		}
		num ^= Turn2KillEnemyCount.GetHashCode();
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (MasterCharId != 0)
		{
			num ^= MasterCharId.GetHashCode();
		}
		if (KillCharacterEnemies != 0)
		{
			num ^= KillCharacterEnemies.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (Guard != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Guard);
		}
		if (DoubleAttack != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DoubleAttack);
		}
		if (ChasingStrike != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChasingStrike);
		}
		if (AttackFast != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AttackFast);
		}
		if (Dodge != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Dodge);
		}
		if (Critical != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Critical);
		}
		if (CooperateAttack != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CooperateAttack);
		}
		if (Damage != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Damage);
		}
		if (BeDamaged != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(BeDamaged);
		}
		if (Heal != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Heal);
		}
		if (TreasureBoxes != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(TreasureBoxes);
		}
		UseSkill_.WriteTo(p1, _map_UseSkill_codec);
		if (DeadTurn != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(DeadTurn);
		}
		if (KillEnemies != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(KillEnemies);
		}
		if (KillerId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(KillerId);
		}
		if (ActorId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(ActorId);
		}
		if (BossDamage != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(BossDamage);
		}
		if (CurTurnBeDamaged != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(CurTurnBeDamaged);
		}
		if (LastTurnBeDamaged != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(LastTurnBeDamaged);
		}
		if (MaxDamage != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(MaxDamage);
		}
		if (MaxDamageSource_ != null)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteMessage(MaxDamageSource);
		}
		if (HealNum != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(HealNum);
		}
		Turn2KillEnemyCount_.WriteTo(p1, _map_Turn2KillEnemyCount_codec);
		if (SkinId != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(SkinId);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(Star);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(Level);
		}
		if (MasterCharId != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(MasterCharId);
		}
		if (KillCharacterEnemies != 0)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt32(KillCharacterEnemies);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Guard != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Guard);
		}
		if (DoubleAttack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DoubleAttack);
		}
		if (ChasingStrike != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasingStrike);
		}
		if (AttackFast != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackFast);
		}
		if (Dodge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dodge);
		}
		if (Critical != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Critical);
		}
		if (CooperateAttack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CooperateAttack);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (BeDamaged != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeDamaged);
		}
		if (Heal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Heal);
		}
		if (TreasureBoxes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureBoxes);
		}
		num += UseSkill_.CalculateSize(_map_UseSkill_codec);
		if (DeadTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeadTurn);
		}
		if (KillEnemies != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEnemies);
		}
		if (KillerId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KillerId);
		}
		if (ActorId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (BossDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BossDamage);
		}
		if (CurTurnBeDamaged != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurTurnBeDamaged);
		}
		if (LastTurnBeDamaged != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LastTurnBeDamaged);
		}
		if (MaxDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxDamage);
		}
		if (MaxDamageSource_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MaxDamageSource);
		}
		if (HealNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HealNum);
		}
		num += Turn2KillEnemyCount_.CalculateSize(_map_Turn2KillEnemyCount_codec);
		if (SkinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (Star != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Level != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (MasterCharId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MasterCharId);
		}
		if (KillCharacterEnemies != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KillCharacterEnemies);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterBattleStatistics p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.Guard != 0)
		{
			Guard = p1.Guard;
		}
		if (p1.DoubleAttack != 0)
		{
			DoubleAttack = p1.DoubleAttack;
		}
		if (p1.ChasingStrike != 0)
		{
			ChasingStrike = p1.ChasingStrike;
		}
		if (p1.AttackFast != 0)
		{
			AttackFast = p1.AttackFast;
		}
		if (p1.Dodge != 0)
		{
			Dodge = p1.Dodge;
		}
		if (p1.Critical != 0)
		{
			Critical = p1.Critical;
		}
		if (p1.CooperateAttack != 0)
		{
			CooperateAttack = p1.CooperateAttack;
		}
		if (p1.Damage != 0)
		{
			Damage = p1.Damage;
		}
		if (p1.BeDamaged != 0)
		{
			BeDamaged = p1.BeDamaged;
		}
		if (p1.Heal != 0)
		{
			Heal = p1.Heal;
		}
		if (p1.TreasureBoxes != 0)
		{
			TreasureBoxes = p1.TreasureBoxes;
		}
		UseSkill_.Add(p1.UseSkill_);
		if (p1.DeadTurn != 0)
		{
			DeadTurn = p1.DeadTurn;
		}
		if (p1.KillEnemies != 0)
		{
			KillEnemies = p1.KillEnemies;
		}
		if (p1.KillerId != 0)
		{
			KillerId = p1.KillerId;
		}
		if (p1.ActorId != 0)
		{
			ActorId = p1.ActorId;
		}
		if (p1.BossDamage != 0)
		{
			BossDamage = p1.BossDamage;
		}
		if (p1.CurTurnBeDamaged != 0)
		{
			CurTurnBeDamaged = p1.CurTurnBeDamaged;
		}
		if (p1.LastTurnBeDamaged != 0)
		{
			LastTurnBeDamaged = p1.LastTurnBeDamaged;
		}
		if (p1.MaxDamage != 0)
		{
			MaxDamage = p1.MaxDamage;
		}
		if (p1.MaxDamageSource_ != null)
		{
			if (MaxDamageSource_ == null)
			{
				MaxDamageSource_ = new ProDamageSourceInfo();
			}
			MaxDamageSource.MergeFrom(p1.MaxDamageSource);
		}
		if (p1.HealNum != 0)
		{
			HealNum = p1.HealNum;
		}
		Turn2KillEnemyCount_.Add(p1.Turn2KillEnemyCount_);
		if (p1.SkinId != 0)
		{
			SkinId = p1.SkinId;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.MasterCharId != 0)
		{
			MasterCharId = p1.MasterCharId;
		}
		if (p1.KillCharacterEnemies != 0)
		{
			KillCharacterEnemies = p1.KillCharacterEnemies;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				Guard = p1.ReadInt32();
				break;
			case 24u:
				DoubleAttack = p1.ReadInt32();
				break;
			case 32u:
				ChasingStrike = p1.ReadInt32();
				break;
			case 40u:
				AttackFast = p1.ReadInt32();
				break;
			case 48u:
				Dodge = p1.ReadInt32();
				break;
			case 56u:
				Critical = p1.ReadInt32();
				break;
			case 64u:
				CooperateAttack = p1.ReadInt32();
				break;
			case 72u:
				Damage = p1.ReadInt32();
				break;
			case 80u:
				BeDamaged = p1.ReadInt32();
				break;
			case 88u:
				Heal = p1.ReadInt32();
				break;
			case 96u:
				TreasureBoxes = p1.ReadInt32();
				break;
			case 106u:
				UseSkill_.AddEntriesFrom(p1, _map_UseSkill_codec);
				break;
			case 112u:
				DeadTurn = p1.ReadInt32();
				break;
			case 120u:
				KillEnemies = p1.ReadInt32();
				break;
			case 128u:
				KillerId = p1.ReadInt32();
				break;
			case 136u:
				ActorId = p1.ReadInt32();
				break;
			case 144u:
				BossDamage = p1.ReadInt32();
				break;
			case 152u:
				CurTurnBeDamaged = p1.ReadInt32();
				break;
			case 160u:
				LastTurnBeDamaged = p1.ReadInt32();
				break;
			case 168u:
				MaxDamage = p1.ReadInt32();
				break;
			case 178u:
				if (MaxDamageSource_ == null)
				{
					MaxDamageSource_ = new ProDamageSourceInfo();
				}
				p1.ReadMessage(MaxDamageSource_);
				break;
			case 184u:
				HealNum = p1.ReadInt32();
				break;
			case 194u:
				Turn2KillEnemyCount_.AddEntriesFrom(p1, _map_Turn2KillEnemyCount_codec);
				break;
			case 200u:
				SkinId = p1.ReadInt32();
				break;
			case 208u:
				Star = p1.ReadInt32();
				break;
			case 216u:
				Level = p1.ReadInt32();
				break;
			case 224u:
				MasterCharId = p1.ReadInt32();
				break;
			case 232u:
				KillCharacterEnemies = p1.ReadInt32();
				break;
			}
		}
	}
}
