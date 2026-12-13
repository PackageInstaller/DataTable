using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouRelicsInfo : IMessage<ConfigDataXiyouRelicsInfo>, IMessage, IEquatable<ConfigDataXiyouRelicsInfo>, IDeepCloneable<ConfigDataXiyouRelicsInfo>
{
	private static readonly MessageParser<ConfigDataXiyouRelicsInfo> _parser = new MessageParser<ConfigDataXiyouRelicsInfo>(() => new ConfigDataXiyouRelicsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RelicsTypeFieldNumber = 3;

	private XiyouRelicsType RelicsType_;

	public const int StackLimitFieldNumber = 4;

	private int StackLimit_;

	public const int FuncTypeFieldNumber = 5;

	private XiyouRelicsFuncType FuncType_;

	public const int P1FieldNumber = 6;

	private int P1_;

	public const int P2FieldNumber = 7;

	private int P2_;

	public const int ItemIdFieldNumber = 8;

	private int ItemId_;

	public const int UnlockDescStrKeyFieldNumber = 9;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouRelicsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouRelicsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public XiyouRelicsType RelicsType
	{
		get
		{
			return RelicsType_;
		}
		set
		{
			RelicsType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StackLimit
	{
		get
		{
			return StackLimit_;
		}
		set
		{
			StackLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouRelicsFuncType FuncType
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
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024MGb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicsInfo(ConfigDataXiyouRelicsInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RelicsType_ = _1.RelicsType_;
		StackLimit_ = _1.StackLimit_;
		FuncType_ = _1.FuncType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		ItemId_ = _1.ItemId_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicsInfo Clone()
	{
		return new ConfigDataXiyouRelicsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouRelicsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouRelicsInfo _1)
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
		if (RelicsType != _1.RelicsType)
		{
			return false;
		}
		if (StackLimit != _1.StackLimit)
		{
			return false;
		}
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
		if (RelicsType != XiyouRelicsType.XiyouRelicsType_None)
		{
			num ^= RelicsType.GetHashCode();
		}
		if (StackLimit != 0)
		{
			num ^= StackLimit.GetHashCode();
		}
		if (FuncType != XiyouRelicsFuncType.XiyouRelicsFuncType_None)
		{
			num ^= FuncType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (RelicsType != XiyouRelicsType.XiyouRelicsType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)RelicsType);
		}
		if (StackLimit != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StackLimit);
		}
		if (FuncType != XiyouRelicsFuncType.XiyouRelicsFuncType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)FuncType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(P2);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ItemId);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(UnlockDescStrKey);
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
		if (RelicsType != XiyouRelicsType.XiyouRelicsType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RelicsType);
		}
		if (StackLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackLimit);
		}
		if (FuncType != XiyouRelicsFuncType.XiyouRelicsFuncType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouRelicsInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.RelicsType != XiyouRelicsType.XiyouRelicsType_None)
			{
				RelicsType = _1.RelicsType;
			}
			if (_1.StackLimit != 0)
			{
				StackLimit = _1.StackLimit;
			}
			if (_1.FuncType != XiyouRelicsFuncType.XiyouRelicsFuncType_None)
			{
				FuncType = _1.FuncType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = _1.UnlockDescStrKey;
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
				RelicsType_ = (XiyouRelicsType)_1.ReadEnum();
				break;
			case 32u:
				StackLimit = _1.ReadInt32();
				break;
			case 40u:
				FuncType_ = (XiyouRelicsFuncType)_1.ReadEnum();
				break;
			case 48u:
				P1 = _1.ReadInt32();
				break;
			case 56u:
				P2 = _1.ReadInt32();
				break;
			case 64u:
				ItemId = _1.ReadInt32();
				break;
			case 74u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
