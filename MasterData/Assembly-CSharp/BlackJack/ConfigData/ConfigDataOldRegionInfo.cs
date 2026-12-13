using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOldRegionInfo : IMessage<ConfigDataOldRegionInfo>, IMessage, IEquatable<ConfigDataOldRegionInfo>, IDeepCloneable<ConfigDataOldRegionInfo>
{
	private static readonly MessageParser<ConfigDataOldRegionInfo> _parser = new MessageParser<ConfigDataOldRegionInfo>(() => new ConfigDataOldRegionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int StartTimeFieldNumber = 5;

	private string StartTime_ = "";

	public const int EndTimeFieldNumber = 6;

	private string EndTime_ = "";

	public const int CopyListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CopyList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> CopyList_ = CommonFields.DefaultInts;

	public const int VideoFieldNumber = 8;

	private int Video_;

	public DateTime BeginDateTime { get; set; }

	public DateTime EndDateTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOldRegionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOldRegionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<int> CopyList => CopyList_;

	[DebuggerNonUserCode]
	public int Video
	{
		get
		{
			return Video_;
		}
		set
		{
			Video_ = value;
		}
	}

	public bool IsOpening(DateTime _1)
	{
		if (BeginDateTime <= _1 && _1 < EndDateTime)
		{
			return true;
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionInfo(ConfigDataOldRegionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Desc_ = _1.Desc_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		CopyList_ = _1.CopyList_.Clone();
		Video_ = _1.Video_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionInfo Clone()
	{
		return new ConfigDataOldRegionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOldRegionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOldRegionInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Desc != _1.Desc)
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
		if (!CopyList_.Equals(_1.CopyList_))
		{
			return false;
		}
		if (Video != _1.Video)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= CopyList_.GetHashCode();
		if (Video != 0)
		{
			num ^= Video.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Desc);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(EndTime);
		}
		CopyList_.WriteTo(_1, _repeated_CopyList_codec);
		if (Video != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Video);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		num += CopyList_.CalculateSize(_repeated_CopyList_codec);
		if (Video != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Video);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOldRegionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.Desc.Length != 0)
		{
			Desc = _1.Desc;
		}
		if (_1.StartTime.Length != 0)
		{
			StartTime = _1.StartTime;
		}
		if (_1.EndTime.Length != 0)
		{
			EndTime = _1.EndTime;
		}
		if (CopyList_ == CommonFields.DefaultInts)
		{
			CopyList_ = CommonFields.TempInts;
			CopyList_.Add(_1.CopyList_);
			if (CopyList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CopyList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CopyList_.Add(_1.CopyList_);
		}
		if (_1.Video != 0)
		{
			Video = _1.Video;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 42u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 50u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 56u:
			case 58u:
				if (CopyList_ == CommonFields.DefaultInts)
				{
					CopyList_ = CommonFields.TempInts;
					CopyList_.AddEntriesFrom(_1, _repeated_CopyList_codec);
					if (CopyList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CopyList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CopyList_.AddEntriesFrom(_1, _repeated_CopyList_codec);
				}
				break;
			case 64u:
				Video = _1.ReadInt32();
				break;
			}
		}
	}
}
