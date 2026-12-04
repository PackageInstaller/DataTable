using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class ReputationBase : IMessage<ReputationBase>, IMessage, IEquatable<ReputationBase>, IDeepCloneable<ReputationBase>
{
	private static readonly MessageParser<ReputationBase> _parser = new MessageParser<ReputationBase>(() => new ReputationBase());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int EffectiveTimeFieldNumber = 3;

	private long effectiveTime_;

	public const int ExpirationTimeFieldNumber = 4;

	private long expirationTime_;

	public const int SettlementGuidFieldNumber = 5;

	private ulong settlementGuid_;

	public const int BattleIdFieldNumber = 6;

	private int battleId_;

	public const int GuidFieldNumber = 7;

	private ulong guid_;

	public const int NotifiedFieldNumber = 8;

	private bool notified_;

	[DebuggerNonUserCode]
	public static MessageParser<ReputationBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EffectiveTime
	{
		get
		{
			return effectiveTime_;
		}
		set
		{
			effectiveTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpirationTime
	{
		get
		{
			return expirationTime_;
		}
		set
		{
			expirationTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong SettlementGuid
	{
		get
		{
			return settlementGuid_;
		}
		set
		{
			settlementGuid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong Guid
	{
		get
		{
			return guid_;
		}
		set
		{
			guid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Notified
	{
		get
		{
			return notified_;
		}
		set
		{
			notified_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReputationBase()
	{
	}

	[DebuggerNonUserCode]
	public ReputationBase(ReputationBase other)
		: this()
	{
		id_ = other.id_;
		effectiveTime_ = other.effectiveTime_;
		expirationTime_ = other.expirationTime_;
		settlementGuid_ = other.settlementGuid_;
		battleId_ = other.battleId_;
		guid_ = other.guid_;
		notified_ = other.notified_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReputationBase Clone()
	{
		return new ReputationBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ReputationBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReputationBase other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (EffectiveTime != other.EffectiveTime)
		{
			return false;
		}
		if (ExpirationTime != other.ExpirationTime)
		{
			return false;
		}
		if (SettlementGuid != other.SettlementGuid)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (Guid != other.Guid)
		{
			return false;
		}
		if (Notified != other.Notified)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (EffectiveTime != 0L)
		{
			num ^= EffectiveTime.GetHashCode();
		}
		if (ExpirationTime != 0L)
		{
			num ^= ExpirationTime.GetHashCode();
		}
		if (SettlementGuid != 0L)
		{
			num ^= SettlementGuid.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
		}
		if (Notified)
		{
			num ^= Notified.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		if (EffectiveTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(EffectiveTime);
		}
		if (ExpirationTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ExpirationTime);
		}
		if (SettlementGuid != 0L)
		{
			output.WriteRawTag(40);
			output.WriteUInt64(SettlementGuid);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(BattleId);
		}
		if (Guid != 0L)
		{
			output.WriteRawTag(56);
			output.WriteUInt64(Guid);
		}
		if (Notified)
		{
			output.WriteRawTag(64);
			output.WriteBool(Notified);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (EffectiveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EffectiveTime);
		}
		if (ExpirationTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpirationTime);
		}
		if (SettlementGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SettlementGuid);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
		}
		if (Notified)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReputationBase other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.EffectiveTime != 0L)
			{
				EffectiveTime = other.EffectiveTime;
			}
			if (other.ExpirationTime != 0L)
			{
				ExpirationTime = other.ExpirationTime;
			}
			if (other.SettlementGuid != 0L)
			{
				SettlementGuid = other.SettlementGuid;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
			}
			if (other.Notified)
			{
				Notified = other.Notified;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Id = input.ReadInt32();
				break;
			case 24u:
				EffectiveTime = input.ReadInt64();
				break;
			case 32u:
				ExpirationTime = input.ReadInt64();
				break;
			case 40u:
				SettlementGuid = input.ReadUInt64();
				break;
			case 48u:
				BattleId = input.ReadInt32();
				break;
			case 56u:
				Guid = input.ReadUInt64();
				break;
			case 64u:
				Notified = input.ReadBool();
				break;
			}
		}
	}
}
