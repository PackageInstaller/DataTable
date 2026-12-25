using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProInt32List : IMessage<ProInt32List>, IMessage, IEquatable<ProInt32List>, IDeepCloneable<ProInt32List>
{
	private static readonly MessageParser<ProInt32List> _parser = new MessageParser<ProInt32List>(() => new ProInt32List());

	private UnknownFieldSet _unknownFields;

	public const int ValuesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Values_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> Values_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProInt32List> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Values => Values_;

	[DebuggerNonUserCode]
	public ProInt32List()
	{
	}

	[DebuggerNonUserCode]
	public ProInt32List(ProInt32List p1)
		: this()
	{
		Values_ = p1.Values_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInt32List Clone()
	{
		return new ProInt32List(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProInt32List);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInt32List p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Values_.Equals(p1.Values_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Values_.GetHashCode();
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
		Values_.WriteTo(p1, _repeated_Values_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Values_.CalculateSize(_repeated_Values_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProInt32List p1)
	{
		if (p1 != null)
		{
			Values_.Add(p1.Values_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 24 && num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Values_.AddEntriesFrom(p1, _repeated_Values_codec);
			}
		}
	}
}
