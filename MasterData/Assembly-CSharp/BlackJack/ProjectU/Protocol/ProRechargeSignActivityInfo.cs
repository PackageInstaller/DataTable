using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRechargeSignActivityInfo : IMessage<ProRechargeSignActivityInfo>, IMessage, IEquatable<ProRechargeSignActivityInfo>, IDeepCloneable<ProRechargeSignActivityInfo>
{
	private static readonly MessageParser<ProRechargeSignActivityInfo> _parser = new MessageParser<ProRechargeSignActivityInfo>(() => new ProRechargeSignActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int IsActiveFieldNumber = 2;

	private bool IsActive_;

	public const int ActiveTimeFieldNumber = 3;

	private long ActiveTime_;

	public const int SignedDaysFieldNumber = 4;

	private int SignedDays_;

	public const int LastSignTimeFieldNumber = 5;

	private long LastSignTime_;

	public const int GetRewardsDaysFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_GetRewardsDays_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> GetRewardsDays_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRechargeSignActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(164);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActive
	{
		get
		{
			return IsActive_;
		}
		set
		{
			IsActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ActiveTime
	{
		get
		{
			return ActiveTime_;
		}
		set
		{
			ActiveTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignedDays
	{
		get
		{
			return SignedDays_;
		}
		set
		{
			SignedDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSignTime
	{
		get
		{
			return LastSignTime_;
		}
		set
		{
			LastSignTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GetRewardsDays => GetRewardsDays_;

	[DebuggerNonUserCode]
	public ProRechargeSignActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRechargeSignActivityInfo(ProRechargeSignActivityInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		IsActive_ = _1.IsActive_;
		ActiveTime_ = _1.ActiveTime_;
		SignedDays_ = _1.SignedDays_;
		LastSignTime_ = _1.LastSignTime_;
		GetRewardsDays_ = _1.GetRewardsDays_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRechargeSignActivityInfo Clone()
	{
		return new ProRechargeSignActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRechargeSignActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRechargeSignActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (IsActive != _1.IsActive)
		{
			return false;
		}
		if (ActiveTime != _1.ActiveTime)
		{
			return false;
		}
		if (SignedDays != _1.SignedDays)
		{
			return false;
		}
		if (LastSignTime != _1.LastSignTime)
		{
			return false;
		}
		if (!GetRewardsDays_.Equals(_1.GetRewardsDays_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (ActiveTime != 0L)
		{
			num ^= ActiveTime.GetHashCode();
		}
		if (SignedDays != 0)
		{
			num ^= SignedDays.GetHashCode();
		}
		if (LastSignTime != 0L)
		{
			num ^= LastSignTime.GetHashCode();
		}
		num ^= GetRewardsDays_.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (IsActive)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsActive);
		}
		if (ActiveTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(ActiveTime);
		}
		if (SignedDays != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SignedDays);
		}
		if (LastSignTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(LastSignTime);
		}
		GetRewardsDays_.WriteTo(_1, _repeated_GetRewardsDays_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (IsActive)
		{
			num += 2;
		}
		if (ActiveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ActiveTime);
		}
		if (SignedDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedDays);
		}
		if (LastSignTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSignTime);
		}
		num += GetRewardsDays_.CalculateSize(_repeated_GetRewardsDays_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRechargeSignActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.IsActive)
			{
				IsActive = _1.IsActive;
			}
			if (_1.ActiveTime != 0L)
			{
				ActiveTime = _1.ActiveTime;
			}
			if (_1.SignedDays != 0)
			{
				SignedDays = _1.SignedDays;
			}
			if (_1.LastSignTime != 0L)
			{
				LastSignTime = _1.LastSignTime;
			}
			GetRewardsDays_.Add(_1.GetRewardsDays_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				IsActive = _1.ReadBool();
				break;
			case 24u:
				ActiveTime = _1.ReadInt64();
				break;
			case 32u:
				SignedDays = _1.ReadInt32();
				break;
			case 40u:
				LastSignTime = _1.ReadInt64();
				break;
			case 48u:
			case 50u:
				GetRewardsDays_.AddEntriesFrom(_1, _repeated_GetRewardsDays_codec);
				break;
			}
		}
	}
}
