using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_LeaveBattleRoom : IMessage<CS_LeaveBattleRoom>, IMessage, IEquatable<CS_LeaveBattleRoom>, IDeepCloneable<CS_LeaveBattleRoom>
{
	private static readonly MessageParser<CS_LeaveBattleRoom> _parser = new MessageParser<CS_LeaveBattleRoom>(() => new CS_LeaveBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int RetLobbyFieldNumber = 1;

	private bool retLobby_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_LeaveBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_LeaveBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public CS_LeaveBattleRoom(CS_LeaveBattleRoom other)
		: this()
	{
		retLobby_ = other.retLobby_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_LeaveBattleRoom Clone()
	{
		return new CS_LeaveBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_LeaveBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_LeaveBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (RetLobby)
		{
			output.WriteRawTag(8);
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
	public void MergeFrom(CS_LeaveBattleRoom other)
	{
		if (other != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				RetLobby = input.ReadBool();
			}
		}
	}
}
