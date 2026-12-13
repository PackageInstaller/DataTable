using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenSelectFaBaoAck : IMessage<FengShenSelectFaBaoAck>, IMessage, IEquatable<FengShenSelectFaBaoAck>, IDeepCloneable<FengShenSelectFaBaoAck>
{
	private static readonly MessageParser<FengShenSelectFaBaoAck> _parser = new MessageParser<FengShenSelectFaBaoAck>(() => new FengShenSelectFaBaoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SelectedFaBaoFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectedFaBao_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectedFaBao_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FengShenSelectFaBaoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(26);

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
	public RepeatedField<int> SelectedFaBao => SelectedFaBao_;

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoAck(FengShenSelectFaBaoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SelectedFaBao_ = _1.SelectedFaBao_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenSelectFaBaoAck Clone()
	{
		return new FengShenSelectFaBaoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenSelectFaBaoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenSelectFaBaoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += SelectedFaBao_.CalculateSize(_repeated_SelectedFaBao_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenSelectFaBaoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SelectedFaBao_.AddEntriesFrom(_1, _repeated_SelectedFaBao_codec);
				break;
			}
		}
	}
}
