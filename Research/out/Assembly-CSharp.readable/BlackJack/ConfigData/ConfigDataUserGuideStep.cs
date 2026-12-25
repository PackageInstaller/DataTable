using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUserGuideStep : IMessage<ConfigDataUserGuideStep>, IMessage, IEquatable<ConfigDataUserGuideStep>, IDeepCloneable<ConfigDataUserGuideStep>
{
	private static readonly MessageParser<ConfigDataUserGuideStep> _parser = new MessageParser<ConfigDataUserGuideStep>(() => new ConfigDataUserGuideStep());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BranchGroupIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BranchGroupIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BranchGroupIdList_ = CommonFields.DefaultInts;

	public const int TriggerTypeFieldNumber = 4;

	private UserGuideTriggerType TriggerType_;

	public const int TriggerParamListFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_TriggerParamList_codec = FieldCodec.ForString(42u);

	private RepeatedField<string> TriggerParamList_ = CommonFields.DefaultStrings;

	public const int TriggerConditionListFieldNumber = 6;

	private static readonly FieldCodec<UserGuideTriggerConditionInfo> _repeated_TriggerConditionList_codec = FieldCodec.ForMessage(50u, UserGuideTriggerConditionInfo.Parser);

	private RepeatedField<UserGuideTriggerConditionInfo> TriggerConditionList_ = CommonFields.DefaultUserGuideTriggerConditionInfos;

	public const int TriggerActionTypeFieldNumber = 7;

	private UserGuideTriggerActionType TriggerActionType_;

	public const int TriggerActionParamListFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_TriggerActionParamList_codec = FieldCodec.ForString(66u);

	private RepeatedField<string> TriggerActionParamList_ = CommonFields.DefaultStrings;

	public const int TriggerInterruptConditionListFieldNumber = 9;

	private static readonly FieldCodec<UserGuideTriggerConditionInfo> _repeated_TriggerInterruptConditionList_codec = FieldCodec.ForMessage(74u, UserGuideTriggerConditionInfo.Parser);

	private RepeatedField<UserGuideTriggerConditionInfo> TriggerInterruptConditionList_ = CommonFields.DefaultUserGuideTriggerConditionInfos;

	public const int ActionStartCheckEventIdListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_ActionStartCheckEventIdList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> ActionStartCheckEventIdList_ = CommonFields.DefaultInts;

	public const int ActionEndCheckEventIdListFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_ActionEndCheckEventIdList_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> ActionEndCheckEventIdList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 12;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUserGuideStep> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUserGuideStepReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BranchGroupIdList => BranchGroupIdList_;

	[DebuggerNonUserCode]
	public UserGuideTriggerType TriggerType
	{
		get
		{
			return TriggerType_;
		}
		set
		{
			TriggerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> TriggerParamList => TriggerParamList_;

	[DebuggerNonUserCode]
	public RepeatedField<UserGuideTriggerConditionInfo> TriggerConditionList => TriggerConditionList_;

	[DebuggerNonUserCode]
	public UserGuideTriggerActionType TriggerActionType
	{
		get
		{
			return TriggerActionType_;
		}
		set
		{
			TriggerActionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> TriggerActionParamList => TriggerActionParamList_;

	[DebuggerNonUserCode]
	public RepeatedField<UserGuideTriggerConditionInfo> TriggerInterruptConditionList => TriggerInterruptConditionList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActionStartCheckEventIdList => ActionStartCheckEventIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActionEndCheckEventIdList => ActionEndCheckEventIdList_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUserGuideStep()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUserGuideStep(ConfigDataUserGuideStep p1)
		: this()
	{
		ID_ = p1.ID_;
		BranchGroupIdList_ = p1.BranchGroupIdList_.Clone();
		TriggerType_ = p1.TriggerType_;
		TriggerParamList_ = p1.TriggerParamList_.Clone();
		TriggerConditionList_ = p1.TriggerConditionList_.Clone();
		TriggerActionType_ = p1.TriggerActionType_;
		TriggerActionParamList_ = p1.TriggerActionParamList_.Clone();
		TriggerInterruptConditionList_ = p1.TriggerInterruptConditionList_.Clone();
		ActionStartCheckEventIdList_ = p1.ActionStartCheckEventIdList_.Clone();
		ActionEndCheckEventIdList_ = p1.ActionEndCheckEventIdList_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUserGuideStep Clone()
	{
		return new ConfigDataUserGuideStep(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUserGuideStep);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUserGuideStep p1)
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
		if (!BranchGroupIdList_.Equals(p1.BranchGroupIdList_))
		{
			return false;
		}
		if (TriggerType != p1.TriggerType)
		{
			return false;
		}
		if (!TriggerParamList_.Equals(p1.TriggerParamList_))
		{
			return false;
		}
		if (!TriggerConditionList_.Equals(p1.TriggerConditionList_))
		{
			return false;
		}
		if (TriggerActionType != p1.TriggerActionType)
		{
			return false;
		}
		if (!TriggerActionParamList_.Equals(p1.TriggerActionParamList_))
		{
			return false;
		}
		if (!TriggerInterruptConditionList_.Equals(p1.TriggerInterruptConditionList_))
		{
			return false;
		}
		if (!ActionStartCheckEventIdList_.Equals(p1.ActionStartCheckEventIdList_))
		{
			return false;
		}
		if (!ActionEndCheckEventIdList_.Equals(p1.ActionEndCheckEventIdList_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= BranchGroupIdList_.GetHashCode();
		if (TriggerType != UserGuideTriggerType.UserGuideTriggerType_Empty)
		{
			num ^= TriggerType.GetHashCode();
		}
		num ^= TriggerParamList_.GetHashCode();
		num ^= TriggerConditionList_.GetHashCode();
		if (TriggerActionType != UserGuideTriggerActionType.UserGuideTriggerActionType_Unknow)
		{
			num ^= TriggerActionType.GetHashCode();
		}
		num ^= TriggerActionParamList_.GetHashCode();
		num ^= TriggerInterruptConditionList_.GetHashCode();
		num ^= ActionStartCheckEventIdList_.GetHashCode();
		num ^= ActionEndCheckEventIdList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		BranchGroupIdList_.WriteTo(p1, _repeated_BranchGroupIdList_codec);
		if (TriggerType != UserGuideTriggerType.UserGuideTriggerType_Empty)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)TriggerType);
		}
		TriggerParamList_.WriteTo(p1, _repeated_TriggerParamList_codec);
		TriggerConditionList_.WriteTo(p1, _repeated_TriggerConditionList_codec);
		if (TriggerActionType != UserGuideTriggerActionType.UserGuideTriggerActionType_Unknow)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)TriggerActionType);
		}
		TriggerActionParamList_.WriteTo(p1, _repeated_TriggerActionParamList_codec);
		TriggerInterruptConditionList_.WriteTo(p1, _repeated_TriggerInterruptConditionList_codec);
		ActionStartCheckEventIdList_.WriteTo(p1, _repeated_ActionStartCheckEventIdList_codec);
		ActionEndCheckEventIdList_.WriteTo(p1, _repeated_ActionEndCheckEventIdList_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(DescStrKey);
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
		num += BranchGroupIdList_.CalculateSize(_repeated_BranchGroupIdList_codec);
		if (TriggerType != UserGuideTriggerType.UserGuideTriggerType_Empty)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerType);
		}
		num += TriggerParamList_.CalculateSize(_repeated_TriggerParamList_codec);
		num += TriggerConditionList_.CalculateSize(_repeated_TriggerConditionList_codec);
		if (TriggerActionType != UserGuideTriggerActionType.UserGuideTriggerActionType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerActionType);
		}
		num += TriggerActionParamList_.CalculateSize(_repeated_TriggerActionParamList_codec);
		num += TriggerInterruptConditionList_.CalculateSize(_repeated_TriggerInterruptConditionList_codec);
		num += ActionStartCheckEventIdList_.CalculateSize(_repeated_ActionStartCheckEventIdList_codec);
		num += ActionEndCheckEventIdList_.CalculateSize(_repeated_ActionEndCheckEventIdList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUserGuideStep p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BranchGroupIdList_ == CommonFields.DefaultInts)
		{
			BranchGroupIdList_ = CommonFields.TempInts;
			BranchGroupIdList_.Add(p1.BranchGroupIdList_);
			if (BranchGroupIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BranchGroupIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BranchGroupIdList_.Add(p1.BranchGroupIdList_);
		}
		if (p1.TriggerType != UserGuideTriggerType.UserGuideTriggerType_Empty)
		{
			TriggerType = p1.TriggerType;
		}
		if (TriggerParamList_ == CommonFields.DefaultStrings)
		{
			TriggerParamList_ = CommonFields.TempStrings;
			TriggerParamList_.Add(p1.TriggerParamList_);
			if (TriggerParamList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				TriggerParamList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			TriggerParamList_.Add(p1.TriggerParamList_);
		}
		if (TriggerConditionList_ == CommonFields.DefaultUserGuideTriggerConditionInfos)
		{
			TriggerConditionList_ = CommonFields.TempUserGuideTriggerConditionInfos;
			TriggerConditionList_.Add(p1.TriggerConditionList_);
			if (TriggerConditionList_.Count != 0)
			{
				CommonFields.TempUserGuideTriggerConditionInfos = new RepeatedField<UserGuideTriggerConditionInfo>();
			}
			else
			{
				TriggerConditionList_ = CommonFields.DefaultUserGuideTriggerConditionInfos;
			}
		}
		else
		{
			TriggerConditionList_.Add(p1.TriggerConditionList_);
		}
		if (p1.TriggerActionType != UserGuideTriggerActionType.UserGuideTriggerActionType_Unknow)
		{
			TriggerActionType = p1.TriggerActionType;
		}
		if (TriggerActionParamList_ == CommonFields.DefaultStrings)
		{
			TriggerActionParamList_ = CommonFields.TempStrings;
			TriggerActionParamList_.Add(p1.TriggerActionParamList_);
			if (TriggerActionParamList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				TriggerActionParamList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			TriggerActionParamList_.Add(p1.TriggerActionParamList_);
		}
		if (TriggerInterruptConditionList_ == CommonFields.DefaultUserGuideTriggerConditionInfos)
		{
			TriggerInterruptConditionList_ = CommonFields.TempUserGuideTriggerConditionInfos;
			TriggerInterruptConditionList_.Add(p1.TriggerInterruptConditionList_);
			if (TriggerInterruptConditionList_.Count != 0)
			{
				CommonFields.TempUserGuideTriggerConditionInfos = new RepeatedField<UserGuideTriggerConditionInfo>();
			}
			else
			{
				TriggerInterruptConditionList_ = CommonFields.DefaultUserGuideTriggerConditionInfos;
			}
		}
		else
		{
			TriggerInterruptConditionList_.Add(p1.TriggerInterruptConditionList_);
		}
		if (ActionStartCheckEventIdList_ == CommonFields.DefaultInts)
		{
			ActionStartCheckEventIdList_ = CommonFields.TempInts;
			ActionStartCheckEventIdList_.Add(p1.ActionStartCheckEventIdList_);
			if (ActionStartCheckEventIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActionStartCheckEventIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActionStartCheckEventIdList_.Add(p1.ActionStartCheckEventIdList_);
		}
		if (ActionEndCheckEventIdList_ == CommonFields.DefaultInts)
		{
			ActionEndCheckEventIdList_ = CommonFields.TempInts;
			ActionEndCheckEventIdList_.Add(p1.ActionEndCheckEventIdList_);
			if (ActionEndCheckEventIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActionEndCheckEventIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActionEndCheckEventIdList_.Add(p1.ActionEndCheckEventIdList_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 26u:
				if (BranchGroupIdList_ == CommonFields.DefaultInts)
				{
					BranchGroupIdList_ = CommonFields.TempInts;
					BranchGroupIdList_.AddEntriesFrom(p1, _repeated_BranchGroupIdList_codec);
					if (BranchGroupIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BranchGroupIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BranchGroupIdList_.AddEntriesFrom(p1, _repeated_BranchGroupIdList_codec);
				}
				break;
			case 32u:
				TriggerType_ = (UserGuideTriggerType)p1.ReadEnum();
				break;
			case 42u:
				if (TriggerParamList_ == CommonFields.DefaultStrings)
				{
					TriggerParamList_ = CommonFields.TempStrings;
					TriggerParamList_.AddEntriesFrom(p1, _repeated_TriggerParamList_codec);
					if (TriggerParamList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						TriggerParamList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					TriggerParamList_.AddEntriesFrom(p1, _repeated_TriggerParamList_codec);
				}
				break;
			case 50u:
				if (TriggerConditionList_ == CommonFields.DefaultUserGuideTriggerConditionInfos)
				{
					TriggerConditionList_ = CommonFields.TempUserGuideTriggerConditionInfos;
					TriggerConditionList_.AddEntriesFrom(p1, _repeated_TriggerConditionList_codec);
					if (TriggerConditionList_.Count != 0)
					{
						CommonFields.TempUserGuideTriggerConditionInfos = new RepeatedField<UserGuideTriggerConditionInfo>();
					}
					else
					{
						TriggerConditionList_ = CommonFields.DefaultUserGuideTriggerConditionInfos;
					}
				}
				else
				{
					TriggerConditionList_.AddEntriesFrom(p1, _repeated_TriggerConditionList_codec);
				}
				break;
			case 56u:
				TriggerActionType_ = (UserGuideTriggerActionType)p1.ReadEnum();
				break;
			case 66u:
				if (TriggerActionParamList_ == CommonFields.DefaultStrings)
				{
					TriggerActionParamList_ = CommonFields.TempStrings;
					TriggerActionParamList_.AddEntriesFrom(p1, _repeated_TriggerActionParamList_codec);
					if (TriggerActionParamList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						TriggerActionParamList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					TriggerActionParamList_.AddEntriesFrom(p1, _repeated_TriggerActionParamList_codec);
				}
				break;
			case 74u:
				if (TriggerInterruptConditionList_ == CommonFields.DefaultUserGuideTriggerConditionInfos)
				{
					TriggerInterruptConditionList_ = CommonFields.TempUserGuideTriggerConditionInfos;
					TriggerInterruptConditionList_.AddEntriesFrom(p1, _repeated_TriggerInterruptConditionList_codec);
					if (TriggerInterruptConditionList_.Count != 0)
					{
						CommonFields.TempUserGuideTriggerConditionInfos = new RepeatedField<UserGuideTriggerConditionInfo>();
					}
					else
					{
						TriggerInterruptConditionList_ = CommonFields.DefaultUserGuideTriggerConditionInfos;
					}
				}
				else
				{
					TriggerInterruptConditionList_.AddEntriesFrom(p1, _repeated_TriggerInterruptConditionList_codec);
				}
				break;
			case 80u:
			case 82u:
				if (ActionStartCheckEventIdList_ == CommonFields.DefaultInts)
				{
					ActionStartCheckEventIdList_ = CommonFields.TempInts;
					ActionStartCheckEventIdList_.AddEntriesFrom(p1, _repeated_ActionStartCheckEventIdList_codec);
					if (ActionStartCheckEventIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActionStartCheckEventIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActionStartCheckEventIdList_.AddEntriesFrom(p1, _repeated_ActionStartCheckEventIdList_codec);
				}
				break;
			case 88u:
			case 90u:
				if (ActionEndCheckEventIdList_ == CommonFields.DefaultInts)
				{
					ActionEndCheckEventIdList_ = CommonFields.TempInts;
					ActionEndCheckEventIdList_.AddEntriesFrom(p1, _repeated_ActionEndCheckEventIdList_codec);
					if (ActionEndCheckEventIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActionEndCheckEventIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActionEndCheckEventIdList_.AddEntriesFrom(p1, _repeated_ActionEndCheckEventIdList_codec);
				}
				break;
			case 98u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
