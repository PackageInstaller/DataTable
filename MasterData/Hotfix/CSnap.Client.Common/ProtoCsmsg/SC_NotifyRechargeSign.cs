using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyRechargeSign : IMessage<SC_NotifyRechargeSign>, IMessage, IEquatable<SC_NotifyRechargeSign>, IDeepCloneable<SC_NotifyRechargeSign>
{
	private static readonly MessageParser<SC_NotifyRechargeSign> _parser = new MessageParser<SC_NotifyRechargeSign>(() => new SC_NotifyRechargeSign());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int RechargeIdFieldNumber = 2;

	private int rechargeId_;

	public const int SignIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_signIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> signIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyRechargeSign> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SignReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RechargeId
	{
		get
		{
			return rechargeId_;
		}
		set
		{
			rechargeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SignIdList => signIdList_;

	[DebuggerNonUserCode]
	public SC_NotifyRechargeSign()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyRechargeSign(SC_NotifyRechargeSign other)
		: this()
	{
		activityId_ = other.activityId_;
		rechargeId_ = other.rechargeId_;
		signIdList_ = other.signIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyRechargeSign Clone()
	{
		return new SC_NotifyRechargeSign(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyRechargeSign);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyRechargeSign other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (RechargeId != other.RechargeId)
		{
			return false;
		}
		if (!signIdList_.Equals(other.signIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (RechargeId != 0)
		{
			num ^= RechargeId.GetHashCode();
		}
		num ^= signIdList_.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ActivityId);
		}
		if (RechargeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RechargeId);
		}
		signIdList_.WriteTo(output, _repeated_signIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (RechargeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeId);
		}
		num += signIdList_.CalculateSize(_repeated_signIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyRechargeSign other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.RechargeId != 0)
			{
				RechargeId = other.RechargeId;
			}
			signIdList_.Add(other.signIdList_);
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
				ActivityId = input.ReadInt32();
				break;
			case 16u:
				RechargeId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				signIdList_.AddEntriesFrom(input, _repeated_signIdList_codec);
				break;
			}
		}
	}
}
