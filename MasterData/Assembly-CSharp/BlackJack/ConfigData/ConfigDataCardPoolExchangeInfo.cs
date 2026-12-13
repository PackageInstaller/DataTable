using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardPoolExchangeInfo : IMessage<ConfigDataCardPoolExchangeInfo>, IMessage, IEquatable<ConfigDataCardPoolExchangeInfo>, IDeepCloneable<ConfigDataCardPoolExchangeInfo>
{
	private static readonly MessageParser<ConfigDataCardPoolExchangeInfo> _parser = new MessageParser<ConfigDataCardPoolExchangeInfo>(() => new ConfigDataCardPoolExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPoolIdFieldNumber = 3;

	private int CardPoolId_;

	public const int BeforeExchangeItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_BeforeExchangeItems_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> BeforeExchangeItems_ = CommonFields.DefaultItemInfos;

	public const int AfterExchangeItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_AfterExchangeItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> AfterExchangeItems_ = CommonFields.DefaultItemInfos;

	public const int ExchangeTimesFieldNumber = 6;

	private int ExchangeTimes_;

	public const int ExchangeCondListFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_ExchangeCondList_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ExchangeCondList_ = CommonFields.DefaultConditionInfos;

	public const int UnlockTipStrKeyFieldNumber = 8;

	private string UnlockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardPoolExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardPoolExchangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> BeforeExchangeItems => BeforeExchangeItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> AfterExchangeItems => AfterExchangeItems_;

	[DebuggerNonUserCode]
	public int ExchangeTimes
	{
		get
		{
			return ExchangeTimes_;
		}
		set
		{
			ExchangeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ExchangeCondList => ExchangeCondList_;

	[DebuggerNonUserCode]
	public string UnlockTipStrKey
	{
		get
		{
			return UnlockTipStrKey_;
		}
		set
		{
			UnlockTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockTip => ConfigDataUtils._0024MGb(UnlockTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeInfo(ConfigDataCardPoolExchangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardPoolId_ = _1.CardPoolId_;
		BeforeExchangeItems_ = _1.BeforeExchangeItems_.Clone();
		AfterExchangeItems_ = _1.AfterExchangeItems_.Clone();
		ExchangeTimes_ = _1.ExchangeTimes_;
		ExchangeCondList_ = _1.ExchangeCondList_.Clone();
		UnlockTipStrKey_ = _1.UnlockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeInfo Clone()
	{
		return new ConfigDataCardPoolExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCardPoolExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardPoolExchangeInfo _1)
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
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (!BeforeExchangeItems_.Equals(_1.BeforeExchangeItems_))
		{
			return false;
		}
		if (!AfterExchangeItems_.Equals(_1.AfterExchangeItems_))
		{
			return false;
		}
		if (ExchangeTimes != _1.ExchangeTimes)
		{
			return false;
		}
		if (!ExchangeCondList_.Equals(_1.ExchangeCondList_))
		{
			return false;
		}
		if (UnlockTipStrKey != _1.UnlockTipStrKey)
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
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		num ^= BeforeExchangeItems_.GetHashCode();
		num ^= AfterExchangeItems_.GetHashCode();
		if (ExchangeTimes != 0)
		{
			num ^= ExchangeTimes.GetHashCode();
		}
		num ^= ExchangeCondList_.GetHashCode();
		if (UnlockTipStrKey.Length != 0)
		{
			num ^= UnlockTipStrKey.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardPoolId);
		}
		BeforeExchangeItems_.WriteTo(_1, _repeated_BeforeExchangeItems_codec);
		AfterExchangeItems_.WriteTo(_1, _repeated_AfterExchangeItems_codec);
		if (ExchangeTimes != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ExchangeTimes);
		}
		ExchangeCondList_.WriteTo(_1, _repeated_ExchangeCondList_codec);
		if (UnlockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(UnlockTipStrKey);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		num += BeforeExchangeItems_.CalculateSize(_repeated_BeforeExchangeItems_codec);
		num += AfterExchangeItems_.CalculateSize(_repeated_AfterExchangeItems_codec);
		if (ExchangeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeTimes);
		}
		num += ExchangeCondList_.CalculateSize(_repeated_ExchangeCondList_codec);
		if (UnlockTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardPoolExchangeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CardPoolId != 0)
		{
			CardPoolId = _1.CardPoolId;
		}
		if (BeforeExchangeItems_ == CommonFields.DefaultItemInfos)
		{
			BeforeExchangeItems_ = CommonFields.TempItemInfos;
			BeforeExchangeItems_.Add(_1.BeforeExchangeItems_);
			if (BeforeExchangeItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				BeforeExchangeItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			BeforeExchangeItems_.Add(_1.BeforeExchangeItems_);
		}
		if (AfterExchangeItems_ == CommonFields.DefaultItemInfos)
		{
			AfterExchangeItems_ = CommonFields.TempItemInfos;
			AfterExchangeItems_.Add(_1.AfterExchangeItems_);
			if (AfterExchangeItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				AfterExchangeItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			AfterExchangeItems_.Add(_1.AfterExchangeItems_);
		}
		if (_1.ExchangeTimes != 0)
		{
			ExchangeTimes = _1.ExchangeTimes;
		}
		if (ExchangeCondList_ == CommonFields.DefaultConditionInfos)
		{
			ExchangeCondList_ = CommonFields.TempConditionInfos;
			ExchangeCondList_.Add(_1.ExchangeCondList_);
			if (ExchangeCondList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				ExchangeCondList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			ExchangeCondList_.Add(_1.ExchangeCondList_);
		}
		if (_1.UnlockTipStrKey.Length != 0)
		{
			UnlockTipStrKey = _1.UnlockTipStrKey;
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
				CardPoolId = _1.ReadInt32();
				break;
			case 34u:
				if (BeforeExchangeItems_ == CommonFields.DefaultItemInfos)
				{
					BeforeExchangeItems_ = CommonFields.TempItemInfos;
					BeforeExchangeItems_.AddEntriesFrom(_1, _repeated_BeforeExchangeItems_codec);
					if (BeforeExchangeItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						BeforeExchangeItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					BeforeExchangeItems_.AddEntriesFrom(_1, _repeated_BeforeExchangeItems_codec);
				}
				break;
			case 42u:
				if (AfterExchangeItems_ == CommonFields.DefaultItemInfos)
				{
					AfterExchangeItems_ = CommonFields.TempItemInfos;
					AfterExchangeItems_.AddEntriesFrom(_1, _repeated_AfterExchangeItems_codec);
					if (AfterExchangeItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						AfterExchangeItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					AfterExchangeItems_.AddEntriesFrom(_1, _repeated_AfterExchangeItems_codec);
				}
				break;
			case 48u:
				ExchangeTimes = _1.ReadInt32();
				break;
			case 58u:
				if (ExchangeCondList_ == CommonFields.DefaultConditionInfos)
				{
					ExchangeCondList_ = CommonFields.TempConditionInfos;
					ExchangeCondList_.AddEntriesFrom(_1, _repeated_ExchangeCondList_codec);
					if (ExchangeCondList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						ExchangeCondList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					ExchangeCondList_.AddEntriesFrom(_1, _repeated_ExchangeCondList_codec);
				}
				break;
			case 66u:
				UnlockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
