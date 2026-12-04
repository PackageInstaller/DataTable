using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyTemporaryTimeTreasureId : IMessage<SC_NotifyTemporaryTimeTreasureId>, IMessage, IEquatable<SC_NotifyTemporaryTimeTreasureId>, IDeepCloneable<SC_NotifyTemporaryTimeTreasureId>
{
	private static readonly MessageParser<SC_NotifyTemporaryTimeTreasureId> _parser = new MessageParser<SC_NotifyTemporaryTimeTreasureId>(() => new SC_NotifyTemporaryTimeTreasureId());

	private UnknownFieldSet _unknownFields;

	public const int TreasureChestIdFieldNumber = 1;

	private int treasureChestId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyTemporaryTimeTreasureId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(3);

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
	public SC_NotifyTemporaryTimeTreasureId()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyTemporaryTimeTreasureId(SC_NotifyTemporaryTimeTreasureId other)
		: this()
	{
		treasureChestId_ = other.treasureChestId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyTemporaryTimeTreasureId Clone()
	{
		return new SC_NotifyTemporaryTimeTreasureId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyTemporaryTimeTreasureId);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyTemporaryTimeTreasureId other)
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
	public void MergeFrom(SC_NotifyTemporaryTimeTreasureId other)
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
