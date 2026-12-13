using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OldRegionBattleFinishAck : IMessage<OldRegionBattleFinishAck>, IMessage, IEquatable<OldRegionBattleFinishAck>, IDeepCloneable<OldRegionBattleFinishAck>
{
	private static readonly MessageParser<OldRegionBattleFinishAck> _parser = new MessageParser<OldRegionBattleFinishAck>(() => new OldRegionBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	public const int FirstRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_FirstRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> FirstRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int ScoreFieldNumber = 6;

	private int Score_;

	public const int AchievementRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int TreasureRewardsFieldNumber = 8;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(66u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<OldRegionBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OldRegionReflection.Descriptor.MessageTypes.get_Item(3);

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
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> FirstRewards => FirstRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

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
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TreasureRewards => TreasureRewards_;

	[DebuggerNonUserCode]
	public OldRegionBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public OldRegionBattleFinishAck(OldRegionBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		IsWin_ = _1.IsWin_;
		FirstRewards_ = _1.FirstRewards_.Clone();
		Rewards_ = _1.Rewards_.Clone();
		Score_ = _1.Score_;
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		TreasureRewards_ = _1.TreasureRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldRegionBattleFinishAck Clone()
	{
		return new OldRegionBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OldRegionBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldRegionBattleFinishAck _1)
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
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!FirstRewards_.Equals(_1.FirstRewards_))
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (Score != _1.Score)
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
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= FirstRewards_.GetHashCode();
		num ^= Rewards_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= AchievementRewards_.GetHashCode();
		num ^= TreasureRewards_.GetHashCode();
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
		if (IsWin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsWin);
		}
		FirstRewards_.WriteTo(_1, _repeated_FirstRewards_codec);
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Score);
		}
		AchievementRewards_.WriteTo(_1, _repeated_AchievementRewards_codec);
		TreasureRewards_.WriteTo(_1, _repeated_TreasureRewards_codec);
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
		if (IsWin)
		{
			num += 2;
		}
		num += FirstRewards_.CalculateSize(_repeated_FirstRewards_codec);
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		num += TreasureRewards_.CalculateSize(_repeated_TreasureRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OldRegionBattleFinishAck _1)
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
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			FirstRewards_.Add(_1.FirstRewards_);
			Rewards_.Add(_1.Rewards_);
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			AchievementRewards_.Add(_1.AchievementRewards_);
			TreasureRewards_.Add(_1.TreasureRewards_);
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
				IsWin = _1.ReadBool();
				break;
			case 34u:
				FirstRewards_.AddEntriesFrom(_1, _repeated_FirstRewards_codec);
				break;
			case 42u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 48u:
				Score = _1.ReadInt32();
				break;
			case 58u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
				break;
			case 66u:
				TreasureRewards_.AddEntriesFrom(_1, _repeated_TreasureRewards_codec);
				break;
			}
		}
	}
}
