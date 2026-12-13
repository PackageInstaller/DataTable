using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataIntegrationActivityFuncRed : IMessage<ConfigDataIntegrationActivityFuncRed>, IMessage, IEquatable<ConfigDataIntegrationActivityFuncRed>, IDeepCloneable<ConfigDataIntegrationActivityFuncRed>
{
	private static readonly MessageParser<ConfigDataIntegrationActivityFuncRed> _parser = new MessageParser<ConfigDataIntegrationActivityFuncRed>(() => new ConfigDataIntegrationActivityFuncRed());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityTypeFieldNumber = 3;

	private OperationalActivityType ActivityType_;

	public const int GameFunctionTypeFieldNumber = 4;

	private GameFunctionType GameFunctionType_;

	public const int RedPointStrFieldNumber = 5;

	private string RedPointStr_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataIntegrationActivityFuncRed> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataIntegrationActivityFuncRedReflection.Descriptor.MessageTypes.get_Item(0);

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
	public OperationalActivityType ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RedPointStr
	{
		get
		{
			return RedPointStr_;
		}
		set
		{
			RedPointStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityFuncRed()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityFuncRed(ConfigDataIntegrationActivityFuncRed _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityType_ = _1.ActivityType_;
		GameFunctionType_ = _1.GameFunctionType_;
		RedPointStr_ = _1.RedPointStr_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityFuncRed Clone()
	{
		return new ConfigDataIntegrationActivityFuncRed(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataIntegrationActivityFuncRed);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataIntegrationActivityFuncRed _1)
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
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (RedPointStr != _1.RedPointStr)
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
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (RedPointStr.Length != 0)
		{
			num ^= RedPointStr.GetHashCode();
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
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActivityType);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)GameFunctionType);
		}
		if (RedPointStr.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RedPointStr);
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
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunctionType);
		}
		if (RedPointStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RedPointStr);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataIntegrationActivityFuncRed _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				ActivityType = _1.ActivityType;
			}
			if (_1.GameFunctionType != GameFunctionType.GameFunctionType_None)
			{
				GameFunctionType = _1.GameFunctionType;
			}
			if (_1.RedPointStr.Length != 0)
			{
				RedPointStr = _1.RedPointStr;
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
				ActivityType_ = (OperationalActivityType)_1.ReadEnum();
				break;
			case 32u:
				GameFunctionType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 42u:
				RedPointStr = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
