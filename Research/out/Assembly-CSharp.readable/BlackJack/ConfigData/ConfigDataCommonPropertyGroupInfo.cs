using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCommonPropertyGroupInfo : IMessage<ConfigDataCommonPropertyGroupInfo>, IMessage, IEquatable<ConfigDataCommonPropertyGroupInfo>, IDeepCloneable<ConfigDataCommonPropertyGroupInfo>
{
	private static readonly MessageParser<ConfigDataCommonPropertyGroupInfo> _parser = new MessageParser<ConfigDataCommonPropertyGroupInfo>(() => new ConfigDataCommonPropertyGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PropertiesFieldNumber = 3;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(26u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCommonPropertyGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCommonPropertyGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public ConfigDataCommonPropertyGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCommonPropertyGroupInfo(ConfigDataCommonPropertyGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Properties_ = p1.Properties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCommonPropertyGroupInfo Clone()
	{
		return new ConfigDataCommonPropertyGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCommonPropertyGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCommonPropertyGroupInfo p1)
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
		if (!Properties_.Equals(p1.Properties_))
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
		num ^= Properties_.GetHashCode();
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
		Properties_.WriteTo(p1, _repeated_Properties_codec);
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
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCommonPropertyGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(p1.Properties_);
			if (Properties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Properties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Properties_.Add(p1.Properties_);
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
			case 26u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
					if (Properties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Properties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
				}
				break;
			}
		}
	}
}
