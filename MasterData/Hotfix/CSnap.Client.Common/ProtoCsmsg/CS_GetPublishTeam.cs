using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetPublishTeam : IMessage<CS_GetPublishTeam>, IMessage, IEquatable<CS_GetPublishTeam>, IDeepCloneable<CS_GetPublishTeam>
{
	private static readonly MessageParser<CS_GetPublishTeam> _parser = new MessageParser<CS_GetPublishTeam>(() => new CS_GetPublishTeam());

	private UnknownFieldSet _unknownFields;

	public const int CountFieldNumber = 1;

	private int count_;

	public const int LobbyModeIdFieldNumber = 2;

	private int lobbyModeId_;

	public const int JoinCondFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_joinCond_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> joinCond_ = new MapField<int, int>();

	public const int SortWayFieldNumber = 4;

	private int sortWay_;

	public const int LobbyModeListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_lobbyModeList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> lobbyModeList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetPublishTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(23);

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
	public MapField<int, int> JoinCond => joinCond_;

	[DebuggerNonUserCode]
	public int SortWay
	{
		get
		{
			return sortWay_;
		}
		set
		{
			sortWay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LobbyModeList => lobbyModeList_;

	[DebuggerNonUserCode]
	public CS_GetPublishTeam()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetPublishTeam(CS_GetPublishTeam other)
		: this()
	{
		count_ = other.count_;
		lobbyModeId_ = other.lobbyModeId_;
		joinCond_ = other.joinCond_.Clone();
		sortWay_ = other.sortWay_;
		lobbyModeList_ = other.lobbyModeList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetPublishTeam Clone()
	{
		return new CS_GetPublishTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetPublishTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetPublishTeam other)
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
		if (!JoinCond.Equals(other.JoinCond))
		{
			return false;
		}
		if (SortWay != other.SortWay)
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
		num ^= JoinCond.GetHashCode();
		if (SortWay != 0)
		{
			num ^= SortWay.GetHashCode();
		}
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
		joinCond_.WriteTo(output, _map_joinCond_codec);
		if (SortWay != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(SortWay);
		}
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
		num += joinCond_.CalculateSize(_map_joinCond_codec);
		if (SortWay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortWay);
		}
		num += lobbyModeList_.CalculateSize(_repeated_lobbyModeList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetPublishTeam other)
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
			joinCond_.Add(other.joinCond_);
			if (other.SortWay != 0)
			{
				SortWay = other.SortWay;
			}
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
				joinCond_.AddEntriesFrom(input, _map_joinCond_codec);
				break;
			case 32u:
				SortWay = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				lobbyModeList_.AddEntriesFrom(input, _repeated_lobbyModeList_codec);
				break;
			}
		}
	}
}
