using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEnchantmentScrollSelectInfo : IMessage<ConfigDataEnchantmentScrollSelectInfo>, IMessage, IEquatable<ConfigDataEnchantmentScrollSelectInfo>, IDeepCloneable<ConfigDataEnchantmentScrollSelectInfo>
{
	private static readonly MessageParser<ConfigDataEnchantmentScrollSelectInfo> _parser = new MessageParser<ConfigDataEnchantmentScrollSelectInfo>(() => new ConfigDataEnchantmentScrollSelectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int SelectTimesRewardInfosFieldNumber = 4;

	private static readonly FieldCodec<SelectTimesRewardInfo> _repeated_SelectTimesRewardInfos_codec = FieldCodec.ForMessage(34u, SelectTimesRewardInfo.Parser);

	private RepeatedField<SelectTimesRewardInfo> SelectTimesRewardInfos_ = CommonFields.DefaultSelectTimesRewardInfos;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	public const int FreeTimesFieldNumber = 6;

	private int FreeTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEnchantmentScrollSelectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEnchantmentScrollSelectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<SelectTimesRewardInfo> SelectTimesRewardInfos => SelectTimesRewardInfos_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FreeTimes
	{
		get
		{
			return FreeTimes_;
		}
		set
		{
			FreeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollSelectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollSelectInfo(ConfigDataEnchantmentScrollSelectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NeedItems_ = _1.NeedItems_.Clone();
		SelectTimesRewardInfos_ = _1.SelectTimesRewardInfos_.Clone();
		Reward_ = _1.Reward_;
		FreeTimes_ = _1.FreeTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollSelectInfo Clone()
	{
		return new ConfigDataEnchantmentScrollSelectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEnchantmentScrollSelectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEnchantmentScrollSelectInfo _1)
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
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (!SelectTimesRewardInfos_.Equals(_1.SelectTimesRewardInfos_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (FreeTimes != _1.FreeTimes)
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
		num ^= NeedItems_.GetHashCode();
		num ^= SelectTimesRewardInfos_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (FreeTimes != 0)
		{
			num ^= FreeTimes.GetHashCode();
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
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		SelectTimesRewardInfos_.WriteTo(_1, _repeated_SelectTimesRewardInfos_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Reward);
		}
		if (FreeTimes != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FreeTimes);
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
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		num += SelectTimesRewardInfos_.CalculateSize(_repeated_SelectTimesRewardInfos_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (FreeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEnchantmentScrollSelectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(_1.NeedItems_);
		}
		if (SelectTimesRewardInfos_ == CommonFields.DefaultSelectTimesRewardInfos)
		{
			SelectTimesRewardInfos_ = CommonFields.TempSelectTimesRewardInfos;
			SelectTimesRewardInfos_.Add(_1.SelectTimesRewardInfos_);
			if (SelectTimesRewardInfos_.Count != 0)
			{
				CommonFields.TempSelectTimesRewardInfos = new RepeatedField<SelectTimesRewardInfo>();
			}
			else
			{
				SelectTimesRewardInfos_ = CommonFields.DefaultSelectTimesRewardInfos;
			}
		}
		else
		{
			SelectTimesRewardInfos_.Add(_1.SelectTimesRewardInfos_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.FreeTimes != 0)
		{
			FreeTimes = _1.FreeTimes;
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
			case 26u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 34u:
				if (SelectTimesRewardInfos_ == CommonFields.DefaultSelectTimesRewardInfos)
				{
					SelectTimesRewardInfos_ = CommonFields.TempSelectTimesRewardInfos;
					SelectTimesRewardInfos_.AddEntriesFrom(_1, _repeated_SelectTimesRewardInfos_codec);
					if (SelectTimesRewardInfos_.Count != 0)
					{
						CommonFields.TempSelectTimesRewardInfos = new RepeatedField<SelectTimesRewardInfo>();
					}
					else
					{
						SelectTimesRewardInfos_ = CommonFields.DefaultSelectTimesRewardInfos;
					}
				}
				else
				{
					SelectTimesRewardInfos_.AddEntriesFrom(_1, _repeated_SelectTimesRewardInfos_codec);
				}
				break;
			case 40u:
				Reward = _1.ReadInt32();
				break;
			case 48u:
				FreeTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
