using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProAffixInfo : IMessage<ConfigDataJiuRuProAffixInfo>, IMessage, IEquatable<ConfigDataJiuRuProAffixInfo>, IDeepCloneable<ConfigDataJiuRuProAffixInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProAffixInfo> _parser = new MessageParser<ConfigDataJiuRuProAffixInfo>(() => new ConfigDataJiuRuProAffixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AffixTargetFieldNumber = 3;

	private JiuRuProAffixTarget AffixTarget_;

	public const int AffixTypeFieldNumber = 4;

	private JiuRuProAffixType AffixType_;

	public const int AffixIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AffixIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> AffixIds_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int StateNameFieldNumber = 7;

	private string StateName_ = "";

	public string Name
	{
		get
		{
			if (AffixType == JiuRuProAffixType.JiuRuProAffixType_Assist)
			{
				return ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(AffixIds.GetValueSafely(0, 0))?.AssistName;
			}
			return null;
		}
	}

	public string Desc
	{
		get
		{
			if (AffixType == JiuRuProAffixType.JiuRuProAffixType_Assist)
			{
				return ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(AffixIds.GetValueSafely(0, 0))?.AssistDesc;
			}
			return null;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProAffixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProAffixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JiuRuProAffixTarget AffixTarget
	{
		get
		{
			return AffixTarget_;
		}
		set
		{
			AffixTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuRuProAffixType AffixType
	{
		get
		{
			return AffixType_;
		}
		set
		{
			AffixType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIds => AffixIds_;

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
	public string StateName
	{
		get
		{
			return StateName_;
		}
		set
		{
			StateName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixInfo(ConfigDataJiuRuProAffixInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AffixTarget_ = _1.AffixTarget_;
		AffixType_ = _1.AffixType_;
		AffixIds_ = _1.AffixIds_.Clone();
		Icon_ = _1.Icon_;
		StateName_ = _1.StateName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixInfo Clone()
	{
		return new ConfigDataJiuRuProAffixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuRuProAffixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProAffixInfo _1)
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
		if (AffixTarget != _1.AffixTarget)
		{
			return false;
		}
		if (AffixType != _1.AffixType)
		{
			return false;
		}
		if (!AffixIds_.Equals(_1.AffixIds_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (StateName != _1.StateName)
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
		if (AffixTarget != JiuRuProAffixTarget.JiuRuProAffixTarget_Unknow)
		{
			num ^= AffixTarget.GetHashCode();
		}
		if (AffixType != JiuRuProAffixType.JiuRuProAffixType_Unknow)
		{
			num ^= AffixType.GetHashCode();
		}
		num ^= AffixIds_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (StateName.Length != 0)
		{
			num ^= StateName.GetHashCode();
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
		if (AffixTarget != JiuRuProAffixTarget.JiuRuProAffixTarget_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)AffixTarget);
		}
		if (AffixType != JiuRuProAffixType.JiuRuProAffixType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)AffixType);
		}
		AffixIds_.WriteTo(_1, _repeated_AffixIds_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (StateName.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(StateName);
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
		if (AffixTarget != JiuRuProAffixTarget.JiuRuProAffixTarget_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AffixTarget);
		}
		if (AffixType != JiuRuProAffixType.JiuRuProAffixType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AffixType);
		}
		num += AffixIds_.CalculateSize(_repeated_AffixIds_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (StateName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StateName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProAffixInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.AffixTarget != JiuRuProAffixTarget.JiuRuProAffixTarget_Unknow)
		{
			AffixTarget = _1.AffixTarget;
		}
		if (_1.AffixType != JiuRuProAffixType.JiuRuProAffixType_Unknow)
		{
			AffixType = _1.AffixType;
		}
		if (AffixIds_ == CommonFields.DefaultInts)
		{
			AffixIds_ = CommonFields.TempInts;
			AffixIds_.Add(_1.AffixIds_);
			if (AffixIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixIds_.Add(_1.AffixIds_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.StateName.Length != 0)
		{
			StateName = _1.StateName;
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
				AffixTarget_ = (JiuRuProAffixTarget)_1.ReadEnum();
				break;
			case 32u:
				AffixType_ = (JiuRuProAffixType)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (AffixIds_ == CommonFields.DefaultInts)
				{
					AffixIds_ = CommonFields.TempInts;
					AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
					if (AffixIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
				}
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				StateName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
