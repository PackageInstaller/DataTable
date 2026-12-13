using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterRefreshInCamp : IMessage<ConfigDataCharacterRefreshInCamp>, IMessage, IEquatable<ConfigDataCharacterRefreshInCamp>, IDeepCloneable<ConfigDataCharacterRefreshInCamp>
{
	private static readonly MessageParser<ConfigDataCharacterRefreshInCamp> _parser = new MessageParser<ConfigDataCharacterRefreshInCamp>(() => new ConfigDataCharacterRefreshInCamp());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIDFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharacterID_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharacterID_ = CommonFields.DefaultInts;

	public const int PriorityFieldNumber = 4;

	private int Priority_;

	public const int AppearConditionFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_AppearCondition_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> AppearCondition_ = CommonFields.DefaultConditionInfos;

	public const int DisappearConditionFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_DisappearCondition_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DisappearCondition_ = CommonFields.DefaultConditionInfos;

	public const int ValidCampSlotTypeFieldNumber = 7;

	private CampSlotType ValidCampSlotType_;

	public const int TriggerOperationFieldNumber = 8;

	private int TriggerOperation_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterRefreshInCamp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterRefreshInCampReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CharacterID => CharacterID_;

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
	public CampSlotType ValidCampSlotType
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
	public ConfigDataCharacterRefreshInCamp()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterRefreshInCamp(ConfigDataCharacterRefreshInCamp _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterID_ = _1.CharacterID_.Clone();
		Priority_ = _1.Priority_;
		AppearCondition_ = _1.AppearCondition_.Clone();
		DisappearCondition_ = _1.DisappearCondition_.Clone();
		ValidCampSlotType_ = _1.ValidCampSlotType_;
		TriggerOperation_ = _1.TriggerOperation_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterRefreshInCamp Clone()
	{
		return new ConfigDataCharacterRefreshInCamp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterRefreshInCamp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterRefreshInCamp _1)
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
		if (!CharacterID_.Equals(_1.CharacterID_))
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
		num ^= CharacterID_.GetHashCode();
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		num ^= AppearCondition_.GetHashCode();
		num ^= DisappearCondition_.GetHashCode();
		if (ValidCampSlotType != CampSlotType.CampSlotType_Unknow)
		{
			num ^= ValidCampSlotType.GetHashCode();
		}
		if (TriggerOperation != 0)
		{
			num ^= TriggerOperation.GetHashCode();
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
		CharacterID_.WriteTo(_1, _repeated_CharacterID_codec);
		if (Priority != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Priority);
		}
		AppearCondition_.WriteTo(_1, _repeated_AppearCondition_codec);
		DisappearCondition_.WriteTo(_1, _repeated_DisappearCondition_codec);
		if (ValidCampSlotType != CampSlotType.CampSlotType_Unknow)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)ValidCampSlotType);
		}
		if (TriggerOperation != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TriggerOperation);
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
		num += CharacterID_.CalculateSize(_repeated_CharacterID_codec);
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		num += AppearCondition_.CalculateSize(_repeated_AppearCondition_codec);
		num += DisappearCondition_.CalculateSize(_repeated_DisappearCondition_codec);
		if (ValidCampSlotType != CampSlotType.CampSlotType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ValidCampSlotType);
		}
		if (TriggerOperation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerOperation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterRefreshInCamp _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CharacterID_ == CommonFields.DefaultInts)
		{
			CharacterID_ = CommonFields.TempInts;
			CharacterID_.Add(_1.CharacterID_);
			if (CharacterID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterID_.Add(_1.CharacterID_);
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
		if (_1.ValidCampSlotType != CampSlotType.CampSlotType_Unknow)
		{
			ValidCampSlotType = _1.ValidCampSlotType;
		}
		if (_1.TriggerOperation != 0)
		{
			TriggerOperation = _1.TriggerOperation;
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
			case 26u:
				if (CharacterID_ == CommonFields.DefaultInts)
				{
					CharacterID_ = CommonFields.TempInts;
					CharacterID_.AddEntriesFrom(_1, _repeated_CharacterID_codec);
					if (CharacterID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterID_.AddEntriesFrom(_1, _repeated_CharacterID_codec);
				}
				break;
			case 32u:
				Priority = _1.ReadInt32();
				break;
			case 42u:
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
			case 50u:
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
			case 56u:
				ValidCampSlotType_ = (CampSlotType)_1.ReadEnum();
				break;
			case 64u:
				TriggerOperation = _1.ReadInt32();
				break;
			}
		}
	}
}
