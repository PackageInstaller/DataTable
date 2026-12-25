using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCurrencyInfo : IMessage<ConfigDataCurrencyInfo>, IMessage, IEquatable<ConfigDataCurrencyInfo>, IDeepCloneable<ConfigDataCurrencyInfo>
{
	public static Dictionary<CurrencyType, ConfigDataCurrencyInfo> Type2Data = new Dictionary<CurrencyType, ConfigDataCurrencyInfo>();

	private static readonly MessageParser<ConfigDataCurrencyInfo> _parser = new MessageParser<ConfigDataCurrencyInfo>(() => new ConfigDataCurrencyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CurrencyTypeFieldNumber = 3;

	private CurrencyType CurrencyType_;

	public const int GotMaxDailyFieldNumber = 4;

	private int GotMaxDaily_;

	public const int GotMaxWeeklyFieldNumber = 5;

	private int GotMaxWeekly_;

	public const int CanGmtModifyToMinusFieldNumber = 6;

	private bool CanGmtModifyToMinus_;

	public const int AccumulateGotMaxFieldNumber = 7;

	private int AccumulateGotMax_;

	public const int GetPathListFieldNumber = 8;

	private static readonly FieldCodec<GetPathData> _repeated_GetPathList_codec = FieldCodec.ForMessage(66u, GetPathData.Parser);

	private RepeatedField<GetPathData> GetPathList_ = CommonFields.DefaultGetPathDatas;

	public const int SellInGiftInfosFieldNumber = 9;

	private static readonly FieldCodec<GiftInfo> _repeated_SellInGiftInfos_codec = FieldCodec.ForMessage(74u, GiftInfo.Parser);

	private RepeatedField<GiftInfo> SellInGiftInfos_ = CommonFields.DefaultGiftInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCurrencyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCurrencyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CurrencyType CurrencyType
	{
		get
		{
			return CurrencyType_;
		}
		set
		{
			CurrencyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotMaxDaily
	{
		get
		{
			return GotMaxDaily_;
		}
		set
		{
			GotMaxDaily_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotMaxWeekly
	{
		get
		{
			return GotMaxWeekly_;
		}
		set
		{
			GotMaxWeekly_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanGmtModifyToMinus
	{
		get
		{
			return CanGmtModifyToMinus_;
		}
		set
		{
			CanGmtModifyToMinus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateGotMax
	{
		get
		{
			return AccumulateGotMax_;
		}
		set
		{
			AccumulateGotMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GetPathData> GetPathList => GetPathList_;

	[DebuggerNonUserCode]
	public RepeatedField<GiftInfo> SellInGiftInfos => SellInGiftInfos_;

	[DebuggerNonUserCode]
	public ConfigDataCurrencyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCurrencyInfo(ConfigDataCurrencyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CurrencyType_ = p1.CurrencyType_;
		GotMaxDaily_ = p1.GotMaxDaily_;
		GotMaxWeekly_ = p1.GotMaxWeekly_;
		CanGmtModifyToMinus_ = p1.CanGmtModifyToMinus_;
		AccumulateGotMax_ = p1.AccumulateGotMax_;
		GetPathList_ = p1.GetPathList_.Clone();
		SellInGiftInfos_ = p1.SellInGiftInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCurrencyInfo Clone()
	{
		return new ConfigDataCurrencyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCurrencyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCurrencyInfo p1)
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
		if (CurrencyType != p1.CurrencyType)
		{
			return false;
		}
		if (GotMaxDaily != p1.GotMaxDaily)
		{
			return false;
		}
		if (GotMaxWeekly != p1.GotMaxWeekly)
		{
			return false;
		}
		if (CanGmtModifyToMinus != p1.CanGmtModifyToMinus)
		{
			return false;
		}
		if (AccumulateGotMax != p1.AccumulateGotMax)
		{
			return false;
		}
		if (!GetPathList_.Equals(p1.GetPathList_))
		{
			return false;
		}
		if (!SellInGiftInfos_.Equals(p1.SellInGiftInfos_))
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
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= CurrencyType.GetHashCode();
		}
		if (GotMaxDaily != 0)
		{
			num ^= GotMaxDaily.GetHashCode();
		}
		if (GotMaxWeekly != 0)
		{
			num ^= GotMaxWeekly.GetHashCode();
		}
		if (CanGmtModifyToMinus)
		{
			num ^= CanGmtModifyToMinus.GetHashCode();
		}
		if (AccumulateGotMax != 0)
		{
			num ^= AccumulateGotMax.GetHashCode();
		}
		num ^= GetPathList_.GetHashCode();
		num ^= SellInGiftInfos_.GetHashCode();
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
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CurrencyType);
		}
		if (GotMaxDaily != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GotMaxDaily);
		}
		if (GotMaxWeekly != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GotMaxWeekly);
		}
		if (CanGmtModifyToMinus)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(CanGmtModifyToMinus);
		}
		if (AccumulateGotMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AccumulateGotMax);
		}
		GetPathList_.WriteTo(p1, _repeated_GetPathList_codec);
		SellInGiftInfos_.WriteTo(p1, _repeated_SellInGiftInfos_codec);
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
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CurrencyType);
		}
		if (GotMaxDaily != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotMaxDaily);
		}
		if (GotMaxWeekly != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotMaxWeekly);
		}
		if (CanGmtModifyToMinus)
		{
			num += 2;
		}
		if (AccumulateGotMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateGotMax);
		}
		num += GetPathList_.CalculateSize(_repeated_GetPathList_codec);
		num += SellInGiftInfos_.CalculateSize(_repeated_SellInGiftInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCurrencyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			CurrencyType = p1.CurrencyType;
		}
		if (p1.GotMaxDaily != 0)
		{
			GotMaxDaily = p1.GotMaxDaily;
		}
		if (p1.GotMaxWeekly != 0)
		{
			GotMaxWeekly = p1.GotMaxWeekly;
		}
		if (p1.CanGmtModifyToMinus)
		{
			CanGmtModifyToMinus = p1.CanGmtModifyToMinus;
		}
		if (p1.AccumulateGotMax != 0)
		{
			AccumulateGotMax = p1.AccumulateGotMax;
		}
		if (GetPathList_ == CommonFields.DefaultGetPathDatas)
		{
			GetPathList_ = CommonFields.TempGetPathDatas;
			GetPathList_.Add(p1.GetPathList_);
			if (GetPathList_.Count != 0)
			{
				CommonFields.TempGetPathDatas = new RepeatedField<GetPathData>();
			}
			else
			{
				GetPathList_ = CommonFields.DefaultGetPathDatas;
			}
		}
		else
		{
			GetPathList_.Add(p1.GetPathList_);
		}
		if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
		{
			SellInGiftInfos_ = CommonFields.TempGiftInfos;
			SellInGiftInfos_.Add(p1.SellInGiftInfos_);
			if (SellInGiftInfos_.Count != 0)
			{
				CommonFields.TempGiftInfos = new RepeatedField<GiftInfo>();
			}
			else
			{
				SellInGiftInfos_ = CommonFields.DefaultGiftInfos;
			}
		}
		else
		{
			SellInGiftInfos_.Add(p1.SellInGiftInfos_);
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
				CurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 32u:
				GotMaxDaily = p1.ReadInt32();
				break;
			case 40u:
				GotMaxWeekly = p1.ReadInt32();
				break;
			case 48u:
				CanGmtModifyToMinus = p1.ReadBool();
				break;
			case 56u:
				AccumulateGotMax = p1.ReadInt32();
				break;
			case 66u:
				if (GetPathList_ == CommonFields.DefaultGetPathDatas)
				{
					GetPathList_ = CommonFields.TempGetPathDatas;
					GetPathList_.AddEntriesFrom(p1, _repeated_GetPathList_codec);
					if (GetPathList_.Count != 0)
					{
						CommonFields.TempGetPathDatas = new RepeatedField<GetPathData>();
					}
					else
					{
						GetPathList_ = CommonFields.DefaultGetPathDatas;
					}
				}
				else
				{
					GetPathList_.AddEntriesFrom(p1, _repeated_GetPathList_codec);
				}
				break;
			case 74u:
				if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
				{
					SellInGiftInfos_ = CommonFields.TempGiftInfos;
					SellInGiftInfos_.AddEntriesFrom(p1, _repeated_SellInGiftInfos_codec);
					if (SellInGiftInfos_.Count != 0)
					{
						CommonFields.TempGiftInfos = new RepeatedField<GiftInfo>();
					}
					else
					{
						SellInGiftInfos_ = CommonFields.DefaultGiftInfos;
					}
				}
				else
				{
					SellInGiftInfos_.AddEntriesFrom(p1, _repeated_SellInGiftInfos_codec);
				}
				break;
			}
		}
	}
}
