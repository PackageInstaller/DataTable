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
	public ConfigDataBattleTypeFaBaoActivityModeTypeInfo(ConfigDataBattleTypeFaBaoActivityModeTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityMode_ = _1.ActivityMode_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeFaBaoActivityModeTypeInfo Clone()
	{
		return new ConfigDataBattleTypeFaBaoActivityModeTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleTypeFaBaoActivityModeTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleTypeFaBaoActivityModeTypeInfo _1)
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
		if (ActivityMode != _1.ActivityMode)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActivityMode);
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
	public void MergeFrom(ConfigDataBattleTypeFaBaoActivityModeTypeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
			{
				ActivityMode = _1.ActivityMode;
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
				ActivityMode_ = (FaBaoActivityModeType)_1.ReadEnum();
				break;
			}
		}
	}
}
