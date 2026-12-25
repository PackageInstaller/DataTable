using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuhunConstInfo : IMessage<ConfigDataSoulSuhunConstInfo>, IMessage, IEquatable<ConfigDataSoulSuhunConstInfo>, IDeepCloneable<ConfigDataSoulSuhunConstInfo>
{
	private static ConfigDataSoulSuhunConstInfo m_const;

	private static readonly MessageParser<ConfigDataSoulSuhunConstInfo> _parser = new MessageParser<ConfigDataSoulSuhunConstInfo>(() => new ConfigDataSoulSuhunConstInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinConsumeCountFieldNumber = 3;

	private int MinConsumeCount_;

	public const int MaxConsumeCountFieldNumber = 4;

	private int MaxConsumeCount_;

	public const int CanLockPropertyCountFieldNumber = 5;

	private int CanLockPropertyCount_;

	public const int MaxLockCountFieldNumber = 6;

	private int MaxLockCount_;

	public const int AutoPutPropertyMaxCountFieldNumber = 7;

	private int AutoPutPropertyMaxCount_;

	public const int CanLockPropertyCountInSlimModeFieldNumber = 8;

	private int CanLockPropertyCountInSlimMode_;

	public const int MinLockCountInSlimModeFieldNumber = 9;

	private int MinLockCountInSlimMode_;

	public const int MaxLockCountInSlimModeFieldNumber = 10;

	private int MaxLockCountInSlimMode_;

	public const int AutoPutPropertyMinCountInSlimModeFieldNumber = 11;

	private int AutoPutPropertyMinCountInSlimMode_;

	public const int AutoPutPropertyMaxCountInSlimModeFieldNumber = 12;

	private int AutoPutPropertyMaxCountInSlimMode_;

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSuhunConstInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuhunConstInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinConsumeCount
	{
		get
		{
			return MinConsumeCount_;
		}
		set
		{
			MinConsumeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxConsumeCount
	{
		get
		{
			return MaxConsumeCount_;
		}
		set
		{
			MaxConsumeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanLockPropertyCount
	{
		get
		{
			return CanLockPropertyCount_;
		}
		set
		{
			CanLockPropertyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLockCount
	{
		get
		{
			return MaxLockCount_;
		}
		set
		{
			MaxLockCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoPutPropertyMaxCount
	{
		get
		{
			return AutoPutPropertyMaxCount_;
		}
		set
		{
			AutoPutPropertyMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanLockPropertyCountInSlimMode
	{
		get
		{
			return CanLockPropertyCountInSlimMode_;
		}
		set
		{
			CanLockPropertyCountInSlimMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinLockCountInSlimMode
	{
		get
		{
			return MinLockCountInSlimMode_;
		}
		set
		{
			MinLockCountInSlimMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLockCountInSlimMode
	{
		get
		{
			return MaxLockCountInSlimMode_;
		}
		set
		{
			MaxLockCountInSlimMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoPutPropertyMinCountInSlimMode
	{
		get
		{
			return AutoPutPropertyMinCountInSlimMode_;
		}
		set
		{
			AutoPutPropertyMinCountInSlimMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoPutPropertyMaxCountInSlimMode
	{
		get
		{
			return AutoPutPropertyMaxCountInSlimMode_;
		}
		set
		{
			AutoPutPropertyMaxCountInSlimMode_ = value;
		}
	}

	public static void SetConstInfo(ConfigDataSoulSuhunConstInfo p1)
	{
		m_const = p1;
	}

	public static ConfigDataSoulSuhunConstInfo GetConstInfo()
	{
		ConfigDataLoader.Instance.GetAllConfigDataSoulSuhunConstInfo();
		return m_const;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_const = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunConstInfo(ConfigDataSoulSuhunConstInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MinConsumeCount_ = p1.MinConsumeCount_;
		MaxConsumeCount_ = p1.MaxConsumeCount_;
		CanLockPropertyCount_ = p1.CanLockPropertyCount_;
		MaxLockCount_ = p1.MaxLockCount_;
		AutoPutPropertyMaxCount_ = p1.AutoPutPropertyMaxCount_;
		CanLockPropertyCountInSlimMode_ = p1.CanLockPropertyCountInSlimMode_;
		MinLockCountInSlimMode_ = p1.MinLockCountInSlimMode_;
		MaxLockCountInSlimMode_ = p1.MaxLockCountInSlimMode_;
		AutoPutPropertyMinCountInSlimMode_ = p1.AutoPutPropertyMinCountInSlimMode_;
		AutoPutPropertyMaxCountInSlimMode_ = p1.AutoPutPropertyMaxCountInSlimMode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunConstInfo Clone()
	{
		return new ConfigDataSoulSuhunConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulSuhunConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuhunConstInfo p1)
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
		if (MinConsumeCount != p1.MinConsumeCount)
		{
			return false;
		}
		if (MaxConsumeCount != p1.MaxConsumeCount)
		{
			return false;
		}
		if (CanLockPropertyCount != p1.CanLockPropertyCount)
		{
			return false;
		}
		if (MaxLockCount != p1.MaxLockCount)
		{
			return false;
		}
		if (AutoPutPropertyMaxCount != p1.AutoPutPropertyMaxCount)
		{
			return false;
		}
		if (CanLockPropertyCountInSlimMode != p1.CanLockPropertyCountInSlimMode)
		{
			return false;
		}
		if (MinLockCountInSlimMode != p1.MinLockCountInSlimMode)
		{
			return false;
		}
		if (MaxLockCountInSlimMode != p1.MaxLockCountInSlimMode)
		{
			return false;
		}
		if (AutoPutPropertyMinCountInSlimMode != p1.AutoPutPropertyMinCountInSlimMode)
		{
			return false;
		}
		if (AutoPutPropertyMaxCountInSlimMode != p1.AutoPutPropertyMaxCountInSlimMode)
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
		if (MinConsumeCount != 0)
		{
			num ^= MinConsumeCount.GetHashCode();
		}
		if (MaxConsumeCount != 0)
		{
			num ^= MaxConsumeCount.GetHashCode();
		}
		if (CanLockPropertyCount != 0)
		{
			num ^= CanLockPropertyCount.GetHashCode();
		}
		if (MaxLockCount != 0)
		{
			num ^= MaxLockCount.GetHashCode();
		}
		if (AutoPutPropertyMaxCount != 0)
		{
			num ^= AutoPutPropertyMaxCount.GetHashCode();
		}
		if (CanLockPropertyCountInSlimMode != 0)
		{
			num ^= CanLockPropertyCountInSlimMode.GetHashCode();
		}
		if (MinLockCountInSlimMode != 0)
		{
			num ^= MinLockCountInSlimMode.GetHashCode();
		}
		if (MaxLockCountInSlimMode != 0)
		{
			num ^= MaxLockCountInSlimMode.GetHashCode();
		}
		if (AutoPutPropertyMinCountInSlimMode != 0)
		{
			num ^= AutoPutPropertyMinCountInSlimMode.GetHashCode();
		}
		if (AutoPutPropertyMaxCountInSlimMode != 0)
		{
			num ^= AutoPutPropertyMaxCountInSlimMode.GetHashCode();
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
		if (MinConsumeCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MinConsumeCount);
		}
		if (MaxConsumeCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxConsumeCount);
		}
		if (CanLockPropertyCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CanLockPropertyCount);
		}
		if (MaxLockCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxLockCount);
		}
		if (AutoPutPropertyMaxCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AutoPutPropertyMaxCount);
		}
		if (CanLockPropertyCountInSlimMode != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CanLockPropertyCountInSlimMode);
		}
		if (MinLockCountInSlimMode != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MinLockCountInSlimMode);
		}
		if (MaxLockCountInSlimMode != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(MaxLockCountInSlimMode);
		}
		if (AutoPutPropertyMinCountInSlimMode != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(AutoPutPropertyMinCountInSlimMode);
		}
		if (AutoPutPropertyMaxCountInSlimMode != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(AutoPutPropertyMaxCountInSlimMode);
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
		if (MinConsumeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinConsumeCount);
		}
		if (MaxConsumeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxConsumeCount);
		}
		if (CanLockPropertyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanLockPropertyCount);
		}
		if (MaxLockCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLockCount);
		}
		if (AutoPutPropertyMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoPutPropertyMaxCount);
		}
		if (CanLockPropertyCountInSlimMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanLockPropertyCountInSlimMode);
		}
		if (MinLockCountInSlimMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinLockCountInSlimMode);
		}
		if (MaxLockCountInSlimMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLockCountInSlimMode);
		}
		if (AutoPutPropertyMinCountInSlimMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoPutPropertyMinCountInSlimMode);
		}
		if (AutoPutPropertyMaxCountInSlimMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoPutPropertyMaxCountInSlimMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSuhunConstInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MinConsumeCount != 0)
			{
				MinConsumeCount = p1.MinConsumeCount;
			}
			if (p1.MaxConsumeCount != 0)
			{
				MaxConsumeCount = p1.MaxConsumeCount;
			}
			if (p1.CanLockPropertyCount != 0)
			{
				CanLockPropertyCount = p1.CanLockPropertyCount;
			}
			if (p1.MaxLockCount != 0)
			{
				MaxLockCount = p1.MaxLockCount;
			}
			if (p1.AutoPutPropertyMaxCount != 0)
			{
				AutoPutPropertyMaxCount = p1.AutoPutPropertyMaxCount;
			}
			if (p1.CanLockPropertyCountInSlimMode != 0)
			{
				CanLockPropertyCountInSlimMode = p1.CanLockPropertyCountInSlimMode;
			}
			if (p1.MinLockCountInSlimMode != 0)
			{
				MinLockCountInSlimMode = p1.MinLockCountInSlimMode;
			}
			if (p1.MaxLockCountInSlimMode != 0)
			{
				MaxLockCountInSlimMode = p1.MaxLockCountInSlimMode;
			}
			if (p1.AutoPutPropertyMinCountInSlimMode != 0)
			{
				AutoPutPropertyMinCountInSlimMode = p1.AutoPutPropertyMinCountInSlimMode;
			}
			if (p1.AutoPutPropertyMaxCountInSlimMode != 0)
			{
				AutoPutPropertyMaxCountInSlimMode = p1.AutoPutPropertyMaxCountInSlimMode;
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
				MinConsumeCount = p1.ReadInt32();
				break;
			case 32u:
				MaxConsumeCount = p1.ReadInt32();
				break;
			case 40u:
				CanLockPropertyCount = p1.ReadInt32();
				break;
			case 48u:
				MaxLockCount = p1.ReadInt32();
				break;
			case 56u:
				AutoPutPropertyMaxCount = p1.ReadInt32();
				break;
			case 64u:
				CanLockPropertyCountInSlimMode = p1.ReadInt32();
				break;
			case 72u:
				MinLockCountInSlimMode = p1.ReadInt32();
				break;
			case 80u:
				MaxLockCountInSlimMode = p1.ReadInt32();
				break;
			case 88u:
				AutoPutPropertyMinCountInSlimMode = p1.ReadInt32();
				break;
			case 96u:
				AutoPutPropertyMaxCountInSlimMode = p1.ReadInt32();
				break;
			}
		}
	}
}
