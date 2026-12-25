using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoActivityConditionInfo : IMessage<ConfigDataFaBaoActivityConditionInfo>, IMessage, IEquatable<ConfigDataFaBaoActivityConditionInfo>, IDeepCloneable<ConfigDataFaBaoActivityConditionInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoActivityConditionInfo> _parser = new MessageParser<ConfigDataFaBaoActivityConditionInfo>(() => new ConfigDataFaBaoActivityConditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int ActivityModeFieldNumber = 4;

	private FaBaoActivityModeType ActivityMode_;

	public const int ParamsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoActivityConditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoActivityConditionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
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
	public ConfigDataFaBaoActivityConditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoActivityConditionInfo(ConfigDataFaBaoActivityConditionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		ActivityMode_ = p1.ActivityMode_;
		Params_ = p1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoActivityConditionInfo Clone()
	{
		return new ConfigDataFaBaoActivityConditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoActivityConditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoActivityConditionInfo p1)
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
		if (ActivityId != p1.ActivityId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num ^= ActivityMode.GetHashCode();
		}
		num ^= Params_.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ActivityMode);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityMode);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoActivityConditionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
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
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
				ActivityMode_ = (FaBaoActivityModeType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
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
			}
		}
	}
}
