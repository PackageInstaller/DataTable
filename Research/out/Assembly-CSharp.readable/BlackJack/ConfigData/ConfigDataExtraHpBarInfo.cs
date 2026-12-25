using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExtraHpBarInfo : IMessage<ConfigDataExtraHpBarInfo>, IMessage, IEquatable<ConfigDataExtraHpBarInfo>, IDeepCloneable<ConfigDataExtraHpBarInfo>
{
	public ConfigDataExtraHpBarShowCondInfo ExtraSkillShowConditionConfig;

	public ConfigDataExtraHpBarShowCondInfo ExtraSkillDisappearConditionConfig;

	private static readonly MessageParser<ConfigDataExtraHpBarInfo> _parser = new MessageParser<ConfigDataExtraHpBarInfo>(() => new ConfigDataExtraHpBarInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExtraHpValueFieldNumber = 3;

	private int ExtraHpValue_;

	public const int SceneActionGroupIdWhenHpLostFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SceneActionGroupIdWhenHpLost_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SceneActionGroupIdWhenHpLost_ = CommonFields.DefaultInts;

	public const int ExtraSkillShowConditionFieldNumber = 5;

	private int ExtraSkillShowCondition_;

	public const int ExtraSkillDisappearConditionFieldNumber = 6;

	private int ExtraSkillDisappearCondition_;

	public const int HpColorFieldNumber = 7;

	private string HpColor_ = "";

	public const int HpTriggerItemsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_HpTriggerItems_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> HpTriggerItems_ = CommonFields.DefaultInts;

	public const int LoopEffectFieldNumber = 9;

	private string LoopEffect_ = "";

	public const int HpBarEfxFieldNumber = 10;

	private string HpBarEfx_ = "";

	public const int ExtraSkillIdFieldNumber = 11;

	private int ExtraSkillId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExtraHpBarInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExtraHpBarInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ExtraHpValue
	{
		get
		{
			return ExtraHpValue_;
		}
		set
		{
			ExtraHpValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SceneActionGroupIdWhenHpLost => SceneActionGroupIdWhenHpLost_;

	[DebuggerNonUserCode]
	public int ExtraSkillShowCondition
	{
		get
		{
			return ExtraSkillShowCondition_;
		}
		set
		{
			ExtraSkillShowCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraSkillDisappearCondition
	{
		get
		{
			return ExtraSkillDisappearCondition_;
		}
		set
		{
			ExtraSkillDisappearCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HpColor
	{
		get
		{
			return HpColor_;
		}
		set
		{
			HpColor_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HpTriggerItems => HpTriggerItems_;

	[DebuggerNonUserCode]
	public string LoopEffect
	{
		get
		{
			return LoopEffect_;
		}
		set
		{
			LoopEffect_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HpBarEfx
	{
		get
		{
			return HpBarEfx_;
		}
		set
		{
			HpBarEfx_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ExtraSkillId
	{
		get
		{
			return ExtraSkillId_;
		}
		set
		{
			ExtraSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarInfo(ConfigDataExtraHpBarInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExtraHpValue_ = p1.ExtraHpValue_;
		SceneActionGroupIdWhenHpLost_ = p1.SceneActionGroupIdWhenHpLost_.Clone();
		ExtraSkillShowCondition_ = p1.ExtraSkillShowCondition_;
		ExtraSkillDisappearCondition_ = p1.ExtraSkillDisappearCondition_;
		HpColor_ = p1.HpColor_;
		HpTriggerItems_ = p1.HpTriggerItems_.Clone();
		LoopEffect_ = p1.LoopEffect_;
		HpBarEfx_ = p1.HpBarEfx_;
		ExtraSkillId_ = p1.ExtraSkillId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarInfo Clone()
	{
		return new ConfigDataExtraHpBarInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExtraHpBarInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarInfo p1)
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
		if (ExtraHpValue != p1.ExtraHpValue)
		{
			return false;
		}
		if (!SceneActionGroupIdWhenHpLost_.Equals(p1.SceneActionGroupIdWhenHpLost_))
		{
			return false;
		}
		if (ExtraSkillShowCondition != p1.ExtraSkillShowCondition)
		{
			return false;
		}
		if (ExtraSkillDisappearCondition != p1.ExtraSkillDisappearCondition)
		{
			return false;
		}
		if (HpColor != p1.HpColor)
		{
			return false;
		}
		if (!HpTriggerItems_.Equals(p1.HpTriggerItems_))
		{
			return false;
		}
		if (LoopEffect != p1.LoopEffect)
		{
			return false;
		}
		if (HpBarEfx != p1.HpBarEfx)
		{
			return false;
		}
		if (ExtraSkillId != p1.ExtraSkillId)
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
		if (ExtraHpValue != 0)
		{
			num ^= ExtraHpValue.GetHashCode();
		}
		num ^= SceneActionGroupIdWhenHpLost_.GetHashCode();
		if (ExtraSkillShowCondition != 0)
		{
			num ^= ExtraSkillShowCondition.GetHashCode();
		}
		if (ExtraSkillDisappearCondition != 0)
		{
			num ^= ExtraSkillDisappearCondition.GetHashCode();
		}
		if (HpColor.Length != 0)
		{
			num ^= HpColor.GetHashCode();
		}
		num ^= HpTriggerItems_.GetHashCode();
		if (LoopEffect.Length != 0)
		{
			num ^= LoopEffect.GetHashCode();
		}
		if (HpBarEfx.Length != 0)
		{
			num ^= HpBarEfx.GetHashCode();
		}
		if (ExtraSkillId != 0)
		{
			num ^= ExtraSkillId.GetHashCode();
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
		if (ExtraHpValue != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExtraHpValue);
		}
		SceneActionGroupIdWhenHpLost_.WriteTo(p1, _repeated_SceneActionGroupIdWhenHpLost_codec);
		if (ExtraSkillShowCondition != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ExtraSkillShowCondition);
		}
		if (ExtraSkillDisappearCondition != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ExtraSkillDisappearCondition);
		}
		if (HpColor.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(HpColor);
		}
		HpTriggerItems_.WriteTo(p1, _repeated_HpTriggerItems_codec);
		if (LoopEffect.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(LoopEffect);
		}
		if (HpBarEfx.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(HpBarEfx);
		}
		if (ExtraSkillId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ExtraSkillId);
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
		if (ExtraHpValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraHpValue);
		}
		num += SceneActionGroupIdWhenHpLost_.CalculateSize(_repeated_SceneActionGroupIdWhenHpLost_codec);
		if (ExtraSkillShowCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraSkillShowCondition);
		}
		if (ExtraSkillDisappearCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraSkillDisappearCondition);
		}
		if (HpColor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HpColor);
		}
		num += HpTriggerItems_.CalculateSize(_repeated_HpTriggerItems_codec);
		if (LoopEffect.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoopEffect);
		}
		if (HpBarEfx.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HpBarEfx);
		}
		if (ExtraSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraSkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExtraHpBarInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ExtraHpValue != 0)
		{
			ExtraHpValue = p1.ExtraHpValue;
		}
		if (SceneActionGroupIdWhenHpLost_ == CommonFields.DefaultInts)
		{
			SceneActionGroupIdWhenHpLost_ = CommonFields.TempInts;
			SceneActionGroupIdWhenHpLost_.Add(p1.SceneActionGroupIdWhenHpLost_);
			if (SceneActionGroupIdWhenHpLost_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SceneActionGroupIdWhenHpLost_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SceneActionGroupIdWhenHpLost_.Add(p1.SceneActionGroupIdWhenHpLost_);
		}
		if (p1.ExtraSkillShowCondition != 0)
		{
			ExtraSkillShowCondition = p1.ExtraSkillShowCondition;
		}
		if (p1.ExtraSkillDisappearCondition != 0)
		{
			ExtraSkillDisappearCondition = p1.ExtraSkillDisappearCondition;
		}
		if (p1.HpColor.Length != 0)
		{
			HpColor = p1.HpColor;
		}
		if (HpTriggerItems_ == CommonFields.DefaultInts)
		{
			HpTriggerItems_ = CommonFields.TempInts;
			HpTriggerItems_.Add(p1.HpTriggerItems_);
			if (HpTriggerItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HpTriggerItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HpTriggerItems_.Add(p1.HpTriggerItems_);
		}
		if (p1.LoopEffect.Length != 0)
		{
			LoopEffect = p1.LoopEffect;
		}
		if (p1.HpBarEfx.Length != 0)
		{
			HpBarEfx = p1.HpBarEfx;
		}
		if (p1.ExtraSkillId != 0)
		{
			ExtraSkillId = p1.ExtraSkillId;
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
				ExtraHpValue = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (SceneActionGroupIdWhenHpLost_ == CommonFields.DefaultInts)
				{
					SceneActionGroupIdWhenHpLost_ = CommonFields.TempInts;
					SceneActionGroupIdWhenHpLost_.AddEntriesFrom(p1, _repeated_SceneActionGroupIdWhenHpLost_codec);
					if (SceneActionGroupIdWhenHpLost_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SceneActionGroupIdWhenHpLost_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SceneActionGroupIdWhenHpLost_.AddEntriesFrom(p1, _repeated_SceneActionGroupIdWhenHpLost_codec);
				}
				break;
			case 40u:
				ExtraSkillShowCondition = p1.ReadInt32();
				break;
			case 48u:
				ExtraSkillDisappearCondition = p1.ReadInt32();
				break;
			case 58u:
				HpColor = string.Intern(p1.ReadString());
				break;
			case 64u:
			case 66u:
				if (HpTriggerItems_ == CommonFields.DefaultInts)
				{
					HpTriggerItems_ = CommonFields.TempInts;
					HpTriggerItems_.AddEntriesFrom(p1, _repeated_HpTriggerItems_codec);
					if (HpTriggerItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HpTriggerItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HpTriggerItems_.AddEntriesFrom(p1, _repeated_HpTriggerItems_codec);
				}
				break;
			case 74u:
				LoopEffect = string.Intern(p1.ReadString());
				break;
			case 82u:
				HpBarEfx = string.Intern(p1.ReadString());
				break;
			case 88u:
				ExtraSkillId = p1.ReadInt32();
				break;
			}
		}
	}
}
