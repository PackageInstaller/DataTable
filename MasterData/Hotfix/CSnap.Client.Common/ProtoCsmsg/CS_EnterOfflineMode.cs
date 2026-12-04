using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_EnterOfflineMode : IMessage<CS_EnterOfflineMode>, IMessage, IEquatable<CS_EnterOfflineMode>, IDeepCloneable<CS_EnterOfflineMode>
{
	private static readonly MessageParser<CS_EnterOfflineMode> _parser = new MessageParser<CS_EnterOfflineMode>(() => new CS_EnterOfflineMode());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 1;

	private int modeId_;

	public const int LobbyModeIdFieldNumber = 2;

	private int lobbyModeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_EnterOfflineMode> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ModeId
	{
		get
		{
			return modeId_;
		}
		set
		{
			modeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_EnterOfflineMode()
	{
	}

	[DebuggerNonUserCode]
	public CS_EnterOfflineMode(CS_EnterOfflineMode other)
		: this()
	{
		modeId_ = other.modeId_;
		lobbyModeId_ = other.lobbyModeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_EnterOfflineMode Clone()
	{
		return new CS_EnterOfflineMode(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_EnterOfflineMode);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_EnterOfflineMode other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModeId != other.ModeId)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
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
		if (ModeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ModeId);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LobbyModeId);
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
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_EnterOfflineMode other)
	{
		if (other != null)
		{
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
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
				ModeId = input.ReadInt32();
				break;
			case 16u:
				LobbyModeId = input.ReadInt32();
				break;
			}
		}
	}
}
