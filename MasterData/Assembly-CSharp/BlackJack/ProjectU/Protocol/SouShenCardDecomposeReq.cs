using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardDecomposeReq : IMessage<SouShenCardDecomposeReq>, IMessage, IEquatable<SouShenCardDecomposeReq>, IDeepCloneable<SouShenCardDecomposeReq>
{
	private static readonly MessageParser<SouShenCardDecomposeReq> _parser = new MessageParser<SouShenCardDecomposeReq>(() => new SouShenCardDecomposeReq());

	private UnknownFieldSet _unknownFields;

	public const int CardIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_CardIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> CardIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardDecomposeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CardIds => CardIds_;

	[DebuggerNonUserCode]
	public SouShenCardDecomposeReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardDecomposeReq(SouShenCardDecomposeReq _1)
		: this()
	{
		CardIds_ = _1.CardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardDecomposeReq Clone()
	{
		return new SouShenCardDecomposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardDecomposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardDecomposeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CardIds_.Equals(_1.CardIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CardIds_.GetHashCode();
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
		CardIds_.WriteTo(_1, _repeated_CardIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CardIds_.CalculateSize(_repeated_CardIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardDecomposeReq _1)
	{
		if (_1 != null)
		{
			CardIds_.Add(_1.CardIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CardIds_.AddEntriesFrom(_1, _repeated_CardIds_codec);
			}
		}
	}
}
