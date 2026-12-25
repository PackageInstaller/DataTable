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
	public ConfigDataActivitySceneEntryCharInfo(ConfigDataActivitySceneEntryCharInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActionList_ = p1.ActionList_.Clone();
		InteractActionList_ = p1.InteractActionList_.Clone();
		PosType_ = p1.PosType_;
		Condition_ = p1.Condition_.Clone();
		DisappearCondition_ = p1.DisappearCondition_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryCharInfo Clone()
	{
		return new ConfigDataActivitySceneEntryCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActivitySceneEntryCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivitySceneEntryCharInfo p1)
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
		if (!ActionList_.Equals(p1.ActionList_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(p1.InteractActionList_))
		{
			return false;
		}
		if (PosType != p1.PosType)
		{
			return false;
		}
		if (!Condition_.Equals(p1.Condition_))
		{
			return false;
		}
		if (!DisappearCondition_.Equals(p1.DisappearCondition_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		ActionList_.WriteTo(p1, _repeated_ActionList_codec);
		InteractActionList_.WriteTo(p1, _repeated_InteractActionList_codec);
		if (PosType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PosType);
		}
		Condition_.WriteTo(p1, _repeated_Condition_codec);
		DisappearCondition_.WriteTo(p1, _repeated_DisappearCondition_codec);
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
	public void MergeFrom(ConfigDataActivitySceneEntryCharInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ActionList_ == CommonFields.DefaultStrings)
		{
			ActionList_ = CommonFields.TempStrings;
			ActionList_.Add(p1.ActionList_);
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
			ActionList_.Add(p1.ActionList_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(p1.InteractActionList_);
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
			InteractActionList_.Add(p1.InteractActionList_);
		}
		if (p1.PosType != 0)
		{
			PosType = p1.PosType;
		}
		if (Condition_ == CommonFields.DefaultConditionInfos)
		{
			Condition_ = CommonFields.TempConditionInfos;
			Condition_.Add(p1.Condition_);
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
			Condition_.Add(p1.Condition_);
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
			case 26u:
				if (ActionList_ == CommonFields.DefaultStrings)
				{
					ActionList_ = CommonFields.TempStrings;
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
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
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
				}
				break;
			case 34u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(p1, _repeated_InteractActionList_codec);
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
					InteractActionList_.AddEntriesFrom(p1, _repeated_InteractActionList_codec);
				}
				break;
			case 40u:
				PosType = p1.ReadInt32();
				break;
			case 50u:
				if (Condition_ == CommonFields.DefaultConditionInfos)
				{
					Condition_ = CommonFields.TempConditionInfos;
					Condition_.AddEntriesFrom(p1, _repeated_Condition_codec);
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
					Condition_.AddEntriesFrom(p1, _repeated_Condition_codec);
				}
				break;
			case 58u:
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
			}
		}
	}
}
