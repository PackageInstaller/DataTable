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
	public ConfigDataUnchartedEntryInfo(ConfigDataUnchartedEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SortOrder_ = _1.SortOrder_;
		EntryType_ = _1.EntryType_;
		PrefabPath_ = _1.PrefabPath_;
		CopyType_ = _1.CopyType_;
		SecretsId_ = _1.SecretsId_;
		ActivityButtonId_ = _1.ActivityButtonId_;
		GameFuncType_ = _1.GameFuncType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnchartedEntryInfo Clone()
	{
		return new ConfigDataUnchartedEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnchartedEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnchartedEntryInfo _1)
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
		if (SortOrder != _1.SortOrder)
		{
			return false;
		}
		if (EntryType != _1.EntryType)
		{
			return false;
		}
		if (PrefabPath != _1.PrefabPath)
		{
			return false;
		}
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (SecretsId != _1.SecretsId)
		{
			return false;
		}
		if (ActivityButtonId != _1.ActivityButtonId)
		{
			return false;
		}
		if (GameFuncType != _1.GameFuncType)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SortOrder != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SortOrder);
		}
		if (EntryType != SecretsTopType.SecretsTopType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)EntryType);
		}
		if (PrefabPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(PrefabPath);
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)CopyType);
		}
		if (SecretsId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SecretsId);
		}
		if (ActivityButtonId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ActivityButtonId);
		}
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)GameFuncType);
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
	public void MergeFrom(ConfigDataUnchartedEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SortOrder != 0)
			{
				SortOrder = _1.SortOrder;
			}
			if (_1.EntryType != SecretsTopType.SecretsTopType_Unknow)
			{
				EntryType = _1.EntryType;
			}
			if (_1.PrefabPath.Length != 0)
			{
				PrefabPath = _1.PrefabPath;
			}
			if (_1.CopyType != SecretsCopyType.SecretsCopyType_None)
			{
				CopyType = _1.CopyType;
			}
			if (_1.SecretsId != 0)
			{
				SecretsId = _1.SecretsId;
			}
			if (_1.ActivityButtonId != 0)
			{
				ActivityButtonId = _1.ActivityButtonId;
			}
			if (_1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				GameFuncType = _1.GameFuncType;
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
				SortOrder = _1.ReadInt32();
				break;
			case 32u:
				EntryType_ = (SecretsTopType)_1.ReadEnum();
				break;
			case 42u:
				PrefabPath = string.Intern(_1.ReadString());
				break;
			case 48u:
				CopyType_ = (SecretsCopyType)_1.ReadEnum();
				break;
			case 56u:
				SecretsId = _1.ReadInt32();
				break;
			case 64u:
				ActivityButtonId = _1.ReadInt32();
				break;
			case 72u:
				GameFuncType_ = (GameFunctionType)_1.ReadEnum();
				break;
			}
		}
	}
}
