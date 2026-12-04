using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_GetPublishTeam : IMessage<SC_GetPublishTeam>, IMessage, IEquatable<SC_GetPublishTeam>, IDeepCloneable<SC_GetPublishTeam>
{
	private static readonly MessageParser<SC_GetPublishTeam> _parser = new MessageParser<SC_GetPublishTeam>(() => new SC_GetPublishTeam());

	private UnknownFieldSet _unknownFields;

	public const int CountFieldNumber = 1;

	private int count_;

	public const int LobbyModeIdFieldNumber = 2;

	private int lobbyModeId_;

	public const int TeamListFieldNumber = 3;

	private static readonly FieldCodec<GameBattleTeamView> _repeated_teamList_codec = FieldCodec.ForMessage(26u, GameBattleTeamView.Parser);

	private readonly RepeatedField<GameBattleTeamView> teamList_ = new RepeatedField<GameBattleTeamView>();

	public const int LobbyModeListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_lobbyModeList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> lobbyModeList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetPublishTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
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
	public RepeatedField<GameBattleTeamView> TeamList => teamList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LobbyModeList => lobbyModeList_;

	[DebuggerNonUserCode]
	public SC_GetPublishTeam()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetPublishTeam(SC_GetPublishTeam other)
		: this()
	{
		count_ = other.count_;
		lobbyModeId_ = other.lobbyModeId_;
		teamList_ = other.teamList_.Clone();
		lobbyModeList_ = other.lobbyModeList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetPublishTeam Clone()
	{
		return new SC_GetPublishTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetPublishTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetPublishTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (!teamList_.Equals(other.teamList_))
		{
			return false;
		}
		if (!lobbyModeList_.Equals(other.lobbyModeList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		num ^= teamList_.GetHashCode();
		num ^= lobbyModeList_.GetHashCode();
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
		if (Count != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Count);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LobbyModeId);
		}
		teamList_.WriteTo(output, _repeated_teamList_codec);
		lobbyModeList_.WriteTo(output, _repeated_lobbyModeList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		num += teamList_.CalculateSize(_repeated_teamList_codec);
		num += lobbyModeList_.CalculateSize(_repeated_lobbyModeList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetPublishTeam other)
	{
		if (other != null)
		{
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			teamList_.Add(other.teamList_);
			lobbyModeList_.Add(other.lobbyModeList_);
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
				Count = input.ReadInt32();
				break;
			case 16u:
				LobbyModeId = input.ReadInt32();
				break;
			case 26u:
				teamList_.AddEntriesFrom(input, _repeated_teamList_codec);
				break;
			case 40u:
			case 42u:
				lobbyModeList_.AddEntriesFrom(input, _repeated_lobbyModeList_codec);
				break;
			}
		}
	}
}
