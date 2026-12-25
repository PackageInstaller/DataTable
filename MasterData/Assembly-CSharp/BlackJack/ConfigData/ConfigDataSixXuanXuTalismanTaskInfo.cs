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
	public ConfigDataSixXuanXuTalismanTaskInfo(ConfigDataSixXuanXuTalismanTaskInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TaskType_ = p1.TaskType_;
		Params_ = p1.Params_.Clone();
		ProgressScope_ = p1.ProgressScope_;
		RestoreTiming_ = p1.RestoreTiming_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanTaskInfo Clone()
	{
		return new ConfigDataSixXuanXuTalismanTaskInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSixXuanXuTalismanTaskInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuTalismanTaskInfo p1)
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
		if (TaskType != p1.TaskType)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		if (ProgressScope != p1.ProgressScope)
		{
			return false;
		}
		if (RestoreTiming != p1.RestoreTiming)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (TaskType != TalismanTaskType.TalismanTaskType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)TaskType);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (ProgressScope != TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ProgressScope);
		}
		if (RestoreTiming != TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)RestoreTiming);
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
	public void MergeFrom(ConfigDataSixXuanXuTalismanTaskInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.TaskType != TalismanTaskType.TalismanTaskType_Unknow)
		{
			TaskType = p1.TaskType;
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
		if (p1.ProgressScope != TalismanTaskProgressScope.TalismanTaskProgressScope_Unknow)
		{
			ProgressScope = p1.ProgressScope;
		}
		if (p1.RestoreTiming != TalismanTaskRestoreTiming.TalismanTaskRestoreTiming_None)
		{
			RestoreTiming = p1.RestoreTiming;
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
				TaskType_ = (TalismanTaskType)p1.ReadEnum();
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
			case 40u:
				ProgressScope_ = (TalismanTaskProgressScope)p1.ReadEnum();
				break;
			case 48u:
				RestoreTiming_ = (TalismanTaskRestoreTiming)p1.ReadEnum();
				break;
			}
		}
	}
}
