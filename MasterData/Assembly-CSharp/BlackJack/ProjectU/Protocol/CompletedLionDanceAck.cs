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
	public CompletedLionDanceAck(CompletedLionDanceAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SongConfId_ = _1.SongConfId_;
		Score_ = _1.Score_;
		BatterCount_ = _1.BatterCount_;
		BlowCount_ = _1.BlowCount_;
		Evaluation_ = _1.Evaluation_;
		BagItems_ = _1.BagItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedLionDanceAck Clone()
	{
		return new CompletedLionDanceAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CompletedLionDanceAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedLionDanceAck _1)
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
		if (SongConfId != _1.SongConfId)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (BatterCount != _1.BatterCount)
		{
			return false;
		}
		if (BlowCount != _1.BlowCount)
		{
			return false;
		}
		if (Evaluation != _1.Evaluation)
		{
			return false;
		}
		if (!BagItems_.Equals(_1.BagItems_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SongConfId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SongConfId);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Score);
		}
		if (BatterCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BatterCount);
		}
		if (BlowCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BlowCount);
		}
		if (Evaluation != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Evaluation);
		}
		BagItems_.WriteTo(_1, _repeated_BagItems_codec);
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
	public void MergeFrom(CompletedLionDanceAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SongConfId != 0)
			{
				SongConfId = _1.SongConfId;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.BatterCount != 0)
			{
				BatterCount = _1.BatterCount;
			}
			if (_1.BlowCount != 0)
			{
				BlowCount = _1.BlowCount;
			}
			if (_1.Evaluation != 0)
			{
				Evaluation = _1.Evaluation;
			}
			BagItems_.Add(_1.BagItems_);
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
				SongConfId = _1.ReadInt32();
				break;
			case 24u:
				Score = _1.ReadInt32();
				break;
			case 32u:
				BatterCount = _1.ReadInt32();
				break;
			case 40u:
				BlowCount = _1.ReadInt32();
				break;
			case 48u:
				Evaluation = _1.ReadInt32();
				break;
			case 58u:
				BagItems_.AddEntriesFrom(_1, _repeated_BagItems_codec);
				break;
			}
		}
	}
}
