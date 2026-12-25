using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoLinbaoExtractAck : IMessage<FaBaoLinbaoExtractAck>, IMessage, IEquatable<FaBaoLinbaoExtractAck>, IDeepCloneable<FaBaoLinbaoExtractAck>
{
	private static readonly MessageParser<FaBaoLinbaoExtractAck> _parser = new MessageParser<FaBaoLinbaoExtractAck>(() => new FaBaoLinbaoExtractAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ExtractCountFieldNumber = 2;

	private int ExtractCount_;

	public const int PerMaterialNumFieldNumber = 3;

	private int PerMaterialNum_;

	public const int LinbaoItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_LinbaoItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> LinbaoItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoLinbaoExtractAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(17);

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
	public int ExtractCount
	{
		get
		{
			return ExtractCount_;
		}
		set
		{
			ExtractCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PerMaterialNum
	{
		get
		{
			return PerMaterialNum_;
		}
		set
		{
			PerMaterialNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> LinbaoItems => LinbaoItems_;

	[DebuggerNonUserCode]
	public FaBaoLinbaoExtractAck()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoExtractAck(FaBaoLinbaoExtractAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ExtractCount_ = p1.ExtractCount_;
		PerMaterialNum_ = p1.PerMaterialNum_;
		LinbaoItems_ = p1.LinbaoItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoExtractAck Clone()
	{
		return new FaBaoLinbaoExtractAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoLinbaoExtractAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoLinbaoExtractAck p1)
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
		if (ExtractCount != p1.ExtractCount)
		{
			return false;
		}
		if (PerMaterialNum != p1.PerMaterialNum)
		{
			return false;
		}
		if (!LinbaoItems_.Equals(p1.LinbaoItems_))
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
		if (ExtractCount != 0)
		{
			num ^= ExtractCount.GetHashCode();
		}
		if (PerMaterialNum != 0)
		{
			num ^= PerMaterialNum.GetHashCode();
		}
		num ^= LinbaoItems_.GetHashCode();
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
		if (ExtractCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ExtractCount);
		}
		if (PerMaterialNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PerMaterialNum);
		}
		LinbaoItems_.WriteTo(p1, _repeated_LinbaoItems_codec);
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
		if (ExtractCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtractCount);
		}
		if (PerMaterialNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerMaterialNum);
		}
		num += LinbaoItems_.CalculateSize(_repeated_LinbaoItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoLinbaoExtractAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ExtractCount != 0)
			{
				ExtractCount = p1.ExtractCount;
			}
			if (p1.PerMaterialNum != 0)
			{
				PerMaterialNum = p1.PerMaterialNum;
			}
			LinbaoItems_.Add(p1.LinbaoItems_);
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
				ExtractCount = p1.ReadInt32();
				break;
			case 24u:
				PerMaterialNum = p1.ReadInt32();
				break;
			case 34u:
				LinbaoItems_.AddEntriesFrom(p1, _repeated_LinbaoItems_codec);
				break;
			}
		}
	}
}
