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
	public ConfigDataDivineWeaponEnhanceGroupInfo(ConfigDataDivineWeaponEnhanceGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupType_ = p1.GroupType_;
		EnhanceUnits_ = p1.EnhanceUnits_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceGroupInfo Clone()
	{
		return new ConfigDataDivineWeaponEnhanceGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDivineWeaponEnhanceGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponEnhanceGroupInfo p1)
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
		if (GroupType != p1.GroupType)
		{
			return false;
		}
		if (!EnhanceUnits_.Equals(p1.EnhanceUnits_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (GroupType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GroupType);
		}
		EnhanceUnits_.WriteTo(p1, _repeated_EnhanceUnits_codec);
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
	public void MergeFrom(ConfigDataDivineWeaponEnhanceGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			GroupType = p1.GroupType;
		}
		if (EnhanceUnits_ == CommonFields.DefaultInts)
		{
			EnhanceUnits_ = CommonFields.TempInts;
			EnhanceUnits_.Add(p1.EnhanceUnits_);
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
			EnhanceUnits_.Add(p1.EnhanceUnits_);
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
				GroupType_ = (DivineWeaponEnhanceGroupType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (EnhanceUnits_ == CommonFields.DefaultInts)
				{
					EnhanceUnits_ = CommonFields.TempInts;
					EnhanceUnits_.AddEntriesFrom(p1, _repeated_EnhanceUnits_codec);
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
					EnhanceUnits_.AddEntriesFrom(p1, _repeated_EnhanceUnits_codec);
				}
				break;
			}
		}
	}
}
