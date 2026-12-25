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
	public ProGuildBattleAttackIndexInfo(ProGuildBattleAttackIndexInfo p1)
		: this()
	{
		AttackIdx_ = p1.AttackIdx_;
		AttackTimes_ = p1.AttackTimes_;
		AttackGuildId_ = p1.AttackGuildId_;
		AttackUserId_ = p1.AttackUserId_;
		AttackUserName_ = p1.AttackUserName_;
		LastRecordInstanceId_ = p1.LastRecordInstanceId_;
		AttackCrystalLostHpPercentList_ = p1.AttackCrystalLostHpPercentList_.Clone();
		AttackCharacterKilledSet_ = p1.AttackCharacterKilledSet_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackIndexInfo Clone()
	{
		return new ProGuildBattleAttackIndexInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleAttackIndexInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleAttackIndexInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AttackIdx != p1.AttackIdx)
		{
			return false;
		}
		if (AttackTimes != p1.AttackTimes)
		{
			return false;
		}
		if (AttackGuildId != p1.AttackGuildId)
		{
			return false;
		}
		if (AttackUserId != p1.AttackUserId)
		{
			return false;
		}
		if (AttackUserName != p1.AttackUserName)
		{
			return false;
		}
		if (LastRecordInstanceId != p1.LastRecordInstanceId)
		{
			return false;
		}
		if (!AttackCrystalLostHpPercentList_.Equals(p1.AttackCrystalLostHpPercentList_))
		{
			return false;
		}
		if (!AttackCharacterKilledSet_.Equals(p1.AttackCharacterKilledSet_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AttackIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AttackIdx);
		}
		if (AttackTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AttackTimes);
		}
		if (AttackGuildId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(AttackGuildId);
		}
		if (AttackUserId.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(AttackUserId);
		}
		if (AttackUserName.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(AttackUserName);
		}
		if (LastRecordInstanceId != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteUInt64(LastRecordInstanceId);
		}
		AttackCrystalLostHpPercentList_.WriteTo(p1, _repeated_AttackCrystalLostHpPercentList_codec);
		AttackCharacterKilledSet_.WriteTo(p1, _repeated_AttackCharacterKilledSet_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGuildBattleAttackIndexInfo p1)
	{
		if (p1 != null)
		{
			if (p1.AttackIdx != 0)
			{
				AttackIdx = p1.AttackIdx;
			}
			if (p1.AttackTimes != 0)
			{
				AttackTimes = p1.AttackTimes;
			}
			if (p1.AttackGuildId != 0L)
			{
				AttackGuildId = p1.AttackGuildId;
			}
			if (p1.AttackUserId.Length != 0)
			{
				AttackUserId = p1.AttackUserId;
			}
			if (p1.AttackUserName.Length != 0)
			{
				AttackUserName = p1.AttackUserName;
			}
			if (p1.LastRecordInstanceId != 0L)
			{
				LastRecordInstanceId = p1.LastRecordInstanceId;
			}
			AttackCrystalLostHpPercentList_.Add(p1.AttackCrystalLostHpPercentList_);
			AttackCharacterKilledSet_.Add(p1.AttackCharacterKilledSet_);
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
				AttackIdx = p1.ReadInt32();
				break;
			case 16u:
				AttackTimes = p1.ReadInt32();
				break;
			case 24u:
				AttackGuildId = p1.ReadUInt64();
				break;
			case 34u:
				AttackUserId = p1.ReadString();
				break;
			case 42u:
				AttackUserName = p1.ReadString();
				break;
			case 48u:
				LastRecordInstanceId = p1.ReadUInt64();
				break;
			case 56u:
			case 58u:
				AttackCrystalLostHpPercentList_.AddEntriesFrom(p1, _repeated_AttackCrystalLostHpPercentList_codec);
				break;
			case 64u:
			case 66u:
				AttackCharacterKilledSet_.AddEntriesFrom(p1, _repeated_AttackCharacterKilledSet_codec);
				break;
			}
		}
	}
}
