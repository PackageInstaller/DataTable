using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCareerShowInfo : IMessage<ConfigDataCareerShowInfo>, IMessage, IEquatable<ConfigDataCareerShowInfo>, IDeepCloneable<ConfigDataCareerShowInfo>
{
	private static readonly MessageParser<ConfigDataCareerShowInfo> _parser = new MessageParser<ConfigDataCareerShowInfo>(() => new ConfigDataCareerShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CareerFieldNumber = 3;

	private CareerType Career_;

	public const int CareerImgFieldNumber = 4;

	private string CareerImg_ = "";

	public const int CareerSmallImgFieldNumber = 5;

	private string CareerSmallImg_ = "";

	public const int IsMeleeFieldNumber = 6;

	private bool IsMelee_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCareerShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCareerShowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CareerType Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CareerImg
	{
		get
		{
			return CareerImg_;
		}
		set
		{
			CareerImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CareerSmallImg
	{
		get
		{
			return CareerSmallImg_;
		}
		set
		{
			CareerSmallImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsMelee
	{
		get
		{
			return IsMelee_;
		}
		set
		{
			IsMelee_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCareerShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerShowInfo(ConfigDataCareerShowInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Career_ = p1.Career_;
		CareerImg_ = p1.CareerImg_;
		CareerSmallImg_ = p1.CareerSmallImg_;
		IsMelee_ = p1.IsMelee_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerShowInfo Clone()
	{
		return new ConfigDataCareerShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCareerShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCareerShowInfo p1)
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
		if (Career != p1.Career)
		{
			return false;
		}
		if (CareerImg != p1.CareerImg)
		{
			return false;
		}
		if (CareerSmallImg != p1.CareerSmallImg)
		{
			return false;
		}
		if (IsMelee != p1.IsMelee)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (Career != CareerType.CareerType_Swordsman)
		{
			num ^= Career.GetHashCode();
		}
		if (CareerImg.Length != 0)
		{
			num ^= CareerImg.GetHashCode();
		}
		if (CareerSmallImg.Length != 0)
		{
			num ^= CareerSmallImg.GetHashCode();
		}
		if (IsMelee)
		{
			num ^= IsMelee.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Career != CareerType.CareerType_Swordsman)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Career);
		}
		if (CareerImg.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(CareerImg);
		}
		if (CareerSmallImg.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(CareerSmallImg);
		}
		if (IsMelee)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsMelee);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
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
		if (Career != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Career);
		}
		if (CareerImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CareerImg);
		}
		if (CareerSmallImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CareerSmallImg);
		}
		if (IsMelee)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCareerShowInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Career != CareerType.CareerType_Swordsman)
			{
				Career = p1.Career;
			}
			if (p1.CareerImg.Length != 0)
			{
				CareerImg = p1.CareerImg;
			}
			if (p1.CareerSmallImg.Length != 0)
			{
				CareerSmallImg = p1.CareerSmallImg;
			}
			if (p1.IsMelee)
			{
				IsMelee = p1.IsMelee;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Career_ = (CareerType)p1.ReadEnum();
				break;
			case 34u:
				CareerImg = string.Intern(p1.ReadString());
				break;
			case 42u:
				CareerSmallImg = string.Intern(p1.ReadString());
				break;
			case 48u:
				IsMelee = p1.ReadBool();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
