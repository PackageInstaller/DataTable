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
	public GameSessionEndNtf(GameSessionEndNtf p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		CompletedReward_ = p1.CompletedReward_.Clone();
		DailyReward_ = p1.DailyReward_.Clone();
		TeamPlusReward_ = p1.TeamPlusReward_.Clone();
		Result_ = p1.Result_;
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		NoviceSpeedRewards_ = p1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionEndNtf Clone()
	{
		return new GameSessionEndNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GameSessionEndNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionEndNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		if (!CompletedReward_.Equals(p1.CompletedReward_))
		{
			return false;
		}
		if (!DailyReward_.Equals(p1.DailyReward_))
		{
			return false;
		}
		if (!TeamPlusReward_.Equals(p1.TeamPlusReward_))
		{
			return false;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, p1.StatisticsInfo))
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(p1.NoviceSpeedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
		}
		CompletedReward_.WriteTo(p1, _repeated_CompletedReward_codec);
		DailyReward_.WriteTo(p1, _repeated_DailyReward_codec);
		TeamPlusReward_.WriteTo(p1, _repeated_TeamPlusReward_codec);
		if (Result != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Result);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(StatisticsInfo);
		}
		NoviceSpeedRewards_.WriteTo(p1, _repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(GameSessionEndNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GameSessionId != 0L)
		{
			GameSessionId = p1.GameSessionId;
		}
		CompletedReward_.Add(p1.CompletedReward_);
		DailyReward_.Add(p1.DailyReward_);
		TeamPlusReward_.Add(p1.TeamPlusReward_);
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(p1.StatisticsInfo);
		}
		NoviceSpeedRewards_.Add(p1.NoviceSpeedRewards_);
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
				GameSessionId = p1.ReadUInt64();
				break;
			case 18u:
				CompletedReward_.AddEntriesFrom(p1, _repeated_CompletedReward_codec);
				break;
			case 26u:
				DailyReward_.AddEntriesFrom(p1, _repeated_DailyReward_codec);
				break;
			case 34u:
				TeamPlusReward_.AddEntriesFrom(p1, _repeated_TeamPlusReward_codec);
				break;
			case 40u:
				Result = p1.ReadInt32();
				break;
			case 50u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				p1.ReadMessage(StatisticsInfo_);
				break;
			case 58u:
				NoviceSpeedRewards_.AddEntriesFrom(p1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
