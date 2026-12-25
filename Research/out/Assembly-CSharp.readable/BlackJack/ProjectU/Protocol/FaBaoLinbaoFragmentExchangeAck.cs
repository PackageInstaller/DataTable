using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoLinbaoFragmentExchangeAck : IMessage<FaBaoLinbaoFragmentExchangeAck>, IMessage, IEquatable<FaBaoLinbaoFragmentExchangeAck>, IDeepCloneable<FaBaoLinbaoFragmentExchangeAck>
{
	private static readonly MessageParser<FaBaoLinbaoFragmentExchangeAck> _parser = new MessageParser<FaBaoLinbaoFragmentExchangeAck>(() => new FaBaoLinbaoFragmentExchangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MaterialsFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_Materials_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> Materials_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoLinbaoFragmentExchangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(23);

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
	public RepeatedField<ProDictionary> Materials => Materials_;

	[DebuggerNonUserCode]
	public FaBaoLinbaoFragmentExchangeAck()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoFragmentExchangeAck(FaBaoLinbaoFragmentExchangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Materials_ = p1.Materials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoFragmentExchangeAck Clone()
	{
		return new FaBaoLinbaoFragmentExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoLinbaoFragmentExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoLinbaoFragmentExchangeAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoLinbaoFragmentExchangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
				break;
			}
		}
	}
}
