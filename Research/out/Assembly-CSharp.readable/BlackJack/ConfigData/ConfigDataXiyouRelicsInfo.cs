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

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicsInfo(ConfigDataXiyouRelicsInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RelicsType_ = p1.RelicsType_;
		StackLimit_ = p1.StackLimit_;
		FuncType_ = p1.FuncType_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		ItemId_ = p1.ItemId_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRelicsInfo Clone()
	{
		return new ConfigDataXiyouRelicsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouRelicsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouRelicsInfo p1)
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
		if (RelicsType != p1.RelicsType)
		{
			return false;
		}
		if (StackLimit != p1.StackLimit)
		{
			return false;
		}
		if (FuncType != p1.FuncType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (RelicsType != XiyouRelicsType.XiyouRelicsType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)RelicsType);
		}
		if (StackLimit != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StackLimit);
		}
		if (FuncType != XiyouRelicsFuncType.XiyouRelicsFuncType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)FuncType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(P2);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ItemId);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(UnlockDescStrKey);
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
	public void MergeFrom(ConfigDataXiyouRelicsInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RelicsType != XiyouRelicsType.XiyouRelicsType_None)
			{
				RelicsType = p1.RelicsType;
			}
			if (p1.StackLimit != 0)
			{
				StackLimit = p1.StackLimit;
			}
			if (p1.FuncType != XiyouRelicsFuncType.XiyouRelicsFuncType_None)
			{
				FuncType = p1.FuncType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = p1.UnlockDescStrKey;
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
				RelicsType_ = (XiyouRelicsType)p1.ReadEnum();
				break;
			case 32u:
				StackLimit = p1.ReadInt32();
				break;
			case 40u:
				FuncType_ = (XiyouRelicsFuncType)p1.ReadEnum();
				break;
			case 48u:
				P1 = p1.ReadInt32();
				break;
			case 56u:
				P2 = p1.ReadInt32();
				break;
			case 64u:
				ItemId = p1.ReadInt32();
				break;
			case 74u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
