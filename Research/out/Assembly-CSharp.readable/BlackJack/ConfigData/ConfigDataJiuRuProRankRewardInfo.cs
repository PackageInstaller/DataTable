using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProRankRewardInfo : IMessage<ConfigDataJiuRuProRankRewardInfo>, IMessage, IEquatable<ConfigDataJiuRuProRankRewardInfo>, IDeepCloneable<ConfigDataJiuRuProRankRewardInfo>
{
	private static Dictionary<int, List<ConfigDataJiuRuProRankRewardInfo>> s_groupInfos = new Dictionary<int, List<ConfigDataJiuRuProRankRewardInfo>>();

	private static readonly MessageParser<ConfigDataJiuRuProRankRewardInfo> _parser = new MessageParser<ConfigDataJiuRuProRankRewardInfo>(() => new ConfigDataJiuRuProRankRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIDFieldNumber = 3;

	private int GroupID_;

	public const int RankRangeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RankRange_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RankRange_ = CommonFields.DefaultInts;

	public const int RewardInfosFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_RewardInfos_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> RewardInfos_ = CommonFields.DefaultItemInfos;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProRankRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProRankRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> RewardInfos => RewardInfos_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	public static void RegistRankRewardInfo(ConfigDataJiuRuProRankRewardInfo p1)
	{
		if (!s_groupInfos.TryGetValue(p1.GroupID, out var value))
		{
			value = new List<ConfigDataJiuRuProRankRewardInfo>();
			s_groupInfos.set_Item(p1.GroupID, value);
		}
		value.Add(p1);
		value.Sort((ConfigDataJiuRuProRankRewardInfo configDataJiuRuProRankRewardInfo, ConfigDataJiuRuProRankRewardInfo configDataJiuRuProRankRewardInfo2) => configDataJiuRuProRankRewardInfo.RankRange.get_Item(0) - configDataJiuRuProRankRewardInfo2.RankRange.get_Item(0));
	}

	public static List<ConfigDataJiuRuProRankRewardInfo> GetRankRewardByGroup(int p1)
	{
		if (!s_groupInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRankRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRankRewardInfo(ConfigDataJiuRuProRankRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupID_ = p1.GroupID_;
		RankRange_ = p1.RankRange_.Clone();
		RewardInfos_ = p1.RewardInfos_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRankRewardInfo Clone()
	{
		return new ConfigDataJiuRuProRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProRankRewardInfo p1)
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
		if (GroupID != p1.GroupID)
		{
			return false;
		}
		if (!RankRange_.Equals(p1.RankRange_))
		{
			return false;
		}
		if (!RewardInfos_.Equals(p1.RewardInfos_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (GroupID != 0)
		{
			num ^= GroupID.GetHashCode();
		}
		num ^= RankRange_.GetHashCode();
		num ^= RewardInfos_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (GroupID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupID);
		}
		RankRange_.WriteTo(p1, _repeated_RankRange_codec);
		RewardInfos_.WriteTo(p1, _repeated_RewardInfos_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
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
		if (GroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupID);
		}
		num += RankRange_.CalculateSize(_repeated_RankRange_codec);
		num += RewardInfos_.CalculateSize(_repeated_RewardInfos_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProRankRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupID != 0)
		{
			GroupID = p1.GroupID;
		}
		if (RankRange_ == CommonFields.DefaultInts)
		{
			RankRange_ = CommonFields.TempInts;
			RankRange_.Add(p1.RankRange_);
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
			RankRange_.Add(p1.RankRange_);
		}
		if (RewardInfos_ == CommonFields.DefaultItemInfos)
		{
			RewardInfos_ = CommonFields.TempItemInfos;
			RewardInfos_.Add(p1.RewardInfos_);
			if (RewardInfos_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				RewardInfos_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			RewardInfos_.Add(p1.RewardInfos_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				GroupID = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (RankRange_ == CommonFields.DefaultInts)
				{
					RankRange_ = CommonFields.TempInts;
					RankRange_.AddEntriesFrom(p1, _repeated_RankRange_codec);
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
					RankRange_.AddEntriesFrom(p1, _repeated_RankRange_codec);
				}
				break;
			case 42u:
				if (RewardInfos_ == CommonFields.DefaultItemInfos)
				{
					RewardInfos_ = CommonFields.TempItemInfos;
					RewardInfos_.AddEntriesFrom(p1, _repeated_RewardInfos_codec);
					if (RewardInfos_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						RewardInfos_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					RewardInfos_.AddEntriesFrom(p1, _repeated_RewardInfos_codec);
				}
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
