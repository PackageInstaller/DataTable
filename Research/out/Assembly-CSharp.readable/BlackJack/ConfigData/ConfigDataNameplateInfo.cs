using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNameplateInfo : IMessage<ConfigDataNameplateInfo>, IMessage, IEquatable<ConfigDataNameplateInfo>, IDeepCloneable<ConfigDataNameplateInfo>
{
	public ConfigDataPeakArenaSeasonInfo BindingSeasonInfo;

	private static readonly MessageParser<ConfigDataNameplateInfo> _parser = new MessageParser<ConfigDataNameplateInfo>(() => new ConfigDataNameplateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SortIDFieldNumber = 3;

	private int SortID_;

	public const int ResourcePathFieldNumber = 4;

	private string ResourcePath_ = "";

	public const int IsHideFieldNumber = 5;

	private bool IsHide_;

	public const int SeasonIdFieldNumber = 6;

	private int SeasonId_;

	public const int StartTimeFieldNumber = 7;

	private string StartTime_ = "";

	public const int EndTimeFieldNumber = 8;

	private string EndTime_ = "";

	public const int TimeoutMailIdFieldNumber = 9;

	private int TimeoutMailId_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	public const int SourceStrKeyFieldNumber = 12;

	private string SourceStrKey_ = "";

	public DateTime StartDateTime { get; set; }

	public DateTime EndDateTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNameplateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNameplateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SortID
	{
		get
		{
			return SortID_;
		}
		set
		{
			SortID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResourcePath
	{
		get
		{
			return ResourcePath_;
		}
		set
		{
			ResourcePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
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
	public int TimeoutMailId
	{
		get
		{
			return TimeoutMailId_;
		}
		set
		{
			TimeoutMailId_ = value;
		}
	}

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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string SourceStrKey
	{
		get
		{
			return SourceStrKey_;
		}
		set
		{
			SourceStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Source => ConfigDataUtils._0024Shb(SourceStrKey);

	public bool IsTimeValid(DateTime p1)
	{
		if (EndDateTime != DateTime.MinValue && p1 > EndDateTime)
		{
			return false;
		}
		if (StartDateTime != DateTime.MinValue && p1 < StartDateTime)
		{
			return false;
		}
		if (BindingSeasonInfo != null && (p1 < BindingSeasonInfo.StartDate || p1 > BindingSeasonInfo.FinishDate))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ConfigDataNameplateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNameplateInfo(ConfigDataNameplateInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SortID_ = p1.SortID_;
		ResourcePath_ = p1.ResourcePath_;
		IsHide_ = p1.IsHide_;
		SeasonId_ = p1.SeasonId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		TimeoutMailId_ = p1.TimeoutMailId_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		SourceStrKey_ = p1.SourceStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNameplateInfo Clone()
	{
		return new ConfigDataNameplateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataNameplateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNameplateInfo p1)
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
		if (SortID != p1.SortID)
		{
			return false;
		}
		if (ResourcePath != p1.ResourcePath)
		{
			return false;
		}
		if (IsHide != p1.IsHide)
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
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
		if (TimeoutMailId != p1.TimeoutMailId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (SourceStrKey != p1.SourceStrKey)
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
		if (SortID != 0)
		{
			num ^= SortID.GetHashCode();
		}
		if (ResourcePath.Length != 0)
		{
			num ^= ResourcePath.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (TimeoutMailId != 0)
		{
			num ^= TimeoutMailId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (SourceStrKey.Length != 0)
		{
			num ^= SourceStrKey.GetHashCode();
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
		if (SortID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SortID);
		}
		if (ResourcePath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ResourcePath);
		}
		if (IsHide)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsHide);
		}
		if (SeasonId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SeasonId);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(EndTime);
		}
		if (TimeoutMailId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TimeoutMailId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(SourceStrKey);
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
		if (SortID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortID);
		}
		if (ResourcePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourcePath);
		}
		if (IsHide)
		{
			num += 2;
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (TimeoutMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeoutMailId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SourceStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNameplateInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SortID != 0)
			{
				SortID = p1.SortID;
			}
			if (p1.ResourcePath.Length != 0)
			{
				ResourcePath = p1.ResourcePath;
			}
			if (p1.IsHide)
			{
				IsHide = p1.IsHide;
			}
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.StartTime.Length != 0)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime.Length != 0)
			{
				EndTime = p1.EndTime;
			}
			if (p1.TimeoutMailId != 0)
			{
				TimeoutMailId = p1.TimeoutMailId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.SourceStrKey.Length != 0)
			{
				SourceStrKey = p1.SourceStrKey;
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
				SortID = p1.ReadInt32();
				break;
			case 34u:
				ResourcePath = string.Intern(p1.ReadString());
				break;
			case 40u:
				IsHide = p1.ReadBool();
				break;
			case 48u:
				SeasonId = p1.ReadInt32();
				break;
			case 58u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 66u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 72u:
				TimeoutMailId = p1.ReadInt32();
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				SourceStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
