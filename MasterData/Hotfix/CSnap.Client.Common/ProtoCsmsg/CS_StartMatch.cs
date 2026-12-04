using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_StartMatch : IMessage<CS_StartMatch>, IMessage, IEquatable<CS_StartMatch>, IDeepCloneable<CS_StartMatch>
{
	private static readonly MessageParser<CS_StartMatch> _parser = new MessageParser<CS_StartMatch>(() => new CS_StartMatch());

	private UnknownFieldSet _unknownFields;

	public const int DsaAreaIdFieldNumber = 1;

	private int dsaAreaId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_StartMatch> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_StartMatch()
	{
	}

	[DebuggerNonUserCode]
	public CS_StartMatch(CS_StartMatch other)
		: this()
	{
		dsaAreaId_ = other.dsaAreaId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_StartMatch Clone()
	{
		return new CS_StartMatch(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_StartMatch);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_StartMatch other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (DsaAreaId != 0)
		{
			output.WriteRawTag(8);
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
	public void MergeFrom(CS_StartMatch other)
	{
		if (other != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				DsaAreaId = input.ReadInt32();
			}
		}
	}
}
