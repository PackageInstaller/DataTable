using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RecycleCharacterFragmentsReq : IMessage<RecycleCharacterFragmentsReq>, IMessage, IEquatable<RecycleCharacterFragmentsReq>, IDeepCloneable<RecycleCharacterFragmentsReq>
{
	private static readonly MessageParser<RecycleCharacterFragmentsReq> _parser = new MessageParser<RecycleCharacterFragmentsReq>(() => new RecycleCharacterFragmentsReq());

	private UnknownFieldSet _unknownFields;

	public const int FragmentsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_Fragments_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> Fragments_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<RecycleCharacterFragmentsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Fragments => Fragments_;

	[DebuggerNonUserCode]
	public RecycleCharacterFragmentsReq()
	{
	}

	[DebuggerNonUserCode]
	public RecycleCharacterFragmentsReq(RecycleCharacterFragmentsReq p1)
		: this()
	{
		Fragments_ = p1.Fragments_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RecycleCharacterFragmentsReq Clone()
	{
		return new RecycleCharacterFragmentsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RecycleCharacterFragmentsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RecycleCharacterFragmentsReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Fragments_.Equals(p1.Fragments_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Fragments_.GetHashCode();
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
		Fragments_.WriteTo(p1, _repeated_Fragments_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Fragments_.CalculateSize(_repeated_Fragments_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RecycleCharacterFragmentsReq p1)
	{
		if (p1 != null)
		{
			Fragments_.Add(p1.Fragments_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Fragments_.AddEntriesFrom(p1, _repeated_Fragments_codec);
			}
		}
	}
}
