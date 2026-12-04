using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDsaBattle;

public sealed class battle_stb_join_room : IMessage<battle_stb_join_room>, IMessage, IEquatable<battle_stb_join_room>, IDeepCloneable<battle_stb_join_room>
{
	private static readonly MessageParser<battle_stb_join_room> _parser = new MessageParser<battle_stb_join_room>(() => new battle_stb_join_room());

	private UnknownFieldSet _unknownFields;

	public const int PlayersFieldNumber = 1;

	private static readonly FieldCodec<player_join_room> _repeated_players_codec = FieldCodec.ForMessage(10u, player_join_room.Parser);

	private readonly RepeatedField<player_join_room> players_ = new RepeatedField<player_join_room>();

	[DebuggerNonUserCode]
	public static MessageParser<battle_stb_join_room> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaBattleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<player_join_room> Players => players_;

	[DebuggerNonUserCode]
	public battle_stb_join_room()
	{
	}

	[DebuggerNonUserCode]
	public battle_stb_join_room(battle_stb_join_room other)
		: this()
	{
		players_ = other.players_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public battle_stb_join_room Clone()
	{
		return new battle_stb_join_room(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as battle_stb_join_room);
	}

	[DebuggerNonUserCode]
	public bool Equals(battle_stb_join_room other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!players_.Equals(other.players_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= players_.GetHashCode();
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
		players_.WriteTo(output, _repeated_players_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += players_.CalculateSize(_repeated_players_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(battle_stb_join_room other)
	{
		if (other != null)
		{
			players_.Add(other.players_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				players_.AddEntriesFrom(input, _repeated_players_codec);
			}
		}
	}
}
