using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeSMatchInfo : IMessage<ConfigDataCliqueChallengeSMatchInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeSMatchInfo>, IDeepCloneable<ConfigDataCliqueChallengeSMatchInfo>
{
	public const int SCORE_MAX = 99999;

	public HashSet<int> RacingLevelIds = new HashSet<int>();

	public static Dictionary<int, ConfigDataCliqueChallengeSMatchInfo> ActivityId2ContentDict = new Dictionary<int, ConfigDataCliqueChallengeSMatchInfo>();

	private static readonly MessageParser<ConfigDataCliqueChallengeSMatchInfo> _parser = new MessageParser<ConfigDataCliqueChallengeSMatchInfo>(() => new ConfigDataCliqueChallengeSMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int RacingCliqueTypeFieldNumber = 4;

	private CliqueChallengeCliqueType RacingCliqueType_;

	public const int RacingTaskIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RacingTaskIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RacingTaskIds_ = CommonFields.DefaultInts;

	public const int TaskMailIdFieldNumber = 6;

	private int TaskMailId_;

	public const int RacingRewardsFieldNumber = 7;

	private static readonly FieldCodec<RacingRewardItem> _repeated_RacingRewards_codec = FieldCodec.ForMessage(58u, RacingRewardItem.Parser);

	private RepeatedField<RacingRewardItem> RacingRewards_ = CommonFields.DefaultRacingRewardItems;

	public const int FastPassRankingListTypeFieldNumber = 8;

	private RankingListType FastPassRankingListType_;

	public const int RankListNumFieldNumber = 9;

	private int RankListNum_;

	public const int BgImageFieldNumber = 10;

	private string BgImage_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeSMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeSMatchInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCliqueType RacingCliqueType
	{
		get
		{
			return RacingCliqueType_;
		}
		set
		{
			RacingCliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RacingTaskIds => RacingTaskIds_;

	[DebuggerNonUserCode]
	public int TaskMailId
	{
		get
		{
			return TaskMailId_;
		}
		set
		{
			TaskMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RacingRewardItem> RacingRewards => RacingRewards_;

	[DebuggerNonUserCode]
	public RankingListType FastPassRankingListType
	{
		get
		{
			return FastPassRankingListType_;
		}
		set
		{
			FastPassRankingListType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankListNum
	{
		get
		{
			return RankListNum_;
		}
		set
		{
			RankListNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BgImage
	{
		get
		{
			return BgImage_;
		}
		set
		{
			BgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeSMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeSMatchInfo(ConfigDataCliqueChallengeSMatchInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		RacingCliqueType_ = p1.RacingCliqueType_;
		RacingTaskIds_ = p1.RacingTaskIds_.Clone();
		TaskMailId_ = p1.TaskMailId_;
		RacingRewards_ = p1.RacingRewards_.Clone();
		FastPassRankingListType_ = p1.FastPassRankingListType_;
		RankListNum_ = p1.RankListNum_;
		BgImage_ = p1.BgImage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeSMatchInfo Clone()
	{
		return new ConfigDataCliqueChallengeSMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeSMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeSMatchInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (RacingCliqueType != p1.RacingCliqueType)
		{
			return false;
		}
		if (!RacingTaskIds_.Equals(p1.RacingTaskIds_))
		{
			return false;
		}
		if (TaskMailId != p1.TaskMailId)
		{
			return false;
		}
		if (!RacingRewards_.Equals(p1.RacingRewards_))
		{
			return false;
		}
		if (FastPassRankingListType != p1.FastPassRankingListType)
		{
			return false;
		}
		if (RankListNum != p1.RankListNum)
		{
			return false;
		}
		if (BgImage != p1.BgImage)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (RacingCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num ^= RacingCliqueType.GetHashCode();
		}
		num ^= RacingTaskIds_.GetHashCode();
		if (TaskMailId != 0)
		{
			num ^= TaskMailId.GetHashCode();
		}
		num ^= RacingRewards_.GetHashCode();
		if (FastPassRankingListType != RankingListType.RankingListType_None)
		{
			num ^= FastPassRankingListType.GetHashCode();
		}
		if (RankListNum != 0)
		{
			num ^= RankListNum.GetHashCode();
		}
		if (BgImage.Length != 0)
		{
			num ^= BgImage.GetHashCode();
		}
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		if (RacingCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)RacingCliqueType);
		}
		RacingTaskIds_.WriteTo(p1, _repeated_RacingTaskIds_codec);
		if (TaskMailId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TaskMailId);
		}
		RacingRewards_.WriteTo(p1, _repeated_RacingRewards_codec);
		if (FastPassRankingListType != RankingListType.RankingListType_None)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)FastPassRankingListType);
		}
		if (RankListNum != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(RankListNum);
		}
		if (BgImage.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(BgImage);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (RacingCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RacingCliqueType);
		}
		num += RacingTaskIds_.CalculateSize(_repeated_RacingTaskIds_codec);
		if (TaskMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskMailId);
		}
		num += RacingRewards_.CalculateSize(_repeated_RacingRewards_codec);
		if (FastPassRankingListType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FastPassRankingListType);
		}
		if (RankListNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankListNum);
		}
		if (BgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BgImage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeSMatchInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (p1.RacingCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			RacingCliqueType = p1.RacingCliqueType;
		}
		if (RacingTaskIds_ == CommonFields.DefaultInts)
		{
			RacingTaskIds_ = CommonFields.TempInts;
			RacingTaskIds_.Add(p1.RacingTaskIds_);
			if (RacingTaskIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RacingTaskIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RacingTaskIds_.Add(p1.RacingTaskIds_);
		}
		if (p1.TaskMailId != 0)
		{
			TaskMailId = p1.TaskMailId;
		}
		if (RacingRewards_ == CommonFields.DefaultRacingRewardItems)
		{
			RacingRewards_ = CommonFields.TempRacingRewardItems;
			RacingRewards_.Add(p1.RacingRewards_);
			if (RacingRewards_.Count != 0)
			{
				CommonFields.TempRacingRewardItems = new RepeatedField<RacingRewardItem>();
			}
			else
			{
				RacingRewards_ = CommonFields.DefaultRacingRewardItems;
			}
		}
		else
		{
			RacingRewards_.Add(p1.RacingRewards_);
		}
		if (p1.FastPassRankingListType != RankingListType.RankingListType_None)
		{
			FastPassRankingListType = p1.FastPassRankingListType;
		}
		if (p1.RankListNum != 0)
		{
			RankListNum = p1.RankListNum;
		}
		if (p1.BgImage.Length != 0)
		{
			BgImage = p1.BgImage;
		}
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
				RacingCliqueType_ = (CliqueChallengeCliqueType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (RacingTaskIds_ == CommonFields.DefaultInts)
				{
					RacingTaskIds_ = CommonFields.TempInts;
					RacingTaskIds_.AddEntriesFrom(p1, _repeated_RacingTaskIds_codec);
					if (RacingTaskIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RacingTaskIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RacingTaskIds_.AddEntriesFrom(p1, _repeated_RacingTaskIds_codec);
				}
				break;
			case 48u:
				TaskMailId = p1.ReadInt32();
				break;
			case 58u:
				if (RacingRewards_ == CommonFields.DefaultRacingRewardItems)
				{
					RacingRewards_ = CommonFields.TempRacingRewardItems;
					RacingRewards_.AddEntriesFrom(p1, _repeated_RacingRewards_codec);
					if (RacingRewards_.Count != 0)
					{
						CommonFields.TempRacingRewardItems = new RepeatedField<RacingRewardItem>();
					}
					else
					{
						RacingRewards_ = CommonFields.DefaultRacingRewardItems;
					}
				}
				else
				{
					RacingRewards_.AddEntriesFrom(p1, _repeated_RacingRewards_codec);
				}
				break;
			case 64u:
				FastPassRankingListType_ = (RankingListType)p1.ReadEnum();
				break;
			case 72u:
				RankListNum = p1.ReadInt32();
				break;
			case 82u:
				BgImage = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
