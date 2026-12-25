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
	public ConfigDataActorBufTriggerCastBehaviourInfo(ConfigDataActorBufTriggerCastBehaviourInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FuncType_ = p1.FuncType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufTriggerCastBehaviourInfo Clone()
	{
		return new ConfigDataActorBufTriggerCastBehaviourInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActorBufTriggerCastBehaviourInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorBufTriggerCastBehaviourInfo p1)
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
		if (FuncType != p1.FuncType)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (FuncType != BufFuncType.BufFuncType_Common)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)FuncType);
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
	public void MergeFrom(ConfigDataActorBufTriggerCastBehaviourInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FuncType != BufFuncType.BufFuncType_Common)
			{
				FuncType = p1.FuncType;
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
				FuncType_ = (BufFuncType)p1.ReadEnum();
				break;
			}
		}
	}
}
