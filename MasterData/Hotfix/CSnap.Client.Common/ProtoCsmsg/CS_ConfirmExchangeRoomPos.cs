using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ConfirmExchangeRoomPos : IMessage<CS_ConfirmExchangeRoomPos>, IMessage, IEquatable<CS_ConfirmExchangeRoomPos>, IDeepCloneable<CS_ConfirmExchangeRoomPos>
{
	private static readonly MessageParser<CS_ConfirmExchangeRoomPos> _parser = new MessageParser<CS_ConfirmExchangeRoomPos>(() => new CS_ConfirmExchangeRoomPos());

	private UnknownFieldSet _unknownFields;

	public const int LaunchPosIndexFieldNumber = 1;

	private int launchPosIndex_;

	public const int AgreeFieldNumber = 2;

	private bool agree_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ConfirmExchangeRoomPos> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LaunchPosIndex
	{
		get
		{
			return launchPosIndex_;
		}
		set
		{
			launchPosIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Agree
	{
		get
		{
			return agree_;
		}
		set
		{
			agree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ConfirmExchangeRoomPos()
	{
	}

	[DebuggerNonUserCode]
	public CS_ConfirmExchangeRoomPos(CS_ConfirmExchangeRoomPos other)
		: this()
	{
		launchPosIndex_ = other.launchPosIndex_;
		agree_ = other.agree_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ConfirmExchangeRoomPos Clone()
	{
		return new CS_ConfirmExchangeRoomPos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ConfirmExchangeRoomPos);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ConfirmExchangeRoomPos other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LaunchPosIndex != other.LaunchPosIndex)
		{
			return false;
		}
		if (Agree != other.Agree)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LaunchPosIndex != 0)
		{
			num ^= LaunchPosIndex.GetHashCode();
		}
		if (Agree)
		{
			num ^= Agree.GetHashCode();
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
		if (LaunchPosIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(LaunchPosIndex);
		}
		if (Agree)
		{
			output.WriteRawTag(16);
			output.WriteBool(Agree);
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
		if (LaunchPosIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LaunchPosIndex);
		}
		if (Agree)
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
	public void MergeFrom(CS_ConfirmExchangeRoomPos other)
	{
		if (other != null)
		{
			if (other.LaunchPosIndex != 0)
			{
				LaunchPosIndex = other.LaunchPosIndex;
			}
			if (other.Agree)
			{
				Agree = other.Agree;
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
				LaunchPosIndex = input.ReadInt32();
				break;
			case 16u:
				Agree = input.ReadBool();
				break;
			}
		}
	}
}
