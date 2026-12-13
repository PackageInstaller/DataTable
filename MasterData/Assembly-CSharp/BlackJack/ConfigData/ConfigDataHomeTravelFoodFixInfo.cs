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

	public string Desc => ConfigDataUtils._0024MGb(DescLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodFixInfo(ConfigDataHomeTravelFoodFixInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Time_ = _1.Time_;
		CharacterExp_ = _1.CharacterExp_;
		CityProduct_ = _1.CityProduct_;
		IsAutoFood_ = _1.IsAutoFood_;
		DescLoc_ = _1.DescLoc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodFixInfo Clone()
	{
		return new ConfigDataHomeTravelFoodFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelFoodFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelFoodFixInfo _1)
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
		if (Time != _1.Time)
		{
			return false;
		}
		if (CharacterExp != _1.CharacterExp)
		{
			return false;
		}
		if (CityProduct != _1.CityProduct)
		{
			return false;
		}
		if (IsAutoFood != _1.IsAutoFood)
		{
			return false;
		}
		if (DescLoc != _1.DescLoc)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Time != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Time);
		}
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharacterExp);
		}
		if (CityProduct != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CityProduct);
		}
		if (IsAutoFood)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsAutoFood);
		}
		if (DescLoc.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescLoc);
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
	public void MergeFrom(ConfigDataHomeTravelFoodFixInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Time != 0)
			{
				Time = _1.Time;
			}
			if (_1.CharacterExp != 0)
			{
				CharacterExp = _1.CharacterExp;
			}
			if (_1.CityProduct != 0)
			{
				CityProduct = _1.CityProduct;
			}
			if (_1.IsAutoFood)
			{
				IsAutoFood = _1.IsAutoFood;
			}
			if (_1.DescLoc.Length != 0)
			{
				DescLoc = _1.DescLoc;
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
				Time = _1.ReadInt32();
				break;
			case 32u:
				CharacterExp = _1.ReadInt32();
				break;
			case 40u:
				CityProduct = _1.ReadInt32();
				break;
			case 48u:
				IsAutoFood = _1.ReadBool();
				break;
			case 58u:
				DescLoc = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
