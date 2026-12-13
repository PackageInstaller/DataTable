using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeSeedEventInfo : IMessage<ConfigDataHomeSeedEventInfo>, IMessage, IEquatable<ConfigDataHomeSeedEventInfo>, IDeepCloneable<ConfigDataHomeSeedEventInfo>
{
	private static readonly MessageParser<ConfigDataHomeSeedEventInfo> _parser = new MessageParser<ConfigDataHomeSeedEventInfo>(() => new ConfigDataHomeSeedEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTypeFieldNumber = 3;

	private HomeSeedEventType EventType_;

	public const int ProduceFixFieldNumber = 4;

	private int ProduceFix_;

	public const int StartTimeRangeLeftFieldNumber = 5;

	private int StartTimeRangeLeft_;

	public const int StartTimeRangeRightFieldNumber = 6;

	private int StartTimeRangeRight_;

	public const int EndTimeRangeLeftFieldNumber = 7;

	private int EndTimeRangeLeft_;

	public const int EndTimeRangeRightFieldNumber = 8;

	private int EndTimeRangeRight_;

	public const int EventSpinePathFieldNumber = 9;

	private string EventSpinePath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeSeedEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeSeedEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HomeSeedEventType EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProduceFix
	{
		get
		{
			return ProduceFix_;
		}
		set
		{
			ProduceFix_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartTimeRangeLeft
	{
		get
		{
			return StartTimeRangeLeft_;
		}
		set
		{
			StartTimeRangeLeft_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartTimeRangeRight
	{
		get
		{
			return StartTimeRangeRight_;
		}
		set
		{
			StartTimeRangeRight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndTimeRangeLeft
	{
		get
		{
			return EndTimeRangeLeft_;
		}
		set
		{
			EndTimeRangeLeft_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndTimeRangeRight
	{
		get
		{
			return EndTimeRangeRight_;
		}
		set
		{
			EndTimeRangeRight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EventSpinePath
	{
		get
		{
			return EventSpinePath_;
		}
		set
		{
			EventSpinePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedEventInfo(ConfigDataHomeSeedEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventType_ = _1.EventType_;
		ProduceFix_ = _1.ProduceFix_;
		StartTimeRangeLeft_ = _1.StartTimeRangeLeft_;
		StartTimeRangeRight_ = _1.StartTimeRangeRight_;
		EndTimeRangeLeft_ = _1.EndTimeRangeLeft_;
		EndTimeRangeRight_ = _1.EndTimeRangeRight_;
		EventSpinePath_ = _1.EventSpinePath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedEventInfo Clone()
	{
		return new ConfigDataHomeSeedEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeSeedEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSeedEventInfo _1)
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
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (ProduceFix != _1.ProduceFix)
		{
			return false;
		}
		if (StartTimeRangeLeft != _1.StartTimeRangeLeft)
		{
			return false;
		}
		if (StartTimeRangeRight != _1.StartTimeRangeRight)
		{
			return false;
		}
		if (EndTimeRangeLeft != _1.EndTimeRangeLeft)
		{
			return false;
		}
		if (EndTimeRangeRight != _1.EndTimeRangeRight)
		{
			return false;
		}
		if (EventSpinePath != _1.EventSpinePath)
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
		if (EventType != HomeSeedEventType.HomeSeedEventType_None)
		{
			num ^= EventType.GetHashCode();
		}
		if (ProduceFix != 0)
		{
			num ^= ProduceFix.GetHashCode();
		}
		if (StartTimeRangeLeft != 0)
		{
			num ^= StartTimeRangeLeft.GetHashCode();
		}
		if (StartTimeRangeRight != 0)
		{
			num ^= StartTimeRangeRight.GetHashCode();
		}
		if (EndTimeRangeLeft != 0)
		{
			num ^= EndTimeRangeLeft.GetHashCode();
		}
		if (EndTimeRangeRight != 0)
		{
			num ^= EndTimeRangeRight.GetHashCode();
		}
		if (EventSpinePath.Length != 0)
		{
			num ^= EventSpinePath.GetHashCode();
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
		if (EventType != HomeSeedEventType.HomeSeedEventType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EventType);
		}
		if (ProduceFix != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ProduceFix);
		}
		if (StartTimeRangeLeft != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartTimeRangeLeft);
		}
		if (StartTimeRangeRight != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StartTimeRangeRight);
		}
		if (EndTimeRangeLeft != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EndTimeRangeLeft);
		}
		if (EndTimeRangeRight != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EndTimeRangeRight);
		}
		if (EventSpinePath.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(EventSpinePath);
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
		if (EventType != HomeSeedEventType.HomeSeedEventType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (ProduceFix != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProduceFix);
		}
		if (StartTimeRangeLeft != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTimeRangeLeft);
		}
		if (StartTimeRangeRight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTimeRangeRight);
		}
		if (EndTimeRangeLeft != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTimeRangeLeft);
		}
		if (EndTimeRangeRight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTimeRangeRight);
		}
		if (EventSpinePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EventSpinePath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeSeedEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EventType != HomeSeedEventType.HomeSeedEventType_None)
			{
				EventType = _1.EventType;
			}
			if (_1.ProduceFix != 0)
			{
				ProduceFix = _1.ProduceFix;
			}
			if (_1.StartTimeRangeLeft != 0)
			{
				StartTimeRangeLeft = _1.StartTimeRangeLeft;
			}
			if (_1.StartTimeRangeRight != 0)
			{
				StartTimeRangeRight = _1.StartTimeRangeRight;
			}
			if (_1.EndTimeRangeLeft != 0)
			{
				EndTimeRangeLeft = _1.EndTimeRangeLeft;
			}
			if (_1.EndTimeRangeRight != 0)
			{
				EndTimeRangeRight = _1.EndTimeRangeRight;
			}
			if (_1.EventSpinePath.Length != 0)
			{
				EventSpinePath = _1.EventSpinePath;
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
				EventType_ = (HomeSeedEventType)_1.ReadEnum();
				break;
			case 32u:
				ProduceFix = _1.ReadInt32();
				break;
			case 40u:
				StartTimeRangeLeft = _1.ReadInt32();
				break;
			case 48u:
				StartTimeRangeRight = _1.ReadInt32();
				break;
			case 56u:
				EndTimeRangeLeft = _1.ReadInt32();
				break;
			case 64u:
				EndTimeRangeRight = _1.ReadInt32();
				break;
			case 74u:
				EventSpinePath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
