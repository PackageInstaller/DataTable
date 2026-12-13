using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoEnchantSlotInfo : IMessage<ConfigDataFaBaoEnchantSlotInfo>, IMessage, IEquatable<ConfigDataFaBaoEnchantSlotInfo>, IDeepCloneable<ConfigDataFaBaoEnchantSlotInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoEnchantSlotInfo> _parser = new MessageParser<ConfigDataFaBaoEnchantSlotInfo>(() => new ConfigDataFaBaoEnchantSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FaBaoLevelFieldNumber = 3;

	private int FaBaoLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoEnchantSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoEnchantSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FaBaoLevel
	{
		get
		{
			return FaBaoLevel_;
		}
		set
		{
			FaBaoLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoEnchantSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoEnchantSlotInfo(ConfigDataFaBaoEnchantSlotInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FaBaoLevel_ = _1.FaBaoLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoEnchantSlotInfo Clone()
	{
		return new ConfigDataFaBaoEnchantSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoEnchantSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoEnchantSlotInfo _1)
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
		if (FaBaoLevel != _1.FaBaoLevel)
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
		if (FaBaoLevel != 0)
		{
			num ^= FaBaoLevel.GetHashCode();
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
		if (FaBaoLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FaBaoLevel);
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
		if (FaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoEnchantSlotInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FaBaoLevel != 0)
			{
				FaBaoLevel = _1.FaBaoLevel;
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
				FaBaoLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
