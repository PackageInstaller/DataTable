using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ItemTreasureBoxAutoDecomposeReq : IMessage<ItemTreasureBoxAutoDecomposeReq>, IMessage, IEquatable<ItemTreasureBoxAutoDecomposeReq>, IDeepCloneable<ItemTreasureBoxAutoDecomposeReq>
{
	private static readonly MessageParser<ItemTreasureBoxAutoDecomposeReq> _parser = new MessageParser<ItemTreasureBoxAutoDecomposeReq>(() => new ItemTreasureBoxAutoDecomposeReq());

	private UnknownFieldSet _unknownFields;

	[DebuggerNonUserCode]
	public static MessageParser<ItemTreasureBoxAutoDecomposeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ItemTreasureBoxAutoDecomposeReq()
	{
	}

	[DebuggerNonUserCode]
	public ItemTreasureBoxAutoDecomposeReq(ItemTreasureBoxAutoDecomposeReq _1)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemTreasureBoxAutoDecomposeReq Clone()
	{
		return new ItemTreasureBoxAutoDecomposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ItemTreasureBoxAutoDecomposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemTreasureBoxAutoDecomposeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemTreasureBoxAutoDecomposeReq _1)
	{
		if (_1 != null)
		{
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		while (_1.ReadTag() != 0)
		{
			_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
		}
	}
}
