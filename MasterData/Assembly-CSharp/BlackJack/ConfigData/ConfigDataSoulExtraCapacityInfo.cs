using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulExtraCapacityInfo : IMessage<ConfigDataSoulExtraCapacityInfo>, IMessage, IEquatable<ConfigDataSoulExtraCapacityInfo>, IDeepCloneable<ConfigDataSoulExtraCapacityInfo>
{
	private static List<ConfigDataSoulExtraCapacityInfo> m_sortedExtraCapacityInfos;

	private static readonly MessageParser<ConfigDataSoulExtraCapacityInfo> _parser = new MessageParser<ConfigDataSoulExtraCapacityInfo>(() => new ConfigDataSoulExtraCapacityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExtraCapacityFieldNumber = 3;

	private int ExtraCapacity_;

	public const int SoulCapacityWarningLineFieldNumber = 4;

	private int SoulCapacityWarningLine_;

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulExtraCapacityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulExtraCapacityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ExtraCapacity
	{
		get
		{
			return ExtraCapacity_;
		}
		set
		{
			ExtraCapacity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoulCapacityWarningLine
	{
		get
		{
			return SoulCapacityWarningLine_;
		}
		set
		{
			SoulCapacityWarningLine_ = value;
		}
	}

	public static void AddExtraCapacityInfo(ConfigDataSoulExtraCapacityInfo _1)
	{
		if (_1.ID > 0)
		{
			if (m_sortedExtraCapacityInfos == null)
			{
				m_sortedExtraCapacityInfos = new List<ConfigDataSoulExtraCapacityInfo>();
			}
			m_sortedExtraCapacityInfos.Add(_1);
			m_sortedExtraCapacityInfos.Sort((ConfigDataSoulExtraCapacityInfo configDataSoulExtraCapacityInfo, ConfigDataSoulExtraCapacityInfo configDataSoulExtraCapacityInfo2) => configDataSoulExtraCapacityInfo.ID - configDataSoulExtraCapacityInfo2.ID);
		}
	}

	public static int GetExtraCapacity(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSoulExtraCapacityInfo();
		if (m_sortedExtraCapacityInfos == null)
		{
			return 0;
		}
		return m_sortedExtraCapacityInfos.FindLast((ConfigDataSoulExtraCapacityInfo configDataSoulExtraCapacityInfo) => configDataSoulExtraCapacityInfo.ID <= _1)?.ExtraCapacity ?? 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulExtraCapacityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulExtraCapacityInfo(ConfigDataSoulExtraCapacityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ExtraCapacity_ = _1.ExtraCapacity_;
		SoulCapacityWarningLine_ = _1.SoulCapacityWarningLine_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulExtraCapacityInfo Clone()
	{
		return new ConfigDataSoulExtraCapacityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulExtraCapacityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulExtraCapacityInfo _1)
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
		if (ExtraCapacity != _1.ExtraCapacity)
		{
			return false;
		}
		if (SoulCapacityWarningLine != _1.SoulCapacityWarningLine)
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
		if (ExtraCapacity != 0)
		{
			num ^= ExtraCapacity.GetHashCode();
		}
		if (SoulCapacityWarningLine != 0)
		{
			num ^= SoulCapacityWarningLine.GetHashCode();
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
		if (ExtraCapacity != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ExtraCapacity);
		}
		if (SoulCapacityWarningLine != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SoulCapacityWarningLine);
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
		if (ExtraCapacity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraCapacity);
		}
		if (SoulCapacityWarningLine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulCapacityWarningLine);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulExtraCapacityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ExtraCapacity != 0)
			{
				ExtraCapacity = _1.ExtraCapacity;
			}
			if (_1.SoulCapacityWarningLine != 0)
			{
				SoulCapacityWarningLine = _1.SoulCapacityWarningLine;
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
				ExtraCapacity = _1.ReadInt32();
				break;
			case 32u:
				SoulCapacityWarningLine = _1.ReadInt32();
				break;
			}
		}
	}
}
