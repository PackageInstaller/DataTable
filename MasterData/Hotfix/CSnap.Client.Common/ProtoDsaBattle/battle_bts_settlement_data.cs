using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDsaBattle;

public sealed class battle_bts_settlement_data : IMessage<battle_bts_settlement_data>, IMessage, IEquatable<battle_bts_settlement_data>, IDeepCloneable<battle_bts_settlement_data>
{
	private static readonly MessageParser<battle_bts_settlement_data> _parser = new MessageParser<battle_bts_settlement_data>(() => new battle_bts_settlement_data());

	private UnknownFieldSet _unknownFields;

	public const int SettlementFieldNumber = 10;

	private DsSettlement settlement_;

	[DebuggerNonUserCode]
	public static MessageParser<battle_bts_settlement_data> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaBattleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public DsSettlement Settlement
	{
		get
		{
			return settlement_;
		}
		set
		{
			settlement_ = value;
		}
	}

	[DebuggerNonUserCode]
	public battle_bts_settlement_data()
	{
	}

	[DebuggerNonUserCode]
	public battle_bts_settlement_data(battle_bts_settlement_data other)
		: this()
	{
		settlement_ = ((other.settlement_ != null) ? other.settlement_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public battle_bts_settlement_data Clone()
	{
		return new battle_bts_settlement_data(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as battle_bts_settlement_data);
	}

	[DebuggerNonUserCode]
	public bool Equals(battle_bts_settlement_data other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Settlement, other.Settlement))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (settlement_ != null)
		{
			num ^= Settlement.GetHashCode();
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
		if (settlement_ != null)
		{
			output.WriteRawTag(82);
			output.WriteMessage(Settlement);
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
		if (settlement_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Settlement);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(battle_bts_settlement_data other)
	{
		if (other == null)
		{
			return;
		}
		if (other.settlement_ != null)
		{
			if (settlement_ == null)
			{
				Settlement = new DsSettlement();
			}
			Settlement.MergeFrom(other.Settlement);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (settlement_ == null)
			{
				Settlement = new DsSettlement();
			}
			input.ReadMessage(Settlement);
		}
	}
}
