using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnchartedEntryInfo : IMessage<ConfigDataUnchartedEntryInfo>, IMessage, IEquatable<ConfigDataUnchartedEntryInfo>, IDeepCloneable<ConfigDataUnchartedEntryInfo>
{
	private static readonly MessageParser<ConfigDataUnchartedEntryInfo> _parser = new MessageParser<ConfigDataUnchartedEntryInfo>(() => new ConfigDataUnchartedEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SortOrderFieldNumber = 3;

	private int SortOrder_;

	public const int EntryTypeFieldNumber = 4;

	private SecretsTopType EntryType_;

	public const int PrefabPathFieldNumber = 5;

	private string PrefabPath_ = "";

	public const int CopyTypeFieldNumber = 6;

	private SecretsCopyType CopyType_;

	public const int SecretsIdFieldNumber = 7;

	private int SecretsId_;

	public const int ActivityButtonIdFieldNumber = 8;

	private int ActivityButtonId_;

	public const int GameFuncTypeFieldNumber = 9;

	private GameFunctionType GameFuncType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnchartedEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnchartedEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SortOrder
	{
		get
		{
			return SortOrder_;
		}
		set
		{
			SortOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SecretsTopType EntryType
	{
		get
		{
			return EntryType_;
		}
		set
		{
			EntryType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PrefabPath
	{
		get
		{
			return PrefabPath_;
		}
		set
		{
			PrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SecretsCopyType CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecretsId
	{
		get
		{
			return SecretsId_;
		}
		set
		{
			SecretsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityButtonId
	{
		get
		{
			return ActivityButtonId_;
		}
		set
		{
			ActivityButtonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType GameFuncType
	{
		get
		{
			return GameFuncType_;
		}
		set
		{
			GameFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnchartedEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnchartedEntryInfo(ConfigDataUnchartedEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SortOrder_ = p1.SortOrder_;
		EntryType_ = p1.EntryType_;
		PrefabPath_ = p1.PrefabPath_;
		CopyType_ = p1.CopyType_;
		SecretsId_ = p1.SecretsId_;
		ActivityButtonId_ = p1.ActivityButtonId_;
		GameFuncType_ = p1.GameFuncType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnchartedEntryInfo Clone()
	{
		return new ConfigDataUnchartedEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnchartedEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnchartedEntryInfo p1)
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
		if (SortOrder != p1.SortOrder)
		{
			return false;
		}
		if (EntryType != p1.EntryType)
		{
			return false;
		}
		if (PrefabPath != p1.PrefabPath)
		{
			return false;
		}
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (SecretsId != p1.SecretsId)
		{
			return false;
		}
		if (ActivityButtonId != p1.ActivityButtonId)
		{
			return false;
		}
		if (GameFuncType != p1.GameFuncType)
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
		if (SortOrder != 0)
		{
			num ^= SortOrder.GetHashCode();
		}
		if (EntryType != SecretsTopType.SecretsTopType_Unknow)
		{
			num ^= EntryType.GetHashCode();
		}
		if (PrefabPath.Length != 0)
		{
			num ^= PrefabPath.GetHashCode();
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			num ^= CopyType.GetHashCode();
		}
		if (SecretsId != 0)
		{
			num ^= SecretsId.GetHashCode();
		}
		if (ActivityButtonId != 0)
		{
			num ^= ActivityButtonId.GetHashCode();
		}
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFuncType.GetHashCode();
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
		if (SortOrder != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SortOrder);
		}
		if (EntryType != SecretsTopType.SecretsTopType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)EntryType);
		}
		if (PrefabPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(PrefabPath);
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)CopyType);
		}
		if (SecretsId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SecretsId);
		}
		if (ActivityButtonId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ActivityButtonId);
		}
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)GameFuncType);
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
		if (SortOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortOrder);
		}
		if (EntryType != SecretsTopType.SecretsTopType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EntryType);
		}
		if (PrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabPath);
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CopyType);
		}
		if (SecretsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecretsId);
		}
		if (ActivityButtonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityButtonId);
		}
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFuncType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnchartedEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SortOrder != 0)
			{
				SortOrder = p1.SortOrder;
			}
			if (p1.EntryType != SecretsTopType.SecretsTopType_Unknow)
			{
				EntryType = p1.EntryType;
			}
			if (p1.PrefabPath.Length != 0)
			{
				PrefabPath = p1.PrefabPath;
			}
			if (p1.CopyType != SecretsCopyType.SecretsCopyType_None)
			{
				CopyType = p1.CopyType;
			}
			if (p1.SecretsId != 0)
			{
				SecretsId = p1.SecretsId;
			}
			if (p1.ActivityButtonId != 0)
			{
				ActivityButtonId = p1.ActivityButtonId;
			}
			if (p1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				GameFuncType = p1.GameFuncType;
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
				SortOrder = p1.ReadInt32();
				break;
			case 32u:
				EntryType_ = (SecretsTopType)p1.ReadEnum();
				break;
			case 42u:
				PrefabPath = string.Intern(p1.ReadString());
				break;
			case 48u:
				CopyType_ = (SecretsCopyType)p1.ReadEnum();
				break;
			case 56u:
				SecretsId = p1.ReadInt32();
				break;
			case 64u:
				ActivityButtonId = p1.ReadInt32();
				break;
			case 72u:
				GameFuncType_ = (GameFunctionType)p1.ReadEnum();
				break;
			}
		}
	}
}
