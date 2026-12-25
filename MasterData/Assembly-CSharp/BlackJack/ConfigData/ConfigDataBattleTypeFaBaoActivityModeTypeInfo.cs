using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleTypeFaBaoActivityModeTypeInfo : IMessage<ConfigDataBattleTypeFaBaoActivityModeTypeInfo>, IMessage, IEquatable<ConfigDataBattleTypeFaBaoActivityModeTypeInfo>, IDeepCloneable<ConfigDataBattleTypeFaBaoActivityModeTypeInfo>
{
	private static readonly MessageParser<ConfigDataBattleTypeFaBaoActivityModeTypeInfo> _parser = new MessageParser<ConfigDataBattleTypeFaBaoActivityModeTypeInfo>(() => new ConfigDataBattleTypeFaBaoActivityModeTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityModeFieldNumber = 3;

	private FaBaoActivityModeType ActivityMode_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleTypeFaBaoActivityModeTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleTypeFaBaoActivityModeTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FaBaoActivityModeType ActivityMode
	{
		get
		{
			return ActivityMode_;
		}
		set
		{
			ActivityMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeFaBaoActivityModeTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeFaBaoActivityModeTypeInfo(ConfigDataBattleTypeFaBaoActivityModeTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityMode_ = p1.ActivityMode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeFaBaoActivityModeTypeInfo Clone()
	{
		return new ConfigDataBattleTypeFaBaoActivityModeTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleTypeFaBaoActivityModeTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleTypeFaBaoActivityModeTypeInfo p1)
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
		if (ActivityMode != p1.ActivityMode)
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
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num ^= ActivityMode.GetHashCode();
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
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActivityMode);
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
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleTypeFaBaoActivityModeTypeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
			{
				ActivityMode = p1.ActivityMode;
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
				ActivityMode_ = (FaBaoActivityModeType)p1.ReadEnum();
				break;
			}
		}
	}
}
