using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GainLadderTierReward : IMessage<CS_GainLadderTierReward>, IMessage, IEquatable<CS_GainLadderTierReward>, IDeepCloneable<CS_GainLadderTierReward>
{
	private static readonly MessageParser<CS_GainLadderTierReward> _parser = new MessageParser<CS_GainLadderTierReward>(() => new CS_GainLadderTierReward());

	private UnknownFieldSet _unknownFields;

	public const int DanIdFieldNumber = 1;

	private int danId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GainLadderTierReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DanId
	{
		get
		{
			return danId_;
		}
		set
		{
			danId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GainLadderTierReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GainLadderTierReward(CS_GainLadderTierReward other)
		: this()
	{
		danId_ = other.danId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GainLadderTierReward Clone()
	{
		return new CS_GainLadderTierReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GainLadderTierReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GainLadderTierReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DanId != other.DanId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DanId != 0)
		{
			num ^= DanId.GetHashCode();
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
		if (DanId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(DanId);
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
		if (DanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DanId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GainLadderTierReward other)
	{
		if (other != null)
		{
			if (other.DanId != 0)
			{
				DanId = other.DanId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				DanId = input.ReadInt32();
			}
		}
	}
}
