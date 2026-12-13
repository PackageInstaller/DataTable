using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStarStepTemplateInfo : IMessage<ConfigDataStarStepTemplateInfo>, IMessage, IEquatable<ConfigDataStarStepTemplateInfo>, IDeepCloneable<ConfigDataStarStepTemplateInfo>
{
	private static readonly MessageParser<ConfigDataStarStepTemplateInfo> _parser = new MessageParser<ConfigDataStarStepTemplateInfo>(() => new ConfigDataStarStepTemplateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TemplateIdFieldNumber = 3;

	private int TemplateId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int PropertiesFieldNumber = 5;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(42u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStarStepTemplateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStarStepTemplateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TemplateId
	{
		get
		{
			return TemplateId_;
		}
		set
		{
			TemplateId_ = value;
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
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public ConfigDataStarStepTemplateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStarStepTemplateInfo(ConfigDataStarStepTemplateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TemplateId_ = _1.TemplateId_;
		Level_ = _1.Level_;
		Properties_ = _1.Properties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarStepTemplateInfo Clone()
	{
		return new ConfigDataStarStepTemplateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStarStepTemplateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarStepTemplateInfo _1)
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
		if (TemplateId != _1.TemplateId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!Properties_.Equals(_1.Properties_))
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
		if (TemplateId != 0)
		{
			num ^= TemplateId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (TemplateId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TemplateId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		Properties_.WriteTo(_1, _repeated_Properties_codec);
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
		if (TemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TemplateId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStarStepTemplateInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TemplateId != 0)
		{
			TemplateId = _1.TemplateId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(_1.Properties_);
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
			Properties_.Add(_1.Properties_);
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
				TemplateId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 42u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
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
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
				}
				break;
			}
		}
	}
}
