using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_QueryPerformanceHistory : IMessage<CS_QueryPerformanceHistory>, IMessage, IEquatable<CS_QueryPerformanceHistory>, IDeepCloneable<CS_QueryPerformanceHistory>
{
	private static readonly MessageParser<CS_QueryPerformanceHistory> _parser = new MessageParser<CS_QueryPerformanceHistory>(() => new CS_QueryPerformanceHistory());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int ModeIdFieldNumber = 2;

	private int modeId_;

	public const int StartIndexFieldNumber = 3;

	private int startIndex_;

	public const int EndIndexFieldNumber = 4;

	private int endIndex_;

	public const int LobbyModeIdFieldNumber = 5;

	private int lobbyModeId_;

	public const int GameModeLobbyGroupIdFieldNumber = 6;

	private int gameModeLobbyGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_QueryPerformanceHistory> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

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
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndIndex
	{
		get
		{
			return endIndex_;
		}
		set
		{
			endIndex_ = value;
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
	public int GameModeLobbyGroupId
	{
		get
		{
			return gameModeLobbyGroupId_;
		}
		set
		{
			gameModeLobbyGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_QueryPerformanceHistory()
	{
	}

	[DebuggerNonUserCode]
	public CS_QueryPerformanceHistory(CS_QueryPerformanceHistory other)
		: this()
	{
		userId_ = other.userId_;
		modeId_ = other.modeId_;
		startIndex_ = other.startIndex_;
		endIndex_ = other.endIndex_;
		lobbyModeId_ = other.lobbyModeId_;
		gameModeLobbyGroupId_ = other.gameModeLobbyGroupId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_QueryPerformanceHistory Clone()
	{
		return new CS_QueryPerformanceHistory(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_QueryPerformanceHistory);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_QueryPerformanceHistory other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (ModeId != other.ModeId)
		{
			return false;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (EndIndex != other.EndIndex)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (GameModeLobbyGroupId != other.GameModeLobbyGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (EndIndex != 0)
		{
			num ^= EndIndex.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (GameModeLobbyGroupId != 0)
		{
			num ^= GameModeLobbyGroupId.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ModeId);
		}
		if (StartIndex != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(StartIndex);
		}
		if (EndIndex != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(EndIndex);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(LobbyModeId);
		}
		if (GameModeLobbyGroupId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(GameModeLobbyGroupId);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (EndIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndIndex);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (GameModeLobbyGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameModeLobbyGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_QueryPerformanceHistory other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.EndIndex != 0)
			{
				EndIndex = other.EndIndex;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.GameModeLobbyGroupId != 0)
			{
				GameModeLobbyGroupId = other.GameModeLobbyGroupId;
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
				UserId = input.ReadUInt32();
				break;
			case 16u:
				ModeId = input.ReadInt32();
				break;
			case 24u:
				StartIndex = input.ReadInt32();
				break;
			case 32u:
				EndIndex = input.ReadInt32();
				break;
			case 40u:
				LobbyModeId = input.ReadInt32();
				break;
			case 48u:
				GameModeLobbyGroupId = input.ReadInt32();
				break;
			}
		}
	}
}
