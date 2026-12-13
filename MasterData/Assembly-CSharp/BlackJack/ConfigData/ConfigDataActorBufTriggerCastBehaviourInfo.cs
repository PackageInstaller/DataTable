using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorBufTriggerCastBehaviourInfo : IMessage<ConfigDataActorBufTriggerCastBehaviourInfo>, IMessage, IEquatable<ConfigDataActorBufTriggerCastBehaviourInfo>, IDeepCloneable<ConfigDataActorBufTriggerCastBehaviourInfo>
{
	private static readonly MessageParser<ConfigDataActorBufTriggerCastBehaviourInfo> _parser = new MessageParser<ConfigDataActorBufTriggerCastBehaviourInfo>(() => new ConfigDataActorBufTriggerCastBehaviourInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FuncTypeFieldNumber = 3;

	private BufFuncType FuncType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorBufTriggerCastBehaviourInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorBufTriggerCastBehaviourInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BufFuncType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufTriggerCastBehaviourInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufTriggerCastBehaviourInfo(ConfigDataActorBufTriggerCastBehaviourInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FuncType_ = _1.FuncType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufTriggerCastBehaviourInfo Clone()
	{
		return new ConfigDataActorBufTriggerCastBehaviourInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorBufTriggerCastBehaviourInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorBufTriggerCastBehaviourInfo _1)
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
		if (FuncType != _1.FuncType)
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
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			num ^= FuncType.GetHashCode();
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
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)FuncType);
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
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorBufTriggerCastBehaviourInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FuncType != BufFuncType.BufFuncType_Common)
			{
				FuncType = _1.FuncType;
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
				FuncType_ = (BufFuncType)_1.ReadEnum();
				break;
			}
		}
	}
}
