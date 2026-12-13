using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateBufInfo : IMessage<ConfigDataTearlessGateBufInfo>, IMessage, IEquatable<ConfigDataTearlessGateBufInfo>, IDeepCloneable<ConfigDataTearlessGateBufInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateBufInfo> _parser = new MessageParser<ConfigDataTearlessGateBufInfo>(() => new ConfigDataTearlessGateBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FuncTypeFieldNumber = 3;

	private TearlessGateBufFuncType FuncType_;

	public const int ActiveCondIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ActiveCondIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ActiveCondIds_ = CommonFields.DefaultInts;

	public const int StageTypeFieldNumber = 5;

	private TearlessGateStageType StageType_;

	public const int P1FieldNumber = 6;

	private int P1_;

	public const int P2FieldNumber = 7;

	private int P2_;

	public const int P3FieldNumber = 8;

	private int P3_;

	public const int P4FieldNumber = 9;

	private int P4_;

	public const int P5FieldNumber = 10;

	private int P5_;

	public const int PropertiesListFieldNumber = 11;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(90u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int RemoveAfterTriggerFieldNumber = 12;

	private bool RemoveAfterTrigger_;

	public const int IconFieldNumber = 13;

	private string Icon_ = "";

	public const int IconBgFieldNumber = 14;

	private string IconBg_ = "";

	public const int BufSpineFieldNumber = 15;

	private string BufSpine_ = "";

	public const int BufSpinePropertyFieldNumber = 16;

	private int BufSpineProperty_;

	public const int DescStrKeyFieldNumber = 17;

	private string DescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 18;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TearlessGateBufFuncType FuncType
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
	public RepeatedField<int> ActiveCondIds => ActiveCondIds_;

	[DebuggerNonUserCode]
	public TearlessGateStageType StageType
	{
		get
		{
			return StageType_;
		}
		set
		{
			StageType_ = value;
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
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P4
	{
		get
		{
			return P4_;
		}
		set
		{
			P4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P5
	{
		get
		{
			return P5_;
		}
		set
		{
			P5_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public bool RemoveAfterTrigger
	{
		get
		{
			return RemoveAfterTrigger_;
		}
		set
		{
			RemoveAfterTrigger_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IconBg
	{
		get
		{
			return IconBg_;
		}
		set
		{
			IconBg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BufSpine
	{
		get
		{
			return BufSpine_;
		}
		set
		{
			BufSpine_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BufSpineProperty
	{
		get
		{
			return BufSpineProperty_;
		}
		set
		{
			BufSpineProperty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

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

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBufInfo(ConfigDataTearlessGateBufInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FuncType_ = _1.FuncType_;
		ActiveCondIds_ = _1.ActiveCondIds_.Clone();
		StageType_ = _1.StageType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		P4_ = _1.P4_;
		P5_ = _1.P5_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		RemoveAfterTrigger_ = _1.RemoveAfterTrigger_;
		Icon_ = _1.Icon_;
		IconBg_ = _1.IconBg_;
		BufSpine_ = _1.BufSpine_;
		BufSpineProperty_ = _1.BufSpineProperty_;
		DescStrKey_ = _1.DescStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBufInfo Clone()
	{
		return new ConfigDataTearlessGateBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateBufInfo _1)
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
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (!ActiveCondIds_.Equals(_1.ActiveCondIds_))
		{
			return false;
		}
		if (StageType != _1.StageType)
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
		if (P3 != _1.P3)
		{
			return false;
		}
		if (P4 != _1.P4)
		{
			return false;
		}
		if (P5 != _1.P5)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (RemoveAfterTrigger != _1.RemoveAfterTrigger)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (IconBg != _1.IconBg)
		{
			return false;
		}
		if (BufSpine != _1.BufSpine)
		{
			return false;
		}
		if (BufSpineProperty != _1.BufSpineProperty)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (FuncType != TearlessGateBufFuncType.TearlessGateBufFuncType_None)
		{
			num ^= FuncType.GetHashCode();
		}
		num ^= ActiveCondIds_.GetHashCode();
		if (StageType != TearlessGateStageType.TearlessGateStageType_None)
		{
			num ^= StageType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
		}
		if (P4 != 0)
		{
			num ^= P4.GetHashCode();
		}
		if (P5 != 0)
		{
			num ^= P5.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		if (RemoveAfterTrigger)
		{
			num ^= RemoveAfterTrigger.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (IconBg.Length != 0)
		{
			num ^= IconBg.GetHashCode();
		}
		if (BufSpine.Length != 0)
		{
			num ^= BufSpine.GetHashCode();
		}
		if (BufSpineProperty != 0)
		{
			num ^= BufSpineProperty.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (FuncType != TearlessGateBufFuncType.TearlessGateBufFuncType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)FuncType);
		}
		ActiveCondIds_.WriteTo(_1, _repeated_ActiveCondIds_codec);
		if (StageType != TearlessGateStageType.TearlessGateStageType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)StageType);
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
		if (P3 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(P3);
		}
		if (P4 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(P4);
		}
		if (P5 != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(P5);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		if (RemoveAfterTrigger)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(RemoveAfterTrigger);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(Icon);
		}
		if (IconBg.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(IconBg);
		}
		if (BufSpine.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(BufSpine);
		}
		if (BufSpineProperty != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(BufSpineProperty);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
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
		if (FuncType != TearlessGateBufFuncType.TearlessGateBufFuncType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		num += ActiveCondIds_.CalculateSize(_repeated_ActiveCondIds_codec);
		if (StageType != TearlessGateStageType.TearlessGateStageType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StageType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (P4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P4);
		}
		if (P5 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P5);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		if (RemoveAfterTrigger)
		{
			num += 2;
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (IconBg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconBg);
		}
		if (BufSpine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BufSpine);
		}
		if (BufSpineProperty != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BufSpineProperty);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateBufInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FuncType != TearlessGateBufFuncType.TearlessGateBufFuncType_None)
		{
			FuncType = _1.FuncType;
		}
		if (ActiveCondIds_ == CommonFields.DefaultInts)
		{
			ActiveCondIds_ = CommonFields.TempInts;
			ActiveCondIds_.Add(_1.ActiveCondIds_);
			if (ActiveCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActiveCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActiveCondIds_.Add(_1.ActiveCondIds_);
		}
		if (_1.StageType != TearlessGateStageType.TearlessGateStageType_None)
		{
			StageType = _1.StageType;
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (_1.P3 != 0)
		{
			P3 = _1.P3;
		}
		if (_1.P4 != 0)
		{
			P4 = _1.P4;
		}
		if (_1.P5 != 0)
		{
			P5 = _1.P5;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (_1.RemoveAfterTrigger)
		{
			RemoveAfterTrigger = _1.RemoveAfterTrigger;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.IconBg.Length != 0)
		{
			IconBg = _1.IconBg;
		}
		if (_1.BufSpine.Length != 0)
		{
			BufSpine = _1.BufSpine;
		}
		if (_1.BufSpineProperty != 0)
		{
			BufSpineProperty = _1.BufSpineProperty;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				FuncType_ = (TearlessGateBufFuncType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ActiveCondIds_ == CommonFields.DefaultInts)
				{
					ActiveCondIds_ = CommonFields.TempInts;
					ActiveCondIds_.AddEntriesFrom(_1, _repeated_ActiveCondIds_codec);
					if (ActiveCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActiveCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActiveCondIds_.AddEntriesFrom(_1, _repeated_ActiveCondIds_codec);
				}
				break;
			case 40u:
				StageType_ = (TearlessGateStageType)_1.ReadEnum();
				break;
			case 48u:
				P1 = _1.ReadInt32();
				break;
			case 56u:
				P2 = _1.ReadInt32();
				break;
			case 64u:
				P3 = _1.ReadInt32();
				break;
			case 72u:
				P4 = _1.ReadInt32();
				break;
			case 80u:
				P5 = _1.ReadInt32();
				break;
			case 90u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 96u:
				RemoveAfterTrigger = _1.ReadBool();
				break;
			case 106u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 114u:
				IconBg = string.Intern(_1.ReadString());
				break;
			case 122u:
				BufSpine = string.Intern(_1.ReadString());
				break;
			case 128u:
				BufSpineProperty = _1.ReadInt32();
				break;
			case 138u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
