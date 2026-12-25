using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StorySummaryItemDataReq : IMessage<StorySummaryItemDataReq>, IMessage, IEquatable<StorySummaryItemDataReq>, IDeepCloneable<StorySummaryItemDataReq>
{
	private static readonly MessageParser<StorySummaryItemDataReq> _parser = new MessageParser<StorySummaryItemDataReq>(() => new StorySummaryItemDataReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	[DebuggerNonUserCode]
	public static MessageParser<StorySummaryItemDataReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => StorySummaryReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StorySummaryItemDataReq()
	{
	}

	[DebuggerNonUserCode]
	public StorySummaryItemDataReq(StorySummaryItemDataReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StorySummaryItemDataReq Clone()
	{
		return new StorySummaryItemDataReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StorySummaryItemDataReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(StorySummaryItemDataReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StorySummaryItemDataReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				EntryId = p1.ReadInt32();
			}
		}
	}
}
