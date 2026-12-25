using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRechargeRebatesMultiRewardsInfo : IMessage<ConfigDataRechargeRebatesMultiRewardsInfo>, IMessage, IEquatable<ConfigDataRechargeRebatesMultiRewardsInfo>, IDeepCloneable<ConfigDataRechargeRebatesMultiRewardsInfo>
{
	private static readonly MessageParser<ConfigDataRechargeRebatesMultiRewardsInfo> _parser = new MessageParser<ConfigDataRechargeRebatesMultiRewardsInfo>(() => new ConfigDataRechargeRebatesMultiRewardsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MultiRewardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MultiRewards_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MultiRewards_ = CommonFields.DefaultInts;

	public const int TitleStrKeyFieldNumber = 4;

	private string TitleStrKey_ = "";

	public const int RewardTitlesStrKeyFieldNumber = 5;

	private string RewardTitlesStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRechargeRebatesMultiRewardsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRechargeRebatesMultiRewardsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MultiRewards => MultiRewards_;

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string RewardTitlesStrKey
	{
		get
		{
			return RewardTitlesStrKey_;
		}
		set
		{
			RewardTitlesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RewardTitles => ConfigDataUtils._0024Shb(RewardTitlesStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRechargeRebatesMultiRewardsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeRebatesMultiRewardsInfo(ConfigDataRechargeRebatesMultiRewardsInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MultiRewards_ = p1.MultiRewards_.Clone();
		TitleStrKey_ = p1.TitleStrKey_;
		RewardTitlesStrKey_ = p1.RewardTitlesStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeRebatesMultiRewardsInfo Clone()
	{
		return new ConfigDataRechargeRebatesMultiRewardsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRechargeRebatesMultiRewardsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRechargeRebatesMultiRewardsInfo p1)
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
		if (!MultiRewards_.Equals(p1.MultiRewards_))
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (RewardTitlesStrKey != p1.RewardTitlesStrKey)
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
		num ^= MultiRewards_.GetHashCode();
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (RewardTitlesStrKey.Length != 0)
		{
			num ^= RewardTitlesStrKey.GetHashCode();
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
		MultiRewards_.WriteTo(p1, _repeated_MultiRewards_codec);
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(TitleStrKey);
		}
		if (RewardTitlesStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RewardTitlesStrKey);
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
		num += MultiRewards_.CalculateSize(_repeated_MultiRewards_codec);
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (RewardTitlesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RewardTitlesStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRechargeRebatesMultiRewardsInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (MultiRewards_ == CommonFields.DefaultInts)
		{
			MultiRewards_ = CommonFields.TempInts;
			MultiRewards_.Add(p1.MultiRewards_);
			if (MultiRewards_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MultiRewards_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MultiRewards_.Add(p1.MultiRewards_);
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.RewardTitlesStrKey.Length != 0)
		{
			RewardTitlesStrKey = p1.RewardTitlesStrKey;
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
			case 26u:
				if (MultiRewards_ == CommonFields.DefaultInts)
				{
					MultiRewards_ = CommonFields.TempInts;
					MultiRewards_.AddEntriesFrom(p1, _repeated_MultiRewards_codec);
					if (MultiRewards_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MultiRewards_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MultiRewards_.AddEntriesFrom(p1, _repeated_MultiRewards_codec);
				}
				break;
			case 34u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				RewardTitlesStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
