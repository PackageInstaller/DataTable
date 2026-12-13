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
	public CompletedCookingAck(CompletedCookingAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FoodId_ = _1.FoodId_;
		ChangeKnackVal_ = _1.ChangeKnackVal_;
		SeasoningSequences_ = _1.SeasoningSequences_.Clone();
		Products_ = _1.Products_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedCookingAck Clone()
	{
		return new CompletedCookingAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CompletedCookingAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedCookingAck _1)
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
		if (FoodId != _1.FoodId)
		{
			return false;
		}
		if (ChangeKnackVal != _1.ChangeKnackVal)
		{
			return false;
		}
		if (!SeasoningSequences_.Equals(_1.SeasoningSequences_))
		{
			return false;
		}
		if (!Products_.Equals(_1.Products_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (FoodId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FoodId);
		}
		if (ChangeKnackVal != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChangeKnackVal);
		}
		SeasoningSequences_.WriteTo(_1, _repeated_SeasoningSequences_codec);
		Products_.WriteTo(_1, _repeated_Products_codec);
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
	public void MergeFrom(CompletedCookingAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FoodId != 0)
			{
				FoodId = _1.FoodId;
			}
			if (_1.ChangeKnackVal != 0)
			{
				ChangeKnackVal = _1.ChangeKnackVal;
			}
			SeasoningSequences_.Add(_1.SeasoningSequences_);
			Products_.Add(_1.Products_);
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
				FoodId = _1.ReadInt32();
				break;
			case 24u:
				ChangeKnackVal = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SeasoningSequences_.AddEntriesFrom(_1, _repeated_SeasoningSequences_codec);
				break;
			case 42u:
				Products_.AddEntriesFrom(_1, _repeated_Products_codec);
				break;
			}
		}
	}
}
