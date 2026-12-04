using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDsaBattle;

public sealed class battle_bts_room_entry_forbidden : IMessage<battle_bts_room_entry_forbidden>, IMessage, IEquatable<battle_bts_room_entry_forbidden>, IDeepCloneable<battle_bts_room_entry_forbidden>
{
	private static readonly MessageParser<battle_bts_room_entry_forbidden> _parser = new MessageParser<battle_bts_room_entry_forbidden>(() => new battle_bts_room_entry_forbidden());

	private UnknownFieldSet _unknownFields;

	[DebuggerNonUserCode]
	public static MessageParser<battle_bts_room_entry_forbidden> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaBattleReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public battle_bts_room_entry_forbidden()
	{
	}

	[DebuggerNonUserCode]
	public battle_bts_room_entry_forbidden(battle_bts_room_entry_forbidden other)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public battle_bts_room_entry_forbidden Clone()
	{
		return new battle_bts_room_entry_forbidden(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as battle_bts_room_entry_forbidden);
	}

	[DebuggerNonUserCode]
	public bool Equals(battle_bts_room_entry_forbidden other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(battle_bts_room_entry_forbidden other)
	{
		if (other != null)
		{
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		while (input.ReadTag() != 0)
		{
			_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
		}
	}
}
