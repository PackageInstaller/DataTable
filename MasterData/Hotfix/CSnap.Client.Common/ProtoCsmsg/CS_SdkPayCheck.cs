using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_SdkPayCheck : IMessage<CS_SdkPayCheck>, IMessage, IEquatable<CS_SdkPayCheck>, IDeepCloneable<CS_SdkPayCheck>
{
	private static readonly MessageParser<CS_SdkPayCheck> _parser = new MessageParser<CS_SdkPayCheck>(() => new CS_SdkPayCheck());

	private UnknownFieldSet _unknownFields;

	public const int RechargeIdFieldNumber = 1;

	private int rechargeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_SdkPayCheck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SdkPayReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CS_SdkPayCheck()
	{
	}

	[DebuggerNonUserCode]
	public CS_SdkPayCheck(CS_SdkPayCheck other)
		: this()
	{
		rechargeId_ = other.rechargeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_SdkPayCheck Clone()
	{
		return new CS_SdkPayCheck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_SdkPayCheck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_SdkPayCheck other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_SdkPayCheck other)
	{
		if (other != null)
		{
			if (other.RechargeId != 0)
			{
				RechargeId = other.RechargeId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				RechargeId = input.ReadInt32();
			}
		}
	}
}
