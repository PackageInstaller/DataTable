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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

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

	public string UnlockDesc => ConfigDataUtils._0024MGb(UnlockDescStrKey);

	public bool IsTimeLimited()
	{
		return LimitStartTime != DateTime.MinValue;
	}

	public bool IsTimeValid(DateTime _1)
	{
		if (!IsTimeLimited())
		{
			return false;
		}
		if (_1 >= LimitStartTime)
		{
			return _1 <= LimitEndTime;
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectHomeStyleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectHomeStyleInfo(ConfigDataSelfBuildSectHomeStyleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Locked_ = _1.Locked_;
		HomePath_ = _1.HomePath_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		DescStrKey_ = _1.DescStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectHomeStyleInfo Clone()
	{
		return new ConfigDataSelfBuildSectHomeStyleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectHomeStyleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectHomeStyleInfo _1)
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
		if (Locked != _1.Locked)
		{
			return false;
		}
		if (HomePath != _1.HomePath)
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
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Locked != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Locked);
		}
		if (HomePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(HomePath);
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
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(UnlockDescStrKey);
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
	public void MergeFrom(ConfigDataSelfBuildSectHomeStyleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Locked != 0)
			{
				Locked = _1.Locked;
			}
			if (_1.HomePath.Length != 0)
			{
				HomePath = _1.HomePath;
			}
			if (_1.StartTime.Length != 0)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime.Length != 0)
			{
				EndTime = _1.EndTime;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = _1.UnlockDescStrKey;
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
				Locked = _1.ReadInt32();
				break;
			case 34u:
				HomePath = string.Intern(_1.ReadString());
				break;
			case 42u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 50u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
