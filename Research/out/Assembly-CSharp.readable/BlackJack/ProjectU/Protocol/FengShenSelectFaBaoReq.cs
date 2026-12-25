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
	public FengShenSelectFaBaoReq(FengShenSelectFaBaoReq p1)
		: this()
	{
		SelectedFaBao_ = p1.SelectedFaBao_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoReq Clone()
	{
		return new FengShenSelectFaBaoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenSelectFaBaoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenSelectFaBaoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SelectedFaBao_.Equals(p1.SelectedFaBao_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		SelectedFaBao_.WriteTo(p1, _repeated_SelectedFaBao_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(FengShenSelectFaBaoReq p1)
	{
		if (p1 != null)
		{
			SelectedFaBao_.Add(p1.SelectedFaBao_);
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
				SelectedFaBao_.AddEntriesFrom(p1, _repeated_SelectedFaBao_codec);
			}
		}
	}
}
