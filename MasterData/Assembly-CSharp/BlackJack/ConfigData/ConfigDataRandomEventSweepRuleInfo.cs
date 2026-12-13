using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomEventSweepRuleInfo : IMessage<ConfigDataRandomEventSweepRuleInfo>, IMessage, IEquatable<ConfigDataRandomEventSweepRuleInfo>, IDeepCloneable<ConfigDataRandomEventSweepRuleInfo>
{
	private static readonly MessageParser<ConfigDataRandomEventSweepRuleInfo> _parser = new MessageParser<ConfigDataRandomEventSweepRuleInfo>(() => new ConfigDataRandomEventSweepRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SweepLevelFieldNumber = 3;

	private int SweepLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomEventSweepRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomEventSweepRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SweepLevel
	{
		get
		{
			return SweepLevel_;
		}
		set
		{
			SweepLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomEventSweepRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomEventSweepRuleInfo(ConfigDataRandomEventSweepRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SweepLevel_ = _1.SweepLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomEventSweepRuleInfo Clone()
	{
		return new ConfigDataRandomEventSweepRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRandomEventSweepRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomEventSweepRuleInfo _1)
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
		if (SweepLevel != _1.SweepLevel)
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
		if (SweepLevel != 0)
		{
			num ^= SweepLevel.GetHashCode();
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
		if (SweepLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SweepLevel);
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
		if (SweepLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomEventSweepRuleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SweepLevel != 0)
			{
				SweepLevel = _1.SweepLevel;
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
				SweepLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
