using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGridActorEventHandlerInfo : IMessage<ConfigDataGridActorEventHandlerInfo>, IMessage, IEquatable<ConfigDataGridActorEventHandlerInfo>, IDeepCloneable<ConfigDataGridActorEventHandlerInfo>
{
	private static readonly MessageParser<ConfigDataGridActorEventHandlerInfo> _parser = new MessageParser<ConfigDataGridActorEventHandlerInfo>(() => new ConfigDataGridActorEventHandlerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventIdFieldNumber = 3;

	private int EventId_;

	public const int ActionListFieldNumber = 4;

	private static readonly FieldCodec<BattleGridActorAction> _repeated_ActionList_codec = FieldCodec.ForMessage(34u, BattleGridActorAction.Parser);

	private RepeatedField<BattleGridActorAction> ActionList_ = CommonFields.DefaultBattleGridActorActions;

	public ConfigDataBattleGridActorEvent Event { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGridActorEventHandlerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGridActorEventHandlerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BattleGridActorAction> ActionList => ActionList_;

	[DebuggerNonUserCode]
	public ConfigDataGridActorEventHandlerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGridActorEventHandlerInfo(ConfigDataGridActorEventHandlerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventId_ = _1.EventId_;
		ActionList_ = _1.ActionList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGridActorEventHandlerInfo Clone()
	{
		return new ConfigDataGridActorEventHandlerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGridActorEventHandlerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGridActorEventHandlerInfo _1)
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
		if (EventId != _1.EventId)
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
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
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
		if (EventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EventId);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		num += ActionList_.CalculateSize(_repeated_ActionList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGridActorEventHandlerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (ActionList_ == CommonFields.DefaultBattleGridActorActions)
		{
			ActionList_ = CommonFields.TempBattleGridActorActions;
			ActionList_.Add(_1.ActionList_);
			if (ActionList_.Count != 0)
			{
				CommonFields.TempBattleGridActorActions = new RepeatedField<BattleGridActorAction>();
			}
			else
			{
				ActionList_ = CommonFields.DefaultBattleGridActorActions;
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
				EventId = _1.ReadInt32();
				break;
			case 34u:
				if (ActionList_ == CommonFields.DefaultBattleGridActorActions)
				{
					ActionList_ = CommonFields.TempBattleGridActorActions;
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
					if (ActionList_.Count != 0)
					{
						CommonFields.TempBattleGridActorActions = new RepeatedField<BattleGridActorAction>();
					}
					else
					{
						ActionList_ = CommonFields.DefaultBattleGridActorActions;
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
