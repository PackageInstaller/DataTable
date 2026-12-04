using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class UserSettlements : IMessage<UserSettlements>, IMessage, IEquatable<UserSettlements>, IDeepCloneable<UserSettlements>
{
	private static readonly MessageParser<UserSettlements> _parser = new MessageParser<UserSettlements>(() => new UserSettlements());

	private UnknownFieldSet _unknownFields;

	public const int SettlementsFieldNumber = 1;

	private static readonly FieldCodec<RoomSettlement> _repeated_settlements_codec = FieldCodec.ForMessage(10u, RoomSettlement.Parser);

	private readonly RepeatedField<RoomSettlement> settlements_ = new RepeatedField<RoomSettlement>();

	[DebuggerNonUserCode]
	public static MessageParser<UserSettlements> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSettlementReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<RoomSettlement> Settlements => settlements_;

	[DebuggerNonUserCode]
	public UserSettlements()
	{
	}

	[DebuggerNonUserCode]
	public UserSettlements(UserSettlements other)
		: this()
	{
		settlements_ = other.settlements_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSettlements Clone()
	{
		return new UserSettlements(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSettlements);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSettlements other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!settlements_.Equals(other.settlements_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= settlements_.GetHashCode();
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
		settlements_.WriteTo(output, _repeated_settlements_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += settlements_.CalculateSize(_repeated_settlements_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSettlements other)
	{
		if (other != null)
		{
			settlements_.Add(other.settlements_);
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
				settlements_.AddEntriesFrom(input, _repeated_settlements_codec);
			}
		}
	}
}
