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
	public ConfigDataTaiWuXiShuaiCaptureSingInfo(ConfigDataTaiWuXiShuaiCaptureSingInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EarlySingerMin_ = p1.EarlySingerMin_;
		EarlySingerMax_ = p1.EarlySingerMax_;
		EarlyStartTimeMaxMs_ = p1.EarlyStartTimeMaxMs_;
		LateStartTimeMinMs_ = p1.LateStartTimeMinMs_;
		LateStartTimeMaxMs_ = p1.LateStartTimeMaxMs_;
		SilentCountMin_ = p1.SilentCountMin_;
		SilentCountMax_ = p1.SilentCountMax_;
		SegmentCountMin_ = p1.SegmentCountMin_;
		SegmentCountMax_ = p1.SegmentCountMax_;
		ForceLoudProgress_ = p1.ForceLoudProgress_;
		LoudLevel_ = p1.LoudLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCaptureSingInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCaptureSingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiCaptureSingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCaptureSingInfo p1)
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
		if (EarlySingerMin != p1.EarlySingerMin)
		{
			return false;
		}
		if (EarlySingerMax != p1.EarlySingerMax)
		{
			return false;
		}
		if (EarlyStartTimeMaxMs != p1.EarlyStartTimeMaxMs)
		{
			return false;
		}
		if (LateStartTimeMinMs != p1.LateStartTimeMinMs)
		{
			return false;
		}
		if (LateStartTimeMaxMs != p1.LateStartTimeMaxMs)
		{
			return false;
		}
		if (SilentCountMin != p1.SilentCountMin)
		{
			return false;
		}
		if (SilentCountMax != p1.SilentCountMax)
		{
			return false;
		}
		if (SegmentCountMin != p1.SegmentCountMin)
		{
			return false;
		}
		if (SegmentCountMax != p1.SegmentCountMax)
		{
			return false;
		}
		if (ForceLoudProgress != p1.ForceLoudProgress)
		{
			return false;
		}
		if (LoudLevel != p1.LoudLevel)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EarlySingerMin != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EarlySingerMin);
		}
		if (EarlySingerMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EarlySingerMax);
		}
		if (EarlyStartTimeMaxMs != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EarlyStartTimeMaxMs);
		}
		if (LateStartTimeMinMs != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LateStartTimeMinMs);
		}
		if (LateStartTimeMaxMs != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(LateStartTimeMaxMs);
		}
		if (SilentCountMin != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SilentCountMin);
		}
		if (SilentCountMax != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SilentCountMax);
		}
		if (SegmentCountMin != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SegmentCountMin);
		}
		if (SegmentCountMax != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SegmentCountMax);
		}
		if (ForceLoudProgress != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ForceLoudProgress);
		}
		if (LoudLevel != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(LoudLevel);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiCaptureSingInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EarlySingerMin != 0)
			{
				EarlySingerMin = p1.EarlySingerMin;
			}
			if (p1.EarlySingerMax != 0)
			{
				EarlySingerMax = p1.EarlySingerMax;
			}
			if (p1.EarlyStartTimeMaxMs != 0)
			{
				EarlyStartTimeMaxMs = p1.EarlyStartTimeMaxMs;
			}
			if (p1.LateStartTimeMinMs != 0)
			{
				LateStartTimeMinMs = p1.LateStartTimeMinMs;
			}
			if (p1.LateStartTimeMaxMs != 0)
			{
				LateStartTimeMaxMs = p1.LateStartTimeMaxMs;
			}
			if (p1.SilentCountMin != 0)
			{
				SilentCountMin = p1.SilentCountMin;
			}
			if (p1.SilentCountMax != 0)
			{
				SilentCountMax = p1.SilentCountMax;
			}
			if (p1.SegmentCountMin != 0)
			{
				SegmentCountMin = p1.SegmentCountMin;
			}
			if (p1.SegmentCountMax != 0)
			{
				SegmentCountMax = p1.SegmentCountMax;
			}
			if (p1.ForceLoudProgress != 0)
			{
				ForceLoudProgress = p1.ForceLoudProgress;
			}
			if (p1.LoudLevel != 0)
			{
				LoudLevel = p1.LoudLevel;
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
				EarlySingerMin = p1.ReadInt32();
				break;
			case 32u:
				EarlySingerMax = p1.ReadInt32();
				break;
			case 40u:
				EarlyStartTimeMaxMs = p1.ReadInt32();
				break;
			case 48u:
				LateStartTimeMinMs = p1.ReadInt32();
				break;
			case 56u:
				LateStartTimeMaxMs = p1.ReadInt32();
				break;
			case 64u:
				SilentCountMin = p1.ReadInt32();
				break;
			case 72u:
				SilentCountMax = p1.ReadInt32();
				break;
			case 80u:
				SegmentCountMin = p1.ReadInt32();
				break;
			case 88u:
				SegmentCountMax = p1.ReadInt32();
				break;
			case 96u:
				ForceLoudProgress = p1.ReadInt32();
				break;
			case 104u:
				LoudLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
