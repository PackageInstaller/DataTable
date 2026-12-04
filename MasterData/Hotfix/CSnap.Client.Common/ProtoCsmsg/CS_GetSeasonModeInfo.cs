using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetSeasonModeInfo : IMessage<CS_GetSeasonModeInfo>, IMessage, IEquatable<CS_GetSeasonModeInfo>, IDeepCloneable<CS_GetSeasonModeInfo>
{
	private static readonly MessageParser<CS_GetSeasonModeInfo> _parser = new MessageParser<CS_GetSeasonModeInfo>(() => new CS_GetSeasonModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int ModeIdFieldNumber = 2;

	private int modeId_;

	public const int LobbyModeIdFieldNumber = 3;

	private int lobbyModeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetSeasonModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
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
	public CS_GetSeasonModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetSeasonModeInfo(CS_GetSeasonModeInfo other)
		: this()
	{
		seasonId_ = other.seasonId_;
		modeId_ = other.modeId_;
		lobbyModeId_ = other.lobbyModeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetSeasonModeInfo Clone()
	{
		return new CS_GetSeasonModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetSeasonModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetSeasonModeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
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
		if (SeasonId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SeasonId);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ModeId);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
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
	public void MergeFrom(CS_GetSeasonModeInfo other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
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
				SeasonId = input.ReadInt32();
				break;
			case 16u:
				ModeId = input.ReadInt32();
				break;
			case 24u:
				LobbyModeId = input.ReadInt32();
				break;
			}
		}
	}
}
