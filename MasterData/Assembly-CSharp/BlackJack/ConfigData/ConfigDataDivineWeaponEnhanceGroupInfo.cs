using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDivineWeaponEnhanceGroupInfo : IMessage<ConfigDataDivineWeaponEnhanceGroupInfo>, IMessage, IEquatable<ConfigDataDivineWeaponEnhanceGroupInfo>, IDeepCloneable<ConfigDataDivineWeaponEnhanceGroupInfo>
{
	private static readonly MessageParser<ConfigDataDivineWeaponEnhanceGroupInfo> _parser = new MessageParser<ConfigDataDivineWeaponEnhanceGroupInfo>(() => new ConfigDataDivineWeaponEnhanceGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupTypeFieldNumber = 3;

	private DivineWeaponEnhanceGroupType GroupType_;

	public const int EnhanceUnitsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_EnhanceUnits_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> EnhanceUnits_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDivineWeaponEnhanceGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDivineWeaponEnhanceGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DivineWeaponEnhanceGroupType GroupType
	{
		get
		{
			return GroupType_;
		}
		set
		{
			GroupType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EnhanceUnits => EnhanceUnits_;

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceGroupInfo(ConfigDataDivineWeaponEnhanceGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupType_ = _1.GroupType_;
		EnhanceUnits_ = _1.EnhanceUnits_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceGroupInfo Clone()
	{
		return new ConfigDataDivineWeaponEnhanceGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDivineWeaponEnhanceGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponEnhanceGroupInfo _1)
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
		if (GroupType != _1.GroupType)
		{
			return false;
		}
		if (!EnhanceUnits_.Equals(_1.EnhanceUnits_))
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
		if (GroupType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			num ^= GroupType.GetHashCode();
		}
		num ^= EnhanceUnits_.GetHashCode();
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
		if (GroupType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)GroupType);
		}
		EnhanceUnits_.WriteTo(_1, _repeated_EnhanceUnits_codec);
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
		if (GroupType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GroupType);
		}
		num += EnhanceUnits_.CalculateSize(_repeated_EnhanceUnits_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDivineWeaponEnhanceGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			GroupType = _1.GroupType;
		}
		if (EnhanceUnits_ == CommonFields.DefaultInts)
		{
			EnhanceUnits_ = CommonFields.TempInts;
			EnhanceUnits_.Add(_1.EnhanceUnits_);
			if (EnhanceUnits_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnhanceUnits_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnhanceUnits_.Add(_1.EnhanceUnits_);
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
				GroupType_ = (DivineWeaponEnhanceGroupType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (EnhanceUnits_ == CommonFields.DefaultInts)
				{
					EnhanceUnits_ = CommonFields.TempInts;
					EnhanceUnits_.AddEntriesFrom(_1, _repeated_EnhanceUnits_codec);
					if (EnhanceUnits_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnhanceUnits_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnhanceUnits_.AddEntriesFrom(_1, _repeated_EnhanceUnits_codec);
				}
				break;
			}
		}
	}
}
