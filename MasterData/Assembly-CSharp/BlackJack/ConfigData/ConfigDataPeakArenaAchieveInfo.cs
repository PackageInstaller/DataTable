using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaAchieveInfo : IMessage<ConfigDataPeakArenaAchieveInfo>, IMessage, IEquatable<ConfigDataPeakArenaAchieveInfo>, IDeepCloneable<ConfigDataPeakArenaAchieveInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaAchieveInfo> _parser = new MessageParser<ConfigDataPeakArenaAchieveInfo>(() => new ConfigDataPeakArenaAchieveInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RelatedMissionIdFieldNumber = 3;

	private int RelatedMissionId_;

	public const int StartTimeFieldNumber = 4;

	private string StartTime_ = "";

	public const int EndTimeFieldNumber = 5;

	private string EndTime_ = "";

	public const int TagIdFieldNumber = 6;

	private int TagId_;

	public const int DescriptStrKeyFieldNumber = 7;

	private string DescriptStrKey_ = "";

	public DateTime StartTimeDT { get; set; }

	public DateTime EndTimeDT { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaAchieveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaAchieveInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RelatedMissionId
	{
		get
		{
			return RelatedMissionId_;
		}
		set
		{
			RelatedMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int TagId
	{
		get
		{
			return TagId_;
		}
		set
		{
			TagId_ = value;
		}
	}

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

	public string Descript => ConfigDataUtils._0024MGb(DescriptStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveInfo(ConfigDataPeakArenaAchieveInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RelatedMissionId_ = _1.RelatedMissionId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		TagId_ = _1.TagId_;
		DescriptStrKey_ = _1.DescriptStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveInfo Clone()
	{
		return new ConfigDataPeakArenaAchieveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaAchieveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaAchieveInfo _1)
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
		if (RelatedMissionId != _1.RelatedMissionId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (TagId != _1.TagId)
		{
			return false;
		}
		if (DescriptStrKey != _1.DescriptStrKey)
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
		if (RelatedMissionId != 0)
		{
			num ^= RelatedMissionId.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (RelatedMissionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RelatedMissionId);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(EndTime);
		}
		if (TagId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TagId);
		}
		if (DescriptStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescriptStrKey);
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
		if (RelatedMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedMissionId);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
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
	public void MergeFrom(ConfigDataPeakArenaAchieveInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.RelatedMissionId != 0)
			{
				RelatedMissionId = _1.RelatedMissionId;
			}
			if (_1.StartTime.Length != 0)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime.Length != 0)
			{
				EndTime = _1.EndTime;
			}
			if (_1.TagId != 0)
			{
				TagId = _1.TagId;
			}
			if (_1.DescriptStrKey.Length != 0)
			{
				DescriptStrKey = _1.DescriptStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				RelatedMissionId = _1.ReadInt32();
				break;
			case 34u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 42u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 48u:
				TagId = _1.ReadInt32();
				break;
			case 58u:
				DescriptStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
