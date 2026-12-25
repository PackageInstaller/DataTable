using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CompletedLionDanceAck : IMessage<CompletedLionDanceAck>, IMessage, IEquatable<CompletedLionDanceAck>, IDeepCloneable<CompletedLionDanceAck>
{
	private static readonly MessageParser<CompletedLionDanceAck> _parser = new MessageParser<CompletedLionDanceAck>(() => new CompletedLionDanceAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SongConfIdFieldNumber = 2;

	private int SongConfId_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int BatterCountFieldNumber = 4;

	private int BatterCount_;

	public const int BlowCountFieldNumber = 5;

	private int BlowCount_;

	public const int EvaluationFieldNumber = 6;

	private int Evaluation_;

	public const int BagItemsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItems_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CompletedLionDanceAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(33);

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
	public int SongConfId
	{
		get
		{
			return SongConfId_;
		}
		set
		{
			SongConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BatterCount
	{
		get
		{
			return BatterCount_;
		}
		set
		{
			BatterCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BlowCount
	{
		get
		{
			return BlowCount_;
		}
		set
		{
			BlowCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Evaluation
	{
		get
		{
			return Evaluation_;
		}
		set
		{
			Evaluation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItems => BagItems_;

	[DebuggerNonUserCode]
	public CompletedLionDanceAck()
	{
	}

	[DebuggerNonUserCode]
	public CompletedLionDanceAck(CompletedLionDanceAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SongConfId_ = p1.SongConfId_;
		Score_ = p1.Score_;
		BatterCount_ = p1.BatterCount_;
		BlowCount_ = p1.BlowCount_;
		Evaluation_ = p1.Evaluation_;
		BagItems_ = p1.BagItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedLionDanceAck Clone()
	{
		return new CompletedLionDanceAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CompletedLionDanceAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedLionDanceAck p1)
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
		if (SongConfId != p1.SongConfId)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (BatterCount != p1.BatterCount)
		{
			return false;
		}
		if (BlowCount != p1.BlowCount)
		{
			return false;
		}
		if (Evaluation != p1.Evaluation)
		{
			return false;
		}
		if (!BagItems_.Equals(p1.BagItems_))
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
		if (SongConfId != 0)
		{
			num ^= SongConfId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (BatterCount != 0)
		{
			num ^= BatterCount.GetHashCode();
		}
		if (BlowCount != 0)
		{
			num ^= BlowCount.GetHashCode();
		}
		if (Evaluation != 0)
		{
			num ^= Evaluation.GetHashCode();
		}
		num ^= BagItems_.GetHashCode();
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
		if (SongConfId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SongConfId);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		if (BatterCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BatterCount);
		}
		if (BlowCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BlowCount);
		}
		if (Evaluation != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Evaluation);
		}
		BagItems_.WriteTo(p1, _repeated_BagItems_codec);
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
		if (SongConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SongConfId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (BatterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BatterCount);
		}
		if (BlowCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlowCount);
		}
		if (Evaluation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Evaluation);
		}
		num += BagItems_.CalculateSize(_repeated_BagItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CompletedLionDanceAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SongConfId != 0)
			{
				SongConfId = p1.SongConfId;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.BatterCount != 0)
			{
				BatterCount = p1.BatterCount;
			}
			if (p1.BlowCount != 0)
			{
				BlowCount = p1.BlowCount;
			}
			if (p1.Evaluation != 0)
			{
				Evaluation = p1.Evaluation;
			}
			BagItems_.Add(p1.BagItems_);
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
				SongConfId = p1.ReadInt32();
				break;
			case 24u:
				Score = p1.ReadInt32();
				break;
			case 32u:
				BatterCount = p1.ReadInt32();
				break;
			case 40u:
				BlowCount = p1.ReadInt32();
				break;
			case 48u:
				Evaluation = p1.ReadInt32();
				break;
			case 58u:
				BagItems_.AddEntriesFrom(p1, _repeated_BagItems_codec);
				break;
			}
		}
	}
}
