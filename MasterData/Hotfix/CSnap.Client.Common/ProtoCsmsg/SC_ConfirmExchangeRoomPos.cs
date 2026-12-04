using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ConfirmExchangeRoomPos : IMessage<SC_ConfirmExchangeRoomPos>, IMessage, IEquatable<SC_ConfirmExchangeRoomPos>, IDeepCloneable<SC_ConfirmExchangeRoomPos>
{
	private static readonly MessageParser<SC_ConfirmExchangeRoomPos> _parser = new MessageParser<SC_ConfirmExchangeRoomPos>(() => new SC_ConfirmExchangeRoomPos());

	private UnknownFieldSet _unknownFields;

	public const int LaunchPosIndexFieldNumber = 1;

	private int launchPosIndex_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	public const int AgreeFieldNumber = 3;

	private bool agree_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ConfirmExchangeRoomPos> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(22);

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
	public SC_ConfirmExchangeRoomPos()
	{
	}

	[DebuggerNonUserCode]
	public SC_ConfirmExchangeRoomPos(SC_ConfirmExchangeRoomPos other)
		: this()
	{
		launchPosIndex_ = other.launchPosIndex_;
		errorCode_ = other.errorCode_;
		agree_ = other.agree_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ConfirmExchangeRoomPos Clone()
	{
		return new SC_ConfirmExchangeRoomPos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ConfirmExchangeRoomPos);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ConfirmExchangeRoomPos other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
		}
		if (Agree)
		{
			output.WriteRawTag(24);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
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
	public void MergeFrom(SC_ConfirmExchangeRoomPos other)
	{
		if (other != null)
		{
			if (other.LaunchPosIndex != 0)
			{
				LaunchPosIndex = other.LaunchPosIndex;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ErrorCode = input.ReadInt32();
				break;
			case 24u:
				Agree = input.ReadBool();
				break;
			}
		}
	}
}
