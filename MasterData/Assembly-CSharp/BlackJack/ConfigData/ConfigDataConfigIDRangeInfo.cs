using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataConfigIDRangeInfo : IMessage<ConfigDataConfigIDRangeInfo>, IMessage, IEquatable<ConfigDataConfigIDRangeInfo>, IDeepCloneable<ConfigDataConfigIDRangeInfo>
{
	private static readonly MessageParser<ConfigDataConfigIDRangeInfo> _parser = new MessageParser<ConfigDataConfigIDRangeInfo>(() => new ConfigDataConfigIDRangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 1;

	private int ID_;

	public const int ConfigObjectNameFieldNumber = 2;

	private string ConfigObjectName_ = "";

	public const int ConfigIDRangeFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ConfigIDRange_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ConfigIDRange_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataConfigIDRangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataConfigIDRangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ConfigObjectName
	{
		get
		{
			return ConfigObjectName_;
		}
		set
		{
			ConfigObjectName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ConfigIDRange => ConfigIDRange_;

	[DebuggerNonUserCode]
	public ConfigDataConfigIDRangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataConfigIDRangeInfo(ConfigDataConfigIDRangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ConfigObjectName_ = _1.ConfigObjectName_;
		ConfigIDRange_ = _1.ConfigIDRange_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataConfigIDRangeInfo Clone()
	{
		return new ConfigDataConfigIDRangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataConfigIDRangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataConfigIDRangeInfo _1)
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
		if (ConfigObjectName != _1.ConfigObjectName)
		{
			return false;
		}
		if (!ConfigIDRange_.Equals(_1.ConfigIDRange_))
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
		if (ConfigObjectName.Length != 0)
		{
			num ^= ConfigObjectName.GetHashCode();
		}
		num ^= ConfigIDRange_.GetHashCode();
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
			_1.WriteRawTag(8);
			_1.WriteInt32(ID);
		}
		if (ConfigObjectName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ConfigObjectName);
		}
		ConfigIDRange_.WriteTo(_1, _repeated_ConfigIDRange_codec);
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
		if (ConfigObjectName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ConfigObjectName);
		}
		num += ConfigIDRange_.CalculateSize(_repeated_ConfigIDRange_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataConfigIDRangeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ConfigObjectName.Length != 0)
		{
			ConfigObjectName = _1.ConfigObjectName;
		}
		if (ConfigIDRange_ == CommonFields.DefaultInts)
		{
			ConfigIDRange_ = CommonFields.TempInts;
			ConfigIDRange_.Add(_1.ConfigIDRange_);
			if (ConfigIDRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ConfigIDRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ConfigIDRange_.Add(_1.ConfigIDRange_);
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
			case 8u:
				ID = _1.ReadInt32();
				break;
			case 18u:
				ConfigObjectName = string.Intern(_1.ReadString());
				break;
			case 24u:
			case 26u:
				if (ConfigIDRange_ == CommonFields.DefaultInts)
				{
					ConfigIDRange_ = CommonFields.TempInts;
					ConfigIDRange_.AddEntriesFrom(_1, _repeated_ConfigIDRange_codec);
					if (ConfigIDRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ConfigIDRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ConfigIDRange_.AddEntriesFrom(_1, _repeated_ConfigIDRange_codec);
				}
				break;
			}
		}
	}
}
