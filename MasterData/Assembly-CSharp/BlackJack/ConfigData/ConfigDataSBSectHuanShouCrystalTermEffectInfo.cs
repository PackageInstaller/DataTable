using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalTermEffectInfo : IMessage<ConfigDataSBSectHuanShouCrystalTermEffectInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalTermEffectInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalTermEffectInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalTermEffectInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalTermEffectInfo>(() => new ConfigDataSBSectHuanShouCrystalTermEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PropertyValueFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PropertyValue_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PropertyValue_ = CommonFields.DefaultInts;

	public const int BuffListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BuffList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> BuffList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalTermEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalTermEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PropertyValue => PropertyValue_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BuffList => BuffList_;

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermEffectInfo(ConfigDataSBSectHuanShouCrystalTermEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PropertyValue_ = _1.PropertyValue_.Clone();
		BuffList_ = _1.BuffList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermEffectInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalTermEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalTermEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalTermEffectInfo _1)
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
		if (!PropertyValue_.Equals(_1.PropertyValue_))
		{
			return false;
		}
		if (!BuffList_.Equals(_1.BuffList_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		num ^= PropertyValue_.GetHashCode();
		num ^= BuffList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		PropertyValue_.WriteTo(_1, _repeated_PropertyValue_codec);
		BuffList_.WriteTo(_1, _repeated_BuffList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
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
		num += PropertyValue_.CalculateSize(_repeated_PropertyValue_codec);
		num += BuffList_.CalculateSize(_repeated_BuffList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalTermEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PropertyValue_ == CommonFields.DefaultInts)
		{
			PropertyValue_ = CommonFields.TempInts;
			PropertyValue_.Add(_1.PropertyValue_);
			if (PropertyValue_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PropertyValue_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PropertyValue_.Add(_1.PropertyValue_);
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
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				if (PropertyValue_ == CommonFields.DefaultInts)
				{
					PropertyValue_ = CommonFields.TempInts;
					PropertyValue_.AddEntriesFrom(_1, _repeated_PropertyValue_codec);
					if (PropertyValue_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PropertyValue_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PropertyValue_.AddEntriesFrom(_1, _repeated_PropertyValue_codec);
				}
				break;
			case 32u:
			case 34u:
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
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
