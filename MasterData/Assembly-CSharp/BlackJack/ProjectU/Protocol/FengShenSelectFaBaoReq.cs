using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenSelectFaBaoReq : IMessage<FengShenSelectFaBaoReq>, IMessage, IEquatable<FengShenSelectFaBaoReq>, IDeepCloneable<FengShenSelectFaBaoReq>
{
	private static readonly MessageParser<FengShenSelectFaBaoReq> _parser = new MessageParser<FengShenSelectFaBaoReq>(() => new FengShenSelectFaBaoReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectedFaBaoFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_SelectedFaBao_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> SelectedFaBao_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FengShenSelectFaBaoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedFaBao => SelectedFaBao_;

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoReq()
	{
	}

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoReq(FengShenSelectFaBaoReq _1)
		: this()
	{
		SelectedFaBao_ = _1.SelectedFaBao_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoReq Clone()
	{
		return new FengShenSelectFaBaoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenSelectFaBaoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenSelectFaBaoReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SelectedFaBao_.Equals(_1.SelectedFaBao_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SelectedFaBao_.GetHashCode();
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
		SelectedFaBao_.WriteTo(_1, _repeated_SelectedFaBao_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SelectedFaBao_.CalculateSize(_repeated_SelectedFaBao_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenSelectFaBaoReq _1)
	{
		if (_1 != null)
		{
			SelectedFaBao_.Add(_1.SelectedFaBao_);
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
				SelectedFaBao_.AddEntriesFrom(_1, _repeated_SelectedFaBao_codec);
			}
		}
	}
}
