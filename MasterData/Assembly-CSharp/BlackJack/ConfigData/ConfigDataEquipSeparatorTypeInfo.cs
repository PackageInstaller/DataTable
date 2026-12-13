using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEquipSeparatorTypeInfo : IMessage<ConfigDataEquipSeparatorTypeInfo>, IMessage, IEquatable<ConfigDataEquipSeparatorTypeInfo>, IDeepCloneable<ConfigDataEquipSeparatorTypeInfo>
{
	private static readonly MessageParser<ConfigDataEquipSeparatorTypeInfo> _parser = new MessageParser<ConfigDataEquipSeparatorTypeInfo>(() => new ConfigDataEquipSeparatorTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SaveTypeFieldNumber = 3;

	private int SaveType_;

	public const int CharKongFuFieldNumber = 4;

	private int CharKongFu_;

	public const int ActivityTypeFieldNumber = 5;

	private OperationalActivityType ActivityType_;

	public const int ForeverInActivityFieldNumber = 6;

	private int ForeverInActivity_;

	public const int ActivityIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ActivityIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ActivityIds_ = CommonFields.DefaultInts;

	public const int CustomizedFunTypeFieldNumber = 8;

	private GameFunctionType CustomizedFunType_;

	public const int CustomizedParamFieldNumber = 9;

	private int CustomizedParam_;

	public const int GameFunctionFieldNumber = 10;

	private GameFunctionType GameFunction_;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public EquipSeparatorType ESType => (EquipSeparatorType)ID;

	public static ConfigDataEquipSeparatorTypeInfo PVPConst { get; set; }

	public static ConfigDataEquipSeparatorTypeInfo PVPOldWorldConst { get; set; }

	public ConfigDataEquipSeparatorKongFuModuleInfo KongFuConfig { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEquipSeparatorTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEquipSeparatorTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SaveType
	{
		get
		{
			return SaveType_;
		}
		set
		{
			SaveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharKongFu
	{
		get
		{
			return CharKongFu_;
		}
		set
		{
			CharKongFu_ = value;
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
	public int ForeverInActivity
	{
		get
		{
			return ForeverInActivity_;
		}
		set
		{
			ForeverInActivity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActivityIds => ActivityIds_;

	[DebuggerNonUserCode]
	public GameFunctionType CustomizedFunType
	{
		get
		{
			return CustomizedFunType_;
		}
		set
		{
			CustomizedFunType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CustomizedParam
	{
		get
		{
			return CustomizedParam_;
		}
		set
		{
			CustomizedParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType GameFunction
	{
		get
		{
			return GameFunction_;
		}
		set
		{
			GameFunction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	public int GetBindActivityIdOfNoForeverSave()
	{
		if (SaveType == 0)
		{
			return 0;
		}
		if (ActivityIds.Count == 0)
		{
			return 0;
		}
		return ActivityIds.get_Item(0);
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorTypeInfo(ConfigDataEquipSeparatorTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SaveType_ = _1.SaveType_;
		CharKongFu_ = _1.CharKongFu_;
		ActivityType_ = _1.ActivityType_;
		ForeverInActivity_ = _1.ForeverInActivity_;
		ActivityIds_ = _1.ActivityIds_.Clone();
		CustomizedFunType_ = _1.CustomizedFunType_;
		CustomizedParam_ = _1.CustomizedParam_;
		GameFunction_ = _1.GameFunction_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorTypeInfo Clone()
	{
		return new ConfigDataEquipSeparatorTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEquipSeparatorTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEquipSeparatorTypeInfo _1)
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
		if (SaveType != _1.SaveType)
		{
			return false;
		}
		if (CharKongFu != _1.CharKongFu)
		{
			return false;
		}
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (ForeverInActivity != _1.ForeverInActivity)
		{
			return false;
		}
		if (!ActivityIds_.Equals(_1.ActivityIds_))
		{
			return false;
		}
		if (CustomizedFunType != _1.CustomizedFunType)
		{
			return false;
		}
		if (CustomizedParam != _1.CustomizedParam)
		{
			return false;
		}
		if (GameFunction != _1.GameFunction)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (SaveType != 0)
		{
			num ^= SaveType.GetHashCode();
		}
		if (CharKongFu != 0)
		{
			num ^= CharKongFu.GetHashCode();
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (ForeverInActivity != 0)
		{
			num ^= ForeverInActivity.GetHashCode();
		}
		num ^= ActivityIds_.GetHashCode();
		if (CustomizedFunType != GameFunctionType.GameFunctionType_None)
		{
			num ^= CustomizedFunType.GetHashCode();
		}
		if (CustomizedParam != 0)
		{
			num ^= CustomizedParam.GetHashCode();
		}
		if (GameFunction != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunction.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (SaveType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SaveType);
		}
		if (CharKongFu != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharKongFu);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)ActivityType);
		}
		if (ForeverInActivity != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ForeverInActivity);
		}
		ActivityIds_.WriteTo(_1, _repeated_ActivityIds_codec);
		if (CustomizedFunType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)CustomizedFunType);
		}
		if (CustomizedParam != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CustomizedParam);
		}
		if (GameFunction != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)GameFunction);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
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
		if (SaveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SaveType);
		}
		if (CharKongFu != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharKongFu);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		if (ForeverInActivity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForeverInActivity);
		}
		num += ActivityIds_.CalculateSize(_repeated_ActivityIds_codec);
		if (CustomizedFunType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CustomizedFunType);
		}
		if (CustomizedParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomizedParam);
		}
		if (GameFunction != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunction);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEquipSeparatorTypeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SaveType != 0)
		{
			SaveType = _1.SaveType;
		}
		if (_1.CharKongFu != 0)
		{
			CharKongFu = _1.CharKongFu;
		}
		if (_1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityType = _1.ActivityType;
		}
		if (_1.ForeverInActivity != 0)
		{
			ForeverInActivity = _1.ForeverInActivity;
		}
		if (ActivityIds_ == CommonFields.DefaultInts)
		{
			ActivityIds_ = CommonFields.TempInts;
			ActivityIds_.Add(_1.ActivityIds_);
			if (ActivityIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActivityIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActivityIds_.Add(_1.ActivityIds_);
		}
		if (_1.CustomizedFunType != GameFunctionType.GameFunctionType_None)
		{
			CustomizedFunType = _1.CustomizedFunType;
		}
		if (_1.CustomizedParam != 0)
		{
			CustomizedParam = _1.CustomizedParam;
		}
		if (_1.GameFunction != GameFunctionType.GameFunctionType_None)
		{
			GameFunction = _1.GameFunction;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				SaveType = _1.ReadInt32();
				break;
			case 32u:
				CharKongFu = _1.ReadInt32();
				break;
			case 40u:
				ActivityType_ = (OperationalActivityType)_1.ReadEnum();
				break;
			case 48u:
				ForeverInActivity = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ActivityIds_ == CommonFields.DefaultInts)
				{
					ActivityIds_ = CommonFields.TempInts;
					ActivityIds_.AddEntriesFrom(_1, _repeated_ActivityIds_codec);
					if (ActivityIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActivityIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActivityIds_.AddEntriesFrom(_1, _repeated_ActivityIds_codec);
				}
				break;
			case 64u:
				CustomizedFunType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 72u:
				CustomizedParam = _1.ReadInt32();
				break;
			case 80u:
				GameFunction_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
