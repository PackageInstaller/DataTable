using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ExchangeRoomPos : IMessage<CS_ExchangeRoomPos>, IMessage, IEquatable<CS_ExchangeRoomPos>, IDeepCloneable<CS_ExchangeRoomPos>
{
	private static readonly MessageParser<CS_ExchangeRoomPos> _parser = new MessageParser<CS_ExchangeRoomPos>(() => new CS_ExchangeRoomPos());

	private UnknownFieldSet _unknownFields;

	public const int PosIndexFieldNumber = 1;

	private int posIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ExchangeRoomPos> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PosIndex
	{
		get
		{
			return posIndex_;
		}
		set
		{
			posIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ExchangeRoomPos()
	{
	}

	[DebuggerNonUserCode]
	public CS_ExchangeRoomPos(CS_ExchangeRoomPos other)
		: this()
	{
		posIndex_ = other.posIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ExchangeRoomPos Clone()
	{
		return new CS_ExchangeRoomPos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ExchangeRoomPos);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ExchangeRoomPos other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PosIndex != other.PosIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PosIndex != 0)
		{
			num ^= PosIndex.GetHashCode();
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
		if (PosIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(PosIndex);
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
		if (PosIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ExchangeRoomPos other)
	{
		if (other != null)
		{
			if (other.PosIndex != 0)
			{
				PosIndex = other.PosIndex;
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
				PosIndex = input.ReadInt32();
			}
		}
	}
}
