using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenFengYaoLuInfo : IMessage<ConfigDataSouShenFengYaoLuInfo>, IMessage, IEquatable<ConfigDataSouShenFengYaoLuInfo>, IDeepCloneable<ConfigDataSouShenFengYaoLuInfo>
{
	private static readonly MessageParser<ConfigDataSouShenFengYaoLuInfo> _parser = new MessageParser<ConfigDataSouShenFengYaoLuInfo>(() => new ConfigDataSouShenFengYaoLuInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GuildHallMonsterRefinerIdFieldNumber = 3;

	private int GuildHallMonsterRefinerId_;

	public const int CharacterIdFieldNumber = 4;

	private int CharacterId_;

	public const int UnlockInGalleryFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UnlockInGallery_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UnlockInGallery_ = CommonFields.DefaultInts;

	public const int UnlockHeadImgFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_UnlockHeadImg_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> UnlockHeadImg_ = CommonFields.DefaultInts;

	public const int UnlockNameFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_UnlockName_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> UnlockName_ = CommonFields.DefaultInts;

	public const int UnlockAppearPlaceFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_UnlockAppearPlace_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> UnlockAppearPlace_ = CommonFields.DefaultInts;

	public const int UnlockAppearTimeFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_UnlockAppearTime_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> UnlockAppearTime_ = CommonFields.DefaultInts;

	public const int AppearTimeFieldNumber = 10;

	private static readonly FieldCodec<SouShenDayPeriod> _repeated_AppearTime_codec = FieldCodec.ForEnum(82u, (SouShenDayPeriod result) => (int)result, (int result) => (SouShenDayPeriod)result);

	private RepeatedField<SouShenDayPeriod> AppearTime_ = CommonFields.DefaultSouShenDayPeriods;

	public const int AppearPlaceStrKeyFieldNumber = 11;

	private string AppearPlaceStrKey_ = "";

	public const int UnlockTipStrKeyFieldNumber = 12;

	private string UnlockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenFengYaoLuInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenFengYaoLuInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GuildHallMonsterRefinerId
	{
		get
		{
			return GuildHallMonsterRefinerId_;
		}
		set
		{
			GuildHallMonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockInGallery => UnlockInGallery_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockHeadImg => UnlockHeadImg_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockName => UnlockName_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockAppearPlace => UnlockAppearPlace_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockAppearTime => UnlockAppearTime_;

	[DebuggerNonUserCode]
	public RepeatedField<SouShenDayPeriod> AppearTime => AppearTime_;

	[DebuggerNonUserCode]
	public string AppearPlaceStrKey
	{
		get
		{
			return AppearPlaceStrKey_;
		}
		set
		{
			AppearPlaceStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AppearPlace => ConfigDataUtils._0024MGb(AppearPlaceStrKey);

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
	public ConfigDataSouShenFengYaoLuInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenFengYaoLuInfo(ConfigDataSouShenFengYaoLuInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GuildHallMonsterRefinerId_ = _1.GuildHallMonsterRefinerId_;
		CharacterId_ = _1.CharacterId_;
		UnlockInGallery_ = _1.UnlockInGallery_.Clone();
		UnlockHeadImg_ = _1.UnlockHeadImg_.Clone();
		UnlockName_ = _1.UnlockName_.Clone();
		UnlockAppearPlace_ = _1.UnlockAppearPlace_.Clone();
		UnlockAppearTime_ = _1.UnlockAppearTime_.Clone();
		AppearTime_ = _1.AppearTime_.Clone();
		AppearPlaceStrKey_ = _1.AppearPlaceStrKey_;
		UnlockTipStrKey_ = _1.UnlockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenFengYaoLuInfo Clone()
	{
		return new ConfigDataSouShenFengYaoLuInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenFengYaoLuInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenFengYaoLuInfo _1)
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
		if (GuildHallMonsterRefinerId != _1.GuildHallMonsterRefinerId)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (!UnlockInGallery_.Equals(_1.UnlockInGallery_))
		{
			return false;
		}
		if (!UnlockHeadImg_.Equals(_1.UnlockHeadImg_))
		{
			return false;
		}
		if (!UnlockName_.Equals(_1.UnlockName_))
		{
			return false;
		}
		if (!UnlockAppearPlace_.Equals(_1.UnlockAppearPlace_))
		{
			return false;
		}
		if (!UnlockAppearTime_.Equals(_1.UnlockAppearTime_))
		{
			return false;
		}
		if (!AppearTime_.Equals(_1.AppearTime_))
		{
			return false;
		}
		if (AppearPlaceStrKey != _1.AppearPlaceStrKey)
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
		if (GuildHallMonsterRefinerId != 0)
		{
			num ^= GuildHallMonsterRefinerId.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		num ^= UnlockInGallery_.GetHashCode();
		num ^= UnlockHeadImg_.GetHashCode();
		num ^= UnlockName_.GetHashCode();
		num ^= UnlockAppearPlace_.GetHashCode();
		num ^= UnlockAppearTime_.GetHashCode();
		num ^= AppearTime_.GetHashCode();
		if (AppearPlaceStrKey.Length != 0)
		{
			num ^= AppearPlaceStrKey.GetHashCode();
		}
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
		if (GuildHallMonsterRefinerId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GuildHallMonsterRefinerId);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharacterId);
		}
		UnlockInGallery_.WriteTo(_1, _repeated_UnlockInGallery_codec);
		UnlockHeadImg_.WriteTo(_1, _repeated_UnlockHeadImg_codec);
		UnlockName_.WriteTo(_1, _repeated_UnlockName_codec);
		UnlockAppearPlace_.WriteTo(_1, _repeated_UnlockAppearPlace_codec);
		UnlockAppearTime_.WriteTo(_1, _repeated_UnlockAppearTime_codec);
		AppearTime_.WriteTo(_1, _repeated_AppearTime_codec);
		if (AppearPlaceStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(AppearPlaceStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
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
		if (GuildHallMonsterRefinerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildHallMonsterRefinerId);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		num += UnlockInGallery_.CalculateSize(_repeated_UnlockInGallery_codec);
		num += UnlockHeadImg_.CalculateSize(_repeated_UnlockHeadImg_codec);
		num += UnlockName_.CalculateSize(_repeated_UnlockName_codec);
		num += UnlockAppearPlace_.CalculateSize(_repeated_UnlockAppearPlace_codec);
		num += UnlockAppearTime_.CalculateSize(_repeated_UnlockAppearTime_codec);
		num += AppearTime_.CalculateSize(_repeated_AppearTime_codec);
		if (AppearPlaceStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AppearPlaceStrKey);
		}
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
	public void MergeFrom(ConfigDataSouShenFengYaoLuInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GuildHallMonsterRefinerId != 0)
		{
			GuildHallMonsterRefinerId = _1.GuildHallMonsterRefinerId;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (UnlockInGallery_ == CommonFields.DefaultInts)
		{
			UnlockInGallery_ = CommonFields.TempInts;
			UnlockInGallery_.Add(_1.UnlockInGallery_);
			if (UnlockInGallery_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockInGallery_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockInGallery_.Add(_1.UnlockInGallery_);
		}
		if (UnlockHeadImg_ == CommonFields.DefaultInts)
		{
			UnlockHeadImg_ = CommonFields.TempInts;
			UnlockHeadImg_.Add(_1.UnlockHeadImg_);
			if (UnlockHeadImg_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockHeadImg_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockHeadImg_.Add(_1.UnlockHeadImg_);
		}
		if (UnlockName_ == CommonFields.DefaultInts)
		{
			UnlockName_ = CommonFields.TempInts;
			UnlockName_.Add(_1.UnlockName_);
			if (UnlockName_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockName_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockName_.Add(_1.UnlockName_);
		}
		if (UnlockAppearPlace_ == CommonFields.DefaultInts)
		{
			UnlockAppearPlace_ = CommonFields.TempInts;
			UnlockAppearPlace_.Add(_1.UnlockAppearPlace_);
			if (UnlockAppearPlace_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockAppearPlace_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockAppearPlace_.Add(_1.UnlockAppearPlace_);
		}
		if (UnlockAppearTime_ == CommonFields.DefaultInts)
		{
			UnlockAppearTime_ = CommonFields.TempInts;
			UnlockAppearTime_.Add(_1.UnlockAppearTime_);
			if (UnlockAppearTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockAppearTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockAppearTime_.Add(_1.UnlockAppearTime_);
		}
		if (AppearTime_ == CommonFields.DefaultSouShenDayPeriods)
		{
			AppearTime_ = CommonFields.TempSouShenDayPeriods;
			AppearTime_.Add(_1.AppearTime_);
			if (AppearTime_.Count != 0)
			{
				CommonFields.TempSouShenDayPeriods = new RepeatedField<SouShenDayPeriod>();
			}
			else
			{
				AppearTime_ = CommonFields.DefaultSouShenDayPeriods;
			}
		}
		else
		{
			AppearTime_.Add(_1.AppearTime_);
		}
		if (_1.AppearPlaceStrKey.Length != 0)
		{
			AppearPlaceStrKey = _1.AppearPlaceStrKey;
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
				GuildHallMonsterRefinerId = _1.ReadInt32();
				break;
			case 32u:
				CharacterId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (UnlockInGallery_ == CommonFields.DefaultInts)
				{
					UnlockInGallery_ = CommonFields.TempInts;
					UnlockInGallery_.AddEntriesFrom(_1, _repeated_UnlockInGallery_codec);
					if (UnlockInGallery_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockInGallery_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockInGallery_.AddEntriesFrom(_1, _repeated_UnlockInGallery_codec);
				}
				break;
			case 48u:
			case 50u:
				if (UnlockHeadImg_ == CommonFields.DefaultInts)
				{
					UnlockHeadImg_ = CommonFields.TempInts;
					UnlockHeadImg_.AddEntriesFrom(_1, _repeated_UnlockHeadImg_codec);
					if (UnlockHeadImg_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockHeadImg_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockHeadImg_.AddEntriesFrom(_1, _repeated_UnlockHeadImg_codec);
				}
				break;
			case 56u:
			case 58u:
				if (UnlockName_ == CommonFields.DefaultInts)
				{
					UnlockName_ = CommonFields.TempInts;
					UnlockName_.AddEntriesFrom(_1, _repeated_UnlockName_codec);
					if (UnlockName_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockName_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockName_.AddEntriesFrom(_1, _repeated_UnlockName_codec);
				}
				break;
			case 64u:
			case 66u:
				if (UnlockAppearPlace_ == CommonFields.DefaultInts)
				{
					UnlockAppearPlace_ = CommonFields.TempInts;
					UnlockAppearPlace_.AddEntriesFrom(_1, _repeated_UnlockAppearPlace_codec);
					if (UnlockAppearPlace_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockAppearPlace_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockAppearPlace_.AddEntriesFrom(_1, _repeated_UnlockAppearPlace_codec);
				}
				break;
			case 72u:
			case 74u:
				if (UnlockAppearTime_ == CommonFields.DefaultInts)
				{
					UnlockAppearTime_ = CommonFields.TempInts;
					UnlockAppearTime_.AddEntriesFrom(_1, _repeated_UnlockAppearTime_codec);
					if (UnlockAppearTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockAppearTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockAppearTime_.AddEntriesFrom(_1, _repeated_UnlockAppearTime_codec);
				}
				break;
			case 80u:
			case 82u:
				if (AppearTime_ == CommonFields.DefaultSouShenDayPeriods)
				{
					AppearTime_ = CommonFields.TempSouShenDayPeriods;
					AppearTime_.AddEntriesFrom(_1, _repeated_AppearTime_codec);
					if (AppearTime_.Count != 0)
					{
						CommonFields.TempSouShenDayPeriods = new RepeatedField<SouShenDayPeriod>();
					}
					else
					{
						AppearTime_ = CommonFields.DefaultSouShenDayPeriods;
					}
				}
				else
				{
					AppearTime_.AddEntriesFrom(_1, _repeated_AppearTime_codec);
				}
				break;
			case 90u:
				AppearPlaceStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				UnlockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
