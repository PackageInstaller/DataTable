using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoAttachEnergyInfo : IMessage<ConfigDataFaBaoAttachEnergyInfo>, IMessage, IEquatable<ConfigDataFaBaoAttachEnergyInfo>, IDeepCloneable<ConfigDataFaBaoAttachEnergyInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoAttachEnergyInfo> _parser = new MessageParser<ConfigDataFaBaoAttachEnergyInfo>(() => new ConfigDataFaBaoAttachEnergyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CarrySlotPropsFieldNumber = 3;

	private static readonly FieldCodec<CarrySlotPropInfo> _repeated_CarrySlotProps_codec = FieldCodec.ForMessage(26u, CarrySlotPropInfo.Parser);

	private RepeatedField<CarrySlotPropInfo> CarrySlotProps_ = CommonFields.DefaultCarrySlotPropInfos;

	public const int RuleIdFieldNumber = 4;

	private int RuleId_;

	public const int EffectDescStrKeyFieldNumber = 5;

	private string EffectDescStrKey_ = "";

	public ConfigDataFaBaoRuleInfo RuleInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoAttachEnergyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoAttachEnergyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CarrySlotPropInfo> CarrySlotProps => CarrySlotProps_;

	[DebuggerNonUserCode]
	public int RuleId
	{
		get
		{
			return RuleId_;
		}
		set
		{
			RuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

	public bool HaveRatioOfSlot()
	{
		return CarrySlotProps.Count > 0;
	}

	public int GetRatioOfSlotId(int p1)
	{
		p1--;
		if (p1 < 0 || p1 >= CarrySlotProps.Count)
		{
			return 0;
		}
		return CarrySlotProps.get_Item(p1).Ratio;
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyInfo(ConfigDataFaBaoAttachEnergyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CarrySlotProps_ = p1.CarrySlotProps_.Clone();
		RuleId_ = p1.RuleId_;
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyInfo Clone()
	{
		return new ConfigDataFaBaoAttachEnergyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoAttachEnergyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoAttachEnergyInfo p1)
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
		if (!CarrySlotProps_.Equals(p1.CarrySlotProps_))
		{
			return false;
		}
		if (RuleId != p1.RuleId)
		{
			return false;
		}
		if (EffectDescStrKey != p1.EffectDescStrKey)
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
		num ^= CarrySlotProps_.GetHashCode();
		if (RuleId != 0)
		{
			num ^= RuleId.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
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
		CarrySlotProps_.WriteTo(p1, _repeated_CarrySlotProps_codec);
		if (RuleId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RuleId);
		}
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(EffectDescStrKey);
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
		num += CarrySlotProps_.CalculateSize(_repeated_CarrySlotProps_codec);
		if (RuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RuleId);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoAttachEnergyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CarrySlotProps_ == CommonFields.DefaultCarrySlotPropInfos)
		{
			CarrySlotProps_ = CommonFields.TempCarrySlotPropInfos;
			CarrySlotProps_.Add(p1.CarrySlotProps_);
			if (CarrySlotProps_.Count != 0)
			{
				CommonFields.TempCarrySlotPropInfos = new RepeatedField<CarrySlotPropInfo>();
			}
			else
			{
				CarrySlotProps_ = CommonFields.DefaultCarrySlotPropInfos;
			}
		}
		else
		{
			CarrySlotProps_.Add(p1.CarrySlotProps_);
		}
		if (p1.RuleId != 0)
		{
			RuleId = p1.RuleId;
		}
		if (p1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = p1.EffectDescStrKey;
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
				if (CarrySlotProps_ == CommonFields.DefaultCarrySlotPropInfos)
				{
					CarrySlotProps_ = CommonFields.TempCarrySlotPropInfos;
					CarrySlotProps_.AddEntriesFrom(p1, _repeated_CarrySlotProps_codec);
					if (CarrySlotProps_.Count != 0)
					{
						CommonFields.TempCarrySlotPropInfos = new RepeatedField<CarrySlotPropInfo>();
					}
					else
					{
						CarrySlotProps_ = CommonFields.DefaultCarrySlotPropInfos;
					}
				}
				else
				{
					CarrySlotProps_.AddEntriesFrom(p1, _repeated_CarrySlotProps_codec);
				}
				break;
			case 32u:
				RuleId = p1.ReadInt32();
				break;
			case 42u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
