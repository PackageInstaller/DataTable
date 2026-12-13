using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuddhaBattleFinishAck : IMessage<BuddhaBattleFinishAck>, IMessage, IEquatable<BuddhaBattleFinishAck>, IDeepCloneable<BuddhaBattleFinishAck>
{
	private static readonly MessageParser<BuddhaBattleFinishAck> _parser = new MessageParser<BuddhaBattleFinishAck>(() => new BuddhaBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int DropRewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_DropRewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> DropRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int TreasureRewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int HighestDifficultyRewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_HighestDifficultyRewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> HighestDifficultyRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BuddhaBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProBagItemInfo> DropRewards => DropRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TreasureRewards => TreasureRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> HighestDifficultyRewards => HighestDifficultyRewards_;

	[DebuggerNonUserCode]
	public BuddhaBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public BuddhaBattleFinishAck(BuddhaBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		DropRewards_ = _1.DropRewards_.Clone();
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		TreasureRewards_ = _1.TreasureRewards_.Clone();
		HighestDifficultyRewards_ = _1.HighestDifficultyRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaBattleFinishAck Clone()
	{
		return new BuddhaBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuddhaBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaBattleFinishAck _1)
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
		if (!DropRewards_.Equals(_1.DropRewards_))
		{
			return false;
		}
		if (!AchievementRewards_.Equals(_1.AchievementRewards_))
		{
			return false;
		}
		if (!TreasureRewards_.Equals(_1.TreasureRewards_))
		{
			return false;
		}
		if (!HighestDifficultyRewards_.Equals(_1.HighestDifficultyRewards_))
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
		num ^= DropRewards_.GetHashCode();
		num ^= AchievementRewards_.GetHashCode();
		num ^= TreasureRewards_.GetHashCode();
		num ^= HighestDifficultyRewards_.GetHashCode();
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
		DropRewards_.WriteTo(_1, _repeated_DropRewards_codec);
		AchievementRewards_.WriteTo(_1, _repeated_AchievementRewards_codec);
		TreasureRewards_.WriteTo(_1, _repeated_TreasureRewards_codec);
		HighestDifficultyRewards_.WriteTo(_1, _repeated_HighestDifficultyRewards_codec);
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
		num += DropRewards_.CalculateSize(_repeated_DropRewards_codec);
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		num += TreasureRewards_.CalculateSize(_repeated_TreasureRewards_codec);
		num += HighestDifficultyRewards_.CalculateSize(_repeated_HighestDifficultyRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuddhaBattleFinishAck _1)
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
			DropRewards_.Add(_1.DropRewards_);
			AchievementRewards_.Add(_1.AchievementRewards_);
			TreasureRewards_.Add(_1.TreasureRewards_);
			HighestDifficultyRewards_.Add(_1.HighestDifficultyRewards_);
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
			case 26u:
				DropRewards_.AddEntriesFrom(_1, _repeated_DropRewards_codec);
				break;
			case 34u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
				break;
			case 42u:
				TreasureRewards_.AddEntriesFrom(_1, _repeated_TreasureRewards_codec);
				break;
			case 50u:
				HighestDifficultyRewards_.AddEntriesFrom(_1, _repeated_HighestDifficultyRewards_codec);
				break;
			}
		}
	}
}
