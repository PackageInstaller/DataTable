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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string RewardTitles => ConfigDataUtils._0024kGb(RewardTitlesStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRechargeRebatesMultiRewardsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeRebatesMultiRewardsInfo(ConfigDataRechargeRebatesMultiRewardsInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MultiRewards_ = _1.MultiRewards_.Clone();
		TitleStrKey_ = _1.TitleStrKey_;
		RewardTitlesStrKey_ = _1.RewardTitlesStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeRebatesMultiRewardsInfo Clone()
	{
		return new ConfigDataRechargeRebatesMultiRewardsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRechargeRebatesMultiRewardsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRechargeRebatesMultiRewardsInfo _1)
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
		if (!MultiRewards_.Equals(_1.MultiRewards_))
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (RewardTitlesStrKey != _1.RewardTitlesStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		MultiRewards_.WriteTo(_1, _repeated_MultiRewards_codec);
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(TitleStrKey);
		}
		if (RewardTitlesStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RewardTitlesStrKey);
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
	public void MergeFrom(ConfigDataRechargeRebatesMultiRewardsInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MultiRewards_ == CommonFields.DefaultInts)
		{
			MultiRewards_ = CommonFields.TempInts;
			MultiRewards_.Add(_1.MultiRewards_);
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
			MultiRewards_.Add(_1.MultiRewards_);
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.RewardTitlesStrKey.Length != 0)
		{
			RewardTitlesStrKey = _1.RewardTitlesStrKey;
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
			case 26u:
				if (MultiRewards_ == CommonFields.DefaultInts)
				{
					MultiRewards_ = CommonFields.TempInts;
					MultiRewards_.AddEntriesFrom(_1, _repeated_MultiRewards_codec);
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
					MultiRewards_.AddEntriesFrom(_1, _repeated_MultiRewards_codec);
				}
				break;
			case 34u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				RewardTitlesStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
