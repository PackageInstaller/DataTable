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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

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

	public string Source => ConfigDataUtils._0024MGb(SourceStrKey);

	public bool IsTimeValid(DateTime _1)
	{
		if (EndDateTime != DateTime.MinValue && _1 > EndDateTime)
		{
			return false;
		}
		if (StartDateTime != DateTime.MinValue && _1 < StartDateTime)
		{
			return false;
		}
		if (BindingSeasonInfo != null && (_1 < BindingSeasonInfo.StartDate || _1 > BindingSeasonInfo.FinishDate))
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
	public ConfigDataNameplateInfo(ConfigDataNameplateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SortID_ = _1.SortID_;
		ResourcePath_ = _1.ResourcePath_;
		IsHide_ = _1.IsHide_;
		SeasonId_ = _1.SeasonId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		TimeoutMailId_ = _1.TimeoutMailId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		SourceStrKey_ = _1.SourceStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNameplateInfo Clone()
	{
		return new ConfigDataNameplateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataNameplateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNameplateInfo _1)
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
		if (SortID != _1.SortID)
		{
			return false;
		}
		if (ResourcePath != _1.ResourcePath)
		{
			return false;
		}
		if (IsHide != _1.IsHide)
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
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
		if (TimeoutMailId != _1.TimeoutMailId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (SourceStrKey != _1.SourceStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SortID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SortID);
		}
		if (ResourcePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ResourcePath);
		}
		if (IsHide)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsHide);
		}
		if (SeasonId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SeasonId);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(EndTime);
		}
		if (TimeoutMailId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TimeoutMailId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DescStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(SourceStrKey);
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
	public void MergeFrom(ConfigDataNameplateInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SortID != 0)
			{
				SortID = _1.SortID;
			}
			if (_1.ResourcePath.Length != 0)
			{
				ResourcePath = _1.ResourcePath;
			}
			if (_1.IsHide)
			{
				IsHide = _1.IsHide;
			}
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.StartTime.Length != 0)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime.Length != 0)
			{
				EndTime = _1.EndTime;
			}
			if (_1.TimeoutMailId != 0)
			{
				TimeoutMailId = _1.TimeoutMailId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.SourceStrKey.Length != 0)
			{
				SourceStrKey = _1.SourceStrKey;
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
				SortID = _1.ReadInt32();
				break;
			case 34u:
				ResourcePath = string.Intern(_1.ReadString());
				break;
			case 40u:
				IsHide = _1.ReadBool();
				break;
			case 48u:
				SeasonId = _1.ReadInt32();
				break;
			case 58u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 66u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 72u:
				TimeoutMailId = _1.ReadInt32();
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				SourceStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
