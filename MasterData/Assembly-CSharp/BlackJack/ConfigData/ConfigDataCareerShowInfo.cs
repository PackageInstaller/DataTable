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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCareerShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerShowInfo(ConfigDataCareerShowInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Career_ = _1.Career_;
		CareerImg_ = _1.CareerImg_;
		CareerSmallImg_ = _1.CareerSmallImg_;
		IsMelee_ = _1.IsMelee_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerShowInfo Clone()
	{
		return new ConfigDataCareerShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCareerShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCareerShowInfo _1)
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
		if (Career != _1.Career)
		{
			return false;
		}
		if (CareerImg != _1.CareerImg)
		{
			return false;
		}
		if (CareerSmallImg != _1.CareerSmallImg)
		{
			return false;
		}
		if (IsMelee != _1.IsMelee)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Career);
		}
		if (CareerImg.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CareerImg);
		}
		if (CareerSmallImg.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(CareerSmallImg);
		}
		if (IsMelee)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsMelee);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataCareerShowInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Career != CareerType.CareerType_Swordsman)
			{
				Career = _1.Career;
			}
			if (_1.CareerImg.Length != 0)
			{
				CareerImg = _1.CareerImg;
			}
			if (_1.CareerSmallImg.Length != 0)
			{
				CareerSmallImg = _1.CareerSmallImg;
			}
			if (_1.IsMelee)
			{
				IsMelee = _1.IsMelee;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Career_ = (CareerType)_1.ReadEnum();
				break;
			case 34u:
				CareerImg = string.Intern(_1.ReadString());
				break;
			case 42u:
				CareerSmallImg = string.Intern(_1.ReadString());
				break;
			case 48u:
				IsMelee = _1.ReadBool();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
