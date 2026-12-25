using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaCharEliteTaskInfo : IMessage<ConfigDataPeakArenaCharEliteTaskInfo>, IMessage, IEquatable<ConfigDataPeakArenaCharEliteTaskInfo>, IDeepCloneable<ConfigDataPeakArenaCharEliteTaskInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaCharEliteTaskInfo> _parser = new MessageParser<ConfigDataPeakArenaCharEliteTaskInfo>(() => new ConfigDataPeakArenaCharEliteTaskInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TaskTypeFieldNumber = 3;

	private PeakArenaCharEliteTaskType TaskType_;

	public const int TargetNumFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TargetNum_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> TargetNum_ = CommonFields.DefaultInts;

	public const int GiveElitePointsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_GiveElitePoints_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> GiveElitePoints_ = CommonFields.DefaultInts;

	public const int DescriptStrKeyFieldNumber = 6;

	private string DescriptStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaCharEliteTaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaCharEliteTaskInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public PeakArenaCharEliteTaskType TaskType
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
	public RepeatedField<int> TargetNum => TargetNum_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GiveElitePoints => GiveElitePoints_;

	[DebuggerNonUserCode]
	public string DescriptStrKey
	{
		get
		{
			return DescriptStrKey_;
		}
		set
		{
			DescriptStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Descript => ConfigDataUtils._0024Shb(DescriptStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaCharEliteTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaCharEliteTaskInfo(ConfigDataPeakArenaCharEliteTaskInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TaskType_ = p1.TaskType_;
		TargetNum_ = p1.TargetNum_.Clone();
		GiveElitePoints_ = p1.GiveElitePoints_.Clone();
		DescriptStrKey_ = p1.DescriptStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaCharEliteTaskInfo Clone()
	{
		return new ConfigDataPeakArenaCharEliteTaskInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaCharEliteTaskInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaCharEliteTaskInfo p1)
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
		if (!TargetNum_.Equals(p1.TargetNum_))
		{
			return false;
		}
		if (!GiveElitePoints_.Equals(p1.GiveElitePoints_))
		{
			return false;
		}
		if (DescriptStrKey != p1.DescriptStrKey)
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
		if (TaskType != PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_Unknow)
		{
			num ^= TaskType.GetHashCode();
		}
		num ^= TargetNum_.GetHashCode();
		num ^= GiveElitePoints_.GetHashCode();
		if (DescriptStrKey.Length != 0)
		{
			num ^= DescriptStrKey.GetHashCode();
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
		if (TaskType != PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)TaskType);
		}
		TargetNum_.WriteTo(p1, _repeated_TargetNum_codec);
		GiveElitePoints_.WriteTo(p1, _repeated_GiveElitePoints_codec);
		if (DescriptStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescriptStrKey);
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
		if (TaskType != PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TaskType);
		}
		num += TargetNum_.CalculateSize(_repeated_TargetNum_codec);
		num += GiveElitePoints_.CalculateSize(_repeated_GiveElitePoints_codec);
		if (DescriptStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaCharEliteTaskInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.TaskType != PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_Unknow)
		{
			TaskType = p1.TaskType;
		}
		if (TargetNum_ == CommonFields.DefaultInts)
		{
			TargetNum_ = CommonFields.TempInts;
			TargetNum_.Add(p1.TargetNum_);
			if (TargetNum_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TargetNum_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TargetNum_.Add(p1.TargetNum_);
		}
		if (GiveElitePoints_ == CommonFields.DefaultInts)
		{
			GiveElitePoints_ = CommonFields.TempInts;
			GiveElitePoints_.Add(p1.GiveElitePoints_);
			if (GiveElitePoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GiveElitePoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GiveElitePoints_.Add(p1.GiveElitePoints_);
		}
		if (p1.DescriptStrKey.Length != 0)
		{
			DescriptStrKey = p1.DescriptStrKey;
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
				TaskType_ = (PeakArenaCharEliteTaskType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (TargetNum_ == CommonFields.DefaultInts)
				{
					TargetNum_ = CommonFields.TempInts;
					TargetNum_.AddEntriesFrom(p1, _repeated_TargetNum_codec);
					if (TargetNum_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TargetNum_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TargetNum_.AddEntriesFrom(p1, _repeated_TargetNum_codec);
				}
				break;
			case 40u:
			case 42u:
				if (GiveElitePoints_ == CommonFields.DefaultInts)
				{
					GiveElitePoints_ = CommonFields.TempInts;
					GiveElitePoints_.AddEntriesFrom(p1, _repeated_GiveElitePoints_codec);
					if (GiveElitePoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GiveElitePoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GiveElitePoints_.AddEntriesFrom(p1, _repeated_GiveElitePoints_codec);
				}
				break;
			case 50u:
				DescriptStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
