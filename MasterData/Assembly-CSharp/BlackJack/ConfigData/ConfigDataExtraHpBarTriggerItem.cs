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

	public string DisplayInfo => ConfigDataUtils._0024MGb(DisplayInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarTriggerItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarTriggerItem(ConfigDataExtraHpBarTriggerItem _1)
		: this()
	{
		ID_ = _1.ID_;
		HpPercent_ = _1.HpPercent_;
		TriggerSceneActionGroupId_ = _1.TriggerSceneActionGroupId_.Clone();
		Icon_ = _1.Icon_;
		LoopEffect_ = _1.LoopEffect_;
		DisplayInfoStrKey_ = _1.DisplayInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarTriggerItem Clone()
	{
		return new ConfigDataExtraHpBarTriggerItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataExtraHpBarTriggerItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarTriggerItem _1)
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
		if (HpPercent != _1.HpPercent)
		{
			return false;
		}
		if (!TriggerSceneActionGroupId_.Equals(_1.TriggerSceneActionGroupId_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (LoopEffect != _1.LoopEffect)
		{
			return false;
		}
		if (DisplayInfoStrKey != _1.DisplayInfoStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (HpPercent != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HpPercent);
		}
		TriggerSceneActionGroupId_.WriteTo(_1, _repeated_TriggerSceneActionGroupId_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Icon);
		}
		if (LoopEffect.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(LoopEffect);
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DisplayInfoStrKey);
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
	public void MergeFrom(ConfigDataExtraHpBarTriggerItem _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.HpPercent != 0)
		{
			HpPercent = _1.HpPercent;
		}
		if (TriggerSceneActionGroupId_ == CommonFields.DefaultInts)
		{
			TriggerSceneActionGroupId_ = CommonFields.TempInts;
			TriggerSceneActionGroupId_.Add(_1.TriggerSceneActionGroupId_);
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
			TriggerSceneActionGroupId_.Add(_1.TriggerSceneActionGroupId_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.LoopEffect.Length != 0)
		{
			LoopEffect = _1.LoopEffect;
		}
		if (_1.DisplayInfoStrKey.Length != 0)
		{
			DisplayInfoStrKey = _1.DisplayInfoStrKey;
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
				HpPercent = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (TriggerSceneActionGroupId_ == CommonFields.DefaultInts)
				{
					TriggerSceneActionGroupId_ = CommonFields.TempInts;
					TriggerSceneActionGroupId_.AddEntriesFrom(_1, _repeated_TriggerSceneActionGroupId_codec);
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
					TriggerSceneActionGroupId_.AddEntriesFrom(_1, _repeated_TriggerSceneActionGroupId_codec);
				}
				break;
			case 42u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 50u:
				LoopEffect = string.Intern(_1.ReadString());
				break;
			case 58u:
				DisplayInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
