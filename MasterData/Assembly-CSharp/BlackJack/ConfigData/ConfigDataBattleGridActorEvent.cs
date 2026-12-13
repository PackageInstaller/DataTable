using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleGridActorEvent : IMessage<ConfigDataBattleGridActorEvent>, IMessage, IEquatable<ConfigDataBattleGridActorEvent>, IDeepCloneable<ConfigDataBattleGridActorEvent>
{
	private static readonly MessageParser<ConfigDataBattleGridActorEvent> _parser = new MessageParser<ConfigDataBattleGridActorEvent>(() => new ConfigDataBattleGridActorEvent());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTypeFieldNumber = 3;

	private BattleGridActorEventType EventType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleGridActorEvent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleGridActorEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleGridActorEventType EventType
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
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridActorEvent()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridActorEvent(ConfigDataBattleGridActorEvent _1)
		: this()
	{
		ID_ = _1.ID_;
		EventType_ = _1.EventType_;
		Param1_ = _1.Param1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridActorEvent Clone()
	{
		return new ConfigDataBattleGridActorEvent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleGridActorEvent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleGridActorEvent _1)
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
		if (Param1 != _1.Param1)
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
		if (EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
		{
			num ^= EventType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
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
		if (EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EventType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Param1);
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
		if (EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleGridActorEvent _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
			{
				EventType = _1.EventType;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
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
				EventType_ = (BattleGridActorEventType)_1.ReadEnum();
				break;
			case 32u:
				Param1 = _1.ReadInt32();
				break;
			}
		}
	}
}
