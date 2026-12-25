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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFishLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishLevelInfo(ConfigDataFishLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapId_ = p1.MapId_;
		ICON_ = p1.ICON_;
		LockTime_ = p1.LockTime_;
		PreLevelId_ = p1.PreLevelId_;
		UnlockConditionList_ = p1.UnlockConditionList_.Clone();
		LimitTime_ = p1.LimitTime_;
		AimScore_ = p1.AimScore_;
		FishScore_ = p1.FishScore_;
		FishScoreTime_ = p1.FishScoreTime_;
		FishList_ = p1.FishList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishLevelInfo Clone()
	{
		return new ConfigDataFishLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFishLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishLevelInfo p1)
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
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (ICON != p1.ICON)
		{
			return false;
		}
		if (LockTime != p1.LockTime)
		{
			return false;
		}
		if (PreLevelId != p1.PreLevelId)
		{
			return false;
		}
		if (!UnlockConditionList_.Equals(p1.UnlockConditionList_))
		{
			return false;
		}
		if (LimitTime != p1.LimitTime)
		{
			return false;
		}
		if (AimScore != p1.AimScore)
		{
			return false;
		}
		if (FishScore != p1.FishScore)
		{
			return false;
		}
		if (FishScoreTime != p1.FishScoreTime)
		{
			return false;
		}
		if (!FishList_.Equals(p1.FishList_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapId);
		}
		if (ICON.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ICON);
		}
		if (LockTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(LockTime);
		}
		if (PreLevelId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PreLevelId);
		}
		UnlockConditionList_.WriteTo(p1, _repeated_UnlockConditionList_codec);
		if (LimitTime != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(LimitTime);
		}
		if (AimScore != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AimScore);
		}
		if (FishScore != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(FishScore);
		}
		if (FishScoreTime != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FishScoreTime);
		}
		FishList_.WriteTo(p1, _repeated_FishList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataFishLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MapId != 0)
		{
			MapId = p1.MapId;
		}
		if (p1.ICON.Length != 0)
		{
			ICON = p1.ICON;
		}
		if (p1.LockTime.Length != 0)
		{
			LockTime = p1.LockTime;
		}
		if (p1.PreLevelId != 0)
		{
			PreLevelId = p1.PreLevelId;
		}
		if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditionList_ = CommonFields.TempConditionInfos;
			UnlockConditionList_.Add(p1.UnlockConditionList_);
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
			UnlockConditionList_.Add(p1.UnlockConditionList_);
		}
		if (p1.LimitTime != 0)
		{
			LimitTime = p1.LimitTime;
		}
		if (p1.AimScore != 0)
		{
			AimScore = p1.AimScore;
		}
		if (p1.FishScore != 0)
		{
			FishScore = p1.FishScore;
		}
		if (p1.FishScoreTime != 0)
		{
			FishScoreTime = p1.FishScoreTime;
		}
		if (FishList_ == CommonFields.DefaultInts)
		{
			FishList_ = CommonFields.TempInts;
			FishList_.Add(p1.FishList_);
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
			FishList_.Add(p1.FishList_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				MapId = p1.ReadInt32();
				break;
			case 34u:
				ICON = string.Intern(p1.ReadString());
				break;
			case 42u:
				LockTime = string.Intern(p1.ReadString());
				break;
			case 48u:
				PreLevelId = p1.ReadInt32();
				break;
			case 58u:
				if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditionList_ = CommonFields.TempConditionInfos;
					UnlockConditionList_.AddEntriesFrom(p1, _repeated_UnlockConditionList_codec);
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
					UnlockConditionList_.AddEntriesFrom(p1, _repeated_UnlockConditionList_codec);
				}
				break;
			case 64u:
				LimitTime = p1.ReadInt32();
				break;
			case 72u:
				AimScore = p1.ReadInt32();
				break;
			case 80u:
				FishScore = p1.ReadInt32();
				break;
			case 88u:
				FishScoreTime = p1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (FishList_ == CommonFields.DefaultInts)
				{
					FishList_ = CommonFields.TempInts;
					FishList_.AddEntriesFrom(p1, _repeated_FishList_codec);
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
					FishList_.AddEntriesFrom(p1, _repeated_FishList_codec);
				}
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
