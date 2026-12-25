using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiZhanJiBattleFinishAck : IMessage<TianDiZhanJiBattleFinishAck>, IMessage, IEquatable<TianDiZhanJiBattleFinishAck>, IDeepCloneable<TianDiZhanJiBattleFinishAck>
{
	private static readonly MessageParser<TianDiZhanJiBattleFinishAck> _parser = new MessageParser<TianDiZhanJiBattleFinishAck>(() => new TianDiZhanJiBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int LevelInfoFieldNumber = 3;

	private ProTianDiZhanJiChallengeLevelInfo LevelInfo_;

	public const int ClearLevelRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ClearLevelRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ClearLevelRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementRewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int TreasureRewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int ScoreRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ScoreRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ScoreRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TianDiZhanJiBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiZhanJiReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ProTianDiZhanJiChallengeLevelInfo LevelInfo
	{
		get
		{
			return LevelInfo_;
		}
		set
		{
			LevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ClearLevelRewards => ClearLevelRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TreasureRewards => TreasureRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ScoreRewards => ScoreRewards_;

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleFinishAck(TianDiZhanJiBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelId_ = p1.LevelId_;
		LevelInfo_ = ((p1.LevelInfo_ != null) ? p1.LevelInfo_.Clone() : null);
		ClearLevelRewards_ = p1.ClearLevelRewards_.Clone();
		AchievementRewards_ = p1.AchievementRewards_.Clone();
		TreasureRewards_ = p1.TreasureRewards_.Clone();
		ScoreRewards_ = p1.ScoreRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleFinishAck Clone()
	{
		return new TianDiZhanJiBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiZhanJiBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiZhanJiBattleFinishAck p1)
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
		if (!object.Equals(LevelInfo, p1.LevelInfo))
		{
			return false;
		}
		if (!ClearLevelRewards_.Equals(p1.ClearLevelRewards_))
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
		if (!ScoreRewards_.Equals(p1.ScoreRewards_))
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
		if (LevelInfo_ != null)
		{
			num ^= LevelInfo.GetHashCode();
		}
		num ^= ClearLevelRewards_.GetHashCode();
		num ^= AchievementRewards_.GetHashCode();
		num ^= TreasureRewards_.GetHashCode();
		num ^= ScoreRewards_.GetHashCode();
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
		if (LevelInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(LevelInfo);
		}
		ClearLevelRewards_.WriteTo(p1, _repeated_ClearLevelRewards_codec);
		AchievementRewards_.WriteTo(p1, _repeated_AchievementRewards_codec);
		TreasureRewards_.WriteTo(p1, _repeated_TreasureRewards_codec);
		ScoreRewards_.WriteTo(p1, _repeated_ScoreRewards_codec);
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
		if (LevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LevelInfo);
		}
		num += ClearLevelRewards_.CalculateSize(_repeated_ClearLevelRewards_codec);
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		num += TreasureRewards_.CalculateSize(_repeated_TreasureRewards_codec);
		num += ScoreRewards_.CalculateSize(_repeated_ScoreRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TianDiZhanJiBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.LevelInfo_ != null)
		{
			if (LevelInfo_ == null)
			{
				LevelInfo_ = new ProTianDiZhanJiChallengeLevelInfo();
			}
			LevelInfo.MergeFrom(p1.LevelInfo);
		}
		ClearLevelRewards_.Add(p1.ClearLevelRewards_);
		AchievementRewards_.Add(p1.AchievementRewards_);
		TreasureRewards_.Add(p1.TreasureRewards_);
		ScoreRewards_.Add(p1.ScoreRewards_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (LevelInfo_ == null)
				{
					LevelInfo_ = new ProTianDiZhanJiChallengeLevelInfo();
				}
				p1.ReadMessage(LevelInfo_);
				break;
			case 34u:
				ClearLevelRewards_.AddEntriesFrom(p1, _repeated_ClearLevelRewards_codec);
				break;
			case 42u:
				AchievementRewards_.AddEntriesFrom(p1, _repeated_AchievementRewards_codec);
				break;
			case 50u:
				TreasureRewards_.AddEntriesFrom(p1, _repeated_TreasureRewards_codec);
				break;
			case 58u:
				ScoreRewards_.AddEntriesFrom(p1, _repeated_ScoreRewards_codec);
				break;
			}
		}
	}
}
