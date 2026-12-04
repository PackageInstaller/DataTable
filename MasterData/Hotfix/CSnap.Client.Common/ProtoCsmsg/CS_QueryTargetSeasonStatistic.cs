using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_QueryTargetSeasonStatistic : IMessage<CS_QueryTargetSeasonStatistic>, IMessage, IEquatable<CS_QueryTargetSeasonStatistic>, IDeepCloneable<CS_QueryTargetSeasonStatistic>
{
	private static readonly MessageParser<CS_QueryTargetSeasonStatistic> _parser = new MessageParser<CS_QueryTargetSeasonStatistic>(() => new CS_QueryTargetSeasonStatistic());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int SeasonIdFieldNumber = 2;

	private int seasonId_;

	public const int LobbyModeIdFieldNumber = 3;

	private int lobbyModeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_QueryTargetSeasonStatistic> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(8);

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
	public CS_QueryTargetSeasonStatistic()
	{
	}

	[DebuggerNonUserCode]
	public CS_QueryTargetSeasonStatistic(CS_QueryTargetSeasonStatistic other)
		: this()
	{
		userId_ = other.userId_;
		seasonId_ = other.seasonId_;
		lobbyModeId_ = other.lobbyModeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_QueryTargetSeasonStatistic Clone()
	{
		return new CS_QueryTargetSeasonStatistic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_QueryTargetSeasonStatistic);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_QueryTargetSeasonStatistic other)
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
		if (SeasonId != other.SeasonId)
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
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SeasonId);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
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
	public void MergeFrom(CS_QueryTargetSeasonStatistic other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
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
				UserId = input.ReadUInt32();
				break;
			case 16u:
				SeasonId = input.ReadInt32();
				break;
			case 24u:
				LobbyModeId = input.ReadInt32();
				break;
			}
		}
	}
}
