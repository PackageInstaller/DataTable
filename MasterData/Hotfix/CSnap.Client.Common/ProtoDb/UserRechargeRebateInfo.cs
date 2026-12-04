using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserRechargeRebateInfo : IMessage<UserRechargeRebateInfo>, IMessage, IEquatable<UserRechargeRebateInfo>, IDeepCloneable<UserRechargeRebateInfo>
{
	private static readonly MessageParser<UserRechargeRebateInfo> _parser = new MessageParser<UserRechargeRebateInfo>(() => new UserRechargeRebateInfo());

	private UnknownFieldSet _unknownFields;

	public const int PaidRechargeIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_paidRechargeIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> paidRechargeIds_ = new RepeatedField<int>();

	public const int ResetTimeFieldNumber = 2;

	private long resetTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserRechargeRebateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RechargeRebateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> PaidRechargeIds => paidRechargeIds_;

	[DebuggerNonUserCode]
	public long ResetTime
	{
		get
		{
			return resetTime_;
		}
		set
		{
			resetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserRechargeRebateInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserRechargeRebateInfo(UserRechargeRebateInfo other)
		: this()
	{
		paidRechargeIds_ = other.paidRechargeIds_.Clone();
		resetTime_ = other.resetTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserRechargeRebateInfo Clone()
	{
		return new UserRechargeRebateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserRechargeRebateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserRechargeRebateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!paidRechargeIds_.Equals(other.paidRechargeIds_))
		{
			return false;
		}
		if (ResetTime != other.ResetTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= paidRechargeIds_.GetHashCode();
		if (ResetTime != 0L)
		{
			num ^= ResetTime.GetHashCode();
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
		paidRechargeIds_.WriteTo(output, _repeated_paidRechargeIds_codec);
		if (ResetTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ResetTime);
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
		num += paidRechargeIds_.CalculateSize(_repeated_paidRechargeIds_codec);
		if (ResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ResetTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserRechargeRebateInfo other)
	{
		if (other != null)
		{
			paidRechargeIds_.Add(other.paidRechargeIds_);
			if (other.ResetTime != 0L)
			{
				ResetTime = other.ResetTime;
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
			case 10u:
				paidRechargeIds_.AddEntriesFrom(input, _repeated_paidRechargeIds_codec);
				break;
			case 16u:
				ResetTime = input.ReadInt64();
				break;
			}
		}
	}
}
