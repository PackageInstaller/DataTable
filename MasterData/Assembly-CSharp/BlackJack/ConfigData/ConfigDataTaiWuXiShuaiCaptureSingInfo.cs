using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiCaptureSingInfo : IMessage<ConfigDataTaiWuXiShuaiCaptureSingInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiCaptureSingInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiCaptureSingInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiCaptureSingInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiCaptureSingInfo>(() => new ConfigDataTaiWuXiShuaiCaptureSingInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EarlySingerMinFieldNumber = 3;

	private int EarlySingerMin_;

	public const int EarlySingerMaxFieldNumber = 4;

	private int EarlySingerMax_;

	public const int EarlyStartTimeMaxMsFieldNumber = 5;

	private int EarlyStartTimeMaxMs_;

	public const int LateStartTimeMinMsFieldNumber = 6;

	private int LateStartTimeMinMs_;

	public const int LateStartTimeMaxMsFieldNumber = 7;

	private int LateStartTimeMaxMs_;

	public const int SilentCountMinFieldNumber = 8;

	private int SilentCountMin_;

	public const int SilentCountMaxFieldNumber = 9;

	private int SilentCountMax_;

	public const int SegmentCountMinFieldNumber = 10;

	private int SegmentCountMin_;

	public const int SegmentCountMaxFieldNumber = 11;

	private int SegmentCountMax_;

	public const int ForceLoudProgressFieldNumber = 12;

	private int ForceLoudProgress_;

	public const int LoudLevelFieldNumber = 13;

	private int LoudLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiCaptureSingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiCaptureSingInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EarlySingerMin
	{
		get
		{
			return EarlySingerMin_;
		}
		set
		{
			EarlySingerMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EarlySingerMax
	{
		get
		{
			return EarlySingerMax_;
		}
		set
		{
			EarlySingerMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EarlyStartTimeMaxMs
	{
		get
		{
			return EarlyStartTimeMaxMs_;
		}
		set
		{
			EarlyStartTimeMaxMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LateStartTimeMinMs
	{
		get
		{
			return LateStartTimeMinMs_;
		}
		set
		{
			LateStartTimeMinMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LateStartTimeMaxMs
	{
		get
		{
			return LateStartTimeMaxMs_;
		}
		set
		{
			LateStartTimeMaxMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SilentCountMin
	{
		get
		{
			return SilentCountMin_;
		}
		set
		{
			SilentCountMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SilentCountMax
	{
		get
		{
			return SilentCountMax_;
		}
		set
		{
			SilentCountMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SegmentCountMin
	{
		get
		{
			return SegmentCountMin_;
		}
		set
		{
			SegmentCountMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SegmentCountMax
	{
		get
		{
			return SegmentCountMax_;
		}
		set
		{
			SegmentCountMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ForceLoudProgress
	{
		get
		{
			return ForceLoudProgress_;
		}
		set
		{
			ForceLoudProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoudLevel
	{
		get
		{
			return LoudLevel_;
		}
		set
		{
			LoudLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCaptureSingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCaptureSingInfo(ConfigDataTaiWuXiShuaiCaptureSingInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EarlySingerMin_ = _1.EarlySingerMin_;
		EarlySingerMax_ = _1.EarlySingerMax_;
		EarlyStartTimeMaxMs_ = _1.EarlyStartTimeMaxMs_;
		LateStartTimeMinMs_ = _1.LateStartTimeMinMs_;
		LateStartTimeMaxMs_ = _1.LateStartTimeMaxMs_;
		SilentCountMin_ = _1.SilentCountMin_;
		SilentCountMax_ = _1.SilentCountMax_;
		SegmentCountMin_ = _1.SegmentCountMin_;
		SegmentCountMax_ = _1.SegmentCountMax_;
		ForceLoudProgress_ = _1.ForceLoudProgress_;
		LoudLevel_ = _1.LoudLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCaptureSingInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCaptureSingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiCaptureSingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCaptureSingInfo _1)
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
		if (EarlySingerMin != _1.EarlySingerMin)
		{
			return false;
		}
		if (EarlySingerMax != _1.EarlySingerMax)
		{
			return false;
		}
		if (EarlyStartTimeMaxMs != _1.EarlyStartTimeMaxMs)
		{
			return false;
		}
		if (LateStartTimeMinMs != _1.LateStartTimeMinMs)
		{
			return false;
		}
		if (LateStartTimeMaxMs != _1.LateStartTimeMaxMs)
		{
			return false;
		}
		if (SilentCountMin != _1.SilentCountMin)
		{
			return false;
		}
		if (SilentCountMax != _1.SilentCountMax)
		{
			return false;
		}
		if (SegmentCountMin != _1.SegmentCountMin)
		{
			return false;
		}
		if (SegmentCountMax != _1.SegmentCountMax)
		{
			return false;
		}
		if (ForceLoudProgress != _1.ForceLoudProgress)
		{
			return false;
		}
		if (LoudLevel != _1.LoudLevel)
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
		if (EarlySingerMin != 0)
		{
			num ^= EarlySingerMin.GetHashCode();
		}
		if (EarlySingerMax != 0)
		{
			num ^= EarlySingerMax.GetHashCode();
		}
		if (EarlyStartTimeMaxMs != 0)
		{
			num ^= EarlyStartTimeMaxMs.GetHashCode();
		}
		if (LateStartTimeMinMs != 0)
		{
			num ^= LateStartTimeMinMs.GetHashCode();
		}
		if (LateStartTimeMaxMs != 0)
		{
			num ^= LateStartTimeMaxMs.GetHashCode();
		}
		if (SilentCountMin != 0)
		{
			num ^= SilentCountMin.GetHashCode();
		}
		if (SilentCountMax != 0)
		{
			num ^= SilentCountMax.GetHashCode();
		}
		if (SegmentCountMin != 0)
		{
			num ^= SegmentCountMin.GetHashCode();
		}
		if (SegmentCountMax != 0)
		{
			num ^= SegmentCountMax.GetHashCode();
		}
		if (ForceLoudProgress != 0)
		{
			num ^= ForceLoudProgress.GetHashCode();
		}
		if (LoudLevel != 0)
		{
			num ^= LoudLevel.GetHashCode();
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
		if (EarlySingerMin != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EarlySingerMin);
		}
		if (EarlySingerMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EarlySingerMax);
		}
		if (EarlyStartTimeMaxMs != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EarlyStartTimeMaxMs);
		}
		if (LateStartTimeMinMs != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LateStartTimeMinMs);
		}
		if (LateStartTimeMaxMs != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LateStartTimeMaxMs);
		}
		if (SilentCountMin != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SilentCountMin);
		}
		if (SilentCountMax != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SilentCountMax);
		}
		if (SegmentCountMin != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SegmentCountMin);
		}
		if (SegmentCountMax != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(SegmentCountMax);
		}
		if (ForceLoudProgress != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(ForceLoudProgress);
		}
		if (LoudLevel != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(LoudLevel);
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
		if (EarlySingerMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EarlySingerMin);
		}
		if (EarlySingerMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EarlySingerMax);
		}
		if (EarlyStartTimeMaxMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EarlyStartTimeMaxMs);
		}
		if (LateStartTimeMinMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LateStartTimeMinMs);
		}
		if (LateStartTimeMaxMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LateStartTimeMaxMs);
		}
		if (SilentCountMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SilentCountMin);
		}
		if (SilentCountMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SilentCountMax);
		}
		if (SegmentCountMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SegmentCountMin);
		}
		if (SegmentCountMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SegmentCountMax);
		}
		if (ForceLoudProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForceLoudProgress);
		}
		if (LoudLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoudLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiCaptureSingInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EarlySingerMin != 0)
			{
				EarlySingerMin = _1.EarlySingerMin;
			}
			if (_1.EarlySingerMax != 0)
			{
				EarlySingerMax = _1.EarlySingerMax;
			}
			if (_1.EarlyStartTimeMaxMs != 0)
			{
				EarlyStartTimeMaxMs = _1.EarlyStartTimeMaxMs;
			}
			if (_1.LateStartTimeMinMs != 0)
			{
				LateStartTimeMinMs = _1.LateStartTimeMinMs;
			}
			if (_1.LateStartTimeMaxMs != 0)
			{
				LateStartTimeMaxMs = _1.LateStartTimeMaxMs;
			}
			if (_1.SilentCountMin != 0)
			{
				SilentCountMin = _1.SilentCountMin;
			}
			if (_1.SilentCountMax != 0)
			{
				SilentCountMax = _1.SilentCountMax;
			}
			if (_1.SegmentCountMin != 0)
			{
				SegmentCountMin = _1.SegmentCountMin;
			}
			if (_1.SegmentCountMax != 0)
			{
				SegmentCountMax = _1.SegmentCountMax;
			}
			if (_1.ForceLoudProgress != 0)
			{
				ForceLoudProgress = _1.ForceLoudProgress;
			}
			if (_1.LoudLevel != 0)
			{
				LoudLevel = _1.LoudLevel;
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
				EarlySingerMin = _1.ReadInt32();
				break;
			case 32u:
				EarlySingerMax = _1.ReadInt32();
				break;
			case 40u:
				EarlyStartTimeMaxMs = _1.ReadInt32();
				break;
			case 48u:
				LateStartTimeMinMs = _1.ReadInt32();
				break;
			case 56u:
				LateStartTimeMaxMs = _1.ReadInt32();
				break;
			case 64u:
				SilentCountMin = _1.ReadInt32();
				break;
			case 72u:
				SilentCountMax = _1.ReadInt32();
				break;
			case 80u:
				SegmentCountMin = _1.ReadInt32();
				break;
			case 88u:
				SegmentCountMax = _1.ReadInt32();
				break;
			case 96u:
				ForceLoudProgress = _1.ReadInt32();
				break;
			case 104u:
				LoudLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
