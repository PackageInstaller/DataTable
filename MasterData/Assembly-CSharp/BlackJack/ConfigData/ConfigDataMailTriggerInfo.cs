using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMailTriggerInfo : IMessage<ConfigDataMailTriggerInfo>, IMessage, IEquatable<ConfigDataMailTriggerInfo>, IDeepCloneable<ConfigDataMailTriggerInfo>
{
	private static readonly MessageParser<ConfigDataMailTriggerInfo> _parser = new MessageParser<ConfigDataMailTriggerInfo>(() => new ConfigDataMailTriggerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TriggerTypeFieldNumber = 3;

	private MailTriggerType TriggerType_;

	public const int TriggerParamsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TriggerParams_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> TriggerParams_ = CommonFields.DefaultInts;

	public const int MailIdFieldNumber = 5;

	private int MailId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMailTriggerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMailTriggerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MailTriggerType TriggerType
	{
		get
		{
			return TriggerType_;
		}
		set
		{
			TriggerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TriggerParams => TriggerParams_;

	[DebuggerNonUserCode]
	public int MailId
	{
		get
		{
			return MailId_;
		}
		set
		{
			MailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMailTriggerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMailTriggerInfo(ConfigDataMailTriggerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TriggerType_ = _1.TriggerType_;
		TriggerParams_ = _1.TriggerParams_.Clone();
		MailId_ = _1.MailId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMailTriggerInfo Clone()
	{
		return new ConfigDataMailTriggerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMailTriggerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMailTriggerInfo _1)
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
		if (TriggerType != _1.TriggerType)
		{
			return false;
		}
		if (!TriggerParams_.Equals(_1.TriggerParams_))
		{
			return false;
		}
		if (MailId != _1.MailId)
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
		if (TriggerType != MailTriggerType.MailTriggerType_Unknow)
		{
			num ^= TriggerType.GetHashCode();
		}
		num ^= TriggerParams_.GetHashCode();
		if (MailId != 0)
		{
			num ^= MailId.GetHashCode();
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
		if (TriggerType != MailTriggerType.MailTriggerType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TriggerType);
		}
		TriggerParams_.WriteTo(_1, _repeated_TriggerParams_codec);
		if (MailId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MailId);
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
		if (TriggerType != MailTriggerType.MailTriggerType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerType);
		}
		num += TriggerParams_.CalculateSize(_repeated_TriggerParams_codec);
		if (MailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMailTriggerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TriggerType != MailTriggerType.MailTriggerType_Unknow)
		{
			TriggerType = _1.TriggerType;
		}
		if (TriggerParams_ == CommonFields.DefaultInts)
		{
			TriggerParams_ = CommonFields.TempInts;
			TriggerParams_.Add(_1.TriggerParams_);
			if (TriggerParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TriggerParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TriggerParams_.Add(_1.TriggerParams_);
		}
		if (_1.MailId != 0)
		{
			MailId = _1.MailId;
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
				TriggerType_ = (MailTriggerType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (TriggerParams_ == CommonFields.DefaultInts)
				{
					TriggerParams_ = CommonFields.TempInts;
					TriggerParams_.AddEntriesFrom(_1, _repeated_TriggerParams_codec);
					if (TriggerParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TriggerParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TriggerParams_.AddEntriesFrom(_1, _repeated_TriggerParams_codec);
				}
				break;
			case 40u:
				MailId = _1.ReadInt32();
				break;
			}
		}
	}
}
