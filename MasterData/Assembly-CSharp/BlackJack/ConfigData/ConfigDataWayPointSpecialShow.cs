using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWayPointSpecialShow : IMessage<ConfigDataWayPointSpecialShow>, IMessage, IEquatable<ConfigDataWayPointSpecialShow>, IDeepCloneable<ConfigDataWayPointSpecialShow>
{
	private static readonly MessageParser<ConfigDataWayPointSpecialShow> _parser = new MessageParser<ConfigDataWayPointSpecialShow>(() => new ConfigDataWayPointSpecialShow());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CityEffectIdFieldNumber = 3;

	private int CityEffectId_;

	public const int CityEffectSmallHeightFieldNumber = 4;

	private int CityEffectSmallHeight_;

	public const int CityEffectBigHeightFieldNumber = 5;

	private int CityEffectBigHeight_;

	public const int SmallStateNameFieldNumber = 6;

	private string SmallStateName_ = "";

	public const int BigCityNameFieldNumber = 7;

	private string BigCityName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWayPointSpecialShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWayPointSpecialShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CityEffectId
	{
		get
		{
			return CityEffectId_;
		}
		set
		{
			CityEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityEffectSmallHeight
	{
		get
		{
			return CityEffectSmallHeight_;
		}
		set
		{
			CityEffectSmallHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityEffectBigHeight
	{
		get
		{
			return CityEffectBigHeight_;
		}
		set
		{
			CityEffectBigHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SmallStateName
	{
		get
		{
			return SmallStateName_;
		}
		set
		{
			SmallStateName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BigCityName
	{
		get
		{
			return BigCityName_;
		}
		set
		{
			BigCityName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointSpecialShow()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointSpecialShow(ConfigDataWayPointSpecialShow _1)
		: this()
	{
		ID_ = _1.ID_;
		CityEffectId_ = _1.CityEffectId_;
		CityEffectSmallHeight_ = _1.CityEffectSmallHeight_;
		CityEffectBigHeight_ = _1.CityEffectBigHeight_;
		SmallStateName_ = _1.SmallStateName_;
		BigCityName_ = _1.BigCityName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointSpecialShow Clone()
	{
		return new ConfigDataWayPointSpecialShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWayPointSpecialShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointSpecialShow _1)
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
		if (CityEffectId != _1.CityEffectId)
		{
			return false;
		}
		if (CityEffectSmallHeight != _1.CityEffectSmallHeight)
		{
			return false;
		}
		if (CityEffectBigHeight != _1.CityEffectBigHeight)
		{
			return false;
		}
		if (SmallStateName != _1.SmallStateName)
		{
			return false;
		}
		if (BigCityName != _1.BigCityName)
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
		if (CityEffectId != 0)
		{
			num ^= CityEffectId.GetHashCode();
		}
		if (CityEffectSmallHeight != 0)
		{
			num ^= CityEffectSmallHeight.GetHashCode();
		}
		if (CityEffectBigHeight != 0)
		{
			num ^= CityEffectBigHeight.GetHashCode();
		}
		if (SmallStateName.Length != 0)
		{
			num ^= SmallStateName.GetHashCode();
		}
		if (BigCityName.Length != 0)
		{
			num ^= BigCityName.GetHashCode();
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
		if (CityEffectId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CityEffectId);
		}
		if (CityEffectSmallHeight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CityEffectSmallHeight);
		}
		if (CityEffectBigHeight != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CityEffectBigHeight);
		}
		if (SmallStateName.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SmallStateName);
		}
		if (BigCityName.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(BigCityName);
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
		if (CityEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityEffectId);
		}
		if (CityEffectSmallHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityEffectSmallHeight);
		}
		if (CityEffectBigHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityEffectBigHeight);
		}
		if (SmallStateName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SmallStateName);
		}
		if (BigCityName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BigCityName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWayPointSpecialShow _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CityEffectId != 0)
			{
				CityEffectId = _1.CityEffectId;
			}
			if (_1.CityEffectSmallHeight != 0)
			{
				CityEffectSmallHeight = _1.CityEffectSmallHeight;
			}
			if (_1.CityEffectBigHeight != 0)
			{
				CityEffectBigHeight = _1.CityEffectBigHeight;
			}
			if (_1.SmallStateName.Length != 0)
			{
				SmallStateName = _1.SmallStateName;
			}
			if (_1.BigCityName.Length != 0)
			{
				BigCityName = _1.BigCityName;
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
				CityEffectId = _1.ReadInt32();
				break;
			case 32u:
				CityEffectSmallHeight = _1.ReadInt32();
				break;
			case 40u:
				CityEffectBigHeight = _1.ReadInt32();
				break;
			case 50u:
				SmallStateName = string.Intern(_1.ReadString());
				break;
			case 58u:
				BigCityName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
