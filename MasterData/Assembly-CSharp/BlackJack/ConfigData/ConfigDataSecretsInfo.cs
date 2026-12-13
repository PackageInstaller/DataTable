using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSecretsInfo : IMessage<ConfigDataSecretsInfo>, IMessage, IEquatable<ConfigDataSecretsInfo>, IDeepCloneable<ConfigDataSecretsInfo>
{
	private static readonly MessageParser<ConfigDataSecretsInfo> _parser = new MessageParser<ConfigDataSecretsInfo>(() => new ConfigDataSecretsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TopTypeFieldNumber = 3;

	private SecretsTopType TopType_;

	public const int CopyTypeFieldNumber = 4;

	private SecretsCopyType CopyType_;

	public const int NameFieldNumber = 5;

	private string Name_ = "";

	public const int ActivityTypeFieldNumber = 6;

	private OperationalActivityType ActivityType_;

	public const int ActivityIdFieldNumber = 7;

	private int ActivityId_;

	public const int DescFieldNumber = 8;

	private string Desc_ = "";

	public const int OpenedBgPathFieldNumber = 9;

	private string OpenedBgPath_ = "";

	public const int ParamsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	public const int SecretsTopNameStrKeyFieldNumber = 11;

	private string SecretsTopNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSecretsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSecretsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SecretsTopType TopType
	{
		get
		{
			return TopType_;
		}
		set
		{
			TopType_ = value;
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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public OperationalActivityType ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OpenedBgPath
	{
		get
		{
			return OpenedBgPath_;
		}
		set
		{
			OpenedBgPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public string SecretsTopNameStrKey
	{
		get
		{
			return SecretsTopNameStrKey_;
		}
		set
		{
			SecretsTopNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SecretsTopName => ConfigDataUtils._0024kGb(SecretsTopNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSecretsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsInfo(ConfigDataSecretsInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TopType_ = _1.TopType_;
		CopyType_ = _1.CopyType_;
		Name_ = _1.Name_;
		ActivityType_ = _1.ActivityType_;
		ActivityId_ = _1.ActivityId_;
		Desc_ = _1.Desc_;
		OpenedBgPath_ = _1.OpenedBgPath_;
		Params_ = _1.Params_.Clone();
		SecretsTopNameStrKey_ = _1.SecretsTopNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsInfo Clone()
	{
		return new ConfigDataSecretsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSecretsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSecretsInfo _1)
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
		if (TopType != _1.TopType)
		{
			return false;
		}
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (OpenedBgPath != _1.OpenedBgPath)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (SecretsTopNameStrKey != _1.SecretsTopNameStrKey)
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
		if (TopType != SecretsTopType.SecretsTopType_Unknow)
		{
			num ^= TopType.GetHashCode();
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			num ^= CopyType.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (OpenedBgPath.Length != 0)
		{
			num ^= OpenedBgPath.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (SecretsTopNameStrKey.Length != 0)
		{
			num ^= SecretsTopNameStrKey.GetHashCode();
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
		if (TopType != SecretsTopType.SecretsTopType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TopType);
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)CopyType);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Name);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)ActivityType);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ActivityId);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Desc);
		}
		if (OpenedBgPath.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(OpenedBgPath);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (SecretsTopNameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(SecretsTopNameStrKey);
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
		if (TopType != SecretsTopType.SecretsTopType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TopType);
		}
		if (CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CopyType);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (OpenedBgPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpenedBgPath);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (SecretsTopNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SecretsTopNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSecretsInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TopType != SecretsTopType.SecretsTopType_Unknow)
		{
			TopType = _1.TopType;
		}
		if (_1.CopyType != SecretsCopyType.SecretsCopyType_None)
		{
			CopyType = _1.CopyType;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityType = _1.ActivityType;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.Desc.Length != 0)
		{
			Desc = _1.Desc;
		}
		if (_1.OpenedBgPath.Length != 0)
		{
			OpenedBgPath = _1.OpenedBgPath;
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(_1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Params_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Params_.Add(_1.Params_);
		}
		if (_1.SecretsTopNameStrKey.Length != 0)
		{
			SecretsTopNameStrKey = _1.SecretsTopNameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				TopType_ = (SecretsTopType)_1.ReadEnum();
				break;
			case 32u:
				CopyType_ = (SecretsCopyType)_1.ReadEnum();
				break;
			case 42u:
				Name = string.Intern(_1.ReadString());
				break;
			case 48u:
				ActivityType_ = (OperationalActivityType)_1.ReadEnum();
				break;
			case 56u:
				ActivityId = _1.ReadInt32();
				break;
			case 66u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 74u:
				OpenedBgPath = string.Intern(_1.ReadString());
				break;
			case 80u:
			case 82u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Params_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				}
				break;
			case 90u:
				SecretsTopNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
