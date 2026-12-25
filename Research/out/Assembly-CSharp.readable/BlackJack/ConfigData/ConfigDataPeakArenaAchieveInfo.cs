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

	public string Descript => ConfigDataUtils._0024Shb(DescriptStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveInfo(ConfigDataPeakArenaAchieveInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RelatedMissionId_ = p1.RelatedMissionId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		TagId_ = p1.TagId_;
		DescriptStrKey_ = p1.DescriptStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveInfo Clone()
	{
		return new ConfigDataPeakArenaAchieveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaAchieveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaAchieveInfo p1)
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
		if (RelatedMissionId != p1.RelatedMissionId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (TagId != p1.TagId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (RelatedMissionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RelatedMissionId);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(EndTime);
		}
		if (TagId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TagId);
		}
		if (DescriptStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
	public void MergeFrom(ConfigDataPeakArenaAchieveInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RelatedMissionId != 0)
			{
				RelatedMissionId = p1.RelatedMissionId;
			}
			if (p1.StartTime.Length != 0)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime.Length != 0)
			{
				EndTime = p1.EndTime;
			}
			if (p1.TagId != 0)
			{
				TagId = p1.TagId;
			}
			if (p1.DescriptStrKey.Length != 0)
			{
				DescriptStrKey = p1.DescriptStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				RelatedMissionId = p1.ReadInt32();
				break;
			case 34u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 42u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 48u:
				TagId = p1.ReadInt32();
				break;
			case 58u:
				DescriptStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
