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

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAppointDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointDropInfo(ConfigDataAppointDropInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PropertyType_ = _1.PropertyType_;
		DropInfoList_ = _1.DropInfoList_.Clone();
		NoviceSpeedRewardInfoList_ = _1.NoviceSpeedRewardInfoList_.Clone();
		DropIdShow_ = _1.DropIdShow_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointDropInfo Clone()
	{
		return new ConfigDataAppointDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAppointDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAppointDropInfo _1)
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
		if (PropertyType != _1.PropertyType)
		{
			return false;
		}
		if (!DropInfoList_.Equals(_1.DropInfoList_))
		{
			return false;
		}
		if (!NoviceSpeedRewardInfoList_.Equals(_1.NoviceSpeedRewardInfoList_))
		{
			return false;
		}
		if (DropIdShow != _1.DropIdShow)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)PropertyType);
		}
		DropInfoList_.WriteTo(_1, _repeated_DropInfoList_codec);
		NoviceSpeedRewardInfoList_.WriteTo(_1, _repeated_NoviceSpeedRewardInfoList_codec);
		if (DropIdShow != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DropIdShow);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataAppointDropInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PropertyType != AppointActorPropertyType.AppointActorPropertyType_Unknow)
		{
			PropertyType = _1.PropertyType;
		}
		if (DropInfoList_ == CommonFields.DefaultAppointDropPairs)
		{
			DropInfoList_ = CommonFields.TempAppointDropPairs;
			DropInfoList_.Add(_1.DropInfoList_);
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
			DropInfoList_.Add(_1.DropInfoList_);
		}
		if (NoviceSpeedRewardInfoList_ == CommonFields.DefaultAppointDropPairs)
		{
			NoviceSpeedRewardInfoList_ = CommonFields.TempAppointDropPairs;
			NoviceSpeedRewardInfoList_.Add(_1.NoviceSpeedRewardInfoList_);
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
			NoviceSpeedRewardInfoList_.Add(_1.NoviceSpeedRewardInfoList_);
		}
		if (_1.DropIdShow != 0)
		{
			DropIdShow = _1.DropIdShow;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				PropertyType_ = (AppointActorPropertyType)_1.ReadEnum();
				break;
			case 34u:
				if (DropInfoList_ == CommonFields.DefaultAppointDropPairs)
				{
					DropInfoList_ = CommonFields.TempAppointDropPairs;
					DropInfoList_.AddEntriesFrom(_1, _repeated_DropInfoList_codec);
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
					DropInfoList_.AddEntriesFrom(_1, _repeated_DropInfoList_codec);
				}
				break;
			case 42u:
				if (NoviceSpeedRewardInfoList_ == CommonFields.DefaultAppointDropPairs)
				{
					NoviceSpeedRewardInfoList_ = CommonFields.TempAppointDropPairs;
					NoviceSpeedRewardInfoList_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewardInfoList_codec);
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
					NoviceSpeedRewardInfoList_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewardInfoList_codec);
				}
				break;
			case 48u:
				DropIdShow = _1.ReadInt32();
				break;
			case 58u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
