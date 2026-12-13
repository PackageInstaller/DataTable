using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleAttackBattleInfo : IMessage<ProGuildBattleAttackBattleInfo>, IMessage, IEquatable<ProGuildBattleAttackBattleInfo>, IDeepCloneable<ProGuildBattleAttackBattleInfo>
{
	private static readonly MessageParser<ProGuildBattleAttackBattleInfo> _parser = new MessageParser<ProGuildBattleAttackBattleInfo>(() => new ProGuildBattleAttackBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int TargetGuildIdFieldNumber = 1;

	private ulong TargetGuildId_;

	public const int BattleExpiredTimeFieldNumber = 2;

	private long BattleExpiredTime_;

	public const int FormationInfoFieldNumber = 3;

	private ProGuildBattleDefFormationDetailInfo FormationInfo_;

	public const int AttackIndexInfoFieldNumber = 4;

	private ProGuildBattleAttackIndexInfo AttackIndexInfo_;

	public const int TalentTriggersFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_TalentTriggers_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> TalentTriggers_ = new RepeatedField<int>();

	public const int TalentExtraDropIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_TalentExtraDropIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> TalentExtraDropIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleAttackBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(264);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TargetGuildId
	{
		get
		{
			return TargetGuildId_;
		}
		set
		{
			TargetGuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleExpiredTime
	{
		get
		{
			return BattleExpiredTime_;
		}
		set
		{
			BattleExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationDetailInfo FormationInfo
	{
		get
		{
			return FormationInfo_;
		}
		set
		{
			FormationInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackIndexInfo AttackIndexInfo
	{
		get
		{
			return AttackIndexInfo_;
		}
		set
		{
			AttackIndexInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentTriggers => TalentTriggers_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentExtraDropIds => TalentExtraDropIds_;

	[DebuggerNonUserCode]
	public ProGuildBattleAttackBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackBattleInfo(ProGuildBattleAttackBattleInfo _1)
		: this()
	{
		TargetGuildId_ = _1.TargetGuildId_;
		BattleExpiredTime_ = _1.BattleExpiredTime_;
		FormationInfo_ = ((_1.FormationInfo_ != null) ? _1.FormationInfo_.Clone() : null);
		AttackIndexInfo_ = ((_1.AttackIndexInfo_ != null) ? _1.AttackIndexInfo_.Clone() : null);
		TalentTriggers_ = _1.TalentTriggers_.Clone();
		TalentExtraDropIds_ = _1.TalentExtraDropIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackBattleInfo Clone()
	{
		return new ProGuildBattleAttackBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleAttackBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleAttackBattleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetGuildId != _1.TargetGuildId)
		{
			return false;
		}
		if (BattleExpiredTime != _1.BattleExpiredTime)
		{
			return false;
		}
		if (!object.Equals(FormationInfo, _1.FormationInfo))
		{
			return false;
		}
		if (!object.Equals(AttackIndexInfo, _1.AttackIndexInfo))
		{
			return false;
		}
		if (!TalentTriggers_.Equals(_1.TalentTriggers_))
		{
			return false;
		}
		if (!TalentExtraDropIds_.Equals(_1.TalentExtraDropIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetGuildId != 0L)
		{
			num ^= TargetGuildId.GetHashCode();
		}
		if (BattleExpiredTime != 0L)
		{
			num ^= BattleExpiredTime.GetHashCode();
		}
		if (FormationInfo_ != null)
		{
			num ^= FormationInfo.GetHashCode();
		}
		if (AttackIndexInfo_ != null)
		{
			num ^= AttackIndexInfo.GetHashCode();
		}
		num ^= TalentTriggers_.GetHashCode();
		num ^= TalentExtraDropIds_.GetHashCode();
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
		if (TargetGuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(TargetGuildId);
		}
		if (BattleExpiredTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(BattleExpiredTime);
		}
		if (FormationInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(FormationInfo);
		}
		if (AttackIndexInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(AttackIndexInfo);
		}
		TalentTriggers_.WriteTo(_1, _repeated_TalentTriggers_codec);
		TalentExtraDropIds_.WriteTo(_1, _repeated_TalentExtraDropIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TargetGuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetGuildId);
		}
		if (BattleExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleExpiredTime);
		}
		if (FormationInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FormationInfo);
		}
		if (AttackIndexInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackIndexInfo);
		}
		num += TalentTriggers_.CalculateSize(_repeated_TalentTriggers_codec);
		num += TalentExtraDropIds_.CalculateSize(_repeated_TalentExtraDropIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleAttackBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.TargetGuildId != 0L)
		{
			TargetGuildId = _1.TargetGuildId;
		}
		if (_1.BattleExpiredTime != 0L)
		{
			BattleExpiredTime = _1.BattleExpiredTime;
		}
		if (_1.FormationInfo_ != null)
		{
			if (FormationInfo_ == null)
			{
				FormationInfo_ = new ProGuildBattleDefFormationDetailInfo();
			}
			FormationInfo.MergeFrom(_1.FormationInfo);
		}
		if (_1.AttackIndexInfo_ != null)
		{
			if (AttackIndexInfo_ == null)
			{
				AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
			}
			AttackIndexInfo.MergeFrom(_1.AttackIndexInfo);
		}
		TalentTriggers_.Add(_1.TalentTriggers_);
		TalentExtraDropIds_.Add(_1.TalentExtraDropIds_);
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
				TargetGuildId = _1.ReadUInt64();
				break;
			case 16u:
				BattleExpiredTime = _1.ReadInt64();
				break;
			case 26u:
				if (FormationInfo_ == null)
				{
					FormationInfo_ = new ProGuildBattleDefFormationDetailInfo();
				}
				_1.ReadMessage(FormationInfo_);
				break;
			case 34u:
				if (AttackIndexInfo_ == null)
				{
					AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
				}
				_1.ReadMessage(AttackIndexInfo_);
				break;
			case 40u:
			case 42u:
				TalentTriggers_.AddEntriesFrom(_1, _repeated_TalentTriggers_codec);
				break;
			case 48u:
			case 50u:
				TalentExtraDropIds_.AddEntriesFrom(_1, _repeated_TalentExtraDropIds_codec);
				break;
			}
		}
	}
}
