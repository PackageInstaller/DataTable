using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_StartMatch : IMessage<SC_StartMatch>, IMessage, IEquatable<SC_StartMatch>, IDeepCloneable<SC_StartMatch>
{
	private static readonly MessageParser<SC_StartMatch> _parser = new MessageParser<SC_StartMatch>(() => new SC_StartMatch());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int DsaAreaIdFieldNumber = 2;

	private int dsaAreaId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_StartMatch> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int DsaAreaId
	{
		get
		{
			return dsaAreaId_;
		}
		set
		{
			dsaAreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_StartMatch()
	{
	}

	[DebuggerNonUserCode]
	public SC_StartMatch(SC_StartMatch other)
		: this()
	{
		errorCode_ = other.errorCode_;
		dsaAreaId_ = other.dsaAreaId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_StartMatch Clone()
	{
		return new SC_StartMatch(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_StartMatch);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_StartMatch other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (DsaAreaId != other.DsaAreaId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (DsaAreaId != 0)
		{
			num ^= DsaAreaId.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (DsaAreaId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(DsaAreaId);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (DsaAreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsaAreaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_StartMatch other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.DsaAreaId != 0)
			{
				DsaAreaId = other.DsaAreaId;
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				DsaAreaId = input.ReadInt32();
				break;
			}
		}
	}
}
