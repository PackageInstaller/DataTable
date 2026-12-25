using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoLinbaoFragmentExchangeReq : IMessage<FaBaoLinbaoFragmentExchangeReq>, IMessage, IEquatable<FaBaoLinbaoFragmentExchangeReq>, IDeepCloneable<FaBaoLinbaoFragmentExchangeReq>
{
	private static readonly MessageParser<FaBaoLinbaoFragmentExchangeReq> _parser = new MessageParser<FaBaoLinbaoFragmentExchangeReq>(() => new FaBaoLinbaoFragmentExchangeReq());

	private UnknownFieldSet _unknownFields;

	public const int MaterialsFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_Materials_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> Materials_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoLinbaoFragmentExchangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> Materials => Materials_;

	[DebuggerNonUserCode]
	public FaBaoLinbaoFragmentExchangeReq()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoFragmentExchangeReq(FaBaoLinbaoFragmentExchangeReq p1)
		: this()
	{
		Materials_ = p1.Materials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoFragmentExchangeReq Clone()
	{
		return new FaBaoLinbaoFragmentExchangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoLinbaoFragmentExchangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoLinbaoFragmentExchangeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Materials_.Equals(p1.Materials_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Materials_.GetHashCode();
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
		Materials_.WriteTo(p1, _repeated_Materials_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoLinbaoFragmentExchangeReq p1)
	{
		if (p1 != null)
		{
			Materials_.Add(p1.Materials_);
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
				Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
			}
		}
	}
}
