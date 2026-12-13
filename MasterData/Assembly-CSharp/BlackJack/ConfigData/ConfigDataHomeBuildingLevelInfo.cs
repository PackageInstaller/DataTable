using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeBuildingLevelInfo : IMessage<ConfigDataHomeBuildingLevelInfo>, IMessage, IEquatable<ConfigDataHomeBuildingLevelInfo>, IDeepCloneable<ConfigDataHomeBuildingLevelInfo>
{
	private static readonly MessageParser<ConfigDataHomeBuildingLevelInfo> _parser = new MessageParser<ConfigDataHomeBuildingLevelInfo>(() => new ConfigDataHomeBuildingLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BuildingIdFieldNumber = 3;

	private int BuildingId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int ModelFieldNumber = 5;

	private string Model_ = "";

	public const int UpgradeModelFieldNumber = 6;

	private string UpgradeModel_ = "";

	public const int MaterialsFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Materials_ = CommonFields.DefaultItemInfos;

	public const int NeedTimeFieldNumber = 8;

	private int NeedTime_;

	public const int ConditionsFieldNumber = 9;

	private static readonly FieldCodec<ConditionInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(74u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Conditions_ = CommonFields.DefaultConditionInfos;

	public const int FunctionsFieldNumber = 10;

	private static readonly FieldCodec<HomeBuildingFunctionInfo> _repeated_Functions_codec = FieldCodec.ForMessage(82u, HomeBuildingFunctionInfo.Parser);

	private RepeatedField<HomeBuildingFunctionInfo> Functions_ = CommonFields.DefaultHomeBuildingFunctionInfos;

	public const int BuildingIconPathFieldNumber = 11;

	private string BuildingIconPath_ = "";

	public const int BuildingDescGroupPerLevelFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_BuildingDescGroupPerLevel_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> BuildingDescGroupPerLevel_ = CommonFields.DefaultInts;

	public const int MainPageBuildingIconPathFieldNumber = 13;

	private string MainPageBuildingIconPath_ = "";

	public const int BuildingLevelFuncDescStrKeyFieldNumber = 14;

	private string BuildingLevelFuncDescStrKey_ = "";

	public const int ConditioStringStrKeyFieldNumber = 15;

	private string ConditioStringStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeBuildingLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeBuildingLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Model
	{
		get
		{
			return Model_;
		}
		set
		{
			Model_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string UpgradeModel
	{
		get
		{
			return UpgradeModel_;
		}
		set
		{
			UpgradeModel_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public int NeedTime
	{
		get
		{
			return NeedTime_;
		}
		set
		{
			NeedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public RepeatedField<HomeBuildingFunctionInfo> Functions => Functions_;

	[DebuggerNonUserCode]
	public string BuildingIconPath
	{
		get
		{
			return BuildingIconPath_;
		}
		set
		{
			BuildingIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BuildingDescGroupPerLevel => BuildingDescGroupPerLevel_;

	[DebuggerNonUserCode]
	public string MainPageBuildingIconPath
	{
		get
		{
			return MainPageBuildingIconPath_;
		}
		set
		{
			MainPageBuildingIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BuildingLevelFuncDescStrKey
	{
		get
		{
			return BuildingLevelFuncDescStrKey_;
		}
		set
		{
			BuildingLevelFuncDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuildingLevelFuncDesc => ConfigDataUtils._0024MGb(BuildingLevelFuncDescStrKey);

	[DebuggerNonUserCode]
	public string ConditioStringStrKey
	{
		get
		{
			return ConditioStringStrKey_;
		}
		set
		{
			ConditioStringStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ConditionString => ConfigDataUtils._0024MGb(ConditioStringStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingLevelInfo(ConfigDataHomeBuildingLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BuildingId_ = _1.BuildingId_;
		Level_ = _1.Level_;
		Model_ = _1.Model_;
		UpgradeModel_ = _1.UpgradeModel_;
		Materials_ = _1.Materials_.Clone();
		NeedTime_ = _1.NeedTime_;
		Conditions_ = _1.Conditions_.Clone();
		Functions_ = _1.Functions_.Clone();
		BuildingIconPath_ = _1.BuildingIconPath_;
		BuildingDescGroupPerLevel_ = _1.BuildingDescGroupPerLevel_.Clone();
		MainPageBuildingIconPath_ = _1.MainPageBuildingIconPath_;
		BuildingLevelFuncDescStrKey_ = _1.BuildingLevelFuncDescStrKey_;
		ConditioStringStrKey_ = _1.ConditioStringStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingLevelInfo Clone()
	{
		return new ConfigDataHomeBuildingLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeBuildingLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeBuildingLevelInfo _1)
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
		if (BuildingId != _1.BuildingId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Model != _1.Model)
		{
			return false;
		}
		if (UpgradeModel != _1.UpgradeModel)
		{
			return false;
		}
		if (!Materials_.Equals(_1.Materials_))
		{
			return false;
		}
		if (NeedTime != _1.NeedTime)
		{
			return false;
		}
		if (!Conditions_.Equals(_1.Conditions_))
		{
			return false;
		}
		if (!Functions_.Equals(_1.Functions_))
		{
			return false;
		}
		if (BuildingIconPath != _1.BuildingIconPath)
		{
			return false;
		}
		if (!BuildingDescGroupPerLevel_.Equals(_1.BuildingDescGroupPerLevel_))
		{
			return false;
		}
		if (MainPageBuildingIconPath != _1.MainPageBuildingIconPath)
		{
			return false;
		}
		if (BuildingLevelFuncDescStrKey != _1.BuildingLevelFuncDescStrKey)
		{
			return false;
		}
		if (ConditioStringStrKey != _1.ConditioStringStrKey)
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
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Model.Length != 0)
		{
			num ^= Model.GetHashCode();
		}
		if (UpgradeModel.Length != 0)
		{
			num ^= UpgradeModel.GetHashCode();
		}
		num ^= Materials_.GetHashCode();
		if (NeedTime != 0)
		{
			num ^= NeedTime.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		num ^= Functions_.GetHashCode();
		if (BuildingIconPath.Length != 0)
		{
			num ^= BuildingIconPath.GetHashCode();
		}
		num ^= BuildingDescGroupPerLevel_.GetHashCode();
		if (MainPageBuildingIconPath.Length != 0)
		{
			num ^= MainPageBuildingIconPath.GetHashCode();
		}
		if (BuildingLevelFuncDescStrKey.Length != 0)
		{
			num ^= BuildingLevelFuncDescStrKey.GetHashCode();
		}
		if (ConditioStringStrKey.Length != 0)
		{
			num ^= ConditioStringStrKey.GetHashCode();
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
		if (BuildingId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BuildingId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (Model.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Model);
		}
		if (UpgradeModel.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(UpgradeModel);
		}
		Materials_.WriteTo(_1, _repeated_Materials_codec);
		if (NeedTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(NeedTime);
		}
		Conditions_.WriteTo(_1, _repeated_Conditions_codec);
		Functions_.WriteTo(_1, _repeated_Functions_codec);
		if (BuildingIconPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(BuildingIconPath);
		}
		BuildingDescGroupPerLevel_.WriteTo(_1, _repeated_BuildingDescGroupPerLevel_codec);
		if (MainPageBuildingIconPath.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(MainPageBuildingIconPath);
		}
		if (BuildingLevelFuncDescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(BuildingLevelFuncDescStrKey);
		}
		if (ConditioStringStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ConditioStringStrKey);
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
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Model.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Model);
		}
		if (UpgradeModel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UpgradeModel);
		}
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		if (NeedTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedTime);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		num += Functions_.CalculateSize(_repeated_Functions_codec);
		if (BuildingIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuildingIconPath);
		}
		num += BuildingDescGroupPerLevel_.CalculateSize(_repeated_BuildingDescGroupPerLevel_codec);
		if (MainPageBuildingIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MainPageBuildingIconPath);
		}
		if (BuildingLevelFuncDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuildingLevelFuncDescStrKey);
		}
		if (ConditioStringStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ConditioStringStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeBuildingLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BuildingId != 0)
		{
			BuildingId = _1.BuildingId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Model.Length != 0)
		{
			Model = _1.Model;
		}
		if (_1.UpgradeModel.Length != 0)
		{
			UpgradeModel = _1.UpgradeModel;
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(_1.Materials_);
			if (Materials_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Materials_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Materials_.Add(_1.Materials_);
		}
		if (_1.NeedTime != 0)
		{
			NeedTime = _1.NeedTime;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(_1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Conditions_.Add(_1.Conditions_);
		}
		if (Functions_ == CommonFields.DefaultHomeBuildingFunctionInfos)
		{
			Functions_ = CommonFields.TempHomeBuildingFunctionInfos;
			Functions_.Add(_1.Functions_);
			if (Functions_.Count != 0)
			{
				CommonFields.TempHomeBuildingFunctionInfos = new RepeatedField<HomeBuildingFunctionInfo>();
			}
			else
			{
				Functions_ = CommonFields.DefaultHomeBuildingFunctionInfos;
			}
		}
		else
		{
			Functions_.Add(_1.Functions_);
		}
		if (_1.BuildingIconPath.Length != 0)
		{
			BuildingIconPath = _1.BuildingIconPath;
		}
		if (BuildingDescGroupPerLevel_ == CommonFields.DefaultInts)
		{
			BuildingDescGroupPerLevel_ = CommonFields.TempInts;
			BuildingDescGroupPerLevel_.Add(_1.BuildingDescGroupPerLevel_);
			if (BuildingDescGroupPerLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BuildingDescGroupPerLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BuildingDescGroupPerLevel_.Add(_1.BuildingDescGroupPerLevel_);
		}
		if (_1.MainPageBuildingIconPath.Length != 0)
		{
			MainPageBuildingIconPath = _1.MainPageBuildingIconPath;
		}
		if (_1.BuildingLevelFuncDescStrKey.Length != 0)
		{
			BuildingLevelFuncDescStrKey = _1.BuildingLevelFuncDescStrKey;
		}
		if (_1.ConditioStringStrKey.Length != 0)
		{
			ConditioStringStrKey = _1.ConditioStringStrKey;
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
				BuildingId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 42u:
				Model = string.Intern(_1.ReadString());
				break;
			case 50u:
				UpgradeModel = string.Intern(_1.ReadString());
				break;
			case 58u:
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
					if (Materials_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Materials_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
				}
				break;
			case 64u:
				NeedTime = _1.ReadInt32();
				break;
			case 74u:
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
				}
				break;
			case 82u:
				if (Functions_ == CommonFields.DefaultHomeBuildingFunctionInfos)
				{
					Functions_ = CommonFields.TempHomeBuildingFunctionInfos;
					Functions_.AddEntriesFrom(_1, _repeated_Functions_codec);
					if (Functions_.Count != 0)
					{
						CommonFields.TempHomeBuildingFunctionInfos = new RepeatedField<HomeBuildingFunctionInfo>();
					}
					else
					{
						Functions_ = CommonFields.DefaultHomeBuildingFunctionInfos;
					}
				}
				else
				{
					Functions_.AddEntriesFrom(_1, _repeated_Functions_codec);
				}
				break;
			case 90u:
				BuildingIconPath = string.Intern(_1.ReadString());
				break;
			case 96u:
			case 98u:
				if (BuildingDescGroupPerLevel_ == CommonFields.DefaultInts)
				{
					BuildingDescGroupPerLevel_ = CommonFields.TempInts;
					BuildingDescGroupPerLevel_.AddEntriesFrom(_1, _repeated_BuildingDescGroupPerLevel_codec);
					if (BuildingDescGroupPerLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BuildingDescGroupPerLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BuildingDescGroupPerLevel_.AddEntriesFrom(_1, _repeated_BuildingDescGroupPerLevel_codec);
				}
				break;
			case 106u:
				MainPageBuildingIconPath = string.Intern(_1.ReadString());
				break;
			case 114u:
				BuildingLevelFuncDescStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				ConditioStringStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
