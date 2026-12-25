using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExtraHpBarTriggerItem : IMessage<ConfigDataExtraHpBarTriggerItem>, IMessage, IEquatable<ConfigDataExtraHpBarTriggerItem>, IDeepCloneable<ConfigDataExtraHpBarTriggerItem>
{
	private static readonly MessageParser<ConfigDataExtraHpBarTriggerItem> _parser = new MessageParser<ConfigDataExtraHpBarTriggerItem>(() => new ConfigDataExtraHpBarTriggerItem());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HpPercentFieldNumber = 3;

	private int HpPercent_;

	public const int TriggerSceneActionGroupIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TriggerSceneActionGroupId_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> TriggerSceneActionGroupId_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 5;

	private string Icon_ = "";

	public const int LoopEffectFieldNumber = 6;

	private string LoopEffect_ = "";

	public const int DisplayInfoStrKeyFieldNumber = 7;

	private string DisplayInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExtraHpBarTriggerItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExtraHpBarTriggerItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HpPercent
	{
		get
		{
			return HpPercent_;
		}
		set
		{
			HpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TriggerSceneActionGroupId => TriggerSceneActionGroupId_;

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public string DisplayInfoStrKey
	{
		get
		{
			return DisplayInfoStrKey_;
		}
		set
		{
			DisplayInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DisplayInfo => ConfigDataUtils._0024Shb(DisplayInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarTriggerItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarTriggerItem(ConfigDataExtraHpBarTriggerItem p1)
		: this()
	{
		ID_ = p1.ID_;
		HpPercent_ = p1.HpPercent_;
		TriggerSceneActionGroupId_ = p1.TriggerSceneActionGroupId_.Clone();
		Icon_ = p1.Icon_;
		LoopEffect_ = p1.LoopEffect_;
		DisplayInfoStrKey_ = p1.DisplayInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarTriggerItem Clone()
	{
		return new ConfigDataExtraHpBarTriggerItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExtraHpBarTriggerItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarTriggerItem p1)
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
		if (HpPercent != p1.HpPercent)
		{
			return false;
		}
		if (!TriggerSceneActionGroupId_.Equals(p1.TriggerSceneActionGroupId_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (LoopEffect != p1.LoopEffect)
		{
			return false;
		}
		if (DisplayInfoStrKey != p1.DisplayInfoStrKey)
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
		if (HpPercent != 0)
		{
			num ^= HpPercent.GetHashCode();
		}
		num ^= TriggerSceneActionGroupId_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (LoopEffect.Length != 0)
		{
			num ^= LoopEffect.GetHashCode();
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			num ^= DisplayInfoStrKey.GetHashCode();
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
		if (HpPercent != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HpPercent);
		}
		TriggerSceneActionGroupId_.WriteTo(p1, _repeated_TriggerSceneActionGroupId_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Icon);
		}
		if (LoopEffect.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(LoopEffect);
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DisplayInfoStrKey);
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
		if (HpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpPercent);
		}
		num += TriggerSceneActionGroupId_.CalculateSize(_repeated_TriggerSceneActionGroupId_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (LoopEffect.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoopEffect);
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DisplayInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExtraHpBarTriggerItem p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.HpPercent != 0)
		{
			HpPercent = p1.HpPercent;
		}
		if (TriggerSceneActionGroupId_ == CommonFields.DefaultInts)
		{
			TriggerSceneActionGroupId_ = CommonFields.TempInts;
			TriggerSceneActionGroupId_.Add(p1.TriggerSceneActionGroupId_);
			if (TriggerSceneActionGroupId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TriggerSceneActionGroupId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TriggerSceneActionGroupId_.Add(p1.TriggerSceneActionGroupId_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.LoopEffect.Length != 0)
		{
			LoopEffect = p1.LoopEffect;
		}
		if (p1.DisplayInfoStrKey.Length != 0)
		{
			DisplayInfoStrKey = p1.DisplayInfoStrKey;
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
				HpPercent = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (TriggerSceneActionGroupId_ == CommonFields.DefaultInts)
				{
					TriggerSceneActionGroupId_ = CommonFields.TempInts;
					TriggerSceneActionGroupId_.AddEntriesFrom(p1, _repeated_TriggerSceneActionGroupId_codec);
					if (TriggerSceneActionGroupId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TriggerSceneActionGroupId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TriggerSceneActionGroupId_.AddEntriesFrom(p1, _repeated_TriggerSceneActionGroupId_codec);
				}
				break;
			case 42u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 50u:
				LoopEffect = string.Intern(p1.ReadString());
				break;
			case 58u:
				DisplayInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
