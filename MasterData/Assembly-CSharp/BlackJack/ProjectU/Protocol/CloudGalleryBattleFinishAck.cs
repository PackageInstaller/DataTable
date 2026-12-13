using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryBattleFinishAck : IMessage<CloudGalleryBattleFinishAck>, IMessage, IEquatable<CloudGalleryBattleFinishAck>, IDeepCloneable<CloudGalleryBattleFinishAck>
{
	private static readonly MessageParser<CloudGalleryBattleFinishAck> _parser = new MessageParser<CloudGalleryBattleFinishAck>(() => new CloudGalleryBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int DifficultyIdFieldNumber = 3;

	private int DifficultyId_;

	public const int ScoreRewardCountFieldNumber = 4;

	private int ScoreRewardCount_;

	public const int CompleteCharIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CompleteCharIdList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> CompleteCharIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CloudGalleryReflection.Descriptor.MessageTypes.get_Item(7);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DifficultyId
	{
		get
		{
			return DifficultyId_;
		}
		set
		{
			DifficultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreRewardCount
	{
		get
		{
			return ScoreRewardCount_;
		}
		set
		{
			ScoreRewardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteCharIdList => CompleteCharIdList_;

	[DebuggerNonUserCode]
	public CloudGalleryBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleFinishAck(CloudGalleryBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		DifficultyId_ = _1.DifficultyId_;
		ScoreRewardCount_ = _1.ScoreRewardCount_;
		CompleteCharIdList_ = _1.CompleteCharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleFinishAck Clone()
	{
		return new CloudGalleryBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CloudGalleryBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryBattleFinishAck _1)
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
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (DifficultyId != _1.DifficultyId)
		{
			return false;
		}
		if (ScoreRewardCount != _1.ScoreRewardCount)
		{
			return false;
		}
		if (!CompleteCharIdList_.Equals(_1.CompleteCharIdList_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
		}
		if (ScoreRewardCount != 0)
		{
			num ^= ScoreRewardCount.GetHashCode();
		}
		num ^= CompleteCharIdList_.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (DifficultyId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DifficultyId);
		}
		if (ScoreRewardCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ScoreRewardCount);
		}
		CompleteCharIdList_.WriteTo(_1, _repeated_CompleteCharIdList_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		if (ScoreRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreRewardCount);
		}
		num += CompleteCharIdList_.CalculateSize(_repeated_CompleteCharIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryBattleFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.DifficultyId != 0)
			{
				DifficultyId = _1.DifficultyId;
			}
			if (_1.ScoreRewardCount != 0)
			{
				ScoreRewardCount = _1.ScoreRewardCount;
			}
			CompleteCharIdList_.Add(_1.CompleteCharIdList_);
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				DifficultyId = _1.ReadInt32();
				break;
			case 32u:
				ScoreRewardCount = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				CompleteCharIdList_.AddEntriesFrom(_1, _repeated_CompleteCharIdList_codec);
				break;
			}
		}
	}
}
