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

	public string EffectDesc => ConfigDataUtils._0024kGb(EffectDescStrKey);

	public bool HaveRatioOfSlot()
	{
		return CarrySlotProps.Count > 0;
	}

	public int GetRatioOfSlotId(int _1)
	{
		_1--;
		if (_1 < 0 || _1 >= CarrySlotProps.Count)
		{
			return 0;
		}
		return CarrySlotProps.get_Item(_1).Ratio;
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyInfo(ConfigDataFaBaoAttachEnergyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CarrySlotProps_ = _1.CarrySlotProps_.Clone();
		RuleId_ = _1.RuleId_;
		EffectDescStrKey_ = _1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyInfo Clone()
	{
		return new ConfigDataFaBaoAttachEnergyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoAttachEnergyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoAttachEnergyInfo _1)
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
		if (!CarrySlotProps_.Equals(_1.CarrySlotProps_))
		{
			return false;
		}
		if (RuleId != _1.RuleId)
		{
			return false;
		}
		if (EffectDescStrKey != _1.EffectDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CarrySlotProps_.WriteTo(_1, _repeated_CarrySlotProps_codec);
		if (RuleId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RuleId);
		}
		if (EffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(EffectDescStrKey);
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
	public void MergeFrom(ConfigDataFaBaoAttachEnergyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CarrySlotProps_ == CommonFields.DefaultCarrySlotPropInfos)
		{
			CarrySlotProps_ = CommonFields.TempCarrySlotPropInfos;
			CarrySlotProps_.Add(_1.CarrySlotProps_);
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
			CarrySlotProps_.Add(_1.CarrySlotProps_);
		}
		if (_1.RuleId != 0)
		{
			RuleId = _1.RuleId;
		}
		if (_1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = _1.EffectDescStrKey;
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
				if (CarrySlotProps_ == CommonFields.DefaultCarrySlotPropInfos)
				{
					CarrySlotProps_ = CommonFields.TempCarrySlotPropInfos;
					CarrySlotProps_.AddEntriesFrom(_1, _repeated_CarrySlotProps_codec);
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
					CarrySlotProps_.AddEntriesFrom(_1, _repeated_CarrySlotProps_codec);
				}
				break;
			case 32u:
				RuleId = _1.ReadInt32();
				break;
			case 42u:
				EffectDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
