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
	public SoulLabelReq(SoulLabelReq p1)
		: this()
	{
		SoulLabel_ = p1.SoulLabel_;
		SoulStoneInsIds_ = p1.SoulStoneInsIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulLabelReq Clone()
	{
		return new SoulLabelReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulLabelReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulLabelReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SoulLabel != p1.SoulLabel)
		{
			return false;
		}
		if (!SoulStoneInsIds_.Equals(p1.SoulStoneInsIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SoulLabel != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SoulLabel);
		}
		SoulStoneInsIds_.WriteTo(p1, _repeated_SoulStoneInsIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SoulLabelReq p1)
	{
		if (p1 != null)
		{
			if (p1.SoulLabel != 0)
			{
				SoulLabel = p1.SoulLabel;
			}
			SoulStoneInsIds_.Add(p1.SoulStoneInsIds_);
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
				SoulLabel = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SoulStoneInsIds_.AddEntriesFrom(p1, _repeated_SoulStoneInsIds_codec);
				break;
			}
		}
	}
}
