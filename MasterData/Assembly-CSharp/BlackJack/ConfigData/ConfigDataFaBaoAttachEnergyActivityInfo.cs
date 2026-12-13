using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoAttachEnergyActivityInfo : IMessage<ConfigDataFaBaoAttachEnergyActivityInfo>, IMessage, IEquatable<ConfigDataFaBaoAttachEnergyActivityInfo>, IDeepCloneable<ConfigDataFaBaoAttachEnergyActivityInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoAttachEnergyActivityInfo> _parser = new MessageParser<ConfigDataFaBaoAttachEnergyActivityInfo>(() => new ConfigDataFaBaoAttachEnergyActivityInfo());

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

	public const int StartHoursFieldNumber = 6;

	private int StartHours_;

	public const int EndHoursFieldNumber = 7;

	private int EndHours_;

	public const int AttachEnergyIdFieldNumber = 8;

	private int AttachEnergyId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoAttachEnergyActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoAttachEnergyActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StartHours
	{
		get
		{
			return StartHours_;
		}
		set
		{
			StartHours_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndHours
	{
		get
		{
			return EndHours_;
		}
		set
		{
			EndHours_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttachEnergyId
	{
		get
		{
			return AttachEnergyId_;
		}
		set
		{
			AttachEnergyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyActivityInfo(ConfigDataFaBaoAttachEnergyActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		ActivityMode_ = _1.ActivityMode_;
		Params_ = _1.Params_.Clone();
		StartHours_ = _1.StartHours_;
		EndHours_ = _1.EndHours_;
		AttachEnergyId_ = _1.AttachEnergyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoAttachEnergyActivityInfo Clone()
	{
		return new ConfigDataFaBaoAttachEnergyActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoAttachEnergyActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoAttachEnergyActivityInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (ActivityMode != _1.ActivityMode)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (StartHours != _1.StartHours)
		{
			return false;
		}
		if (EndHours != _1.EndHours)
		{
			return false;
		}
		if (AttachEnergyId != _1.AttachEnergyId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num ^= ActivityMode.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (StartHours != 0)
		{
			num ^= StartHours.GetHashCode();
		}
		if (EndHours != 0)
		{
			num ^= EndHours.GetHashCode();
		}
		if (AttachEnergyId != 0)
		{
			num ^= AttachEnergyId.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ActivityMode);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (StartHours != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StartHours);
		}
		if (EndHours != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EndHours);
		}
		if (AttachEnergyId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(AttachEnergyId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityMode);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (StartHours != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartHours);
		}
		if (EndHours != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndHours);
		}
		if (AttachEnergyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttachEnergyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoAttachEnergyActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.ActivityMode != FaBaoActivityModeType.FaBaoActivityModeType_Unknow)
		{
			ActivityMode = _1.ActivityMode;
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(_1.Params_);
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
			Params_.Add(_1.Params_);
		}
		if (_1.StartHours != 0)
		{
			StartHours = _1.StartHours;
		}
		if (_1.EndHours != 0)
		{
			EndHours = _1.EndHours;
		}
		if (_1.AttachEnergyId != 0)
		{
			AttachEnergyId = _1.AttachEnergyId;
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
				ActivityMode_ = (FaBaoActivityModeType)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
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
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				}
				break;
			case 48u:
				StartHours = _1.ReadInt32();
				break;
			case 56u:
				EndHours = _1.ReadInt32();
				break;
			case 64u:
				AttachEnergyId = _1.ReadInt32();
				break;
			}
		}
	}
}
