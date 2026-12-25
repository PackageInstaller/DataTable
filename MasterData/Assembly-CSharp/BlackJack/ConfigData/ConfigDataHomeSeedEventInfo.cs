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
	public ConfigDataHomeSeedEventInfo(ConfigDataHomeSeedEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EventType_ = p1.EventType_;
		ProduceFix_ = p1.ProduceFix_;
		StartTimeRangeLeft_ = p1.StartTimeRangeLeft_;
		StartTimeRangeRight_ = p1.StartTimeRangeRight_;
		EndTimeRangeLeft_ = p1.EndTimeRangeLeft_;
		EndTimeRangeRight_ = p1.EndTimeRangeRight_;
		EventSpinePath_ = p1.EventSpinePath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedEventInfo Clone()
	{
		return new ConfigDataHomeSeedEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeSeedEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSeedEventInfo p1)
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
		if (EventType != p1.EventType)
		{
			return false;
		}
		if (ProduceFix != p1.ProduceFix)
		{
			return false;
		}
		if (StartTimeRangeLeft != p1.StartTimeRangeLeft)
		{
			return false;
		}
		if (StartTimeRangeRight != p1.StartTimeRangeRight)
		{
			return false;
		}
		if (EndTimeRangeLeft != p1.EndTimeRangeLeft)
		{
			return false;
		}
		if (EndTimeRangeRight != p1.EndTimeRangeRight)
		{
			return false;
		}
		if (EventSpinePath != p1.EventSpinePath)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EventType != HomeSeedEventType.HomeSeedEventType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EventType);
		}
		if (ProduceFix != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ProduceFix);
		}
		if (StartTimeRangeLeft != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StartTimeRangeLeft);
		}
		if (StartTimeRangeRight != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(StartTimeRangeRight);
		}
		if (EndTimeRangeLeft != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EndTimeRangeLeft);
		}
		if (EndTimeRangeRight != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EndTimeRangeRight);
		}
		if (EventSpinePath.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(EventSpinePath);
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
	public void MergeFrom(ConfigDataHomeSeedEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EventType != HomeSeedEventType.HomeSeedEventType_None)
			{
				EventType = p1.EventType;
			}
			if (p1.ProduceFix != 0)
			{
				ProduceFix = p1.ProduceFix;
			}
			if (p1.StartTimeRangeLeft != 0)
			{
				StartTimeRangeLeft = p1.StartTimeRangeLeft;
			}
			if (p1.StartTimeRangeRight != 0)
			{
				StartTimeRangeRight = p1.StartTimeRangeRight;
			}
			if (p1.EndTimeRangeLeft != 0)
			{
				EndTimeRangeLeft = p1.EndTimeRangeLeft;
			}
			if (p1.EndTimeRangeRight != 0)
			{
				EndTimeRangeRight = p1.EndTimeRangeRight;
			}
			if (p1.EventSpinePath.Length != 0)
			{
				EventSpinePath = p1.EventSpinePath;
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
				EventType_ = (HomeSeedEventType)p1.ReadEnum();
				break;
			case 32u:
				ProduceFix = p1.ReadInt32();
				break;
			case 40u:
				StartTimeRangeLeft = p1.ReadInt32();
				break;
			case 48u:
				StartTimeRangeRight = p1.ReadInt32();
				break;
			case 56u:
				EndTimeRangeLeft = p1.ReadInt32();
				break;
			case 64u:
				EndTimeRangeRight = p1.ReadInt32();
				break;
			case 74u:
				EventSpinePath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
