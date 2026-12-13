using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerChooseEventInfo : IMessage<ConfigDataClimbTowerChooseEventInfo>, IMessage, IEquatable<ConfigDataClimbTowerChooseEventInfo>, IDeepCloneable<ConfigDataClimbTowerChooseEventInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerChooseEventInfo> _parser = new MessageParser<ConfigDataClimbTowerChooseEventInfo>(() => new ConfigDataClimbTowerChooseEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChooseEffectListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ChooseEffectList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ChooseEffectList_ = CommonFields.DefaultInts;

	public const int ChooseSpineFieldNumber = 4;

	private int ChooseSpine_;

	public const int IconFieldNumber = 5;

	private string Icon_ = "";

	public const int TitleStrKeyFieldNumber = 6;

	private string TitleStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 7;

	private string DescriptionStrKey_ = "";

	public const int ChooseString1StrKeyFieldNumber = 8;

	private string ChooseString1StrKey_ = "";

	public const int ChooseString2StrKeyFieldNumber = 9;

	private string ChooseString2StrKey_ = "";

	public const int ChooseString3StrKeyFieldNumber = 10;

	private string ChooseString3StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerChooseEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerChooseEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ChooseEffectList => ChooseEffectList_;

	[DebuggerNonUserCode]
	public int ChooseSpine
	{
		get
		{
			return ChooseSpine_;
		}
		set
		{
			ChooseSpine_ = value;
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
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public string ChooseString1StrKey
	{
		get
		{
			return ChooseString1StrKey_;
		}
		set
		{
			ChooseString1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChooseString1 => ConfigDataUtils._0024MGb(ChooseString1StrKey);

	[DebuggerNonUserCode]
	public string ChooseString2StrKey
	{
		get
		{
			return ChooseString2StrKey_;
		}
		set
		{
			ChooseString2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChooseString2 => ConfigDataUtils._0024MGb(ChooseString2StrKey);

	[DebuggerNonUserCode]
	public string ChooseString3StrKey
	{
		get
		{
			return ChooseString3StrKey_;
		}
		set
		{
			ChooseString3StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChooseString3 => ConfigDataUtils._0024MGb(ChooseString3StrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerChooseEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerChooseEventInfo(ConfigDataClimbTowerChooseEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChooseEffectList_ = _1.ChooseEffectList_.Clone();
		ChooseSpine_ = _1.ChooseSpine_;
		Icon_ = _1.Icon_;
		TitleStrKey_ = _1.TitleStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		ChooseString1StrKey_ = _1.ChooseString1StrKey_;
		ChooseString2StrKey_ = _1.ChooseString2StrKey_;
		ChooseString3StrKey_ = _1.ChooseString3StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerChooseEventInfo Clone()
	{
		return new ConfigDataClimbTowerChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerChooseEventInfo _1)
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
		if (!ChooseEffectList_.Equals(_1.ChooseEffectList_))
		{
			return false;
		}
		if (ChooseSpine != _1.ChooseSpine)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
		{
			return false;
		}
		if (ChooseString1StrKey != _1.ChooseString1StrKey)
		{
			return false;
		}
		if (ChooseString2StrKey != _1.ChooseString2StrKey)
		{
			return false;
		}
		if (ChooseString3StrKey != _1.ChooseString3StrKey)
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
		num ^= ChooseEffectList_.GetHashCode();
		if (ChooseSpine != 0)
		{
			num ^= ChooseSpine.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
		if (ChooseString1StrKey.Length != 0)
		{
			num ^= ChooseString1StrKey.GetHashCode();
		}
		if (ChooseString2StrKey.Length != 0)
		{
			num ^= ChooseString2StrKey.GetHashCode();
		}
		if (ChooseString3StrKey.Length != 0)
		{
			num ^= ChooseString3StrKey.GetHashCode();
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
		ChooseEffectList_.WriteTo(_1, _repeated_ChooseEffectList_codec);
		if (ChooseSpine != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChooseSpine);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Icon);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescriptionStrKey);
		}
		if (ChooseString1StrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ChooseString1StrKey);
		}
		if (ChooseString2StrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(ChooseString2StrKey);
		}
		if (ChooseString3StrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(ChooseString3StrKey);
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
		num += ChooseEffectList_.CalculateSize(_repeated_ChooseEffectList_codec);
		if (ChooseSpine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChooseSpine);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (ChooseString1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChooseString1StrKey);
		}
		if (ChooseString2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChooseString2StrKey);
		}
		if (ChooseString3StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChooseString3StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerChooseEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ChooseEffectList_ == CommonFields.DefaultInts)
		{
			ChooseEffectList_ = CommonFields.TempInts;
			ChooseEffectList_.Add(_1.ChooseEffectList_);
			if (ChooseEffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChooseEffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChooseEffectList_.Add(_1.ChooseEffectList_);
		}
		if (_1.ChooseSpine != 0)
		{
			ChooseSpine = _1.ChooseSpine;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
		}
		if (_1.ChooseString1StrKey.Length != 0)
		{
			ChooseString1StrKey = _1.ChooseString1StrKey;
		}
		if (_1.ChooseString2StrKey.Length != 0)
		{
			ChooseString2StrKey = _1.ChooseString2StrKey;
		}
		if (_1.ChooseString3StrKey.Length != 0)
		{
			ChooseString3StrKey = _1.ChooseString3StrKey;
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
			case 26u:
				if (ChooseEffectList_ == CommonFields.DefaultInts)
				{
					ChooseEffectList_ = CommonFields.TempInts;
					ChooseEffectList_.AddEntriesFrom(_1, _repeated_ChooseEffectList_codec);
					if (ChooseEffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChooseEffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChooseEffectList_.AddEntriesFrom(_1, _repeated_ChooseEffectList_codec);
				}
				break;
			case 32u:
				ChooseSpine = _1.ReadInt32();
				break;
			case 42u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 50u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				ChooseString1StrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				ChooseString2StrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				ChooseString3StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
