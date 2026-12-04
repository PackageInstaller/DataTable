using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_EnterOfflineMode : IMessage<SC_EnterOfflineMode>, IMessage, IEquatable<SC_EnterOfflineMode>, IDeepCloneable<SC_EnterOfflineMode>
{
	private static readonly MessageParser<SC_EnterOfflineMode> _parser = new MessageParser<SC_EnterOfflineMode>(() => new SC_EnterOfflineMode());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 1;

	private int modeId_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	public const int LobbyModeIdFieldNumber = 3;

	private int lobbyModeId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_EnterOfflineMode> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(44);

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
	public SC_EnterOfflineMode()
	{
	}

	[DebuggerNonUserCode]
	public SC_EnterOfflineMode(SC_EnterOfflineMode other)
		: this()
	{
		modeId_ = other.modeId_;
		errorCode_ = other.errorCode_;
		lobbyModeId_ = other.lobbyModeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_EnterOfflineMode Clone()
	{
		return new SC_EnterOfflineMode(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_EnterOfflineMode);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_EnterOfflineMode other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(24);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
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
	public void MergeFrom(SC_EnterOfflineMode other)
	{
		if (other != null)
		{
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ErrorCode = input.ReadInt32();
				break;
			case 24u:
				LobbyModeId = input.ReadInt32();
				break;
			}
		}
	}
}
