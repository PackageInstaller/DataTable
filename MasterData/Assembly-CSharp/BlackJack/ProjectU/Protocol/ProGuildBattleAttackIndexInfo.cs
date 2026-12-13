using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleAttackIndexInfo : IMessage<ProGuildBattleAttackIndexInfo>, IMessage, IEquatable<ProGuildBattleAttackIndexInfo>, IDeepCloneable<ProGuildBattleAttackIndexInfo>
{
	private static readonly MessageParser<ProGuildBattleAttackIndexInfo> _parser = new MessageParser<ProGuildBattleAttackIndexInfo>(() => new ProGuildBattleAttackIndexInfo());

	private UnknownFieldSet _unknownFields;

	public const int AttackIdxFieldNumber = 1;

	private int AttackIdx_;

	public const int AttackTimesFieldNumber = 2;

	private int AttackTimes_;

	public const int AttackGuildIdFieldNumber = 3;

	private ulong AttackGuildId_;

	public const int AttackUserIdFieldNumber = 4;

	private string AttackUserId_ = "";

	public const int AttackUserNameFieldNumber = 5;

	private string AttackUserName_ = "";

	public const int LastRecordInstanceIdFieldNumber = 6;

	private ulong LastRecordInstanceId_;

	public const int AttackCrystalLostHpPercentListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AttackCrystalLostHpPercentList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> AttackCrystalLostHpPercentList_ = new RepeatedField<int>();

	public const int AttackCharacterKilledSetFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_AttackCharacterKilledSet_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> AttackCharacterKilledSet_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleAttackIndexInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(252);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AttackIdx
	{
		get
		{
			return AttackIdx_;
		}
		set
		{
			AttackIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackTimes
	{
		get
		{
			return AttackTimes_;
		}
		set
		{
			AttackTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong AttackGuildId
	{
		get
		{
			return AttackGuildId_;
		}
		set
		{
			AttackGuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AttackUserId
	{
		get
		{
			return AttackUserId_;
		}
		set
		{
			AttackUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AttackUserName
	{
		get
		{
			return AttackUserName_;
		}
		set
		{
			AttackUserName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ulong LastRecordInstanceId
	{
		get
		{
			return LastRecordInstanceId_;
		}
		set
		{
			LastRecordInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackCrystalLostHpPercentList => AttackCrystalLostHpPercentList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackCharacterKilledSet => AttackCharacterKilledSet_;

	[DebuggerNonUserCode]
	public ProGuildBattleAttackIndexInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackIndexInfo(ProGuildBattleAttackIndexInfo _1)
		: this()
	{
		AttackIdx_ = _1.AttackIdx_;
		AttackTimes_ = _1.AttackTimes_;
		AttackGuildId_ = _1.AttackGuildId_;
		AttackUserId_ = _1.AttackUserId_;
		AttackUserName_ = _1.AttackUserName_;
		LastRecordInstanceId_ = _1.LastRecordInstanceId_;
		AttackCrystalLostHpPercentList_ = _1.AttackCrystalLostHpPercentList_.Clone();
		AttackCharacterKilledSet_ = _1.AttackCharacterKilledSet_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackIndexInfo Clone()
	{
		return new ProGuildBattleAttackIndexInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleAttackIndexInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleAttackIndexInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AttackIdx != _1.AttackIdx)
		{
			return false;
		}
		if (AttackTimes != _1.AttackTimes)
		{
			return false;
		}
		if (AttackGuildId != _1.AttackGuildId)
		{
			return false;
		}
		if (AttackUserId != _1.AttackUserId)
		{
			return false;
		}
		if (AttackUserName != _1.AttackUserName)
		{
			return false;
		}
		if (LastRecordInstanceId != _1.LastRecordInstanceId)
		{
			return false;
		}
		if (!AttackCrystalLostHpPercentList_.Equals(_1.AttackCrystalLostHpPercentList_))
		{
			return false;
		}
		if (!AttackCharacterKilledSet_.Equals(_1.AttackCharacterKilledSet_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AttackIdx != 0)
		{
			num ^= AttackIdx.GetHashCode();
		}
		if (AttackTimes != 0)
		{
			num ^= AttackTimes.GetHashCode();
		}
		if (AttackGuildId != 0L)
		{
			num ^= AttackGuildId.GetHashCode();
		}
		if (AttackUserId.Length != 0)
		{
			num ^= AttackUserId.GetHashCode();
		}
		if (AttackUserName.Length != 0)
		{
			num ^= AttackUserName.GetHashCode();
		}
		if (LastRecordInstanceId != 0L)
		{
			num ^= LastRecordInstanceId.GetHashCode();
		}
		num ^= AttackCrystalLostHpPercentList_.GetHashCode();
		num ^= AttackCharacterKilledSet_.GetHashCode();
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
		if (AttackIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AttackIdx);
		}
		if (AttackTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AttackTimes);
		}
		if (AttackGuildId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(AttackGuildId);
		}
		if (AttackUserId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(AttackUserId);
		}
		if (AttackUserName.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(AttackUserName);
		}
		if (LastRecordInstanceId != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteUInt64(LastRecordInstanceId);
		}
		AttackCrystalLostHpPercentList_.WriteTo(_1, _repeated_AttackCrystalLostHpPercentList_codec);
		AttackCharacterKilledSet_.WriteTo(_1, _repeated_AttackCharacterKilledSet_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AttackIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackIdx);
		}
		if (AttackTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackTimes);
		}
		if (AttackGuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AttackGuildId);
		}
		if (AttackUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttackUserId);
		}
		if (AttackUserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttackUserName);
		}
		if (LastRecordInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LastRecordInstanceId);
		}
		num += AttackCrystalLostHpPercentList_.CalculateSize(_repeated_AttackCrystalLostHpPercentList_codec);
		num += AttackCharacterKilledSet_.CalculateSize(_repeated_AttackCharacterKilledSet_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleAttackIndexInfo _1)
	{
		if (_1 != null)
		{
			if (_1.AttackIdx != 0)
			{
				AttackIdx = _1.AttackIdx;
			}
			if (_1.AttackTimes != 0)
			{
				AttackTimes = _1.AttackTimes;
			}
			if (_1.AttackGuildId != 0L)
			{
				AttackGuildId = _1.AttackGuildId;
			}
			if (_1.AttackUserId.Length != 0)
			{
				AttackUserId = _1.AttackUserId;
			}
			if (_1.AttackUserName.Length != 0)
			{
				AttackUserName = _1.AttackUserName;
			}
			if (_1.LastRecordInstanceId != 0L)
			{
				LastRecordInstanceId = _1.LastRecordInstanceId;
			}
			AttackCrystalLostHpPercentList_.Add(_1.AttackCrystalLostHpPercentList_);
			AttackCharacterKilledSet_.Add(_1.AttackCharacterKilledSet_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				AttackIdx = _1.ReadInt32();
				break;
			case 16u:
				AttackTimes = _1.ReadInt32();
				break;
			case 24u:
				AttackGuildId = _1.ReadUInt64();
				break;
			case 34u:
				AttackUserId = _1.ReadString();
				break;
			case 42u:
				AttackUserName = _1.ReadString();
				break;
			case 48u:
				LastRecordInstanceId = _1.ReadUInt64();
				break;
			case 56u:
			case 58u:
				AttackCrystalLostHpPercentList_.AddEntriesFrom(_1, _repeated_AttackCrystalLostHpPercentList_codec);
				break;
			case 64u:
			case 66u:
				AttackCharacterKilledSet_.AddEntriesFrom(_1, _repeated_AttackCharacterKilledSet_codec);
				break;
			}
		}
	}
}
