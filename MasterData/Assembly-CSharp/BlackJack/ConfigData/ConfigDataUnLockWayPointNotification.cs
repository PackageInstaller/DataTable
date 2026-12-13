using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnLockWayPointNotification : IMessage<ConfigDataUnLockWayPointNotification>, IMessage, IEquatable<ConfigDataUnLockWayPointNotification>, IDeepCloneable<ConfigDataUnLockWayPointNotification>
{
	private static readonly MessageParser<ConfigDataUnLockWayPointNotification> _parser = new MessageParser<ConfigDataUnLockWayPointNotification>(() => new ConfigDataUnLockWayPointNotification());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnLockInfoFieldNumber = 3;

	private static readonly FieldCodec<UnLockWayPointIfno> _repeated_UnLockInfo_codec = FieldCodec.ForMessage(26u, UnLockWayPointIfno.Parser);

	private RepeatedField<UnLockWayPointIfno> UnLockInfo_ = CommonFields.DefaultUnLockWayPointIfnos;

	public const int MessageTypeFieldNumber = 4;

	private UnLockWayPointMessageType MessageType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnLockWayPointNotification> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnLockWayPointNotificationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<UnLockWayPointIfno> UnLockInfo => UnLockInfo_;

	[DebuggerNonUserCode]
	public UnLockWayPointMessageType MessageType
	{
		get
		{
			return MessageType_;
		}
		set
		{
			MessageType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnLockWayPointNotification()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnLockWayPointNotification(ConfigDataUnLockWayPointNotification _1)
		: this()
	{
		ID_ = _1.ID_;
		UnLockInfo_ = _1.UnLockInfo_.Clone();
		MessageType_ = _1.MessageType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnLockWayPointNotification Clone()
	{
		return new ConfigDataUnLockWayPointNotification(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnLockWayPointNotification);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnLockWayPointNotification _1)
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
		if (!UnLockInfo_.Equals(_1.UnLockInfo_))
		{
			return false;
		}
		if (MessageType != _1.MessageType)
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
		num ^= UnLockInfo_.GetHashCode();
		if (MessageType != UnLockWayPointMessageType.UnLockWayPointMessageType_Unknow)
		{
			num ^= MessageType.GetHashCode();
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
		UnLockInfo_.WriteTo(_1, _repeated_UnLockInfo_codec);
		if (MessageType != UnLockWayPointMessageType.UnLockWayPointMessageType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)MessageType);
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
		num += UnLockInfo_.CalculateSize(_repeated_UnLockInfo_codec);
		if (MessageType != UnLockWayPointMessageType.UnLockWayPointMessageType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MessageType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnLockWayPointNotification _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnLockInfo_ == CommonFields.DefaultUnLockWayPointIfnos)
		{
			UnLockInfo_ = CommonFields.TempUnLockWayPointIfnos;
			UnLockInfo_.Add(_1.UnLockInfo_);
			if (UnLockInfo_.Count != 0)
			{
				CommonFields.TempUnLockWayPointIfnos = new RepeatedField<UnLockWayPointIfno>();
			}
			else
			{
				UnLockInfo_ = CommonFields.DefaultUnLockWayPointIfnos;
			}
		}
		else
		{
			UnLockInfo_.Add(_1.UnLockInfo_);
		}
		if (_1.MessageType != UnLockWayPointMessageType.UnLockWayPointMessageType_Unknow)
		{
			MessageType = _1.MessageType;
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
			case 26u:
				if (UnLockInfo_ == CommonFields.DefaultUnLockWayPointIfnos)
				{
					UnLockInfo_ = CommonFields.TempUnLockWayPointIfnos;
					UnLockInfo_.AddEntriesFrom(_1, _repeated_UnLockInfo_codec);
					if (UnLockInfo_.Count != 0)
					{
						CommonFields.TempUnLockWayPointIfnos = new RepeatedField<UnLockWayPointIfno>();
					}
					else
					{
						UnLockInfo_ = CommonFields.DefaultUnLockWayPointIfnos;
					}
				}
				else
				{
					UnLockInfo_.AddEntriesFrom(_1, _repeated_UnLockInfo_codec);
				}
				break;
			case 32u:
				MessageType_ = (UnLockWayPointMessageType)_1.ReadEnum();
				break;
			}
		}
	}
}
