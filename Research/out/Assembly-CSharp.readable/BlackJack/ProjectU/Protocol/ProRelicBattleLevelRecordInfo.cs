using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRelicBattleLevelRecordInfo : IMessage<ProRelicBattleLevelRecordInfo>, IMessage, IEquatable<ProRelicBattleLevelRecordInfo>, IDeepCloneable<ProRelicBattleLevelRecordInfo>
{
	private static readonly MessageParser<ProRelicBattleLevelRecordInfo> _parser = new MessageParser<ProRelicBattleLevelRecordInfo>(() => new ProRelicBattleLevelRecordInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int CharInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(18u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int RelicIdFieldNumber = 3;

	private int RelicId_;

	public const int RelicCharIdFieldNumber = 4;

	private int RelicCharId_;

	public const int DamageFieldNumber = 5;

	private int Damage_;

	public const int SkillIdFieldNumber = 6;

	private int SkillId_;

	public const int SkillDamageFieldNumber = 7;

	private int SkillDamage_;

	public const int CompleteAchIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_CompleteAchIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> CompleteAchIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRelicBattleLevelRecordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public int RelicId
	{
		get
		{
			return RelicId_;
		}
		set
		{
			RelicId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelicCharId
	{
		get
		{
			return RelicCharId_;
		}
		set
		{
			RelicCharId_ = value;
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
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillDamage
	{
		get
		{
			return SkillDamage_;
		}
		set
		{
			SkillDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteAchIds => CompleteAchIds_;

	[DebuggerNonUserCode]
	public ProRelicBattleLevelRecordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelRecordInfo(ProRelicBattleLevelRecordInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		CharInfos_ = p1.CharInfos_.Clone();
		RelicId_ = p1.RelicId_;
		RelicCharId_ = p1.RelicCharId_;
		Damage_ = p1.Damage_;
		SkillId_ = p1.SkillId_;
		SkillDamage_ = p1.SkillDamage_;
		CompleteAchIds_ = p1.CompleteAchIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelRecordInfo Clone()
	{
		return new ProRelicBattleLevelRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRelicBattleLevelRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (RelicId != p1.RelicId)
		{
			return false;
		}
		if (RelicCharId != p1.RelicCharId)
		{
			return false;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (SkillDamage != p1.SkillDamage)
		{
			return false;
		}
		if (!CompleteAchIds_.Equals(p1.CompleteAchIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= CharInfos_.GetHashCode();
		if (RelicId != 0)
		{
			num ^= RelicId.GetHashCode();
		}
		if (RelicCharId != 0)
		{
			num ^= RelicCharId.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (SkillDamage != 0)
		{
			num ^= SkillDamage.GetHashCode();
		}
		num ^= CompleteAchIds_.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		if (RelicId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RelicId);
		}
		if (RelicCharId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RelicCharId);
		}
		if (Damage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Damage);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SkillId);
		}
		if (SkillDamage != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SkillDamage);
		}
		CompleteAchIds_.WriteTo(p1, _repeated_CompleteAchIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (RelicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelicId);
		}
		if (RelicCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelicCharId);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (SkillDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillDamage);
		}
		num += CompleteAchIds_.CalculateSize(_repeated_CompleteAchIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRelicBattleLevelRecordInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			CharInfos_.Add(p1.CharInfos_);
			if (p1.RelicId != 0)
			{
				RelicId = p1.RelicId;
			}
			if (p1.RelicCharId != 0)
			{
				RelicCharId = p1.RelicCharId;
			}
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.SkillDamage != 0)
			{
				SkillDamage = p1.SkillDamage;
			}
			CompleteAchIds_.Add(p1.CompleteAchIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				LevelId = p1.ReadInt32();
				break;
			case 18u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 24u:
				RelicId = p1.ReadInt32();
				break;
			case 32u:
				RelicCharId = p1.ReadInt32();
				break;
			case 40u:
				Damage = p1.ReadInt32();
				break;
			case 48u:
				SkillId = p1.ReadInt32();
				break;
			case 56u:
				SkillDamage = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				CompleteAchIds_.AddEntriesFrom(p1, _repeated_CompleteAchIds_codec);
				break;
			}
		}
	}
}
