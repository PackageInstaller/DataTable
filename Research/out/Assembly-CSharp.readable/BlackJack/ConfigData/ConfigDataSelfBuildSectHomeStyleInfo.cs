using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectHomeStyleInfo : IMessage<ConfigDataSelfBuildSectHomeStyleInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectHomeStyleInfo>, IDeepCloneable<ConfigDataSelfBuildSectHomeStyleInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectHomeStyleInfo> _parser = new MessageParser<ConfigDataSelfBuildSectHomeStyleInfo>(() => new ConfigDataSelfBuildSectHomeStyleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LockedFieldNumber = 3;

	private int Locked_;

	public const int HomePathFieldNumber = 4;

	private string HomePath_ = "";

	public const int StartTimeFieldNumber = 5;

	private string StartTime_ = "";

	public const int EndTimeFieldNumber = 6;

	private string EndTime_ = "";

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 8;

	private string UnlockDescStrKey_ = "";

	public DateTime LimitStartTime { get; set; }

	public DateTime LimitEndTime { get; set; }

	public static int DefaultHomeStyleId { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectHomeStyleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectHomeStyleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Locked
	{
		get
		{
			return Locked_;
		}
		set
		{
			Locked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HomePath
	{
		get
		{
			return HomePath_;
		}
		set
		{
			HomePath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	public bool IsTimeLimited()
	{
		return LimitStartTime != DateTime.MinValue;
	}

	public bool IsTimeValid(DateTime p1)
	{
		if (!IsTimeLimited())
		{
			return false;
		}
		if (p1 >= LimitStartTime)
		{
			return p1 <= LimitEndTime;
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectHomeStyleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectHomeStyleInfo(ConfigDataSelfBuildSectHomeStyleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Locked_ = p1.Locked_;
		HomePath_ = p1.HomePath_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		DescStrKey_ = p1.DescStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectHomeStyleInfo Clone()
	{
		return new ConfigDataSelfBuildSectHomeStyleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectHomeStyleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectHomeStyleInfo p1)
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
		if (Locked != p1.Locked)
		{
			return false;
		}
		if (HomePath != p1.HomePath)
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
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
		if (Locked != 0)
		{
			num ^= Locked.GetHashCode();
		}
		if (HomePath.Length != 0)
		{
			num ^= HomePath.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (Locked != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Locked);
		}
		if (HomePath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(HomePath);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(EndTime);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(UnlockDescStrKey);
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
		if (Locked != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Locked);
		}
		if (HomePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HomePath);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectHomeStyleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Locked != 0)
			{
				Locked = p1.Locked;
			}
			if (p1.HomePath.Length != 0)
			{
				HomePath = p1.HomePath;
			}
			if (p1.StartTime.Length != 0)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime.Length != 0)
			{
				EndTime = p1.EndTime;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = p1.UnlockDescStrKey;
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
				Locked = p1.ReadInt32();
				break;
			case 34u:
				HomePath = string.Intern(p1.ReadString());
				break;
			case 42u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 50u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
