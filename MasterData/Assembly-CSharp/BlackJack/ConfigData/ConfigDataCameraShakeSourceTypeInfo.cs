using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCameraShakeSourceTypeInfo : IMessage<ConfigDataCameraShakeSourceTypeInfo>, IMessage, IEquatable<ConfigDataCameraShakeSourceTypeInfo>, IDeepCloneable<ConfigDataCameraShakeSourceTypeInfo>
{
	private static readonly MessageParser<ConfigDataCameraShakeSourceTypeInfo> _parser = new MessageParser<ConfigDataCameraShakeSourceTypeInfo>(() => new ConfigDataCameraShakeSourceTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ParamsFieldNumber = 3;

	private static readonly FieldCodec<ConfigParams> _repeated_Params_codec = FieldCodec.ForMessage(26u, ConfigParams.Parser);

	private RepeatedField<ConfigParams> Params_ = CommonFields.DefaultConfigParamss;

	public const int IncludeZFieldNumber = 4;

	private bool IncludeZ_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCameraShakeSourceTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCameraShakeSourceTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConfigParams> Params => Params_;

	[DebuggerNonUserCode]
	public bool IncludeZ
	{
		get
		{
			return IncludeZ_;
		}
		set
		{
			IncludeZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeSourceTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeSourceTypeInfo(ConfigDataCameraShakeSourceTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Params_ = p1.Params_.Clone();
		IncludeZ_ = p1.IncludeZ_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeSourceTypeInfo Clone()
	{
		return new ConfigDataCameraShakeSourceTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCameraShakeSourceTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCameraShakeSourceTypeInfo p1)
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
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		if (IncludeZ != p1.IncludeZ)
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
		num ^= Params_.GetHashCode();
		if (IncludeZ)
		{
			num ^= IncludeZ.GetHashCode();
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
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (IncludeZ)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IncludeZ);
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
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (IncludeZ)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCameraShakeSourceTypeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Params_ == CommonFields.DefaultConfigParamss)
		{
			Params_ = CommonFields.TempConfigParamss;
			Params_.Add(p1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempConfigParamss = new RepeatedField<ConfigParams>();
			}
			else
			{
				Params_ = CommonFields.DefaultConfigParamss;
			}
		}
		else
		{
			Params_.Add(p1.Params_);
		}
		if (p1.IncludeZ)
		{
			IncludeZ = p1.IncludeZ;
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
				if (Params_ == CommonFields.DefaultConfigParamss)
				{
					Params_ = CommonFields.TempConfigParamss;
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempConfigParamss = new RepeatedField<ConfigParams>();
					}
					else
					{
						Params_ = CommonFields.DefaultConfigParamss;
					}
				}
				else
				{
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				}
				break;
			case 32u:
				IncludeZ = p1.ReadBool();
				break;
			}
		}
	}
}
