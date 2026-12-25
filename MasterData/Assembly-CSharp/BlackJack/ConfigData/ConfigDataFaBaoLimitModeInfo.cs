using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoLimitModeInfo : IMessage<ConfigDataFaBaoLimitModeInfo>, IMessage, IEquatable<ConfigDataFaBaoLimitModeInfo>, IDeepCloneable<ConfigDataFaBaoLimitModeInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoLimitModeInfo> _parser = new MessageParser<ConfigDataFaBaoLimitModeInfo>(() => new ConfigDataFaBaoLimitModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityModeFieldNumber = 3;

	private FaBaoActivityModeType ActivityMode_;

	public const int ParamsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoLimitModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoLimitModeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FaBaoActivityModeType ActivityMode
	{
		get
		{
			return ActivityMode_;
		}
		set
		{
			ActivityMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLimitModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLimitModeInfo(ConfigDataFaBaoLimitModeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityMode_ = p1.ActivityMode_;
		Params_ = p1.Params_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLimitModeInfo Clone()
	{
		return new ConfigDataFaBaoLimitModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoLimitModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLimitModeInfo p1)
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
		if (ActivityMode != p1.ActivityMode)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num ^= ActivityMode.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActivityMode);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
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
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityMode);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoLimitModeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			ActivityMode = p1.ActivityMode;
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(p1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Params_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Params_.Add(p1.Params_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				ActivityMode_ = (FaBaoActivityModeType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Params_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
