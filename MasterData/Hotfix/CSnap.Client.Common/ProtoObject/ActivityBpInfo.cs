using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityBpInfo : IMessage<ActivityBpInfo>, IMessage, IEquatable<ActivityBpInfo>, IDeepCloneable<ActivityBpInfo>
{
	private static readonly MessageParser<ActivityBpInfo> _parser = new MessageParser<ActivityBpInfo>(() => new ActivityBpInfo());

	private UnknownFieldSet _unknownFields;

	public const int BpIdFieldNumber = 1;

	private int bpId_;

	public const int HasGainedLevelFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_hasGainedLevel_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> hasGainedLevel_ = new RepeatedField<int>();

	public const int OwnFieldNumber = 3;

	private bool own_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityBpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BpId
	{
		get
		{
			return bpId_;
		}
		set
		{
			bpId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HasGainedLevel => hasGainedLevel_;

	[DebuggerNonUserCode]
	public bool Own
	{
		get
		{
			return own_;
		}
		set
		{
			own_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityBpInfo()
	{
	}

	[DebuggerNonUserCode]
	public ActivityBpInfo(ActivityBpInfo other)
		: this()
	{
		bpId_ = other.bpId_;
		hasGainedLevel_ = other.hasGainedLevel_.Clone();
		own_ = other.own_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityBpInfo Clone()
	{
		return new ActivityBpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityBpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityBpInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BpId != other.BpId)
		{
			return false;
		}
		if (!hasGainedLevel_.Equals(other.hasGainedLevel_))
		{
			return false;
		}
		if (Own != other.Own)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BpId != 0)
		{
			num ^= BpId.GetHashCode();
		}
		num ^= hasGainedLevel_.GetHashCode();
		if (Own)
		{
			num ^= Own.GetHashCode();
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
		if (BpId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(BpId);
		}
		hasGainedLevel_.WriteTo(output, _repeated_hasGainedLevel_codec);
		if (Own)
		{
			output.WriteRawTag(24);
			output.WriteBool(Own);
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
		if (BpId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BpId);
		}
		num += hasGainedLevel_.CalculateSize(_repeated_hasGainedLevel_codec);
		if (Own)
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
	public void MergeFrom(ActivityBpInfo other)
	{
		if (other != null)
		{
			if (other.BpId != 0)
			{
				BpId = other.BpId;
			}
			hasGainedLevel_.Add(other.hasGainedLevel_);
			if (other.Own)
			{
				Own = other.Own;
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
				BpId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				hasGainedLevel_.AddEntriesFrom(input, _repeated_hasGainedLevel_codec);
				break;
			case 24u:
				Own = input.ReadBool();
				break;
			}
		}
	}
}
