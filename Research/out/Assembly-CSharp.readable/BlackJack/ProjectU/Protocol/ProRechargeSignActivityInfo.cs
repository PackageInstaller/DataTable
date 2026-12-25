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
	public ProRechargeSignActivityInfo(ProRechargeSignActivityInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		IsActive_ = p1.IsActive_;
		ActiveTime_ = p1.ActiveTime_;
		SignedDays_ = p1.SignedDays_;
		LastSignTime_ = p1.LastSignTime_;
		GetRewardsDays_ = p1.GetRewardsDays_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRechargeSignActivityInfo Clone()
	{
		return new ProRechargeSignActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRechargeSignActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRechargeSignActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsActive != p1.IsActive)
		{
			return false;
		}
		if (ActiveTime != p1.ActiveTime)
		{
			return false;
		}
		if (SignedDays != p1.SignedDays)
		{
			return false;
		}
		if (LastSignTime != p1.LastSignTime)
		{
			return false;
		}
		if (!GetRewardsDays_.Equals(p1.GetRewardsDays_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (IsActive)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsActive);
		}
		if (ActiveTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ActiveTime);
		}
		if (SignedDays != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SignedDays);
		}
		if (LastSignTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(LastSignTime);
		}
		GetRewardsDays_.WriteTo(p1, _repeated_GetRewardsDays_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProRechargeSignActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsActive)
			{
				IsActive = p1.IsActive;
			}
			if (p1.ActiveTime != 0L)
			{
				ActiveTime = p1.ActiveTime;
			}
			if (p1.SignedDays != 0)
			{
				SignedDays = p1.SignedDays;
			}
			if (p1.LastSignTime != 0L)
			{
				LastSignTime = p1.LastSignTime;
			}
			GetRewardsDays_.Add(p1.GetRewardsDays_);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				IsActive = p1.ReadBool();
				break;
			case 24u:
				ActiveTime = p1.ReadInt64();
				break;
			case 32u:
				SignedDays = p1.ReadInt32();
				break;
			case 40u:
				LastSignTime = p1.ReadInt64();
				break;
			case 48u:
			case 50u:
				GetRewardsDays_.AddEntriesFrom(p1, _repeated_GetRewardsDays_codec);
				break;
			}
		}
	}
}
