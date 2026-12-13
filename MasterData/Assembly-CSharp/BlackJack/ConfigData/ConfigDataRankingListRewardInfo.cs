using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRankingListRewardInfo : IMessage<ConfigDataRankingListRewardInfo>, IMessage, IEquatable<ConfigDataRankingListRewardInfo>, IDeepCloneable<ConfigDataRankingListRewardInfo>
{
	public static Dictionary<int, ConfigDataRankingListRewardInfo> DefaultReward = new Dictionary<int, ConfigDataRankingListRewardInfo>();

	private static Dictionary<int, List<ConfigDataRankingListRewardInfo>> s_groupInfo = new Dictionary<int, List<ConfigDataRankingListRewardInfo>>();

	private static readonly MessageParser<ConfigDataRankingListRewardInfo> _parser = new MessageParser<ConfigDataRankingListRewardInfo>(() => new ConfigDataRankingListRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIDFieldNumber = 3;

	private int GroupID_;

	public const int RankRangeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RankRange_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RankRange_ = CommonFields.DefaultInts;

	public const int RewardMailTemplateIdFieldNumber = 5;

	private int RewardMailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRankingListRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRankingListRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupID
	{
		get
		{
			return GroupID_;
		}
		set
		{
			GroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RankRange => RankRange_;

	[DebuggerNonUserCode]
	public int RewardMailTemplateId
	{
		get
		{
			return RewardMailTemplateId_;
		}
		set
		{
			RewardMailTemplateId_ = value;
		}
	}

	public static void RegistRewardInfo(ConfigDataRankingListRewardInfo _1)
	{
		if (_1 != null && _1.RankRange.Count == 2)
		{
			if (!s_groupInfo.TryGetValue(_1.GroupID, out var value))
			{
				value = new List<ConfigDataRankingListRewardInfo>();
				s_groupInfo.set_Item(_1.GroupID, value);
			}
			value.Add(_1);
			if (_1.RankRange.get_Item(1) == -1)
			{
				DefaultReward.set_Item(_1.GroupID, _1);
			}
		}
	}

	public static ConfigDataRankingListRewardInfo GetRankReward(int _1, int _1)
	{
		if (!s_groupInfo.TryGetValue(_1, out var value))
		{
			return null;
		}
		foreach (ConfigDataRankingListRewardInfo item in value)
		{
			if (_1 >= item.RankRange.get_Item(0) && _1 <= item.RankRange.get_Item(1))
			{
				return item;
			}
		}
		ConfigDataRankingListRewardInfo value2 = null;
		DefaultReward.TryGetValue(_1, out value2);
		return value2;
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListRewardInfo(ConfigDataRankingListRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupID_ = _1.GroupID_;
		RankRange_ = _1.RankRange_.Clone();
		RewardMailTemplateId_ = _1.RewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListRewardInfo Clone()
	{
		return new ConfigDataRankingListRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRankingListRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRankingListRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (GroupID != _1.GroupID)
		{
			return false;
		}
		if (!RankRange_.Equals(_1.RankRange_))
		{
			return false;
		}
		if (RewardMailTemplateId != _1.RewardMailTemplateId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (GroupID != 0)
		{
			num ^= GroupID.GetHashCode();
		}
		num ^= RankRange_.GetHashCode();
		if (RewardMailTemplateId != 0)
		{
			num ^= RewardMailTemplateId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GroupID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupID);
		}
		RankRange_.WriteTo(_1, _repeated_RankRange_codec);
		if (RewardMailTemplateId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RewardMailTemplateId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (GroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupID);
		}
		num += RankRange_.CalculateSize(_repeated_RankRange_codec);
		if (RewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardMailTemplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRankingListRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupID != 0)
		{
			GroupID = _1.GroupID;
		}
		if (RankRange_ == CommonFields.DefaultInts)
		{
			RankRange_ = CommonFields.TempInts;
			RankRange_.Add(_1.RankRange_);
			if (RankRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RankRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RankRange_.Add(_1.RankRange_);
		}
		if (_1.RewardMailTemplateId != 0)
		{
			RewardMailTemplateId = _1.RewardMailTemplateId;
		}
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				GroupID = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (RankRange_ == CommonFields.DefaultInts)
				{
					RankRange_ = CommonFields.TempInts;
					RankRange_.AddEntriesFrom(_1, _repeated_RankRange_codec);
					if (RankRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RankRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RankRange_.AddEntriesFrom(_1, _repeated_RankRange_codec);
				}
				break;
			case 40u:
				RewardMailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
