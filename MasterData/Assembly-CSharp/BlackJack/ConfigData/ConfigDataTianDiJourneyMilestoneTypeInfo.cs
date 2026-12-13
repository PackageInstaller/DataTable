using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiJourneyMilestoneTypeInfo : IMessage<ConfigDataTianDiJourneyMilestoneTypeInfo>, IMessage, IEquatable<ConfigDataTianDiJourneyMilestoneTypeInfo>, IDeepCloneable<ConfigDataTianDiJourneyMilestoneTypeInfo>
{
	private static readonly MessageParser<ConfigDataTianDiJourneyMilestoneTypeInfo> _parser = new MessageParser<ConfigDataTianDiJourneyMilestoneTypeInfo>(() => new ConfigDataTianDiJourneyMilestoneTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IntParamsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_IntParams_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> IntParams_ = CommonFields.DefaultInts;

	public const int UIHideFieldNumber = 4;

	private int UIHide_;

	public const int UILocationFieldNumber = 5;

	private int UILocation_;

	public const int FilterTypeFieldNumber = 6;

	private BadgeType FilterType_;

	public const int ShowTextStrKeyFieldNumber = 7;

	private string ShowTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiJourneyMilestoneTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiJourneyMilestoneTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> IntParams => IntParams_;

	[DebuggerNonUserCode]
	public int UIHide
	{
		get
		{
			return UIHide_;
		}
		set
		{
			UIHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UILocation
	{
		get
		{
			return UILocation_;
		}
		set
		{
			UILocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BadgeType FilterType
	{
		get
		{
			return FilterType_;
		}
		set
		{
			FilterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ShowTextStrKey
	{
		get
		{
			return ShowTextStrKey_;
		}
		set
		{
			ShowTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ShowText => ConfigDataUtils._0024MGb(ShowTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTypeInfo(ConfigDataTianDiJourneyMilestoneTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IntParams_ = _1.IntParams_.Clone();
		UIHide_ = _1.UIHide_;
		UILocation_ = _1.UILocation_;
		FilterType_ = _1.FilterType_;
		ShowTextStrKey_ = _1.ShowTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTypeInfo Clone()
	{
		return new ConfigDataTianDiJourneyMilestoneTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiJourneyMilestoneTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiJourneyMilestoneTypeInfo _1)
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
		if (!IntParams_.Equals(_1.IntParams_))
		{
			return false;
		}
		if (UIHide != _1.UIHide)
		{
			return false;
		}
		if (UILocation != _1.UILocation)
		{
			return false;
		}
		if (FilterType != _1.FilterType)
		{
			return false;
		}
		if (ShowTextStrKey != _1.ShowTextStrKey)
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
		num ^= IntParams_.GetHashCode();
		if (UIHide != 0)
		{
			num ^= UIHide.GetHashCode();
		}
		if (UILocation != 0)
		{
			num ^= UILocation.GetHashCode();
		}
		if (FilterType != BadgeType.BadgeType_None)
		{
			num ^= FilterType.GetHashCode();
		}
		if (ShowTextStrKey.Length != 0)
		{
			num ^= ShowTextStrKey.GetHashCode();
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
		IntParams_.WriteTo(_1, _repeated_IntParams_codec);
		if (UIHide != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UIHide);
		}
		if (UILocation != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UILocation);
		}
		if (FilterType != BadgeType.BadgeType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)FilterType);
		}
		if (ShowTextStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ShowTextStrKey);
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
		num += IntParams_.CalculateSize(_repeated_IntParams_codec);
		if (UIHide != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UIHide);
		}
		if (UILocation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UILocation);
		}
		if (FilterType != BadgeType.BadgeType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FilterType);
		}
		if (ShowTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiJourneyMilestoneTypeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (IntParams_ == CommonFields.DefaultInts)
		{
			IntParams_ = CommonFields.TempInts;
			IntParams_.Add(_1.IntParams_);
			if (IntParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				IntParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			IntParams_.Add(_1.IntParams_);
		}
		if (_1.UIHide != 0)
		{
			UIHide = _1.UIHide;
		}
		if (_1.UILocation != 0)
		{
			UILocation = _1.UILocation;
		}
		if (_1.FilterType != BadgeType.BadgeType_None)
		{
			FilterType = _1.FilterType;
		}
		if (_1.ShowTextStrKey.Length != 0)
		{
			ShowTextStrKey = _1.ShowTextStrKey;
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
			case 26u:
				if (IntParams_ == CommonFields.DefaultInts)
				{
					IntParams_ = CommonFields.TempInts;
					IntParams_.AddEntriesFrom(_1, _repeated_IntParams_codec);
					if (IntParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						IntParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					IntParams_.AddEntriesFrom(_1, _repeated_IntParams_codec);
				}
				break;
			case 32u:
				UIHide = _1.ReadInt32();
				break;
			case 40u:
				UILocation = _1.ReadInt32();
				break;
			case 48u:
				FilterType_ = (BadgeType)_1.ReadEnum();
				break;
			case 58u:
				ShowTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
