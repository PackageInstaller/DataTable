using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameBotDistributeInfo : IMessage<ConfigDataBotGameBotDistributeInfo>, IMessage, IEquatable<ConfigDataBotGameBotDistributeInfo>, IDeepCloneable<ConfigDataBotGameBotDistributeInfo>
{
	private static Dictionary<int, List<ConfigDataBotGameBotDistributeInfo>> s_groupInfos = new Dictionary<int, List<ConfigDataBotGameBotDistributeInfo>>();

	private static readonly MessageParser<ConfigDataBotGameBotDistributeInfo> _parser = new MessageParser<ConfigDataBotGameBotDistributeInfo>(() => new ConfigDataBotGameBotDistributeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int RankRangeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RankRange_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RankRange_ = CommonFields.DefaultInts;

	public const int WeightFieldNumber = 5;

	private int Weight_;

	public const int RateFieldNumber = 6;

	private int Rate_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameBotDistributeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameBotDistributeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RankRange => RankRange_;

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rate
	{
		get
		{
			return Rate_;
		}
		set
		{
			Rate_ = value;
		}
	}

	public static void RegistConf(ConfigDataBotGameBotDistributeInfo p1)
	{
		if (!s_groupInfos.TryGetValue(p1.GroupId, out var value))
		{
			value = new List<ConfigDataBotGameBotDistributeInfo>();
			s_groupInfos.set_Item(p1.GroupId, value);
		}
		value.Add(p1);
		value.Sort((ConfigDataBotGameBotDistributeInfo configDataBotGameBotDistributeInfo, ConfigDataBotGameBotDistributeInfo configDataBotGameBotDistributeInfo2) => configDataBotGameBotDistributeInfo.RankRange.get_Item(0) - configDataBotGameBotDistributeInfo2.RankRange.get_Item(0));
	}

	public static List<ConfigDataBotGameBotDistributeInfo> GetDistributeByGroup(int p1)
	{
		if (!s_groupInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBotDistributeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBotDistributeInfo(ConfigDataBotGameBotDistributeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		RankRange_ = p1.RankRange_.Clone();
		Weight_ = p1.Weight_;
		Rate_ = p1.Rate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBotDistributeInfo Clone()
	{
		return new ConfigDataBotGameBotDistributeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBotGameBotDistributeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameBotDistributeInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!RankRange_.Equals(p1.RankRange_))
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (Rate != p1.Rate)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= RankRange_.GetHashCode();
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Rate != 0)
		{
			num ^= Rate.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		RankRange_.WriteTo(p1, _repeated_RankRange_codec);
		if (Weight != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Weight);
		}
		if (Rate != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Rate);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += RankRange_.CalculateSize(_repeated_RankRange_codec);
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Rate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBotGameBotDistributeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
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
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (p1.Rate != 0)
		{
			Rate = p1.Rate;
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
				GroupId = p1.ReadInt32();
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
			case 40u:
				Weight = p1.ReadInt32();
				break;
			case 48u:
				Rate = p1.ReadInt32();
				break;
			}
		}
	}
}
