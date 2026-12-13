using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTerrainEventHandlerInfo : IMessage<ConfigDataTerrainEventHandlerInfo>, IMessage, IEquatable<ConfigDataTerrainEventHandlerInfo>, IDeepCloneable<ConfigDataTerrainEventHandlerInfo>
{
	private static readonly MessageParser<ConfigDataTerrainEventHandlerInfo> _parser = new MessageParser<ConfigDataTerrainEventHandlerInfo>(() => new ConfigDataTerrainEventHandlerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTypeFieldNumber = 3;

	private TerrainEventType EventType_;

	public const int ActionListFieldNumber = 4;

	private static readonly FieldCodec<TerrainAction> _repeated_ActionList_codec = FieldCodec.ForMessage(34u, TerrainAction.Parser);

	private RepeatedField<TerrainAction> ActionList_ = CommonFields.DefaultTerrainActions;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTerrainEventHandlerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTerrainEventHandlerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TerrainEventType EventType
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
	public RepeatedField<TerrainAction> ActionList => ActionList_;

	[DebuggerNonUserCode]
	public ConfigDataTerrainEventHandlerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainEventHandlerInfo(ConfigDataTerrainEventHandlerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventType_ = _1.EventType_;
		ActionList_ = _1.ActionList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainEventHandlerInfo Clone()
	{
		return new ConfigDataTerrainEventHandlerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTerrainEventHandlerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTerrainEventHandlerInfo _1)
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
		if (!ActionList_.Equals(_1.ActionList_))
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
		if (EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			num ^= EventType.GetHashCode();
		}
		num ^= ActionList_.GetHashCode();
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
		if (EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EventType);
		}
		ActionList_.WriteTo(_1, _repeated_ActionList_codec);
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
		if (EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		num += ActionList_.CalculateSize(_repeated_ActionList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTerrainEventHandlerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			EventType = _1.EventType;
		}
		if (ActionList_ == CommonFields.DefaultTerrainActions)
		{
			ActionList_ = CommonFields.TempTerrainActions;
			ActionList_.Add(_1.ActionList_);
			if (ActionList_.Count != 0)
			{
				CommonFields.TempTerrainActions = new RepeatedField<TerrainAction>();
			}
			else
			{
				ActionList_ = CommonFields.DefaultTerrainActions;
			}
		}
		else
		{
			ActionList_.Add(_1.ActionList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				EventType_ = (TerrainEventType)_1.ReadEnum();
				break;
			case 34u:
				if (ActionList_ == CommonFields.DefaultTerrainActions)
				{
					ActionList_ = CommonFields.TempTerrainActions;
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
					if (ActionList_.Count != 0)
					{
						CommonFields.TempTerrainActions = new RepeatedField<TerrainAction>();
					}
					else
					{
						ActionList_ = CommonFields.DefaultTerrainActions;
					}
				}
				else
				{
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
				}
				break;
			}
		}
	}
}
