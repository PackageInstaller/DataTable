using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFishLevelInfo : IMessage<ConfigDataFishLevelInfo>, IMessage, IEquatable<ConfigDataFishLevelInfo>, IDeepCloneable<ConfigDataFishLevelInfo>
{
	public static bool m_hasAllInit;

	public bool m_hasInit;

	private static readonly MessageParser<ConfigDataFishLevelInfo> _parser = new MessageParser<ConfigDataFishLevelInfo>(() => new ConfigDataFishLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int ICONFieldNumber = 4;

	private string ICON_ = "";

	public const int LockTimeFieldNumber = 5;

	private string LockTime_ = "";

	public const int PreLevelIdFieldNumber = 6;

	private int PreLevelId_;

	public const int UnlockConditionListFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditionList_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditionList_ = CommonFields.DefaultConditionInfos;

	public const int LimitTimeFieldNumber = 8;

	private int LimitTime_;

	public const int AimScoreFieldNumber = 9;

	private int AimScore_;

	public const int FishScoreFieldNumber = 10;

	private int FishScore_;

	public const int FishScoreTimeFieldNumber = 11;

	private int FishScoreTime_;

	public const int FishListFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_FishList_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> FishList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public DateTime OpenTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFishLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFishLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ICON
	{
		get
		{
			return ICON_;
		}
		set
		{
			ICON_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LockTime
	{
		get
		{
			return LockTime_;
		}
		set
		{
			LockTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PreLevelId
	{
		get
		{
			return PreLevelId_;
		}
		set
		{
			PreLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditionList => UnlockConditionList_;

	[DebuggerNonUserCode]
	public int LimitTime
	{
		get
		{
			return LimitTime_;
		}
		set
		{
			LimitTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AimScore
	{
		get
		{
			return AimScore_;
		}
		set
		{
			AimScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FishScore
	{
		get
		{
			return FishScore_;
		}
		set
		{
			FishScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FishScoreTime
	{
		get
		{
			return FishScoreTime_;
		}
		set
		{
			FishScoreTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FishList => FishList_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFishLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishLevelInfo(ConfigDataFishLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapId_ = _1.MapId_;
		ICON_ = _1.ICON_;
		LockTime_ = _1.LockTime_;
		PreLevelId_ = _1.PreLevelId_;
		UnlockConditionList_ = _1.UnlockConditionList_.Clone();
		LimitTime_ = _1.LimitTime_;
		AimScore_ = _1.AimScore_;
		FishScore_ = _1.FishScore_;
		FishScoreTime_ = _1.FishScoreTime_;
		FishList_ = _1.FishList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishLevelInfo Clone()
	{
		return new ConfigDataFishLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFishLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishLevelInfo _1)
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
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (ICON != _1.ICON)
		{
			return false;
		}
		if (LockTime != _1.LockTime)
		{
			return false;
		}
		if (PreLevelId != _1.PreLevelId)
		{
			return false;
		}
		if (!UnlockConditionList_.Equals(_1.UnlockConditionList_))
		{
			return false;
		}
		if (LimitTime != _1.LimitTime)
		{
			return false;
		}
		if (AimScore != _1.AimScore)
		{
			return false;
		}
		if (FishScore != _1.FishScore)
		{
			return false;
		}
		if (FishScoreTime != _1.FishScoreTime)
		{
			return false;
		}
		if (!FishList_.Equals(_1.FishList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (ICON.Length != 0)
		{
			num ^= ICON.GetHashCode();
		}
		if (LockTime.Length != 0)
		{
			num ^= LockTime.GetHashCode();
		}
		if (PreLevelId != 0)
		{
			num ^= PreLevelId.GetHashCode();
		}
		num ^= UnlockConditionList_.GetHashCode();
		if (LimitTime != 0)
		{
			num ^= LimitTime.GetHashCode();
		}
		if (AimScore != 0)
		{
			num ^= AimScore.GetHashCode();
		}
		if (FishScore != 0)
		{
			num ^= FishScore.GetHashCode();
		}
		if (FishScoreTime != 0)
		{
			num ^= FishScoreTime.GetHashCode();
		}
		num ^= FishList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (MapId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MapId);
		}
		if (ICON.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ICON);
		}
		if (LockTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(LockTime);
		}
		if (PreLevelId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PreLevelId);
		}
		UnlockConditionList_.WriteTo(_1, _repeated_UnlockConditionList_codec);
		if (LimitTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(LimitTime);
		}
		if (AimScore != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(AimScore);
		}
		if (FishScore != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(FishScore);
		}
		if (FishScoreTime != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FishScoreTime);
		}
		FishList_.WriteTo(_1, _repeated_FishList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (ICON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ICON);
		}
		if (LockTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LockTime);
		}
		if (PreLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevelId);
		}
		num += UnlockConditionList_.CalculateSize(_repeated_UnlockConditionList_codec);
		if (LimitTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitTime);
		}
		if (AimScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AimScore);
		}
		if (FishScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FishScore);
		}
		if (FishScoreTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FishScoreTime);
		}
		num += FishList_.CalculateSize(_repeated_FishList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFishLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MapId != 0)
		{
			MapId = _1.MapId;
		}
		if (_1.ICON.Length != 0)
		{
			ICON = _1.ICON;
		}
		if (_1.LockTime.Length != 0)
		{
			LockTime = _1.LockTime;
		}
		if (_1.PreLevelId != 0)
		{
			PreLevelId = _1.PreLevelId;
		}
		if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditionList_ = CommonFields.TempConditionInfos;
			UnlockConditionList_.Add(_1.UnlockConditionList_);
			if (UnlockConditionList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditionList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditionList_.Add(_1.UnlockConditionList_);
		}
		if (_1.LimitTime != 0)
		{
			LimitTime = _1.LimitTime;
		}
		if (_1.AimScore != 0)
		{
			AimScore = _1.AimScore;
		}
		if (_1.FishScore != 0)
		{
			FishScore = _1.FishScore;
		}
		if (_1.FishScoreTime != 0)
		{
			FishScoreTime = _1.FishScoreTime;
		}
		if (FishList_ == CommonFields.DefaultInts)
		{
			FishList_ = CommonFields.TempInts;
			FishList_.Add(_1.FishList_);
			if (FishList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FishList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FishList_.Add(_1.FishList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				MapId = _1.ReadInt32();
				break;
			case 34u:
				ICON = string.Intern(_1.ReadString());
				break;
			case 42u:
				LockTime = string.Intern(_1.ReadString());
				break;
			case 48u:
				PreLevelId = _1.ReadInt32();
				break;
			case 58u:
				if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditionList_ = CommonFields.TempConditionInfos;
					UnlockConditionList_.AddEntriesFrom(_1, _repeated_UnlockConditionList_codec);
					if (UnlockConditionList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditionList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditionList_.AddEntriesFrom(_1, _repeated_UnlockConditionList_codec);
				}
				break;
			case 64u:
				LimitTime = _1.ReadInt32();
				break;
			case 72u:
				AimScore = _1.ReadInt32();
				break;
			case 80u:
				FishScore = _1.ReadInt32();
				break;
			case 88u:
				FishScoreTime = _1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (FishList_ == CommonFields.DefaultInts)
				{
					FishList_ = CommonFields.TempInts;
					FishList_.AddEntriesFrom(_1, _repeated_FishList_codec);
					if (FishList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FishList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FishList_.AddEntriesFrom(_1, _repeated_FishList_codec);
				}
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
