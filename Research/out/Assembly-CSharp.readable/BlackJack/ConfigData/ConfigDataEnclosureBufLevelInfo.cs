using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEnclosureBufLevelInfo : IMessage<ConfigDataEnclosureBufLevelInfo>, IMessage, IEquatable<ConfigDataEnclosureBufLevelInfo>, IDeepCloneable<ConfigDataEnclosureBufLevelInfo>
{
	private static readonly MessageParser<ConfigDataEnclosureBufLevelInfo> _parser = new MessageParser<ConfigDataEnclosureBufLevelInfo>(() => new ConfigDataEnclosureBufLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BuffListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BuffList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BuffList_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 4;

	private string Icon_ = "";

	public const int UIEffectPathFieldNumber = 5;

	private string UIEffectPath_ = "";

	public const int NameDescStrKeyFieldNumber = 6;

	private string NameDescStrKey_ = "";

	public const int BuffDescStrKeyFieldNumber = 7;

	private string BuffDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEnclosureBufLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEnclosureBufLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BuffList => BuffList_;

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
	public string UIEffectPath
	{
		get
		{
			return UIEffectPath_;
		}
		set
		{
			UIEffectPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameDescStrKey
	{
		get
		{
			return NameDescStrKey_;
		}
		set
		{
			NameDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NameDesc => ConfigDataUtils._0024Shb(NameDescStrKey);

	[DebuggerNonUserCode]
	public string BuffDescStrKey
	{
		get
		{
			return BuffDescStrKey_;
		}
		set
		{
			BuffDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffDesc => ConfigDataUtils._0024Shb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufLevelInfo(ConfigDataEnclosureBufLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BuffList_ = p1.BuffList_.Clone();
		Icon_ = p1.Icon_;
		UIEffectPath_ = p1.UIEffectPath_;
		NameDescStrKey_ = p1.NameDescStrKey_;
		BuffDescStrKey_ = p1.BuffDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufLevelInfo Clone()
	{
		return new ConfigDataEnclosureBufLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEnclosureBufLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEnclosureBufLevelInfo p1)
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
		if (!BuffList_.Equals(p1.BuffList_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (UIEffectPath != p1.UIEffectPath)
		{
			return false;
		}
		if (NameDescStrKey != p1.NameDescStrKey)
		{
			return false;
		}
		if (BuffDescStrKey != p1.BuffDescStrKey)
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
		num ^= BuffList_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (UIEffectPath.Length != 0)
		{
			num ^= UIEffectPath.GetHashCode();
		}
		if (NameDescStrKey.Length != 0)
		{
			num ^= NameDescStrKey.GetHashCode();
		}
		if (BuffDescStrKey.Length != 0)
		{
			num ^= BuffDescStrKey.GetHashCode();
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
		BuffList_.WriteTo(p1, _repeated_BuffList_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Icon);
		}
		if (UIEffectPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(UIEffectPath);
		}
		if (NameDescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(BuffDescStrKey);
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
		num += BuffList_.CalculateSize(_repeated_BuffList_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (UIEffectPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UIEffectPath);
		}
		if (NameDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuffDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEnclosureBufLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BuffList_ == CommonFields.DefaultInts)
		{
			BuffList_ = CommonFields.TempInts;
			BuffList_.Add(p1.BuffList_);
			if (BuffList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BuffList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BuffList_.Add(p1.BuffList_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.UIEffectPath.Length != 0)
		{
			UIEffectPath = p1.UIEffectPath;
		}
		if (p1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = p1.NameDescStrKey;
		}
		if (p1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = p1.BuffDescStrKey;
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
			case 26u:
				if (BuffList_ == CommonFields.DefaultInts)
				{
					BuffList_ = CommonFields.TempInts;
					BuffList_.AddEntriesFrom(p1, _repeated_BuffList_codec);
					if (BuffList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BuffList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BuffList_.AddEntriesFrom(p1, _repeated_BuffList_codec);
				}
				break;
			case 34u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 42u:
				UIEffectPath = string.Intern(p1.ReadString());
				break;
			case 50u:
				NameDescStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				BuffDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
