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

	public string ShowText => ConfigDataUtils._0024Shb(ShowTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTypeInfo(ConfigDataTianDiJourneyMilestoneTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IntParams_ = p1.IntParams_.Clone();
		UIHide_ = p1.UIHide_;
		UILocation_ = p1.UILocation_;
		FilterType_ = p1.FilterType_;
		ShowTextStrKey_ = p1.ShowTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneTypeInfo Clone()
	{
		return new ConfigDataTianDiJourneyMilestoneTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiJourneyMilestoneTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiJourneyMilestoneTypeInfo p1)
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
		if (!IntParams_.Equals(p1.IntParams_))
		{
			return false;
		}
		if (UIHide != p1.UIHide)
		{
			return false;
		}
		if (UILocation != p1.UILocation)
		{
			return false;
		}
		if (FilterType != p1.FilterType)
		{
			return false;
		}
		if (ShowTextStrKey != p1.ShowTextStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		IntParams_.WriteTo(p1, _repeated_IntParams_codec);
		if (UIHide != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UIHide);
		}
		if (UILocation != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UILocation);
		}
		if (FilterType != BadgeType.BadgeType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)FilterType);
		}
		if (ShowTextStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ShowTextStrKey);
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
	public void MergeFrom(ConfigDataTianDiJourneyMilestoneTypeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (IntParams_ == CommonFields.DefaultInts)
		{
			IntParams_ = CommonFields.TempInts;
			IntParams_.Add(p1.IntParams_);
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
			IntParams_.Add(p1.IntParams_);
		}
		if (p1.UIHide != 0)
		{
			UIHide = p1.UIHide;
		}
		if (p1.UILocation != 0)
		{
			UILocation = p1.UILocation;
		}
		if (p1.FilterType != BadgeType.BadgeType_None)
		{
			FilterType = p1.FilterType;
		}
		if (p1.ShowTextStrKey.Length != 0)
		{
			ShowTextStrKey = p1.ShowTextStrKey;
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
			case 26u:
				if (IntParams_ == CommonFields.DefaultInts)
				{
					IntParams_ = CommonFields.TempInts;
					IntParams_.AddEntriesFrom(p1, _repeated_IntParams_codec);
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
					IntParams_.AddEntriesFrom(p1, _repeated_IntParams_codec);
				}
				break;
			case 32u:
				UIHide = p1.ReadInt32();
				break;
			case 40u:
				UILocation = p1.ReadInt32();
				break;
			case 48u:
				FilterType_ = (BadgeType)p1.ReadEnum();
				break;
			case 58u:
				ShowTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
