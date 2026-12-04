using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDsaBattle;

public sealed class battle_bts_player_terminate_settlement : IMessage<battle_bts_player_terminate_settlement>, IMessage, IEquatable<battle_bts_player_terminate_settlement>, IDeepCloneable<battle_bts_player_terminate_settlement>
{
	private static readonly MessageParser<battle_bts_player_terminate_settlement> _parser = new MessageParser<battle_bts_player_terminate_settlement>(() => new battle_bts_player_terminate_settlement());

	private UnknownFieldSet _unknownFields;

	public const int SettlementFieldNumber = 1;

	private DsSettlement settlement_;

	public const int PlayerIdFieldNumber = 2;

	private uint playerId_;

	[DebuggerNonUserCode]
	public static MessageParser<battle_bts_player_terminate_settlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaBattleReflection.Descriptor.MessageTypes.get_Item(3);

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
	public uint PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public battle_bts_player_terminate_settlement()
	{
	}

	[DebuggerNonUserCode]
	public battle_bts_player_terminate_settlement(battle_bts_player_terminate_settlement other)
		: this()
	{
		settlement_ = ((other.settlement_ != null) ? other.settlement_.Clone() : null);
		playerId_ = other.playerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public battle_bts_player_terminate_settlement Clone()
	{
		return new battle_bts_player_terminate_settlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as battle_bts_player_terminate_settlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(battle_bts_player_terminate_settlement other)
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
		if (PlayerId != other.PlayerId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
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
			output.WriteRawTag(10);
			output.WriteMessage(Settlement);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(PlayerId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PlayerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(battle_bts_player_terminate_settlement other)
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
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (settlement_ == null)
				{
					Settlement = new DsSettlement();
				}
				input.ReadMessage(Settlement);
				break;
			case 16u:
				PlayerId = input.ReadUInt32();
				break;
			}
		}
	}
}
