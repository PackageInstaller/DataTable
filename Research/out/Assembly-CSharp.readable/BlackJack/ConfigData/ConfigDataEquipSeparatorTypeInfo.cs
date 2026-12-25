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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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
	public ConfigDataEquipSeparatorTypeInfo(ConfigDataEquipSeparatorTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SaveType_ = p1.SaveType_;
		CharKongFu_ = p1.CharKongFu_;
		ActivityType_ = p1.ActivityType_;
		ForeverInActivity_ = p1.ForeverInActivity_;
		ActivityIds_ = p1.ActivityIds_.Clone();
		CustomizedFunType_ = p1.CustomizedFunType_;
		CustomizedParam_ = p1.CustomizedParam_;
		GameFunction_ = p1.GameFunction_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorTypeInfo Clone()
	{
		return new ConfigDataEquipSeparatorTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEquipSeparatorTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEquipSeparatorTypeInfo p1)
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
		if (SaveType != p1.SaveType)
		{
			return false;
		}
		if (CharKongFu != p1.CharKongFu)
		{
			return false;
		}
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (ForeverInActivity != p1.ForeverInActivity)
		{
			return false;
		}
		if (!ActivityIds_.Equals(p1.ActivityIds_))
		{
			return false;
		}
		if (CustomizedFunType != p1.CustomizedFunType)
		{
			return false;
		}
		if (CustomizedParam != p1.CustomizedParam)
		{
			return false;
		}
		if (GameFunction != p1.GameFunction)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SaveType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SaveType);
		}
		if (CharKongFu != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharKongFu);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ActivityType);
		}
		if (ForeverInActivity != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ForeverInActivity);
		}
		ActivityIds_.WriteTo(p1, _repeated_ActivityIds_codec);
		if (CustomizedFunType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)CustomizedFunType);
		}
		if (CustomizedParam != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CustomizedParam);
		}
		if (GameFunction != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)GameFunction);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataEquipSeparatorTypeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SaveType != 0)
		{
			SaveType = p1.SaveType;
		}
		if (p1.CharKongFu != 0)
		{
			CharKongFu = p1.CharKongFu;
		}
		if (p1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityType = p1.ActivityType;
		}
		if (p1.ForeverInActivity != 0)
		{
			ForeverInActivity = p1.ForeverInActivity;
		}
		if (ActivityIds_ == CommonFields.DefaultInts)
		{
			ActivityIds_ = CommonFields.TempInts;
			ActivityIds_.Add(p1.ActivityIds_);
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
			ActivityIds_.Add(p1.ActivityIds_);
		}
		if (p1.CustomizedFunType != GameFunctionType.GameFunctionType_None)
		{
			CustomizedFunType = p1.CustomizedFunType;
		}
		if (p1.CustomizedParam != 0)
		{
			CustomizedParam = p1.CustomizedParam;
		}
		if (p1.GameFunction != GameFunctionType.GameFunctionType_None)
		{
			GameFunction = p1.GameFunction;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				SaveType = p1.ReadInt32();
				break;
			case 32u:
				CharKongFu = p1.ReadInt32();
				break;
			case 40u:
				ActivityType_ = (OperationalActivityType)p1.ReadEnum();
				break;
			case 48u:
				ForeverInActivity = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ActivityIds_ == CommonFields.DefaultInts)
				{
					ActivityIds_ = CommonFields.TempInts;
					ActivityIds_.AddEntriesFrom(p1, _repeated_ActivityIds_codec);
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
					ActivityIds_.AddEntriesFrom(p1, _repeated_ActivityIds_codec);
				}
				break;
			case 64u:
				CustomizedFunType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 72u:
				CustomizedParam = p1.ReadInt32();
				break;
			case 80u:
				GameFunction_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
