using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CompletedCookingAck : IMessage<CompletedCookingAck>, IMessage, IEquatable<CompletedCookingAck>, IDeepCloneable<CompletedCookingAck>
{
	private static readonly MessageParser<CompletedCookingAck> _parser = new MessageParser<CompletedCookingAck>(() => new CompletedCookingAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FoodIdFieldNumber = 2;

	private int FoodId_;

	public const int ChangeKnackValFieldNumber = 3;

	private int ChangeKnackVal_;

	public const int SeasoningSequencesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SeasoningSequences_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> SeasoningSequences_ = new RepeatedField<int>();

	public const int ProductsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Products_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Products_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CompletedCookingAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(12);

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
	public int FoodId
	{
		get
		{
			return FoodId_;
		}
		set
		{
			FoodId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChangeKnackVal
	{
		get
		{
			return ChangeKnackVal_;
		}
		set
		{
			ChangeKnackVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SeasoningSequences => SeasoningSequences_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Products => Products_;

	[DebuggerNonUserCode]
	public CompletedCookingAck()
	{
	}

	[DebuggerNonUserCode]
	public CompletedCookingAck(CompletedCookingAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FoodId_ = p1.FoodId_;
		ChangeKnackVal_ = p1.ChangeKnackVal_;
		SeasoningSequences_ = p1.SeasoningSequences_.Clone();
		Products_ = p1.Products_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedCookingAck Clone()
	{
		return new CompletedCookingAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CompletedCookingAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedCookingAck p1)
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
		if (FoodId != p1.FoodId)
		{
			return false;
		}
		if (ChangeKnackVal != p1.ChangeKnackVal)
		{
			return false;
		}
		if (!SeasoningSequences_.Equals(p1.SeasoningSequences_))
		{
			return false;
		}
		if (!Products_.Equals(p1.Products_))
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
		if (FoodId != 0)
		{
			num ^= FoodId.GetHashCode();
		}
		if (ChangeKnackVal != 0)
		{
			num ^= ChangeKnackVal.GetHashCode();
		}
		num ^= SeasoningSequences_.GetHashCode();
		num ^= Products_.GetHashCode();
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
		if (FoodId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FoodId);
		}
		if (ChangeKnackVal != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChangeKnackVal);
		}
		SeasoningSequences_.WriteTo(p1, _repeated_SeasoningSequences_codec);
		Products_.WriteTo(p1, _repeated_Products_codec);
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
		if (FoodId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FoodId);
		}
		if (ChangeKnackVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeKnackVal);
		}
		num += SeasoningSequences_.CalculateSize(_repeated_SeasoningSequences_codec);
		num += Products_.CalculateSize(_repeated_Products_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CompletedCookingAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FoodId != 0)
			{
				FoodId = p1.FoodId;
			}
			if (p1.ChangeKnackVal != 0)
			{
				ChangeKnackVal = p1.ChangeKnackVal;
			}
			SeasoningSequences_.Add(p1.SeasoningSequences_);
			Products_.Add(p1.Products_);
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
				FoodId = p1.ReadInt32();
				break;
			case 24u:
				ChangeKnackVal = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SeasoningSequences_.AddEntriesFrom(p1, _repeated_SeasoningSequences_codec);
				break;
			case 42u:
				Products_.AddEntriesFrom(p1, _repeated_Products_codec);
				break;
			}
		}
	}
}
