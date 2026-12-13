using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianBookDialogueCompleteAck : IMessage<BaoQingTianBookDialogueCompleteAck>, IMessage, IEquatable<BaoQingTianBookDialogueCompleteAck>, IDeepCloneable<BaoQingTianBookDialogueCompleteAck>
{
	private static readonly MessageParser<BaoQingTianBookDialogueCompleteAck> _parser = new MessageParser<BaoQingTianBookDialogueCompleteAck>(() => new BaoQingTianBookDialogueCompleteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BookDialogueIdFieldNumber = 2;

	private int BookDialogueId_;

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianBookDialogueCompleteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BookDialogueId
	{
		get
		{
			return BookDialogueId_;
		}
		set
		{
			BookDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BaoQingTianBookDialogueCompleteAck()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianBookDialogueCompleteAck(BaoQingTianBookDialogueCompleteAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BookDialogueId_ = _1.BookDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianBookDialogueCompleteAck Clone()
	{
		return new BaoQingTianBookDialogueCompleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BaoQingTianBookDialogueCompleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianBookDialogueCompleteAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (BookDialogueId != _1.BookDialogueId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BookDialogueId != 0)
		{
			num ^= BookDialogueId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (BookDialogueId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BookDialogueId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BookDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BookDialogueId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BaoQingTianBookDialogueCompleteAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.BookDialogueId != 0)
			{
				BookDialogueId = _1.BookDialogueId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				BookDialogueId = _1.ReadInt32();
				break;
			}
		}
	}
}
