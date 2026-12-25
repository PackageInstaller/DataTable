using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAppointDropInfo : IMessage<ConfigDataAppointDropInfo>, IMessage, IEquatable<ConfigDataAppointDropInfo>, IDeepCloneable<ConfigDataAppointDropInfo>
{
	private static readonly MessageParser<ConfigDataAppointDropInfo> _parser = new MessageParser<ConfigDataAppointDropInfo>(() => new ConfigDataAppointDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PropertyTypeFieldNumber = 3;

	private AppointActorPropertyType PropertyType_;

	public const int DropInfoListFieldNumber = 4;

	private static readonly FieldCodec<AppointDropPair> _repeated_DropInfoList_codec = FieldCodec.ForMessage(34u, AppointDropPair.Parser);

	private RepeatedField<AppointDropPair> DropInfoList_ = CommonFields.DefaultAppointDropPairs;

	public const int NoviceSpeedRewardInfoListFieldNumber = 5;

	private static readonly FieldCodec<AppointDropPair> _repeated_NoviceSpeedRewardInfoList_codec = FieldCodec.ForMessage(42u, AppointDropPair.Parser);

	private RepeatedField<AppointDropPair> NoviceSpeedRewardInfoList_ = CommonFields.DefaultAppointDropPairs;

	public const int DropIdShowFieldNumber = 6;

	private int DropIdShow_;

	public const int DescriptionStrKeyFieldNumber = 7;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAppointDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAppointDropInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public AppointActorPropertyType PropertyType
	{
		get
		{
			return PropertyType_;
		}
		set
		{
			PropertyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<AppointDropPair> DropInfoList => DropInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<AppointDropPair> NoviceSpeedRewardInfoList => NoviceSpeedRewardInfoList_;

	[DebuggerNonUserCode]
	public int DropIdShow
	{
		get
		{
			return DropIdShow_;
		}
		set
		{
			DropIdShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAppointDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointDropInfo(ConfigDataAppointDropInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PropertyType_ = p1.PropertyType_;
		DropInfoList_ = p1.DropInfoList_.Clone();
		NoviceSpeedRewardInfoList_ = p1.NoviceSpeedRewardInfoList_.Clone();
		DropIdShow_ = p1.DropIdShow_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointDropInfo Clone()
	{
		return new ConfigDataAppointDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAppointDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAppointDropInfo p1)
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
		if (PropertyType != p1.PropertyType)
		{
			return false;
		}
		if (!DropInfoList_.Equals(p1.DropInfoList_))
		{
			return false;
		}
		if (!NoviceSpeedRewardInfoList_.Equals(p1.NoviceSpeedRewardInfoList_))
		{
			return false;
		}
		if (DropIdShow != p1.DropIdShow)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			num ^= PropertyType.GetHashCode();
		}
		num ^= DropInfoList_.GetHashCode();
		num ^= NoviceSpeedRewardInfoList_.GetHashCode();
		if (DropIdShow != 0)
		{
			num ^= DropIdShow.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)PropertyType);
		}
		DropInfoList_.WriteTo(p1, _repeated_DropInfoList_codec);
		NoviceSpeedRewardInfoList_.WriteTo(p1, _repeated_NoviceSpeedRewardInfoList_codec);
		if (DropIdShow != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DropIdShow);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DescriptionStrKey);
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
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertyType);
		}
		num += DropInfoList_.CalculateSize(_repeated_DropInfoList_codec);
		num += NoviceSpeedRewardInfoList_.CalculateSize(_repeated_NoviceSpeedRewardInfoList_codec);
		if (DropIdShow != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropIdShow);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAppointDropInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			PropertyType = p1.PropertyType;
		}
		if (DropInfoList_ == CommonFields.DefaultAppointDropPairs)
		{
			DropInfoList_ = CommonFields.TempAppointDropPairs;
			DropInfoList_.Add(p1.DropInfoList_);
			if (DropInfoList_.Count != 0)
			{
				CommonFields.TempAppointDropPairs = new RepeatedField<AppointDropPair>();
			}
			else
			{
				DropInfoList_ = CommonFields.DefaultAppointDropPairs;
			}
		}
		else
		{
			DropInfoList_.Add(p1.DropInfoList_);
		}
		if (NoviceSpeedRewardInfoList_ == CommonFields.DefaultAppointDropPairs)
		{
			NoviceSpeedRewardInfoList_ = CommonFields.TempAppointDropPairs;
			NoviceSpeedRewardInfoList_.Add(p1.NoviceSpeedRewardInfoList_);
			if (NoviceSpeedRewardInfoList_.Count != 0)
			{
				CommonFields.TempAppointDropPairs = new RepeatedField<AppointDropPair>();
			}
			else
			{
				NoviceSpeedRewardInfoList_ = CommonFields.DefaultAppointDropPairs;
			}
		}
		else
		{
			NoviceSpeedRewardInfoList_.Add(p1.NoviceSpeedRewardInfoList_);
		}
		if (p1.DropIdShow != 0)
		{
			DropIdShow = p1.DropIdShow;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				PropertyType_ = (AppointActorPropertyType)p1.ReadEnum();
				break;
			case 34u:
				if (DropInfoList_ == CommonFields.DefaultAppointDropPairs)
				{
					DropInfoList_ = CommonFields.TempAppointDropPairs;
					DropInfoList_.AddEntriesFrom(p1, _repeated_DropInfoList_codec);
					if (DropInfoList_.Count != 0)
					{
						CommonFields.TempAppointDropPairs = new RepeatedField<AppointDropPair>();
					}
					else
					{
						DropInfoList_ = CommonFields.DefaultAppointDropPairs;
					}
				}
				else
				{
					DropInfoList_.AddEntriesFrom(p1, _repeated_DropInfoList_codec);
				}
				break;
			case 42u:
				if (NoviceSpeedRewardInfoList_ == CommonFields.DefaultAppointDropPairs)
				{
					NoviceSpeedRewardInfoList_ = CommonFields.TempAppointDropPairs;
					NoviceSpeedRewardInfoList_.AddEntriesFrom(p1, _repeated_NoviceSpeedRewardInfoList_codec);
					if (NoviceSpeedRewardInfoList_.Count != 0)
					{
						CommonFields.TempAppointDropPairs = new RepeatedField<AppointDropPair>();
					}
					else
					{
						NoviceSpeedRewardInfoList_ = CommonFields.DefaultAppointDropPairs;
					}
				}
				else
				{
					NoviceSpeedRewardInfoList_.AddEntriesFrom(p1, _repeated_NoviceSpeedRewardInfoList_codec);
				}
				break;
			case 48u:
				DropIdShow = p1.ReadInt32();
				break;
			case 58u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
