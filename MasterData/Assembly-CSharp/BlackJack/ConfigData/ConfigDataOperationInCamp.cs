using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOperationInCamp : IMessage<ConfigDataOperationInCamp>, IMessage, IEquatable<ConfigDataOperationInCamp>, IDeepCloneable<ConfigDataOperationInCamp>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public int CharInCampId;

	public ConfigDataDialogueShowTypeGroup ShowTypeGroupInfo;

	private static readonly MessageParser<ConfigDataOperationInCamp> _parser = new MessageParser<ConfigDataOperationInCamp>(() => new ConfigDataOperationInCamp());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int IsInDiaryFieldNumber = 4;

	private bool IsInDiary_;

	public const int DialogueIDFieldNumber = 5;

	private int DialogueID_;

	public const int TriggerTimeLineFieldNumber = 6;

	private int TriggerTimeLine_;

	public const int AppearConditionFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_AppearCondition_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> AppearCondition_ = CommonFields.DefaultConditionInfos;

	public const int DisappearConditionFieldNumber = 8;

	private static readonly FieldCodec<ConditionInfo> _repeated_DisappearCondition_codec = FieldCodec.ForMessage(66u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DisappearCondition_ = CommonFields.DefaultConditionInfos;

	public const int FuncInfosFieldNumber = 9;

	private static readonly FieldCodec<CampOperationFuncInfo> _repeated_FuncInfos_codec = FieldCodec.ForMessage(74u, CampOperationFuncInfo.Parser);

	private RepeatedField<CampOperationFuncInfo> FuncInfos_ = CommonFields.DefaultCampOperationFuncInfos;

	public const int RewardFieldNumber = 10;

	private int Reward_;

	public const int ShowTypeFieldNumber = 11;

	private DialogueShowTypeEnum ShowType_;

	public const int IsHiddenEventFieldNumber = 12;

	private bool IsHiddenEvent_;

	public const int NotRequiredRefreshFieldNumber = 13;

	private bool NotRequiredRefresh_;

	public const int IsWaitFuncFieldNumber = 14;

	private bool IsWaitFunc_;

	public const int ChapterIdFieldNumber = 15;

	private int ChapterId_;

	public const int ReCallCurrencyTypeFieldNumber = 16;

	private CurrencyType ReCallCurrencyType_;

	public const int ReCallCostFieldNumber = 17;

	private int ReCallCost_;

	public const int WordsStrKeyFieldNumber = 18;

	private string WordsStrKey_ = "";

	public const int Title2StrKeyFieldNumber = 19;

	private string Title2StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOperationInCamp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOperationInCampReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsInDiary
	{
		get
		{
			return IsInDiary_;
		}
		set
		{
			IsInDiary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogueID
	{
		get
		{
			return DialogueID_;
		}
		set
		{
			DialogueID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerTimeLine
	{
		get
		{
			return TriggerTimeLine_;
		}
		set
		{
			TriggerTimeLine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> AppearCondition => AppearCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> DisappearCondition => DisappearCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<CampOperationFuncInfo> FuncInfos => FuncInfos_;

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
	public DialogueShowTypeEnum ShowType
	{
		get
		{
			return ShowType_;
		}
		set
		{
			ShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHiddenEvent
	{
		get
		{
			return IsHiddenEvent_;
		}
		set
		{
			IsHiddenEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NotRequiredRefresh
	{
		get
		{
			return NotRequiredRefresh_;
		}
		set
		{
			NotRequiredRefresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWaitFunc
	{
		get
		{
			return IsWaitFunc_;
		}
		set
		{
			IsWaitFunc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CurrencyType ReCallCurrencyType
	{
		get
		{
			return ReCallCurrencyType_;
		}
		set
		{
			ReCallCurrencyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReCallCost
	{
		get
		{
			return ReCallCost_;
		}
		set
		{
			ReCallCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public string Title2StrKey
	{
		get
		{
			return Title2StrKey_;
		}
		set
		{
			Title2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title2 => ConfigDataUtils._0024Shb(Title2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataOperationInCamp()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationInCamp(ConfigDataOperationInCamp p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		IsInDiary_ = p1.IsInDiary_;
		DialogueID_ = p1.DialogueID_;
		TriggerTimeLine_ = p1.TriggerTimeLine_;
		AppearCondition_ = p1.AppearCondition_.Clone();
		DisappearCondition_ = p1.DisappearCondition_.Clone();
		FuncInfos_ = p1.FuncInfos_.Clone();
		Reward_ = p1.Reward_;
		ShowType_ = p1.ShowType_;
		IsHiddenEvent_ = p1.IsHiddenEvent_;
		NotRequiredRefresh_ = p1.NotRequiredRefresh_;
		IsWaitFunc_ = p1.IsWaitFunc_;
		ChapterId_ = p1.ChapterId_;
		ReCallCurrencyType_ = p1.ReCallCurrencyType_;
		ReCallCost_ = p1.ReCallCost_;
		WordsStrKey_ = p1.WordsStrKey_;
		Title2StrKey_ = p1.Title2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationInCamp Clone()
	{
		return new ConfigDataOperationInCamp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOperationInCamp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationInCamp p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (IsInDiary != p1.IsInDiary)
		{
			return false;
		}
		if (DialogueID != p1.DialogueID)
		{
			return false;
		}
		if (TriggerTimeLine != p1.TriggerTimeLine)
		{
			return false;
		}
		if (!AppearCondition_.Equals(p1.AppearCondition_))
		{
			return false;
		}
		if (!DisappearCondition_.Equals(p1.DisappearCondition_))
		{
			return false;
		}
		if (!FuncInfos_.Equals(p1.FuncInfos_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (ShowType != p1.ShowType)
		{
			return false;
		}
		if (IsHiddenEvent != p1.IsHiddenEvent)
		{
			return false;
		}
		if (NotRequiredRefresh != p1.NotRequiredRefresh)
		{
			return false;
		}
		if (IsWaitFunc != p1.IsWaitFunc)
		{
			return false;
		}
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (ReCallCurrencyType != p1.ReCallCurrencyType)
		{
			return false;
		}
		if (ReCallCost != p1.ReCallCost)
		{
			return false;
		}
		if (WordsStrKey != p1.WordsStrKey)
		{
			return false;
		}
		if (Title2StrKey != p1.Title2StrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (IsInDiary)
		{
			num ^= IsInDiary.GetHashCode();
		}
		if (DialogueID != 0)
		{
			num ^= DialogueID.GetHashCode();
		}
		if (TriggerTimeLine != 0)
		{
			num ^= TriggerTimeLine.GetHashCode();
		}
		num ^= AppearCondition_.GetHashCode();
		num ^= DisappearCondition_.GetHashCode();
		num ^= FuncInfos_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (ShowType != DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
		{
			num ^= ShowType.GetHashCode();
		}
		if (IsHiddenEvent)
		{
			num ^= IsHiddenEvent.GetHashCode();
		}
		if (NotRequiredRefresh)
		{
			num ^= NotRequiredRefresh.GetHashCode();
		}
		if (IsWaitFunc)
		{
			num ^= IsWaitFunc.GetHashCode();
		}
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		if (ReCallCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num ^= ReCallCurrencyType.GetHashCode();
		}
		if (ReCallCost != 0)
		{
			num ^= ReCallCost.GetHashCode();
		}
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
		}
		if (Title2StrKey.Length != 0)
		{
			num ^= Title2StrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (IsInDiary)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsInDiary);
		}
		if (DialogueID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DialogueID);
		}
		if (TriggerTimeLine != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TriggerTimeLine);
		}
		AppearCondition_.WriteTo(p1, _repeated_AppearCondition_codec);
		DisappearCondition_.WriteTo(p1, _repeated_DisappearCondition_codec);
		FuncInfos_.WriteTo(p1, _repeated_FuncInfos_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Reward);
		}
		if (ShowType != DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)ShowType);
		}
		if (IsHiddenEvent)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(IsHiddenEvent);
		}
		if (NotRequiredRefresh)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(NotRequiredRefresh);
		}
		if (IsWaitFunc)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(IsWaitFunc);
		}
		if (ChapterId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(ChapterId);
		}
		if (ReCallCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteEnum((int)ReCallCurrencyType);
		}
		if (ReCallCost != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(ReCallCost);
		}
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(WordsStrKey);
		}
		if (Title2StrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(Title2StrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (IsInDiary)
		{
			num += 2;
		}
		if (DialogueID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogueID);
		}
		if (TriggerTimeLine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerTimeLine);
		}
		num += AppearCondition_.CalculateSize(_repeated_AppearCondition_codec);
		num += DisappearCondition_.CalculateSize(_repeated_DisappearCondition_codec);
		num += FuncInfos_.CalculateSize(_repeated_FuncInfos_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (ShowType != DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (IsHiddenEvent)
		{
			num += 2;
		}
		if (NotRequiredRefresh)
		{
			num += 2;
		}
		if (IsWaitFunc)
		{
			num += 2;
		}
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		if (ReCallCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ReCallCurrencyType);
		}
		if (ReCallCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReCallCost);
		}
		if (WordsStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (Title2StrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Title2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOperationInCamp p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.IsInDiary)
		{
			IsInDiary = p1.IsInDiary;
		}
		if (p1.DialogueID != 0)
		{
			DialogueID = p1.DialogueID;
		}
		if (p1.TriggerTimeLine != 0)
		{
			TriggerTimeLine = p1.TriggerTimeLine;
		}
		if (AppearCondition_ == CommonFields.DefaultConditionInfos)
		{
			AppearCondition_ = CommonFields.TempConditionInfos;
			AppearCondition_.Add(p1.AppearCondition_);
			if (AppearCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				AppearCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			AppearCondition_.Add(p1.AppearCondition_);
		}
		if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
		{
			DisappearCondition_ = CommonFields.TempConditionInfos;
			DisappearCondition_.Add(p1.DisappearCondition_);
			if (DisappearCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				DisappearCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			DisappearCondition_.Add(p1.DisappearCondition_);
		}
		if (FuncInfos_ == CommonFields.DefaultCampOperationFuncInfos)
		{
			FuncInfos_ = CommonFields.TempCampOperationFuncInfos;
			FuncInfos_.Add(p1.FuncInfos_);
			if (FuncInfos_.Count != 0)
			{
				CommonFields.TempCampOperationFuncInfos = new RepeatedField<CampOperationFuncInfo>();
			}
			else
			{
				FuncInfos_ = CommonFields.DefaultCampOperationFuncInfos;
			}
		}
		else
		{
			FuncInfos_.Add(p1.FuncInfos_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.ShowType != DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
		{
			ShowType = p1.ShowType;
		}
		if (p1.IsHiddenEvent)
		{
			IsHiddenEvent = p1.IsHiddenEvent;
		}
		if (p1.NotRequiredRefresh)
		{
			NotRequiredRefresh = p1.NotRequiredRefresh;
		}
		if (p1.IsWaitFunc)
		{
			IsWaitFunc = p1.IsWaitFunc;
		}
		if (p1.ChapterId != 0)
		{
			ChapterId = p1.ChapterId;
		}
		if (p1.ReCallCurrencyType != CurrencyType.CurrencyType_Unknow)
		{
			ReCallCurrencyType = p1.ReCallCurrencyType;
		}
		if (p1.ReCallCost != 0)
		{
			ReCallCost = p1.ReCallCost;
		}
		if (p1.WordsStrKey.Length != 0)
		{
			WordsStrKey = p1.WordsStrKey;
		}
		if (p1.Title2StrKey.Length != 0)
		{
			Title2StrKey = p1.Title2StrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				IsInDiary = p1.ReadBool();
				break;
			case 40u:
				DialogueID = p1.ReadInt32();
				break;
			case 48u:
				TriggerTimeLine = p1.ReadInt32();
				break;
			case 58u:
				if (AppearCondition_ == CommonFields.DefaultConditionInfos)
				{
					AppearCondition_ = CommonFields.TempConditionInfos;
					AppearCondition_.AddEntriesFrom(p1, _repeated_AppearCondition_codec);
					if (AppearCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						AppearCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					AppearCondition_.AddEntriesFrom(p1, _repeated_AppearCondition_codec);
				}
				break;
			case 66u:
				if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
				{
					DisappearCondition_ = CommonFields.TempConditionInfos;
					DisappearCondition_.AddEntriesFrom(p1, _repeated_DisappearCondition_codec);
					if (DisappearCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						DisappearCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					DisappearCondition_.AddEntriesFrom(p1, _repeated_DisappearCondition_codec);
				}
				break;
			case 74u:
				if (FuncInfos_ == CommonFields.DefaultCampOperationFuncInfos)
				{
					FuncInfos_ = CommonFields.TempCampOperationFuncInfos;
					FuncInfos_.AddEntriesFrom(p1, _repeated_FuncInfos_codec);
					if (FuncInfos_.Count != 0)
					{
						CommonFields.TempCampOperationFuncInfos = new RepeatedField<CampOperationFuncInfo>();
					}
					else
					{
						FuncInfos_ = CommonFields.DefaultCampOperationFuncInfos;
					}
				}
				else
				{
					FuncInfos_.AddEntriesFrom(p1, _repeated_FuncInfos_codec);
				}
				break;
			case 80u:
				Reward = p1.ReadInt32();
				break;
			case 88u:
				ShowType_ = (DialogueShowTypeEnum)p1.ReadEnum();
				break;
			case 96u:
				IsHiddenEvent = p1.ReadBool();
				break;
			case 104u:
				NotRequiredRefresh = p1.ReadBool();
				break;
			case 112u:
				IsWaitFunc = p1.ReadBool();
				break;
			case 120u:
				ChapterId = p1.ReadInt32();
				break;
			case 128u:
				ReCallCurrencyType_ = (CurrencyType)p1.ReadEnum();
				break;
			case 136u:
				ReCallCost = p1.ReadInt32();
				break;
			case 146u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				Title2StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
