using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelFirstCustomInfo : IMessage<ConfigDataHomeTravelFirstCustomInfo>, IMessage, IEquatable<ConfigDataHomeTravelFirstCustomInfo>, IDeepCloneable<ConfigDataHomeTravelFirstCustomInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelFirstCustomInfo> _parser = new MessageParser<ConfigDataHomeTravelFirstCustomInfo>(() => new ConfigDataHomeTravelFirstCustomInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TimeFieldNumber = 3;

	private int Time_;

	public const int EventSeqFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_EventSeq_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> EventSeq_ = CommonFields.DefaultInts;

	public const int ConsumeFoodFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_ConsumeFood_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ConsumeFood_ = CommonFields.DefaultItemInfos;

	public const int ProductFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_Product_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Product_ = CommonFields.DefaultItemInfos;

	public const int CityExpFieldNumber = 7;

	private int CityExp_;

	public const int CharacterExpFieldNumber = 8;

	private int CharacterExp_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelFirstCustomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelFirstCustomInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EventSeq => EventSeq_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ConsumeFood => ConsumeFood_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Product => Product_;

	[DebuggerNonUserCode]
	public int CityExp
	{
		get
		{
			return CityExp_;
		}
		set
		{
			CityExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFirstCustomInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFirstCustomInfo(ConfigDataHomeTravelFirstCustomInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Time_ = p1.Time_;
		EventSeq_ = p1.EventSeq_.Clone();
		ConsumeFood_ = p1.ConsumeFood_.Clone();
		Product_ = p1.Product_.Clone();
		CityExp_ = p1.CityExp_;
		CharacterExp_ = p1.CharacterExp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFirstCustomInfo Clone()
	{
		return new ConfigDataHomeTravelFirstCustomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelFirstCustomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelFirstCustomInfo p1)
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
		if (Time != p1.Time)
		{
			return false;
		}
		if (!EventSeq_.Equals(p1.EventSeq_))
		{
			return false;
		}
		if (!ConsumeFood_.Equals(p1.ConsumeFood_))
		{
			return false;
		}
		if (!Product_.Equals(p1.Product_))
		{
			return false;
		}
		if (CityExp != p1.CityExp)
		{
			return false;
		}
		if (CharacterExp != p1.CharacterExp)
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
		if (Time != 0)
		{
			num ^= Time.GetHashCode();
		}
		num ^= EventSeq_.GetHashCode();
		num ^= ConsumeFood_.GetHashCode();
		num ^= Product_.GetHashCode();
		if (CityExp != 0)
		{
			num ^= CityExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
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
		if (Time != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Time);
		}
		EventSeq_.WriteTo(p1, _repeated_EventSeq_codec);
		ConsumeFood_.WriteTo(p1, _repeated_ConsumeFood_codec);
		Product_.WriteTo(p1, _repeated_Product_codec);
		if (CityExp != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CityExp);
		}
		if (CharacterExp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CharacterExp);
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
		if (Time != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Time);
		}
		num += EventSeq_.CalculateSize(_repeated_EventSeq_codec);
		num += ConsumeFood_.CalculateSize(_repeated_ConsumeFood_codec);
		num += Product_.CalculateSize(_repeated_Product_codec);
		if (CityExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityExp);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelFirstCustomInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Time != 0)
		{
			Time = p1.Time;
		}
		if (EventSeq_ == CommonFields.DefaultInts)
		{
			EventSeq_ = CommonFields.TempInts;
			EventSeq_.Add(p1.EventSeq_);
			if (EventSeq_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventSeq_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventSeq_.Add(p1.EventSeq_);
		}
		if (ConsumeFood_ == CommonFields.DefaultItemInfos)
		{
			ConsumeFood_ = CommonFields.TempItemInfos;
			ConsumeFood_.Add(p1.ConsumeFood_);
			if (ConsumeFood_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ConsumeFood_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ConsumeFood_.Add(p1.ConsumeFood_);
		}
		if (Product_ == CommonFields.DefaultItemInfos)
		{
			Product_ = CommonFields.TempItemInfos;
			Product_.Add(p1.Product_);
			if (Product_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Product_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Product_.Add(p1.Product_);
		}
		if (p1.CityExp != 0)
		{
			CityExp = p1.CityExp;
		}
		if (p1.CharacterExp != 0)
		{
			CharacterExp = p1.CharacterExp;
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
				Time = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (EventSeq_ == CommonFields.DefaultInts)
				{
					EventSeq_ = CommonFields.TempInts;
					EventSeq_.AddEntriesFrom(p1, _repeated_EventSeq_codec);
					if (EventSeq_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventSeq_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventSeq_.AddEntriesFrom(p1, _repeated_EventSeq_codec);
				}
				break;
			case 42u:
				if (ConsumeFood_ == CommonFields.DefaultItemInfos)
				{
					ConsumeFood_ = CommonFields.TempItemInfos;
					ConsumeFood_.AddEntriesFrom(p1, _repeated_ConsumeFood_codec);
					if (ConsumeFood_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ConsumeFood_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ConsumeFood_.AddEntriesFrom(p1, _repeated_ConsumeFood_codec);
				}
				break;
			case 50u:
				if (Product_ == CommonFields.DefaultItemInfos)
				{
					Product_ = CommonFields.TempItemInfos;
					Product_.AddEntriesFrom(p1, _repeated_Product_codec);
					if (Product_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Product_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Product_.AddEntriesFrom(p1, _repeated_Product_codec);
				}
				break;
			case 56u:
				CityExp = p1.ReadInt32();
				break;
			case 64u:
				CharacterExp = p1.ReadInt32();
				break;
			}
		}
	}
}
