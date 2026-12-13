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
	public TianDiZhanJiBattleFinishAck(TianDiZhanJiBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		LevelInfo_ = ((_1.LevelInfo_ != null) ? _1.LevelInfo_.Clone() : null);
		ClearLevelRewards_ = _1.ClearLevelRewards_.Clone();
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		TreasureRewards_ = _1.TreasureRewards_.Clone();
		ScoreRewards_ = _1.ScoreRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleFinishAck Clone()
	{
		return new TianDiZhanJiBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TianDiZhanJiBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiZhanJiBattleFinishAck _1)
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
		if (!object.Equals(LevelInfo, _1.LevelInfo))
		{
			return false;
		}
		if (!ClearLevelRewards_.Equals(_1.ClearLevelRewards_))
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
		if (!ScoreRewards_.Equals(_1.ScoreRewards_))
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
		if (LevelInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(LevelInfo);
		}
		ClearLevelRewards_.WriteTo(_1, _repeated_ClearLevelRewards_codec);
		AchievementRewards_.WriteTo(_1, _repeated_AchievementRewards_codec);
		TreasureRewards_.WriteTo(_1, _repeated_TreasureRewards_codec);
		ScoreRewards_.WriteTo(_1, _repeated_ScoreRewards_codec);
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
	public void MergeFrom(TianDiZhanJiBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.LevelInfo_ != null)
		{
			if (LevelInfo_ == null)
			{
				LevelInfo_ = new ProTianDiZhanJiChallengeLevelInfo();
			}
			LevelInfo.MergeFrom(_1.LevelInfo);
		}
		ClearLevelRewards_.Add(_1.ClearLevelRewards_);
		AchievementRewards_.Add(_1.AchievementRewards_);
		TreasureRewards_.Add(_1.TreasureRewards_);
		ScoreRewards_.Add(_1.ScoreRewards_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (LevelInfo_ == null)
				{
					LevelInfo_ = new ProTianDiZhanJiChallengeLevelInfo();
				}
				_1.ReadMessage(LevelInfo_);
				break;
			case 34u:
				ClearLevelRewards_.AddEntriesFrom(_1, _repeated_ClearLevelRewards_codec);
				break;
			case 42u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
				break;
			case 50u:
				TreasureRewards_.AddEntriesFrom(_1, _repeated_TreasureRewards_codec);
				break;
			case 58u:
				ScoreRewards_.AddEntriesFrom(_1, _repeated_ScoreRewards_codec);
				break;
			}
		}
	}
}
