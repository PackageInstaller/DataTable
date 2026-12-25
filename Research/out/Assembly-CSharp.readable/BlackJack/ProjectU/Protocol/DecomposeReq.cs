using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DecomposeReq : IMessage<DecomposeReq>, IMessage, IEquatable<DecomposeReq>, IDeepCloneable<DecomposeReq>
{
	private static readonly MessageParser<DecomposeReq> _parser = new MessageParser<DecomposeReq>(() => new DecomposeReq());

	private UnknownFieldSet _unknownFields;

	public const int ItemsFieldNumber = 1;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Items_codec = FieldCodec.ForMessage(10u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Items_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<DecomposeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Items => Items_;

	[DebuggerNonUserCode]
	public DecomposeReq()
	{
	}

	[DebuggerNonUserCode]
	public DecomposeReq(DecomposeReq p1)
		: this()
	{
		Items_ = p1.Items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DecomposeReq Clone()
	{
		return new DecomposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DecomposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DecomposeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Items_.Equals(p1.Items_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Items_.GetHashCode();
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
		Items_.WriteTo(p1, _repeated_Items_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DecomposeReq p1)
	{
		if (p1 != null)
		{
			Items_.Add(p1.Items_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Items_.AddEntriesFrom(p1, _repeated_Items_codec);
			}
		}
	}
}
