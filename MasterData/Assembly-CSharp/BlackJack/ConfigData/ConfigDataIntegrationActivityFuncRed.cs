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
	public ConfigDataIntegrationActivityFuncRed(ConfigDataIntegrationActivityFuncRed p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityType_ = p1.ActivityType_;
		GameFunctionType_ = p1.GameFunctionType_;
		RedPointStr_ = p1.RedPointStr_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataIntegrationActivityFuncRed Clone()
	{
		return new ConfigDataIntegrationActivityFuncRed(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataIntegrationActivityFuncRed);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataIntegrationActivityFuncRed p1)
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
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (RedPointStr != p1.RedPointStr)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActivityType);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)GameFunctionType);
		}
		if (RedPointStr.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RedPointStr);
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
	public void MergeFrom(ConfigDataIntegrationActivityFuncRed p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				ActivityType = p1.ActivityType;
			}
			if (p1.GameFunctionType != GameFunctionType.GameFunctionType_None)
			{
				GameFunctionType = p1.GameFunctionType;
			}
			if (p1.RedPointStr.Length != 0)
			{
				RedPointStr = p1.RedPointStr;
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
				ActivityType_ = (OperationalActivityType)p1.ReadEnum();
				break;
			case 32u:
				GameFunctionType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 42u:
				RedPointStr = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
