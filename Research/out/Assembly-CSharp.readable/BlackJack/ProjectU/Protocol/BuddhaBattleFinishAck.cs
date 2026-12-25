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
	public BuddhaBattleFinishAck(BuddhaBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelId_ = p1.LevelId_;
		DropRewards_ = p1.DropRewards_.Clone();
		AchievementRewards_ = p1.AchievementRewards_.Clone();
		TreasureRewards_ = p1.TreasureRewards_.Clone();
		HighestDifficultyRewards_ = p1.HighestDifficultyRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaBattleFinishAck Clone()
	{
		return new BuddhaBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuddhaBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaBattleFinishAck p1)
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
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!DropRewards_.Equals(p1.DropRewards_))
		{
			return false;
		}
		if (!AchievementRewards_.Equals(p1.AchievementRewards_))
		{
			return false;
		}
		if (!TreasureRewards_.Equals(p1.TreasureRewards_))
		{
			return false;
		}
		if (!HighestDifficultyRewards_.Equals(p1.HighestDifficultyRewards_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		DropRewards_.WriteTo(p1, _repeated_DropRewards_codec);
		AchievementRewards_.WriteTo(p1, _repeated_AchievementRewards_codec);
		TreasureRewards_.WriteTo(p1, _repeated_TreasureRewards_codec);
		HighestDifficultyRewards_.WriteTo(p1, _repeated_HighestDifficultyRewards_codec);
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
	public void MergeFrom(BuddhaBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			DropRewards_.Add(p1.DropRewards_);
			AchievementRewards_.Add(p1.AchievementRewards_);
			TreasureRewards_.Add(p1.TreasureRewards_);
			HighestDifficultyRewards_.Add(p1.HighestDifficultyRewards_);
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
				LevelId = p1.ReadInt32();
				break;
			case 26u:
				DropRewards_.AddEntriesFrom(p1, _repeated_DropRewards_codec);
				break;
			case 34u:
				AchievementRewards_.AddEntriesFrom(p1, _repeated_AchievementRewards_codec);
				break;
			case 42u:
				TreasureRewards_.AddEntriesFrom(p1, _repeated_TreasureRewards_codec);
				break;
			case 50u:
				HighestDifficultyRewards_.AddEntriesFrom(p1, _repeated_HighestDifficultyRewards_codec);
				break;
			}
		}
	}
}
