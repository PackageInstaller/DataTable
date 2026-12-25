using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CompletedCookingReq : IMessage<CompletedCookingReq>, IMessage, IEquatable<CompletedCookingReq>, IDeepCloneable<CompletedCookingReq>
{
	private static readonly MessageParser<CompletedCookingReq> _parser = new MessageParser<CompletedCookingReq>(() => new CompletedCookingReq());

	private UnknownFieldSet _unknownFields;

	public const int FoodIdFieldNumber = 1;

	private int FoodId_;

	public const int ChangeKnackValFieldNumber = 2;

	private int ChangeKnackVal_;

	public const int SeasoningSequencesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SeasoningSequences_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SeasoningSequences_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CompletedCookingReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CompletedCookingReq()
	{
	}

	[DebuggerNonUserCode]
	public CompletedCookingReq(CompletedCookingReq p1)
		: this()
	{
		FoodId_ = p1.FoodId_;
		ChangeKnackVal_ = p1.ChangeKnackVal_;
		SeasoningSequences_ = p1.SeasoningSequences_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedCookingReq Clone()
	{
		return new CompletedCookingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CompletedCookingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedCookingReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FoodId != 0)
		{
			num ^= FoodId.GetHashCode();
		}
		if (ChangeKnackVal != 0)
		{
			num ^= ChangeKnackVal.GetHashCode();
		}
		num ^= SeasoningSequences_.GetHashCode();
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
		if (FoodId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FoodId);
		}
		if (ChangeKnackVal != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChangeKnackVal);
		}
		SeasoningSequences_.WriteTo(p1, _repeated_SeasoningSequences_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FoodId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FoodId);
		}
		if (ChangeKnackVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeKnackVal);
		}
		num += SeasoningSequences_.CalculateSize(_repeated_SeasoningSequences_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CompletedCookingReq p1)
	{
		if (p1 != null)
		{
			if (p1.FoodId != 0)
			{
				FoodId = p1.FoodId;
			}
			if (p1.ChangeKnackVal != 0)
			{
				ChangeKnackVal = p1.ChangeKnackVal;
			}
			SeasoningSequences_.Add(p1.SeasoningSequences_);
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
				FoodId = p1.ReadInt32();
				break;
			case 16u:
				ChangeKnackVal = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				SeasoningSequences_.AddEntriesFrom(p1, _repeated_SeasoningSequences_codec);
				break;
			}
		}
	}
}
