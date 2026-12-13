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

	public string NameDesc => ConfigDataUtils._0024MGb(NameDescStrKey);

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

	public string BuffDesc => ConfigDataUtils._0024MGb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufLevelInfo(ConfigDataEnclosureBufLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BuffList_ = _1.BuffList_.Clone();
		Icon_ = _1.Icon_;
		UIEffectPath_ = _1.UIEffectPath_;
		NameDescStrKey_ = _1.NameDescStrKey_;
		BuffDescStrKey_ = _1.BuffDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEnclosureBufLevelInfo Clone()
	{
		return new ConfigDataEnclosureBufLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEnclosureBufLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEnclosureBufLevelInfo _1)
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
		if (!BuffList_.Equals(_1.BuffList_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (UIEffectPath != _1.UIEffectPath)
		{
			return false;
		}
		if (NameDescStrKey != _1.NameDescStrKey)
		{
			return false;
		}
		if (BuffDescStrKey != _1.BuffDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		BuffList_.WriteTo(_1, _repeated_BuffList_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Icon);
		}
		if (UIEffectPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(UIEffectPath);
		}
		if (NameDescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameDescStrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(BuffDescStrKey);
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
	public void MergeFrom(ConfigDataEnclosureBufLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BuffList_ == CommonFields.DefaultInts)
		{
			BuffList_ = CommonFields.TempInts;
			BuffList_.Add(_1.BuffList_);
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
			BuffList_.Add(_1.BuffList_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.UIEffectPath.Length != 0)
		{
			UIEffectPath = _1.UIEffectPath;
		}
		if (_1.NameDescStrKey.Length != 0)
		{
			NameDescStrKey = _1.NameDescStrKey;
		}
		if (_1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = _1.BuffDescStrKey;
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
				if (BuffList_ == CommonFields.DefaultInts)
				{
					BuffList_ = CommonFields.TempInts;
					BuffList_.AddEntriesFrom(_1, _repeated_BuffList_codec);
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
					BuffList_.AddEntriesFrom(_1, _repeated_BuffList_codec);
				}
				break;
			case 34u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 42u:
				UIEffectPath = string.Intern(_1.ReadString());
				break;
			case 50u:
				NameDescStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				BuffDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
