using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public sealed class bts_create_room : IMessage<bts_create_room>, IMessage, IEquatable<bts_create_room>, IDeepCloneable<bts_create_room>
{
	private static readonly MessageParser<bts_create_room> _parser = new MessageParser<bts_create_room>(() => new bts_create_room());

	private UnknownFieldSet _unknownFields;

	public const int BattleIdFieldNumber = 1;

	private int battleId_;

	public const int OkFieldNumber = 2;

	private bool ok_;

	[DebuggerNonUserCode]
	public static MessageParser<bts_create_room> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Ok
	{
		get
		{
			return ok_;
		}
		set
		{
			ok_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bts_create_room()
	{
	}

	[DebuggerNonUserCode]
	public bts_create_room(bts_create_room other)
		: this()
	{
		battleId_ = other.battleId_;
		ok_ = other.ok_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public bts_create_room Clone()
	{
		return new bts_create_room(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as bts_create_room);
	}

	[DebuggerNonUserCode]
	public bool Equals(bts_create_room other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (Ok != other.Ok)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (Ok)
		{
			num ^= Ok.GetHashCode();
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
		if (BattleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(BattleId);
		}
		if (Ok)
		{
			output.WriteRawTag(16);
			output.WriteBool(Ok);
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
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (Ok)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(bts_create_room other)
	{
		if (other != null)
		{
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			if (other.Ok)
			{
				Ok = other.Ok;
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
				BattleId = input.ReadInt32();
				break;
			case 16u:
				Ok = input.ReadBool();
				break;
			}
		}
	}
}
