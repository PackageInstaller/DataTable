using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationChallengeInfo : IMessage<ConfigDataGDTribulationChallengeInfo>, IMessage, IEquatable<ConfigDataGDTribulationChallengeInfo>, IDeepCloneable<ConfigDataGDTribulationChallengeInfo>
{
	public const int TURN_MAX = 99999;

	public static Dictionary<int, ConfigDataGDTribulationChallengeInfo> ActivityId2ContentDict = new Dictionary<int, ConfigDataGDTribulationChallengeInfo>();

	private static readonly MessageParser<ConfigDataGDTribulationChallengeInfo> _parser = new MessageParser<ConfigDataGDTribulationChallengeInfo>(() => new ConfigDataGDTribulationChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int JoinDaysFieldNumber = 4;

	private int JoinDays_;

	public const int JoinLevelIdFieldNumber = 5;

	private int JoinLevelId_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<GDCRewardItem> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, GDCRewardItem.Parser);

	private RepeatedField<GDCRewardItem> Rewards_ = CommonFields.DefaultGDCRewardItems;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationChallengeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int JoinDays
	{
		get
		{
			return JoinDays_;
		}
		set
		{
			JoinDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JoinLevelId
	{
		get
		{
			return JoinLevelId_;
		}
		set
		{
			JoinLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GDCRewardItem> Rewards => Rewards_;

	public static int GetActivityIdFromLevelId(int p1)
	{
		foreach (ConfigDataGDTribulationChallengeInfo value in ActivityId2ContentDict.Values)
		{
			if (value.JoinLevelId == p1)
			{
				return value.ActivityId;
			}
		}
		return 0;
	}

	public bool CanJoinLeadboard(DateTime p1, DateTime p2)
	{
		return p2.AddDays(JoinDays) > p1;
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeInfo(ConfigDataGDTribulationChallengeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		JoinDays_ = p1.JoinDays_;
		JoinLevelId_ = p1.JoinLevelId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeInfo Clone()
	{
		return new ConfigDataGDTribulationChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationChallengeInfo p1)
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
		if (JoinDays != p1.JoinDays)
		{
			return false;
		}
		if (JoinLevelId != p1.JoinLevelId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (JoinDays != 0)
		{
			num ^= JoinDays.GetHashCode();
		}
		if (JoinLevelId != 0)
		{
			num ^= JoinLevelId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (JoinDays != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(JoinDays);
		}
		if (JoinLevelId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(JoinLevelId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		if (JoinDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinDays);
		}
		if (JoinLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinLevelId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationChallengeInfo p1)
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
		if (p1.JoinDays != 0)
		{
			JoinDays = p1.JoinDays;
		}
		if (p1.JoinLevelId != 0)
		{
			JoinLevelId = p1.JoinLevelId;
		}
		if (Rewards_ == CommonFields.DefaultGDCRewardItems)
		{
			Rewards_ = CommonFields.TempGDCRewardItems;
			Rewards_.Add(p1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempGDCRewardItems = new RepeatedField<GDCRewardItem>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultGDCRewardItems;
			}
		}
		else
		{
			Rewards_.Add(p1.Rewards_);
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
				JoinDays = p1.ReadInt32();
				break;
			case 40u:
				JoinLevelId = p1.ReadInt32();
				break;
			case 50u:
				if (Rewards_ == CommonFields.DefaultGDCRewardItems)
				{
					Rewards_ = CommonFields.TempGDCRewardItems;
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempGDCRewardItems = new RepeatedField<GDCRewardItem>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultGDCRewardItems;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				}
				break;
			}
		}
	}
}
