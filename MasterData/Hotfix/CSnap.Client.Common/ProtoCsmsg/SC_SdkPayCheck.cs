using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SdkPayCheck : IMessage<SC_SdkPayCheck>, IMessage, IEquatable<SC_SdkPayCheck>, IDeepCloneable<SC_SdkPayCheck>
{
	private static readonly MessageParser<SC_SdkPayCheck> _parser = new MessageParser<SC_SdkPayCheck>(() => new SC_SdkPayCheck());

	private UnknownFieldSet _unknownFields;

	public const int RechargeIdFieldNumber = 1;

	private int rechargeId_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SdkPayCheck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SdkPayReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_SdkPayCheck()
	{
	}

	[DebuggerNonUserCode]
	public SC_SdkPayCheck(SC_SdkPayCheck other)
		: this()
	{
		rechargeId_ = other.rechargeId_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SdkPayCheck Clone()
	{
		return new SC_SdkPayCheck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SdkPayCheck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SdkPayCheck other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RechargeId != other.RechargeId)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RechargeId != 0)
		{
			num ^= RechargeId.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (RechargeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RechargeId);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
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
		if (RechargeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeId);
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SdkPayCheck other)
	{
		if (other != null)
		{
			if (other.RechargeId != 0)
			{
				RechargeId = other.RechargeId;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				RechargeId = input.ReadInt32();
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
