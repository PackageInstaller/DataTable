using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RechargeRebateInfo : IMessage<RechargeRebateInfo>, IMessage, IEquatable<RechargeRebateInfo>, IDeepCloneable<RechargeRebateInfo>
{
	private static readonly MessageParser<RechargeRebateInfo> _parser = new MessageParser<RechargeRebateInfo>(() => new RechargeRebateInfo());

	private UnknownFieldSet _unknownFields;

	public const int RechargeCountFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_rechargeCount_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> rechargeCount_ = new RepeatedField<int>();

	public const int ResetTimeFieldNumber = 2;

	private long resetTime_;

	[DebuggerNonUserCode]
	public static MessageParser<RechargeRebateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityRechargeRebateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RechargeCount => rechargeCount_;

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
	public RechargeRebateInfo()
	{
	}

	[DebuggerNonUserCode]
	public RechargeRebateInfo(RechargeRebateInfo other)
		: this()
	{
		rechargeCount_ = other.rechargeCount_.Clone();
		resetTime_ = other.resetTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RechargeRebateInfo Clone()
	{
		return new RechargeRebateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RechargeRebateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RechargeRebateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rechargeCount_.Equals(other.rechargeCount_))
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
		num ^= rechargeCount_.GetHashCode();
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
		rechargeCount_.WriteTo(output, _repeated_rechargeCount_codec);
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
		num += rechargeCount_.CalculateSize(_repeated_rechargeCount_codec);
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
	public void MergeFrom(RechargeRebateInfo other)
	{
		if (other != null)
		{
			rechargeCount_.Add(other.rechargeCount_);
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
				rechargeCount_.AddEntriesFrom(input, _repeated_rechargeCount_codec);
				break;
			case 16u:
				ResetTime = input.ReadInt64();
				break;
			}
		}
	}
}
