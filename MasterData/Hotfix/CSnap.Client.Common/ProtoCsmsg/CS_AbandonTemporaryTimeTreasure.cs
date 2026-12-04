using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_AbandonTemporaryTimeTreasure : IMessage<CS_AbandonTemporaryTimeTreasure>, IMessage, IEquatable<CS_AbandonTemporaryTimeTreasure>, IDeepCloneable<CS_AbandonTemporaryTimeTreasure>
{
	private static readonly MessageParser<CS_AbandonTemporaryTimeTreasure> _parser = new MessageParser<CS_AbandonTemporaryTimeTreasure>(() => new CS_AbandonTemporaryTimeTreasure());

	private UnknownFieldSet _unknownFields;

	public const int TreasureChestIdFieldNumber = 1;

	private int treasureChestId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_AbandonTemporaryTimeTreasure> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TreasureChestId
	{
		get
		{
			return treasureChestId_;
		}
		set
		{
			treasureChestId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_AbandonTemporaryTimeTreasure()
	{
	}

	[DebuggerNonUserCode]
	public CS_AbandonTemporaryTimeTreasure(CS_AbandonTemporaryTimeTreasure other)
		: this()
	{
		treasureChestId_ = other.treasureChestId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_AbandonTemporaryTimeTreasure Clone()
	{
		return new CS_AbandonTemporaryTimeTreasure(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_AbandonTemporaryTimeTreasure);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_AbandonTemporaryTimeTreasure other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreasureChestId != other.TreasureChestId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TreasureChestId != 0)
		{
			num ^= TreasureChestId.GetHashCode();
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
		if (TreasureChestId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TreasureChestId);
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
		if (TreasureChestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureChestId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_AbandonTemporaryTimeTreasure other)
	{
		if (other != null)
		{
			if (other.TreasureChestId != 0)
			{
				TreasureChestId = other.TreasureChestId;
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
				TreasureChestId = input.ReadInt32();
			}
		}
	}
}
