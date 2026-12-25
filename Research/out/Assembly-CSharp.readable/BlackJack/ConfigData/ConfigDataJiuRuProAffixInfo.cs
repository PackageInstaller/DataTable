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
	public ConfigDataJiuRuProAffixInfo(ConfigDataJiuRuProAffixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AffixTarget_ = p1.AffixTarget_;
		AffixType_ = p1.AffixType_;
		AffixIds_ = p1.AffixIds_.Clone();
		Icon_ = p1.Icon_;
		StateName_ = p1.StateName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixInfo Clone()
	{
		return new ConfigDataJiuRuProAffixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProAffixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProAffixInfo p1)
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
		if (AffixTarget != p1.AffixTarget)
		{
			return false;
		}
		if (AffixType != p1.AffixType)
		{
			return false;
		}
		if (!AffixIds_.Equals(p1.AffixIds_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (StateName != p1.StateName)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (AffixTarget != JiuRuProAffixTarget.JiuRuProAffixTarget_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)AffixTarget);
		}
		if (AffixType != JiuRuProAffixType.JiuRuProAffixType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)AffixType);
		}
		AffixIds_.WriteTo(p1, _repeated_AffixIds_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (StateName.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(StateName);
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
	public void MergeFrom(ConfigDataJiuRuProAffixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.AffixTarget != JiuRuProAffixTarget.JiuRuProAffixTarget_Unknow)
		{
			AffixTarget = p1.AffixTarget;
		}
		if (p1.AffixType != JiuRuProAffixType.JiuRuProAffixType_Unknow)
		{
			AffixType = p1.AffixType;
		}
		if (AffixIds_ == CommonFields.DefaultInts)
		{
			AffixIds_ = CommonFields.TempInts;
			AffixIds_.Add(p1.AffixIds_);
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
			AffixIds_.Add(p1.AffixIds_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.StateName.Length != 0)
		{
			StateName = p1.StateName;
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
				AffixTarget_ = (JiuRuProAffixTarget)p1.ReadEnum();
				break;
			case 32u:
				AffixType_ = (JiuRuProAffixType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (AffixIds_ == CommonFields.DefaultInts)
				{
					AffixIds_ = CommonFields.TempInts;
					AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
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
					AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
				}
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 58u:
				StateName = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
