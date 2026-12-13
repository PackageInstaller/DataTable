using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianBookDialogueCompleteReq : IMessage<BaoQingTianBookDialogueCompleteReq>, IMessage, IEquatable<BaoQingTianBookDialogueCompleteReq>, IDeepCloneable<BaoQingTianBookDialogueCompleteReq>
{
	private static readonly MessageParser<BaoQingTianBookDialogueCompleteReq> _parser = new MessageParser<BaoQingTianBookDialogueCompleteReq>(() => new BaoQingTianBookDialogueCompleteReq());

	private UnknownFieldSet _unknownFields;

	public const int BookDialogueIdFieldNumber = 1;

	private int BookDialogueId_;

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianBookDialogueCompleteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BaoQingTianBookDialogueCompleteReq()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianBookDialogueCompleteReq(BaoQingTianBookDialogueCompleteReq _1)
		: this()
	{
		BookDialogueId_ = _1.BookDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianBookDialogueCompleteReq Clone()
	{
		return new BaoQingTianBookDialogueCompleteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BaoQingTianBookDialogueCompleteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianBookDialogueCompleteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (BookDialogueId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(BaoQingTianBookDialogueCompleteReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				BookDialogueId = _1.ReadInt32();
			}
		}
	}
}
