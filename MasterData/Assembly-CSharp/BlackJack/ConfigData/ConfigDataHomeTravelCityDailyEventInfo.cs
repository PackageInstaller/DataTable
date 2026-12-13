using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelCityDailyEventInfo : IMessage<ConfigDataHomeTravelCityDailyEventInfo>, IMessage, IEquatable<ConfigDataHomeTravelCityDailyEventInfo>, IDeepCloneable<ConfigDataHomeTravelCityDailyEventInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelCityDailyEventInfo> _parser = new MessageParser<ConfigDataHomeTravelCityDailyEventInfo>(() => new ConfigDataHomeTravelCityDailyEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CityIdFieldNumber = 3;

	private int CityId_;

	public const int WeekFieldNumber = 4;

	private int Week_;

	public const int DailyEventFieldNumber = 5;

	private HomeTravelEventType DailyEvent_;

	public const int NameLocFieldNumber = 6;

	private string NameLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelCityDailyEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelCityDailyEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Week
	{
		get
		{
			return Week_;
		}
		set
		{
			Week_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeTravelEventType DailyEvent
	{
		get
		{
			return DailyEvent_;
		}
		set
		{
			DailyEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameLoc
	{
		get
		{
			return NameLoc_;
		}
		set
		{
			NameLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityDailyEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityDailyEventInfo(ConfigDataHomeTravelCityDailyEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CityId_ = _1.CityId_;
		Week_ = _1.Week_;
		DailyEvent_ = _1.DailyEvent_;
		NameLoc_ = _1.NameLoc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityDailyEventInfo Clone()
	{
		return new ConfigDataHomeTravelCityDailyEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelCityDailyEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCityDailyEventInfo _1)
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
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (Week != _1.Week)
		{
			return false;
		}
		if (DailyEvent != _1.DailyEvent)
		{
			return false;
		}
		if (NameLoc != _1.NameLoc)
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
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (Week != 0)
		{
			num ^= Week.GetHashCode();
		}
		if (DailyEvent != HomeTravelEventType.HomeTravelEventType_None)
		{
			num ^= DailyEvent.GetHashCode();
		}
		if (NameLoc.Length != 0)
		{
			num ^= NameLoc.GetHashCode();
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
		if (CityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CityId);
		}
		if (Week != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Week);
		}
		if (DailyEvent != HomeTravelEventType.HomeTravelEventType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)DailyEvent);
		}
		if (NameLoc.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameLoc);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (Week != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Week);
		}
		if (DailyEvent != HomeTravelEventType.HomeTravelEventType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DailyEvent);
		}
		if (NameLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelCityDailyEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CityId != 0)
			{
				CityId = _1.CityId;
			}
			if (_1.Week != 0)
			{
				Week = _1.Week;
			}
			if (_1.DailyEvent != HomeTravelEventType.HomeTravelEventType_None)
			{
				DailyEvent = _1.DailyEvent;
			}
			if (_1.NameLoc.Length != 0)
			{
				NameLoc = _1.NameLoc;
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
				CityId = _1.ReadInt32();
				break;
			case 32u:
				Week = _1.ReadInt32();
				break;
			case 40u:
				DailyEvent_ = (HomeTravelEventType)_1.ReadEnum();
				break;
			case 50u:
				NameLoc = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
