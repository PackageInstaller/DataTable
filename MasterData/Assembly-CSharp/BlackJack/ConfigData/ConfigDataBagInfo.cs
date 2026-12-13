using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBagInfo : IMessage<ConfigDataBagInfo>, IMessage, IEquatable<ConfigDataBagInfo>, IDeepCloneable<ConfigDataBagInfo>
{
	public static Dictionary<BagType, ConfigDataBagInfo> BagType2Info = new Dictionary<BagType, ConfigDataBagInfo>(EqualityComparerConfigData.m_bagTypeComparer);

	public static Dictionary<int, int> CharFragmentID2CharID = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataBagInfo> _parser = new MessageParser<ConfigDataBagInfo>(() => new ConfigDataBagInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CapacityFieldNumber = 3;

	private int Capacity_;

	public const int BagTypeFieldNumber = 4;

	private BagType BagType_;

	public const int BagNameStrKeyFieldNumber = 5;

	private string BagNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBagInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBagInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Capacity
	{
		get
		{
			return Capacity_;
		}
		set
		{
			Capacity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BagType BagType
	{
		get
		{
			return BagType_;
		}
		set
		{
			BagType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BagNameStrKey
	{
		get
		{
			return BagNameStrKey_;
		}
		set
		{
			BagNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BagName => ConfigDataUtils._0024MGb(BagNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBagInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBagInfo(ConfigDataBagInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Capacity_ = _1.Capacity_;
		BagType_ = _1.BagType_;
		BagNameStrKey_ = _1.BagNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBagInfo Clone()
	{
		return new ConfigDataBagInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBagInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBagInfo _1)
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
		if (Capacity != _1.Capacity)
		{
			return false;
		}
		if (BagType != _1.BagType)
		{
			return false;
		}
		if (BagNameStrKey != _1.BagNameStrKey)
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
		if (Capacity != 0)
		{
			num ^= Capacity.GetHashCode();
		}
		if (BagType != BagType.BagType_None)
		{
			num ^= BagType.GetHashCode();
		}
		if (BagNameStrKey.Length != 0)
		{
			num ^= BagNameStrKey.GetHashCode();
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
		if (Capacity != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Capacity);
		}
		if (BagType != BagType.BagType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)BagType);
		}
		if (BagNameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(BagNameStrKey);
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
		if (Capacity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Capacity);
		}
		if (BagType != BagType.BagType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BagType);
		}
		if (BagNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BagNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBagInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Capacity != 0)
			{
				Capacity = _1.Capacity;
			}
			if (_1.BagType != BagType.BagType_None)
			{
				BagType = _1.BagType;
			}
			if (_1.BagNameStrKey.Length != 0)
			{
				BagNameStrKey = _1.BagNameStrKey;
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
				Capacity = _1.ReadInt32();
				break;
			case 32u:
				BagType_ = (BagType)_1.ReadEnum();
				break;
			case 42u:
				BagNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
