using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerForcePropertiesPointInfo : IMessage<ConfigDataInnerForcePropertiesPointInfo>, IMessage, IEquatable<ConfigDataInnerForcePropertiesPointInfo>, IDeepCloneable<ConfigDataInnerForcePropertiesPointInfo>
{
	private static readonly MessageParser<ConfigDataInnerForcePropertiesPointInfo> _parser = new MessageParser<ConfigDataInnerForcePropertiesPointInfo>(() => new ConfigDataInnerForcePropertiesPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RarityFieldNumber = 3;

	private Rarity Rarity_;

	public const int WeightFieldNumber = 4;

	private int Weight_;

	public const int PropertiesFieldNumber = 5;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(42u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int InnerForcePointFieldNumber = 6;

	private int InnerForcePoint_;

	public const int SuccessPercentageFieldNumber = 7;

	private int SuccessPercentage_;

	public const int FailAddPercentageFieldNumber = 8;

	private int FailAddPercentage_;

	public const int IconFieldNumber = 9;

	private string Icon_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerForcePropertiesPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerForcePropertiesPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public int InnerForcePoint
	{
		get
		{
			return InnerForcePoint_;
		}
		set
		{
			InnerForcePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuccessPercentage
	{
		get
		{
			return SuccessPercentage_;
		}
		set
		{
			SuccessPercentage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailAddPercentage
	{
		get
		{
			return FailAddPercentage_;
		}
		set
		{
			FailAddPercentage_ = value;
		}
	}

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
	public ConfigDataInnerForcePropertiesPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForcePropertiesPointInfo(ConfigDataInnerForcePropertiesPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rarity_ = p1.Rarity_;
		Weight_ = p1.Weight_;
		Properties_ = p1.Properties_.Clone();
		InnerForcePoint_ = p1.InnerForcePoint_;
		SuccessPercentage_ = p1.SuccessPercentage_;
		FailAddPercentage_ = p1.FailAddPercentage_;
		Icon_ = p1.Icon_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForcePropertiesPointInfo Clone()
	{
		return new ConfigDataInnerForcePropertiesPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInnerForcePropertiesPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerForcePropertiesPointInfo p1)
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
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (!Properties_.Equals(p1.Properties_))
		{
			return false;
		}
		if (InnerForcePoint != p1.InnerForcePoint)
		{
			return false;
		}
		if (SuccessPercentage != p1.SuccessPercentage)
		{
			return false;
		}
		if (FailAddPercentage != p1.FailAddPercentage)
		{
			return false;
		}
		if (Icon != p1.Icon)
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
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		num ^= Properties_.GetHashCode();
		if (InnerForcePoint != 0)
		{
			num ^= InnerForcePoint.GetHashCode();
		}
		if (SuccessPercentage != 0)
		{
			num ^= SuccessPercentage.GetHashCode();
		}
		if (FailAddPercentage != 0)
		{
			num ^= FailAddPercentage.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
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
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Rarity);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Weight);
		}
		Properties_.WriteTo(p1, _repeated_Properties_codec);
		if (InnerForcePoint != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(InnerForcePoint);
		}
		if (SuccessPercentage != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SuccessPercentage);
		}
		if (FailAddPercentage != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(FailAddPercentage);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Icon);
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
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (InnerForcePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForcePoint);
		}
		if (SuccessPercentage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessPercentage);
		}
		if (FailAddPercentage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailAddPercentage);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerForcePropertiesPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(p1.Properties_);
			if (Properties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Properties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Properties_.Add(p1.Properties_);
		}
		if (p1.InnerForcePoint != 0)
		{
			InnerForcePoint = p1.InnerForcePoint;
		}
		if (p1.SuccessPercentage != 0)
		{
			SuccessPercentage = p1.SuccessPercentage;
		}
		if (p1.FailAddPercentage != 0)
		{
			FailAddPercentage = p1.FailAddPercentage;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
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
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 32u:
				Weight = p1.ReadInt32();
				break;
			case 42u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
					if (Properties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Properties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
				}
				break;
			case 48u:
				InnerForcePoint = p1.ReadInt32();
				break;
			case 56u:
				SuccessPercentage = p1.ReadInt32();
				break;
			case 64u:
				FailAddPercentage = p1.ReadInt32();
				break;
			case 74u:
				Icon = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
