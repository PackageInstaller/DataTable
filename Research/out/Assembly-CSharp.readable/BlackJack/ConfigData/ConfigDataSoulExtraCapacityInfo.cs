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

	public static void AddExtraCapacityInfo(ConfigDataSoulExtraCapacityInfo p1)
	{
		if (p1.ID > 0)
		{
			if (m_sortedExtraCapacityInfos == null)
			{
				m_sortedExtraCapacityInfos = new List<ConfigDataSoulExtraCapacityInfo>();
			}
			m_sortedExtraCapacityInfos.Add(p1);
			m_sortedExtraCapacityInfos.Sort((ConfigDataSoulExtraCapacityInfo configDataSoulExtraCapacityInfo, ConfigDataSoulExtraCapacityInfo configDataSoulExtraCapacityInfo2) => configDataSoulExtraCapacityInfo.ID - configDataSoulExtraCapacityInfo2.ID);
		}
	}

	public static int GetExtraCapacity(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSoulExtraCapacityInfo();
		if (m_sortedExtraCapacityInfos == null)
		{
			return 0;
		}
		return m_sortedExtraCapacityInfos.FindLast((ConfigDataSoulExtraCapacityInfo configDataSoulExtraCapacityInfo) => configDataSoulExtraCapacityInfo.ID <= p1)?.ExtraCapacity ?? 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulExtraCapacityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulExtraCapacityInfo(ConfigDataSoulExtraCapacityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExtraCapacity_ = p1.ExtraCapacity_;
		SoulCapacityWarningLine_ = p1.SoulCapacityWarningLine_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulExtraCapacityInfo Clone()
	{
		return new ConfigDataSoulExtraCapacityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulExtraCapacityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulExtraCapacityInfo p1)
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
		if (ExtraCapacity != p1.ExtraCapacity)
		{
			return false;
		}
		if (SoulCapacityWarningLine != p1.SoulCapacityWarningLine)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ExtraCapacity != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExtraCapacity);
		}
		if (SoulCapacityWarningLine != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SoulCapacityWarningLine);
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
	public void MergeFrom(ConfigDataSoulExtraCapacityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ExtraCapacity != 0)
			{
				ExtraCapacity = p1.ExtraCapacity;
			}
			if (p1.SoulCapacityWarningLine != 0)
			{
				SoulCapacityWarningLine = p1.SoulCapacityWarningLine;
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
				ExtraCapacity = p1.ReadInt32();
				break;
			case 32u:
				SoulCapacityWarningLine = p1.ReadInt32();
				break;
			}
		}
	}
}
