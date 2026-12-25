using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulLabelAck : IMessage<SoulLabelAck>, IMessage, IEquatable<SoulLabelAck>, IDeepCloneable<SoulLabelAck>
{
	private static readonly MessageParser<SoulLabelAck> _parser = new MessageParser<SoulLabelAck>(() => new SoulLabelAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SoulLabelFieldNumber = 2;

	private int SoulLabel_;

	public const int SoulStoneInsIdsFieldNumber = 3;

	private static readonly FieldCodec<long> _repeated_SoulStoneInsIds_codec = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> SoulStoneInsIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulLabelAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(25);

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
	public SoulLabelAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulLabelAck(SoulLabelAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SoulLabel_ = p1.SoulLabel_;
		SoulStoneInsIds_ = p1.SoulStoneInsIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulLabelAck Clone()
	{
		return new SoulLabelAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulLabelAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulLabelAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SoulLabel != 0)
		{
			p1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SoulLabelAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				SoulLabel = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				SoulStoneInsIds_.AddEntriesFrom(p1, _repeated_SoulStoneInsIds_codec);
				break;
			}
		}
	}
}
