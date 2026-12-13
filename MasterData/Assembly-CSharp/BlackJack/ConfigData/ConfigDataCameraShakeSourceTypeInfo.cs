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
	public ConfigDataCameraShakeSourceTypeInfo(ConfigDataCameraShakeSourceTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Params_ = _1.Params_.Clone();
		IncludeZ_ = _1.IncludeZ_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCameraShakeSourceTypeInfo Clone()
	{
		return new ConfigDataCameraShakeSourceTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCameraShakeSourceTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCameraShakeSourceTypeInfo _1)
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
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (IncludeZ != _1.IncludeZ)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (IncludeZ)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IncludeZ);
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
	public void MergeFrom(ConfigDataCameraShakeSourceTypeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Params_ == CommonFields.DefaultConfigParamss)
		{
			Params_ = CommonFields.TempConfigParamss;
			Params_.Add(_1.Params_);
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
			Params_.Add(_1.Params_);
		}
		if (_1.IncludeZ)
		{
			IncludeZ = _1.IncludeZ;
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
			case 26u:
				if (Params_ == CommonFields.DefaultConfigParamss)
				{
					Params_ = CommonFields.TempConfigParamss;
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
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
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				}
				break;
			case 32u:
				IncludeZ = _1.ReadBool();
				break;
			}
		}
	}
}
