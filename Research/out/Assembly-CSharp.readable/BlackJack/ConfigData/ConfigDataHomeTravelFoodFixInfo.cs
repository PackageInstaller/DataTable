using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelFoodFixInfo : IMessage<ConfigDataHomeTravelFoodFixInfo>, IMessage, IEquatable<ConfigDataHomeTravelFoodFixInfo>, IDeepCloneable<ConfigDataHomeTravelFoodFixInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelFoodFixInfo> _parser = new MessageParser<ConfigDataHomeTravelFoodFixInfo>(() => new ConfigDataHomeTravelFoodFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TimeFieldNumber = 3;

	private int Time_;

	public const int CharacterExpFieldNumber = 4;

	private int CharacterExp_;

	public const int CityProductFieldNumber = 5;

	private int CityProduct_;

	public const int IsAutoFoodFieldNumber = 6;

	private bool IsAutoFood_;

	public const int DescLocFieldNumber = 7;

	private string DescLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelFoodFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelFoodFixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityProduct
	{
		get
		{
			return CityProduct_;
		}
		set
		{
			CityProduct_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAutoFood
	{
		get
		{
			return IsAutoFood_;
		}
		set
		{
			IsAutoFood_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescLoc
	{
		get
		{
			return DescLoc_;
		}
		set
		{
			DescLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodFixInfo(ConfigDataHomeTravelFoodFixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Time_ = p1.Time_;
		CharacterExp_ = p1.CharacterExp_;
		CityProduct_ = p1.CityProduct_;
		IsAutoFood_ = p1.IsAutoFood_;
		DescLoc_ = p1.DescLoc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodFixInfo Clone()
	{
		return new ConfigDataHomeTravelFoodFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelFoodFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelFoodFixInfo p1)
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
		if (Time != p1.Time)
		{
			return false;
		}
		if (CharacterExp != p1.CharacterExp)
		{
			return false;
		}
		if (CityProduct != p1.CityProduct)
		{
			return false;
		}
		if (IsAutoFood != p1.IsAutoFood)
		{
			return false;
		}
		if (DescLoc != p1.DescLoc)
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
		if (Time != 0)
		{
			num ^= Time.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (CityProduct != 0)
		{
			num ^= CityProduct.GetHashCode();
		}
		if (IsAutoFood)
		{
			num ^= IsAutoFood.GetHashCode();
		}
		if (DescLoc.Length != 0)
		{
			num ^= DescLoc.GetHashCode();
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
		if (Time != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Time);
		}
		if (CharacterExp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharacterExp);
		}
		if (CityProduct != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CityProduct);
		}
		if (IsAutoFood)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsAutoFood);
		}
		if (DescLoc.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DescLoc);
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
		if (Time != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Time);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (CityProduct != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityProduct);
		}
		if (IsAutoFood)
		{
			num += 2;
		}
		if (DescLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelFoodFixInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Time != 0)
			{
				Time = p1.Time;
			}
			if (p1.CharacterExp != 0)
			{
				CharacterExp = p1.CharacterExp;
			}
			if (p1.CityProduct != 0)
			{
				CityProduct = p1.CityProduct;
			}
			if (p1.IsAutoFood)
			{
				IsAutoFood = p1.IsAutoFood;
			}
			if (p1.DescLoc.Length != 0)
			{
				DescLoc = p1.DescLoc;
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
				Time = p1.ReadInt32();
				break;
			case 32u:
				CharacterExp = p1.ReadInt32();
				break;
			case 40u:
				CityProduct = p1.ReadInt32();
				break;
			case 48u:
				IsAutoFood = p1.ReadBool();
				break;
			case 58u:
				DescLoc = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
