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
	public ConfigDataCurrencyInfo(ConfigDataCurrencyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CurrencyType_ = _1.CurrencyType_;
		GotMaxDaily_ = _1.GotMaxDaily_;
		GotMaxWeekly_ = _1.GotMaxWeekly_;
		CanGmtModifyToMinus_ = _1.CanGmtModifyToMinus_;
		AccumulateGotMax_ = _1.AccumulateGotMax_;
		GetPathList_ = _1.GetPathList_.Clone();
		SellInGiftInfos_ = _1.SellInGiftInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCurrencyInfo Clone()
	{
		return new ConfigDataCurrencyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCurrencyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCurrencyInfo _1)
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
		if (CurrencyType != _1.CurrencyType)
		{
			return false;
		}
		if (GotMaxDaily != _1.GotMaxDaily)
		{
			return false;
		}
		if (GotMaxWeekly != _1.GotMaxWeekly)
		{
			return false;
		}
		if (CanGmtModifyToMinus != _1.CanGmtModifyToMinus)
		{
			return false;
		}
		if (AccumulateGotMax != _1.AccumulateGotMax)
		{
			return false;
		}
		if (!GetPathList_.Equals(_1.GetPathList_))
		{
			return false;
		}
		if (!SellInGiftInfos_.Equals(_1.SellInGiftInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CurrencyType);
		}
		if (GotMaxDaily != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GotMaxDaily);
		}
		if (GotMaxWeekly != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GotMaxWeekly);
		}
		if (CanGmtModifyToMinus)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(CanGmtModifyToMinus);
		}
		if (AccumulateGotMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AccumulateGotMax);
		}
		GetPathList_.WriteTo(_1, _repeated_GetPathList_codec);
		SellInGiftInfos_.WriteTo(_1, _repeated_SellInGiftInfos_codec);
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
	public void MergeFrom(ConfigDataCurrencyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			CurrencyType = _1.CurrencyType;
		}
		if (_1.GotMaxDaily != 0)
		{
			GotMaxDaily = _1.GotMaxDaily;
		}
		if (_1.GotMaxWeekly != 0)
		{
			GotMaxWeekly = _1.GotMaxWeekly;
		}
		if (_1.CanGmtModifyToMinus)
		{
			CanGmtModifyToMinus = _1.CanGmtModifyToMinus;
		}
		if (_1.AccumulateGotMax != 0)
		{
			AccumulateGotMax = _1.AccumulateGotMax;
		}
		if (GetPathList_ == CommonFields.DefaultGetPathDatas)
		{
			GetPathList_ = CommonFields.TempGetPathDatas;
			GetPathList_.Add(_1.GetPathList_);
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
			GetPathList_.Add(_1.GetPathList_);
		}
		if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
		{
			SellInGiftInfos_ = CommonFields.TempGiftInfos;
			SellInGiftInfos_.Add(_1.SellInGiftInfos_);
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
			SellInGiftInfos_.Add(_1.SellInGiftInfos_);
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
				CurrencyType_ = (CurrencyType)_1.ReadEnum();
				break;
			case 32u:
				GotMaxDaily = _1.ReadInt32();
				break;
			case 40u:
				GotMaxWeekly = _1.ReadInt32();
				break;
			case 48u:
				CanGmtModifyToMinus = _1.ReadBool();
				break;
			case 56u:
				AccumulateGotMax = _1.ReadInt32();
				break;
			case 66u:
				if (GetPathList_ == CommonFields.DefaultGetPathDatas)
				{
					GetPathList_ = CommonFields.TempGetPathDatas;
					GetPathList_.AddEntriesFrom(_1, _repeated_GetPathList_codec);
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
					GetPathList_.AddEntriesFrom(_1, _repeated_GetPathList_codec);
				}
				break;
			case 74u:
				if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
				{
					SellInGiftInfos_ = CommonFields.TempGiftInfos;
					SellInGiftInfos_.AddEntriesFrom(_1, _repeated_SellInGiftInfos_codec);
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
					SellInGiftInfos_.AddEntriesFrom(_1, _repeated_SellInGiftInfos_codec);
				}
				break;
			}
		}
	}
}
