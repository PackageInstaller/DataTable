using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivityCharacterInCamp : IMessage<ConfigDataActivityCharacterInCamp>, IMessage, IEquatable<ConfigDataActivityCharacterInCamp>, IDeepCloneable<ConfigDataActivityCharacterInCamp>
{
	private static readonly MessageParser<ConfigDataActivityCharacterInCamp> _parser = new MessageParser<ConfigDataActivityCharacterInCamp>(() => new ConfigDataActivityCharacterInCamp());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIDFieldNumber = 3;

	private int CharacterID_;

	public const int CampIdFieldNumber = 4;

	private int CampId_;

	public const int PriorityFieldNumber = 5;

	private int Priority_;

	public const int AppearConditionFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_AppearCondition_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> AppearCondition_ = CommonFields.DefaultConditionInfos;

	public const int DisappearConditionFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_DisappearCondition_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DisappearCondition_ = CommonFields.DefaultConditionInfos;

	public const int ValidCampSlotTypeFieldNumber = 8;

	private ActivityCampSlotType ValidCampSlotType_;

	public const int TriggerOperationFieldNumber = 9;

	private int TriggerOperation_;

	public const int OperationIDsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_OperationIDs_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> OperationIDs_ = CommonFields.DefaultInts;

	public const int DefRandomDialogueIDFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_DefRandomDialogueID_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> DefRandomDialogueID_ = CommonFields.DefaultInts;

	public const int InteractActionFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_InteractAction_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> InteractAction_ = CommonFields.DefaultInts;

	public const int StayAnimationFieldNumber = 13;

	private int StayAnimation_;

	public const int DialogueQuitTitleFieldNumber = 14;

	private string DialogueQuitTitle_ = "";

	public const int ActivityIdFieldNumber = 15;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivityCharacterInCamp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivityCharacterInCampReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CampId
	{
		get
		{
			return CampId_;
		}
		set
		{
			CampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> AppearCondition => AppearCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> DisappearCondition => DisappearCondition_;

	[DebuggerNonUserCode]
	public ActivityCampSlotType ValidCampSlotType
	{
		get
		{
			return ValidCampSlotType_;
		}
		set
		{
			ValidCampSlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerOperation
	{
		get
		{
			return TriggerOperation_;
		}
		set
		{
			TriggerOperation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OperationIDs => OperationIDs_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefRandomDialogueID => DefRandomDialogueID_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InteractAction => InteractAction_;

	[DebuggerNonUserCode]
	public int StayAnimation
	{
		get
		{
			return StayAnimation_;
		}
		set
		{
			StayAnimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DialogueQuitTitle
	{
		get
		{
			return DialogueQuitTitle_;
		}
		set
		{
			DialogueQuitTitle_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCharacterInCamp()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCharacterInCamp(ConfigDataActivityCharacterInCamp _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterID_ = _1.CharacterID_;
		CampId_ = _1.CampId_;
		Priority_ = _1.Priority_;
		AppearCondition_ = _1.AppearCondition_.Clone();
		DisappearCondition_ = _1.DisappearCondition_.Clone();
		ValidCampSlotType_ = _1.ValidCampSlotType_;
		TriggerOperation_ = _1.TriggerOperation_;
		OperationIDs_ = _1.OperationIDs_.Clone();
		DefRandomDialogueID_ = _1.DefRandomDialogueID_.Clone();
		InteractAction_ = _1.InteractAction_.Clone();
		StayAnimation_ = _1.StayAnimation_;
		DialogueQuitTitle_ = _1.DialogueQuitTitle_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCharacterInCamp Clone()
	{
		return new ConfigDataActivityCharacterInCamp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivityCharacterInCamp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityCharacterInCamp _1)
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
		if (CharacterID != _1.CharacterID)
		{
			return false;
		}
		if (CampId != _1.CampId)
		{
			return false;
		}
		if (Priority != _1.Priority)
		{
			return false;
		}
		if (!AppearCondition_.Equals(_1.AppearCondition_))
		{
			return false;
		}
		if (!DisappearCondition_.Equals(_1.DisappearCondition_))
		{
			return false;
		}
		if (ValidCampSlotType != _1.ValidCampSlotType)
		{
			return false;
		}
		if (TriggerOperation != _1.TriggerOperation)
		{
			return false;
		}
		if (!OperationIDs_.Equals(_1.OperationIDs_))
		{
			return false;
		}
		if (!DefRandomDialogueID_.Equals(_1.DefRandomDialogueID_))
		{
			return false;
		}
		if (!InteractAction_.Equals(_1.InteractAction_))
		{
			return false;
		}
		if (StayAnimation != _1.StayAnimation)
		{
			return false;
		}
		if (DialogueQuitTitle != _1.DialogueQuitTitle)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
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
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		if (CampId != 0)
		{
			num ^= CampId.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		num ^= AppearCondition_.GetHashCode();
		num ^= DisappearCondition_.GetHashCode();
		if (ValidCampSlotType != ActivityCampSlotType.ActivityCampSlotType_Unknow)
		{
			num ^= ValidCampSlotType.GetHashCode();
		}
		if (TriggerOperation != 0)
		{
			num ^= TriggerOperation.GetHashCode();
		}
		num ^= OperationIDs_.GetHashCode();
		num ^= DefRandomDialogueID_.GetHashCode();
		num ^= InteractAction_.GetHashCode();
		if (StayAnimation != 0)
		{
			num ^= StayAnimation.GetHashCode();
		}
		if (DialogueQuitTitle.Length != 0)
		{
			num ^= DialogueQuitTitle.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (CharacterID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharacterID);
		}
		if (CampId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CampId);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Priority);
		}
		AppearCondition_.WriteTo(_1, _repeated_AppearCondition_codec);
		DisappearCondition_.WriteTo(_1, _repeated_DisappearCondition_codec);
		if (ValidCampSlotType != ActivityCampSlotType.ActivityCampSlotType_Unknow)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)ValidCampSlotType);
		}
		if (TriggerOperation != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TriggerOperation);
		}
		OperationIDs_.WriteTo(_1, _repeated_OperationIDs_codec);
		DefRandomDialogueID_.WriteTo(_1, _repeated_DefRandomDialogueID_codec);
		InteractAction_.WriteTo(_1, _repeated_InteractAction_codec);
		if (StayAnimation != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(StayAnimation);
		}
		if (DialogueQuitTitle.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(DialogueQuitTitle);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(ActivityId);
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
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		if (CampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CampId);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		num += AppearCondition_.CalculateSize(_repeated_AppearCondition_codec);
		num += DisappearCondition_.CalculateSize(_repeated_DisappearCondition_codec);
		if (ValidCampSlotType != ActivityCampSlotType.ActivityCampSlotType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ValidCampSlotType);
		}
		if (TriggerOperation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerOperation);
		}
		num += OperationIDs_.CalculateSize(_repeated_OperationIDs_codec);
		num += DefRandomDialogueID_.CalculateSize(_repeated_DefRandomDialogueID_codec);
		num += InteractAction_.CalculateSize(_repeated_InteractAction_codec);
		if (StayAnimation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StayAnimation);
		}
		if (DialogueQuitTitle.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DialogueQuitTitle);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivityCharacterInCamp _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharacterID != 0)
		{
			CharacterID = _1.CharacterID;
		}
		if (_1.CampId != 0)
		{
			CampId = _1.CampId;
		}
		if (_1.Priority != 0)
		{
			Priority = _1.Priority;
		}
		if (AppearCondition_ == CommonFields.DefaultConditionInfos)
		{
			AppearCondition_ = CommonFields.TempConditionInfos;
			AppearCondition_.Add(_1.AppearCondition_);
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
			AppearCondition_.Add(_1.AppearCondition_);
		}
		if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
		{
			DisappearCondition_ = CommonFields.TempConditionInfos;
			DisappearCondition_.Add(_1.DisappearCondition_);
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
			DisappearCondition_.Add(_1.DisappearCondition_);
		}
		if (_1.ValidCampSlotType != ActivityCampSlotType.ActivityCampSlotType_Unknow)
		{
			ValidCampSlotType = _1.ValidCampSlotType;
		}
		if (_1.TriggerOperation != 0)
		{
			TriggerOperation = _1.TriggerOperation;
		}
		if (OperationIDs_ == CommonFields.DefaultInts)
		{
			OperationIDs_ = CommonFields.TempInts;
			OperationIDs_.Add(_1.OperationIDs_);
			if (OperationIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OperationIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OperationIDs_.Add(_1.OperationIDs_);
		}
		if (DefRandomDialogueID_ == CommonFields.DefaultInts)
		{
			DefRandomDialogueID_ = CommonFields.TempInts;
			DefRandomDialogueID_.Add(_1.DefRandomDialogueID_);
			if (DefRandomDialogueID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefRandomDialogueID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefRandomDialogueID_.Add(_1.DefRandomDialogueID_);
		}
		if (InteractAction_ == CommonFields.DefaultInts)
		{
			InteractAction_ = CommonFields.TempInts;
			InteractAction_.Add(_1.InteractAction_);
			if (InteractAction_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InteractAction_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InteractAction_.Add(_1.InteractAction_);
		}
		if (_1.StayAnimation != 0)
		{
			StayAnimation = _1.StayAnimation;
		}
		if (_1.DialogueQuitTitle.Length != 0)
		{
			DialogueQuitTitle = _1.DialogueQuitTitle;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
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
				CharacterID = _1.ReadInt32();
				break;
			case 32u:
				CampId = _1.ReadInt32();
				break;
			case 40u:
				Priority = _1.ReadInt32();
				break;
			case 50u:
				if (AppearCondition_ == CommonFields.DefaultConditionInfos)
				{
					AppearCondition_ = CommonFields.TempConditionInfos;
					AppearCondition_.AddEntriesFrom(_1, _repeated_AppearCondition_codec);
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
					AppearCondition_.AddEntriesFrom(_1, _repeated_AppearCondition_codec);
				}
				break;
			case 58u:
				if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
				{
					DisappearCondition_ = CommonFields.TempConditionInfos;
					DisappearCondition_.AddEntriesFrom(_1, _repeated_DisappearCondition_codec);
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
					DisappearCondition_.AddEntriesFrom(_1, _repeated_DisappearCondition_codec);
				}
				break;
			case 64u:
				ValidCampSlotType_ = (ActivityCampSlotType)_1.ReadEnum();
				break;
			case 72u:
				TriggerOperation = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (OperationIDs_ == CommonFields.DefaultInts)
				{
					OperationIDs_ = CommonFields.TempInts;
					OperationIDs_.AddEntriesFrom(_1, _repeated_OperationIDs_codec);
					if (OperationIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OperationIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OperationIDs_.AddEntriesFrom(_1, _repeated_OperationIDs_codec);
				}
				break;
			case 88u:
			case 90u:
				if (DefRandomDialogueID_ == CommonFields.DefaultInts)
				{
					DefRandomDialogueID_ = CommonFields.TempInts;
					DefRandomDialogueID_.AddEntriesFrom(_1, _repeated_DefRandomDialogueID_codec);
					if (DefRandomDialogueID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefRandomDialogueID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefRandomDialogueID_.AddEntriesFrom(_1, _repeated_DefRandomDialogueID_codec);
				}
				break;
			case 96u:
			case 98u:
				if (InteractAction_ == CommonFields.DefaultInts)
				{
					InteractAction_ = CommonFields.TempInts;
					InteractAction_.AddEntriesFrom(_1, _repeated_InteractAction_codec);
					if (InteractAction_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InteractAction_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InteractAction_.AddEntriesFrom(_1, _repeated_InteractAction_codec);
				}
				break;
			case 104u:
				StayAnimation = _1.ReadInt32();
				break;
			case 114u:
				DialogueQuitTitle = string.Intern(_1.ReadString());
				break;
			case 120u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
