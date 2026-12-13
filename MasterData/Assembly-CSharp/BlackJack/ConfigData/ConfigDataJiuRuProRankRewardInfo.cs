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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	public static void RegistRankRewardInfo(ConfigDataJiuRuProRankRewardInfo _1)
	{
		if (!s_groupInfos.TryGetValue(_1.GroupID, out var value))
		{
			value = new List<ConfigDataJiuRuProRankRewardInfo>();
			s_groupInfos.set_Item(_1.GroupID, value);
		}
		value.Add(_1);
		value.Sort((ConfigDataJiuRuProRankRewardInfo configDataJiuRuProRankRewardInfo, ConfigDataJiuRuProRankRewardInfo configDataJiuRuProRankRewardInfo2) => configDataJiuRuProRankRewardInfo.RankRange.get_Item(0) - configDataJiuRuProRankRewardInfo2.RankRange.get_Item(0));
	}

	public static List<ConfigDataJiuRuProRankRewardInfo> GetRankRewardByGroup(int _1)
	{
		if (!s_groupInfos.TryGetValue(_1, out var value))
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
	public ConfigDataJiuRuProRankRewardInfo(ConfigDataJiuRuProRankRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupID_ = _1.GroupID_;
		RankRange_ = _1.RankRange_.Clone();
		RewardInfos_ = _1.RewardInfos_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRankRewardInfo Clone()
	{
		return new ConfigDataJiuRuProRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuRuProRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProRankRewardInfo _1)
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
		if (!RewardInfos_.Equals(_1.RewardInfos_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		RewardInfos_.WriteTo(_1, _repeated_RewardInfos_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataJiuRuProRankRewardInfo _1)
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
		if (RewardInfos_ == CommonFields.DefaultItemInfos)
		{
			RewardInfos_ = CommonFields.TempItemInfos;
			RewardInfos_.Add(_1.RewardInfos_);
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
			RewardInfos_.Add(_1.RewardInfos_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 42u:
				if (RewardInfos_ == CommonFields.DefaultItemInfos)
				{
					RewardInfos_ = CommonFields.TempItemInfos;
					RewardInfos_.AddEntriesFrom(_1, _repeated_RewardInfos_codec);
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
					RewardInfos_.AddEntriesFrom(_1, _repeated_RewardInfos_codec);
				}
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
