using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulLabelReq : IMessage<SoulLabelReq>, IMessage, IEquatable<SoulLabelReq>, IDeepCloneable<SoulLabelReq>
{
	private static readonly MessageParser<SoulLabelReq> _parser = new MessageParser<SoulLabelReq>(() => new SoulLabelReq());

	private UnknownFieldSet _unknownFields;

	public const int SoulLabelFieldNumber = 1;

	private int SoulLabel_;

	public const int SoulStoneInsIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_SoulStoneInsIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> SoulStoneInsIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulLabelReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SoulLabel
	{
		get
		{
			return SoulLabel_;
		}
		set
		{
			SoulLabel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulStoneInsIds => SoulStoneInsIds_;

	[DebuggerNonUserCode]
	public SoulLabelReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulLabelReq(SoulLabelReq _1)
		: this()
	{
		SoulLabel_ = _1.SoulLabel_;
		SoulStoneInsIds_ = _1.SoulStoneInsIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulLabelReq Clone()
	{
		return new SoulLabelReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulLabelReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulLabelReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SoulLabel != _1.SoulLabel)
		{
			return false;
		}
		if (!SoulStoneInsIds_.Equals(_1.SoulStoneInsIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SoulLabel != 0)
		{
			num ^= SoulLabel.GetHashCode();
		}
		num ^= SoulStoneInsIds_.GetHashCode();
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
		if (SoulLabel != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SoulLabel);
		}
		SoulStoneInsIds_.WriteTo(_1, _repeated_SoulStoneInsIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SoulLabel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulLabel);
		}
		num += SoulStoneInsIds_.CalculateSize(_repeated_SoulStoneInsIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulLabelReq _1)
	{
		if (_1 != null)
		{
			if (_1.SoulLabel != 0)
			{
				SoulLabel = _1.SoulLabel;
			}
			SoulStoneInsIds_.Add(_1.SoulStoneInsIds_);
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
				SoulLabel = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SoulStoneInsIds_.AddEntriesFrom(_1, _repeated_SoulStoneInsIds_codec);
				break;
			}
		}
	}
}
