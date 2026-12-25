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
	public BaoQingTianBookDialogueCompleteAck(BaoQingTianBookDialogueCompleteAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BookDialogueId_ = p1.BookDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianBookDialogueCompleteAck Clone()
	{
		return new BaoQingTianBookDialogueCompleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BaoQingTianBookDialogueCompleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianBookDialogueCompleteAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (BookDialogueId != p1.BookDialogueId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BookDialogueId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BookDialogueId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(BaoQingTianBookDialogueCompleteAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BookDialogueId != 0)
			{
				BookDialogueId = p1.BookDialogueId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				BookDialogueId = p1.ReadInt32();
				break;
			}
		}
	}
}
