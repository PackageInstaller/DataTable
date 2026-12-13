using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivitySceneEntryCharInfo : IMessage<ConfigDataActivitySceneEntryCharInfo>, IMessage, IEquatable<ConfigDataActivitySceneEntryCharInfo>, IDeepCloneable<ConfigDataActivitySceneEntryCharInfo>
{
	private static readonly MessageParser<ConfigDataActivitySceneEntryCharInfo> _parser = new MessageParser<ConfigDataActivitySceneEntryCharInfo>(() => new ConfigDataActivitySceneEntryCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActionListFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_ActionList_codec = FieldCodec.ForString(26u);

	private RepeatedField<string> ActionList_ = CommonFields.DefaultStrings;

	public const int InteractActionListFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_InteractActionList_codec = FieldCodec.ForString(34u);

	private RepeatedField<string> InteractActionList_ = CommonFields.DefaultStrings;

	public const int PosTypeFieldNumber = 5;

	private int PosType_;

	public const int ConditionFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_Condition_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Condition_ = CommonFields.DefaultConditionInfos;

	public const int DisappearConditionFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_DisappearCondition_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DisappearCondition_ = CommonFields.DefaultConditionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivitySceneEntryCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivitySceneEntryCharInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> ActionList => ActionList_;

	[DebuggerNonUserCode]
	public RepeatedField<string> InteractActionList => InteractActionList_;

	[DebuggerNonUserCode]
	public int PosType
	{
		get
		{
			return PosType_;
		}
		set
		{
			PosType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> Condition => Condition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> DisappearCondition => DisappearCondition_;

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryCharInfo(ConfigDataActivitySceneEntryCharInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActionList_ = _1.ActionList_.Clone();
		InteractActionList_ = _1.InteractActionList_.Clone();
		PosType_ = _1.PosType_;
		Condition_ = _1.Condition_.Clone();
		DisappearCondition_ = _1.DisappearCondition_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryCharInfo Clone()
	{
		return new ConfigDataActivitySceneEntryCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivitySceneEntryCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivitySceneEntryCharInfo _1)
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
		if (!ActionList_.Equals(_1.ActionList_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(_1.InteractActionList_))
		{
			return false;
		}
		if (PosType != _1.PosType)
		{
			return false;
		}
		if (!Condition_.Equals(_1.Condition_))
		{
			return false;
		}
		if (!DisappearCondition_.Equals(_1.DisappearCondition_))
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
		num ^= ActionList_.GetHashCode();
		num ^= InteractActionList_.GetHashCode();
		if (PosType != 0)
		{
			num ^= PosType.GetHashCode();
		}
		num ^= Condition_.GetHashCode();
		num ^= DisappearCondition_.GetHashCode();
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
		ActionList_.WriteTo(_1, _repeated_ActionList_codec);
		InteractActionList_.WriteTo(_1, _repeated_InteractActionList_codec);
		if (PosType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PosType);
		}
		Condition_.WriteTo(_1, _repeated_Condition_codec);
		DisappearCondition_.WriteTo(_1, _repeated_DisappearCondition_codec);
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
		num += ActionList_.CalculateSize(_repeated_ActionList_codec);
		num += InteractActionList_.CalculateSize(_repeated_InteractActionList_codec);
		if (PosType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosType);
		}
		num += Condition_.CalculateSize(_repeated_Condition_codec);
		num += DisappearCondition_.CalculateSize(_repeated_DisappearCondition_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivitySceneEntryCharInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ActionList_ == CommonFields.DefaultStrings)
		{
			ActionList_ = CommonFields.TempStrings;
			ActionList_.Add(_1.ActionList_);
			if (ActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				ActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			ActionList_.Add(_1.ActionList_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(_1.InteractActionList_);
			if (InteractActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				InteractActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			InteractActionList_.Add(_1.InteractActionList_);
		}
		if (_1.PosType != 0)
		{
			PosType = _1.PosType;
		}
		if (Condition_ == CommonFields.DefaultConditionInfos)
		{
			Condition_ = CommonFields.TempConditionInfos;
			Condition_.Add(_1.Condition_);
			if (Condition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Condition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Condition_.Add(_1.Condition_);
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
			case 26u:
				if (ActionList_ == CommonFields.DefaultStrings)
				{
					ActionList_ = CommonFields.TempStrings;
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
					if (ActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						ActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
				}
				break;
			case 34u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
					if (InteractActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						InteractActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
				}
				break;
			case 40u:
				PosType = _1.ReadInt32();
				break;
			case 50u:
				if (Condition_ == CommonFields.DefaultConditionInfos)
				{
					Condition_ = CommonFields.TempConditionInfos;
					Condition_.AddEntriesFrom(_1, _repeated_Condition_codec);
					if (Condition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Condition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Condition_.AddEntriesFrom(_1, _repeated_Condition_codec);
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
			}
		}
	}
}
