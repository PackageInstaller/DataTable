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
	public ProCharacterBattleStatistics(ProCharacterBattleStatistics _1)
		: this()
	{
		CharId_ = _1.CharId_;
		Guard_ = _1.Guard_;
		DoubleAttack_ = _1.DoubleAttack_;
		ChasingStrike_ = _1.ChasingStrike_;
		AttackFast_ = _1.AttackFast_;
		Dodge_ = _1.Dodge_;
		Critical_ = _1.Critical_;
		CooperateAttack_ = _1.CooperateAttack_;
		Damage_ = _1.Damage_;
		BeDamaged_ = _1.BeDamaged_;
		Heal_ = _1.Heal_;
		TreasureBoxes_ = _1.TreasureBoxes_;
		UseSkill_ = _1.UseSkill_.Clone();
		DeadTurn_ = _1.DeadTurn_;
		KillEnemies_ = _1.KillEnemies_;
		KillerId_ = _1.KillerId_;
		ActorId_ = _1.ActorId_;
		BossDamage_ = _1.BossDamage_;
		CurTurnBeDamaged_ = _1.CurTurnBeDamaged_;
		LastTurnBeDamaged_ = _1.LastTurnBeDamaged_;
		MaxDamage_ = _1.MaxDamage_;
		MaxDamageSource_ = ((_1.MaxDamageSource_ != null) ? _1.MaxDamageSource_.Clone() : null);
		HealNum_ = _1.HealNum_;
		Turn2KillEnemyCount_ = _1.Turn2KillEnemyCount_.Clone();
		SkinId_ = _1.SkinId_;
		Star_ = _1.Star_;
		Level_ = _1.Level_;
		MasterCharId_ = _1.MasterCharId_;
		KillCharacterEnemies_ = _1.KillCharacterEnemies_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterBattleStatistics Clone()
	{
		return new ProCharacterBattleStatistics(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterBattleStatistics);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterBattleStatistics _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Guard != _1.Guard)
		{
			return false;
		}
		if (DoubleAttack != _1.DoubleAttack)
		{
			return false;
		}
		if (ChasingStrike != _1.ChasingStrike)
		{
			return false;
		}
		if (AttackFast != _1.AttackFast)
		{
			return false;
		}
		if (Dodge != _1.Dodge)
		{
			return false;
		}
		if (Critical != _1.Critical)
		{
			return false;
		}
		if (CooperateAttack != _1.CooperateAttack)
		{
			return false;
		}
		if (Damage != _1.Damage)
		{
			return false;
		}
		if (BeDamaged != _1.BeDamaged)
		{
			return false;
		}
		if (Heal != _1.Heal)
		{
			return false;
		}
		if (TreasureBoxes != _1.TreasureBoxes)
		{
			return false;
		}
		if (!UseSkill.Equals(_1.UseSkill))
		{
			return false;
		}
		if (DeadTurn != _1.DeadTurn)
		{
			return false;
		}
		if (KillEnemies != _1.KillEnemies)
		{
			return false;
		}
		if (KillerId != _1.KillerId)
		{
			return false;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (BossDamage != _1.BossDamage)
		{
			return false;
		}
		if (CurTurnBeDamaged != _1.CurTurnBeDamaged)
		{
			return false;
		}
		if (LastTurnBeDamaged != _1.LastTurnBeDamaged)
		{
			return false;
		}
		if (MaxDamage != _1.MaxDamage)
		{
			return false;
		}
		if (!object.Equals(MaxDamageSource, _1.MaxDamageSource))
		{
			return false;
		}
		if (HealNum != _1.HealNum)
		{
			return false;
		}
		if (!Turn2KillEnemyCount.Equals(_1.Turn2KillEnemyCount))
		{
			return false;
		}
		if (SkinId != _1.SkinId)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (MasterCharId != _1.MasterCharId)
		{
			return false;
		}
		if (KillCharacterEnemies != _1.KillCharacterEnemies)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (Guard != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Guard);
		}
		if (DoubleAttack != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DoubleAttack);
		}
		if (ChasingStrike != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChasingStrike);
		}
		if (AttackFast != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AttackFast);
		}
		if (Dodge != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Dodge);
		}
		if (Critical != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Critical);
		}
		if (CooperateAttack != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CooperateAttack);
		}
		if (Damage != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Damage);
		}
		if (BeDamaged != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(BeDamaged);
		}
		if (Heal != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Heal);
		}
		if (TreasureBoxes != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(TreasureBoxes);
		}
		UseSkill_.WriteTo(_1, _map_UseSkill_codec);
		if (DeadTurn != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(DeadTurn);
		}
		if (KillEnemies != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(KillEnemies);
		}
		if (KillerId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(KillerId);
		}
		if (ActorId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(ActorId);
		}
		if (BossDamage != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(BossDamage);
		}
		if (CurTurnBeDamaged != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(CurTurnBeDamaged);
		}
		if (LastTurnBeDamaged != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(LastTurnBeDamaged);
		}
		if (MaxDamage != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(MaxDamage);
		}
		if (MaxDamageSource_ != null)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteMessage(MaxDamageSource);
		}
		if (HealNum != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(HealNum);
		}
		Turn2KillEnemyCount_.WriteTo(_1, _map_Turn2KillEnemyCount_codec);
		if (SkinId != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(SkinId);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(Star);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(Level);
		}
		if (MasterCharId != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(MasterCharId);
		}
		if (KillCharacterEnemies != 0)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt32(KillCharacterEnemies);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProCharacterBattleStatistics _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.Guard != 0)
		{
			Guard = _1.Guard;
		}
		if (_1.DoubleAttack != 0)
		{
			DoubleAttack = _1.DoubleAttack;
		}
		if (_1.ChasingStrike != 0)
		{
			ChasingStrike = _1.ChasingStrike;
		}
		if (_1.AttackFast != 0)
		{
			AttackFast = _1.AttackFast;
		}
		if (_1.Dodge != 0)
		{
			Dodge = _1.Dodge;
		}
		if (_1.Critical != 0)
		{
			Critical = _1.Critical;
		}
		if (_1.CooperateAttack != 0)
		{
			CooperateAttack = _1.CooperateAttack;
		}
		if (_1.Damage != 0)
		{
			Damage = _1.Damage;
		}
		if (_1.BeDamaged != 0)
		{
			BeDamaged = _1.BeDamaged;
		}
		if (_1.Heal != 0)
		{
			Heal = _1.Heal;
		}
		if (_1.TreasureBoxes != 0)
		{
			TreasureBoxes = _1.TreasureBoxes;
		}
		UseSkill_.Add(_1.UseSkill_);
		if (_1.DeadTurn != 0)
		{
			DeadTurn = _1.DeadTurn;
		}
		if (_1.KillEnemies != 0)
		{
			KillEnemies = _1.KillEnemies;
		}
		if (_1.KillerId != 0)
		{
			KillerId = _1.KillerId;
		}
		if (_1.ActorId != 0)
		{
			ActorId = _1.ActorId;
		}
		if (_1.BossDamage != 0)
		{
			BossDamage = _1.BossDamage;
		}
		if (_1.CurTurnBeDamaged != 0)
		{
			CurTurnBeDamaged = _1.CurTurnBeDamaged;
		}
		if (_1.LastTurnBeDamaged != 0)
		{
			LastTurnBeDamaged = _1.LastTurnBeDamaged;
		}
		if (_1.MaxDamage != 0)
		{
			MaxDamage = _1.MaxDamage;
		}
		if (_1.MaxDamageSource_ != null)
		{
			if (MaxDamageSource_ == null)
			{
				MaxDamageSource_ = new ProDamageSourceInfo();
			}
			MaxDamageSource.MergeFrom(_1.MaxDamageSource);
		}
		if (_1.HealNum != 0)
		{
			HealNum = _1.HealNum;
		}
		Turn2KillEnemyCount_.Add(_1.Turn2KillEnemyCount_);
		if (_1.SkinId != 0)
		{
			SkinId = _1.SkinId;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.MasterCharId != 0)
		{
			MasterCharId = _1.MasterCharId;
		}
		if (_1.KillCharacterEnemies != 0)
		{
			KillCharacterEnemies = _1.KillCharacterEnemies;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				CharId = _1.ReadInt32();
				break;
			case 16u:
				Guard = _1.ReadInt32();
				break;
			case 24u:
				DoubleAttack = _1.ReadInt32();
				break;
			case 32u:
				ChasingStrike = _1.ReadInt32();
				break;
			case 40u:
				AttackFast = _1.ReadInt32();
				break;
			case 48u:
				Dodge = _1.ReadInt32();
				break;
			case 56u:
				Critical = _1.ReadInt32();
				break;
			case 64u:
				CooperateAttack = _1.ReadInt32();
				break;
			case 72u:
				Damage = _1.ReadInt32();
				break;
			case 80u:
				BeDamaged = _1.ReadInt32();
				break;
			case 88u:
				Heal = _1.ReadInt32();
				break;
			case 96u:
				TreasureBoxes = _1.ReadInt32();
				break;
			case 106u:
				UseSkill_.AddEntriesFrom(_1, _map_UseSkill_codec);
				break;
			case 112u:
				DeadTurn = _1.ReadInt32();
				break;
			case 120u:
				KillEnemies = _1.ReadInt32();
				break;
			case 128u:
				KillerId = _1.ReadInt32();
				break;
			case 136u:
				ActorId = _1.ReadInt32();
				break;
			case 144u:
				BossDamage = _1.ReadInt32();
				break;
			case 152u:
				CurTurnBeDamaged = _1.ReadInt32();
				break;
			case 160u:
				LastTurnBeDamaged = _1.ReadInt32();
				break;
			case 168u:
				MaxDamage = _1.ReadInt32();
				break;
			case 178u:
				if (MaxDamageSource_ == null)
				{
					MaxDamageSource_ = new ProDamageSourceInfo();
				}
				_1.ReadMessage(MaxDamageSource_);
				break;
			case 184u:
				HealNum = _1.ReadInt32();
				break;
			case 194u:
				Turn2KillEnemyCount_.AddEntriesFrom(_1, _map_Turn2KillEnemyCount_codec);
				break;
			case 200u:
				SkinId = _1.ReadInt32();
				break;
			case 208u:
				Star = _1.ReadInt32();
				break;
			case 216u:
				Level = _1.ReadInt32();
				break;
			case 224u:
				MasterCharId = _1.ReadInt32();
				break;
			case 232u:
				KillCharacterEnemies = _1.ReadInt32();
				break;
			}
		}
	}
}
