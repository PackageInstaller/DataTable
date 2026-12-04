using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_AbandonTemporaryTimeTreasure : IMessage<SC_AbandonTemporaryTimeTreasure>, IMessage, IEquatable<SC_AbandonTemporaryTimeTreasure>, IDeepCloneable<SC_AbandonTemporaryTimeTreasure>
{
	private static readonly MessageParser<SC_AbandonTemporaryTimeTreasure> _parser = new MessageParser<SC_AbandonTemporaryTimeTreasure>(() => new SC_AbandonTemporaryTimeTreasure());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int TreasureChestIdFieldNumber = 2;

	private int treasureChestId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_AbandonTemporaryTimeTreasure> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public SC_AbandonTemporaryTimeTreasure()
	{
	}

	[DebuggerNonUserCode]
	public SC_AbandonTemporaryTimeTreasure(SC_AbandonTemporaryTimeTreasure other)
		: this()
	{
		errorCode_ = other.errorCode_;
		treasureChestId_ = other.treasureChestId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_AbandonTemporaryTimeTreasure Clone()
	{
		return new SC_AbandonTemporaryTimeTreasure(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_AbandonTemporaryTimeTreasure);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_AbandonTemporaryTimeTreasure other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (TreasureChestId != 0)
		{
			output.WriteRawTag(16);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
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
	public void MergeFrom(SC_AbandonTemporaryTimeTreasure other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				TreasureChestId = input.ReadInt32();
				break;
			}
		}
	}
}
