using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuTalismanTaskInfo : IMessage<ConfigDataSixXuanXuTalismanTaskInfo>, IMessage, IEquatable<ConfigDataSixXuanXuTalismanTaskInfo>, IDeepCloneable<ConfigDataSixXuanXuTalismanTaskInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuTalismanTaskInfo> _parser = new MessageParser<ConfigDataSixXuanXuTalismanTaskInfo>(() => new ConfigDataSixXuanXuTalismanTaskInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TaskTypeFieldNumber = 3;

	private TalismanTaskType TaskType_;

	public const int ParamsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	public const int ProgressScopeFieldNumber = 5;

	private TalismanTaskProgressScope ProgressScope_;

	public const int RestoreTimingFieldNumber = 6;

	private TalismanTaskRestoreTiming RestoreTiming_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuTalismanTaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuTalismanTaskInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TalismanTaskType TaskType
	{
		get
		{
			return TaskType_;
		}
		set
		{
			TaskType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public TalismanTaskProgressScope ProgressScope
	{
		get
		{
			return ProgressScope_;
		}
		set
		{
			ProgressScope_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TalismanTaskRestoreTiming RestoreTiming
	{
		get
		{
			return RestoreTiming_;
		}
		set
		{
			RestoreTiming_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanTaskInfo(ConfigDataSixXuanXuTalismanTaskInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TaskType_ = _1.TaskType_;
		Params_ = _1.Params_.Clone();
		ProgressScope_ = _1.ProgressScope_;
		RestoreTiming_ = _1.RestoreTiming_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanTaskInfo Clone()
	{
		return new ConfigDataSixXuanXuTalismanTaskInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSixXuanXuTalismanTaskInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuTalismanTaskInfo _1)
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
		if (TaskType != _1.TaskType)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (ProgressScope != _1.ProgressScope)
		{
			return false;
		}
		if (RestoreTiming != _1.RestoreTiming)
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
		if (TaskType != TalismanTaskType.TalismanTaskType_Unknow)
		{
			num ^= TaskType.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (ProgressScope != TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow)
		{
			num ^= ProgressScope.GetHashCode();
		}
		if (RestoreTiming != TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_None)
		{
			num ^= RestoreTiming.GetHashCode();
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
		if (TaskType != TalismanTaskType.TalismanTaskType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TaskType);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (ProgressScope != TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)ProgressScope);
		}
		if (RestoreTiming != TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)RestoreTiming);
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
		if (TaskType != TalismanTaskType.TalismanTaskType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TaskType);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (ProgressScope != TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ProgressScope);
		}
		if (RestoreTiming != TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RestoreTiming);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuTalismanTaskInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TaskType != TalismanTaskType.TalismanTaskType_Unknow)
		{
			TaskType = _1.TaskType;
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
		if (_1.ProgressScope != TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow)
		{
			ProgressScope = _1.ProgressScope;
		}
		if (_1.RestoreTiming != TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_None)
		{
			RestoreTiming = _1.RestoreTiming;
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
				TaskType_ = (TalismanTaskType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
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
			case 40u:
				ProgressScope_ = (TalismanTaskProgressScope)_1.ReadEnum();
				break;
			case 48u:
				RestoreTiming_ = (TalismanTaskRestoreTiming)_1.ReadEnum();
				break;
			}
		}
	}
}
