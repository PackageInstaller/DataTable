using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionEndNtf : IMessage<GameSessionEndNtf>, IMessage, IEquatable<GameSessionEndNtf>, IDeepCloneable<GameSessionEndNtf>
{
	private static readonly MessageParser<GameSessionEndNtf> _parser = new MessageParser<GameSessionEndNtf>(() => new GameSessionEndNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int CompletedRewardFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedReward_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedReward_ = new RepeatedField<ProBagItemInfo>();

	public const int DailyRewardFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_DailyReward_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> DailyReward_ = new RepeatedField<ProBagItemInfo>();

	public const int TeamPlusRewardFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TeamPlusReward_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TeamPlusReward_ = new RepeatedField<ProBagItemInfo>();

	public const int ResultFieldNumber = 5;

	private int Result_;

	public const int StatisticsInfoFieldNumber = 6;

	private ProBattleStatisticsInfo StatisticsInfo_;

	public const int NoviceSpeedRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionEndNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedReward => CompletedReward_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> DailyReward => DailyReward_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TeamPlusReward => TeamPlusReward_;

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
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NoviceSpeedRewards => NoviceSpeedRewards_;

	[DebuggerNonUserCode]
	public GameSessionEndNtf()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionEndNtf(GameSessionEndNtf _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		CompletedReward_ = _1.CompletedReward_.Clone();
		DailyReward_ = _1.DailyReward_.Clone();
		TeamPlusReward_ = _1.TeamPlusReward_.Clone();
		Result_ = _1.Result_;
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionEndNtf Clone()
	{
		return new GameSessionEndNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionEndNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionEndNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (!CompletedReward_.Equals(_1.CompletedReward_))
		{
			return false;
		}
		if (!DailyReward_.Equals(_1.DailyReward_))
		{
			return false;
		}
		if (!TeamPlusReward_.Equals(_1.TeamPlusReward_))
		{
			return false;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(_1.NoviceSpeedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		num ^= CompletedReward_.GetHashCode();
		num ^= DailyReward_.GetHashCode();
		num ^= TeamPlusReward_.GetHashCode();
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
		}
		num ^= NoviceSpeedRewards_.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
		}
		CompletedReward_.WriteTo(_1, _repeated_CompletedReward_codec);
		DailyReward_.WriteTo(_1, _repeated_DailyReward_codec);
		TeamPlusReward_.WriteTo(_1, _repeated_TeamPlusReward_codec);
		if (Result != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Result);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(StatisticsInfo);
		}
		NoviceSpeedRewards_.WriteTo(_1, _repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		num += CompletedReward_.CalculateSize(_repeated_CompletedReward_codec);
		num += DailyReward_.CalculateSize(_repeated_DailyReward_codec);
		num += TeamPlusReward_.CalculateSize(_repeated_TeamPlusReward_codec);
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionEndNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
		}
		CompletedReward_.Add(_1.CompletedReward_);
		DailyReward_.Add(_1.DailyReward_);
		TeamPlusReward_.Add(_1.TeamPlusReward_);
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
		}
		NoviceSpeedRewards_.Add(_1.NoviceSpeedRewards_);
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
				GameSessionId = _1.ReadUInt64();
				break;
			case 18u:
				CompletedReward_.AddEntriesFrom(_1, _repeated_CompletedReward_codec);
				break;
			case 26u:
				DailyReward_.AddEntriesFrom(_1, _repeated_DailyReward_codec);
				break;
			case 34u:
				TeamPlusReward_.AddEntriesFrom(_1, _repeated_TeamPlusReward_codec);
				break;
			case 40u:
				Result = _1.ReadInt32();
				break;
			case 50u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			case 58u:
				NoviceSpeedRewards_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
