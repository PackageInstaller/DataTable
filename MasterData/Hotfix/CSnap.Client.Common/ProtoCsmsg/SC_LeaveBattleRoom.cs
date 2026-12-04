using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_LeaveBattleRoom : IMessage<SC_LeaveBattleRoom>, IMessage, IEquatable<SC_LeaveBattleRoom>, IDeepCloneable<SC_LeaveBattleRoom>
{
	private static readonly MessageParser<SC_LeaveBattleRoom> _parser = new MessageParser<SC_LeaveBattleRoom>(() => new SC_LeaveBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int RetLobbyFieldNumber = 2;

	private bool retLobby_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_LeaveBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(26);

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
	public bool RetLobby
	{
		get
		{
			return retLobby_;
		}
		set
		{
			retLobby_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_LeaveBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public SC_LeaveBattleRoom(SC_LeaveBattleRoom other)
		: this()
	{
		errorCode_ = other.errorCode_;
		retLobby_ = other.retLobby_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LeaveBattleRoom Clone()
	{
		return new SC_LeaveBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LeaveBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LeaveBattleRoom other)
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
		if (RetLobby != other.RetLobby)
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
		if (RetLobby)
		{
			num ^= RetLobby.GetHashCode();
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
		if (RetLobby)
		{
			output.WriteRawTag(16);
			output.WriteBool(RetLobby);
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
		if (RetLobby)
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
	public void MergeFrom(SC_LeaveBattleRoom other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.RetLobby)
			{
				RetLobby = other.RetLobby;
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
				RetLobby = input.ReadBool();
				break;
			}
		}
	}
}
