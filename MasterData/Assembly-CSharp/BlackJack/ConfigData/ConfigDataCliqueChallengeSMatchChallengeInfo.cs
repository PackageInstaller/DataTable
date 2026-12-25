using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeSMatchChallengeInfo : IMessage<ConfigDataCliqueChallengeSMatchChallengeInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeSMatchChallengeInfo>, IDeepCloneable<ConfigDataCliqueChallengeSMatchChallengeInfo>
{
	public HashSet<int> ChallengeAchievementIds = new HashSet<int>();

	public static Dictionary<int, List<ConfigDataCliqueChallengeSMatchChallengeInfo>> ActivityId2ContentDict = new Dictionary<int, List<ConfigDataCliqueChallengeSMatchChallengeInfo>>();

	private static readonly MessageParser<ConfigDataCliqueChallengeSMatchChallengeInfo> _parser = new MessageParser<ConfigDataCliqueChallengeSMatchChallengeInfo>(() => new ConfigDataCliqueChallengeSMatchChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int ChallengeCliqueTypeFieldNumber = 4;

	private CliqueChallengeCliqueType ChallengeCliqueType_;

	public const int ChallengeRewardsFieldNumber = 5;

	private static readonly FieldCodec<ChallengeRewardItem> _repeated_ChallengeRewards_codec = FieldCodec.ForMessage(42u, ChallengeRewardItem.Parser);

	private RepeatedField<ChallengeRewardItem> ChallengeRewards_ = CommonFields.DefaultChallengeRewardItems;

	public const int StartHoursFieldNumber = 6;

	private int StartHours_;

	public const int EndHoursFieldNumber = 7;

	private int EndHours_;

	public const int BgImageFieldNumber = 8;

	private string BgImage_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeSMatchChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeSMatchChallengeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CliqueChallengeCliqueType ChallengeCliqueType
	{
		get
		{
			return ChallengeCliqueType_;
		}
		set
		{
			ChallengeCliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ChallengeRewardItem> ChallengeRewards => ChallengeRewards_;

	[DebuggerNonUserCode]
	public int StartHours
	{
		get
		{
			return StartHours_;
		}
		set
		{
			StartHours_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndHours
	{
		get
		{
			return EndHours_;
		}
		set
		{
			EndHours_ = value;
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
	public ConfigDataCliqueChallengeSMatchChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeSMatchChallengeInfo(ConfigDataCliqueChallengeSMatchChallengeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		ChallengeCliqueType_ = p1.ChallengeCliqueType_;
		ChallengeRewards_ = p1.ChallengeRewards_.Clone();
		StartHours_ = p1.StartHours_;
		EndHours_ = p1.EndHours_;
		BgImage_ = p1.BgImage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeSMatchChallengeInfo Clone()
	{
		return new ConfigDataCliqueChallengeSMatchChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeSMatchChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeSMatchChallengeInfo p1)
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
		if (ChallengeCliqueType != p1.ChallengeCliqueType)
		{
			return false;
		}
		if (!ChallengeRewards_.Equals(p1.ChallengeRewards_))
		{
			return false;
		}
		if (StartHours != p1.StartHours)
		{
			return false;
		}
		if (EndHours != p1.EndHours)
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
		if (ChallengeCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num ^= ChallengeCliqueType.GetHashCode();
		}
		num ^= ChallengeRewards_.GetHashCode();
		if (StartHours != 0)
		{
			num ^= StartHours.GetHashCode();
		}
		if (EndHours != 0)
		{
			num ^= EndHours.GetHashCode();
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
		if (ChallengeCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ChallengeCliqueType);
		}
		ChallengeRewards_.WriteTo(p1, _repeated_ChallengeRewards_codec);
		if (StartHours != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(StartHours);
		}
		if (EndHours != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EndHours);
		}
		if (BgImage.Length != 0)
		{
			p1.WriteRawTag(66);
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
		if (ChallengeCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeCliqueType);
		}
		num += ChallengeRewards_.CalculateSize(_repeated_ChallengeRewards_codec);
		if (StartHours != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartHours);
		}
		if (EndHours != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndHours);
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
	public void MergeFrom(ConfigDataCliqueChallengeSMatchChallengeInfo p1)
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
		if (p1.ChallengeCliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			ChallengeCliqueType = p1.ChallengeCliqueType;
		}
		if (ChallengeRewards_ == CommonFields.DefaultChallengeRewardItems)
		{
			ChallengeRewards_ = CommonFields.TempChallengeRewardItems;
			ChallengeRewards_.Add(p1.ChallengeRewards_);
			if (ChallengeRewards_.Count != 0)
			{
				CommonFields.TempChallengeRewardItems = new RepeatedField<ChallengeRewardItem>();
			}
			else
			{
				ChallengeRewards_ = CommonFields.DefaultChallengeRewardItems;
			}
		}
		else
		{
			ChallengeRewards_.Add(p1.ChallengeRewards_);
		}
		if (p1.StartHours != 0)
		{
			StartHours = p1.StartHours;
		}
		if (p1.EndHours != 0)
		{
			EndHours = p1.EndHours;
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
				ChallengeCliqueType_ = (CliqueChallengeCliqueType)p1.ReadEnum();
				break;
			case 42u:
				if (ChallengeRewards_ == CommonFields.DefaultChallengeRewardItems)
				{
					ChallengeRewards_ = CommonFields.TempChallengeRewardItems;
					ChallengeRewards_.AddEntriesFrom(p1, _repeated_ChallengeRewards_codec);
					if (ChallengeRewards_.Count != 0)
					{
						CommonFields.TempChallengeRewardItems = new RepeatedField<ChallengeRewardItem>();
					}
					else
					{
						ChallengeRewards_ = CommonFields.DefaultChallengeRewardItems;
					}
				}
				else
				{
					ChallengeRewards_.AddEntriesFrom(p1, _repeated_ChallengeRewards_codec);
				}
				break;
			case 48u:
				StartHours = p1.ReadInt32();
				break;
			case 56u:
				EndHours = p1.ReadInt32();
				break;
			case 66u:
				BgImage = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
