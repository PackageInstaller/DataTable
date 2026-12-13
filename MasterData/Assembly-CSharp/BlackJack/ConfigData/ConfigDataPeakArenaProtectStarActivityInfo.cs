using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaProtectStarActivityInfo : IMessage<ConfigDataPeakArenaProtectStarActivityInfo>, IMessage, IEquatable<ConfigDataPeakArenaProtectStarActivityInfo>, IDeepCloneable<ConfigDataPeakArenaProtectStarActivityInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaProtectStarActivityInfo> _parser = new MessageParser<ConfigDataPeakArenaProtectStarActivityInfo>(() => new ConfigDataPeakArenaProtectStarActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinGradeFieldNumber = 3;

	private int MinGrade_;

	public const int MaxGradeFieldNumber = 4;

	private int MaxGrade_;

	public const int ProtectCountDailyFieldNumber = 5;

	private int ProtectCountDaily_;

	public const int ProtectItemIDFieldNumber = 6;

	private int ProtectItemID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaProtectStarActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaProtectStarActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinGrade
	{
		get
		{
			return MinGrade_;
		}
		set
		{
			MinGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxGrade
	{
		get
		{
			return MaxGrade_;
		}
		set
		{
			MaxGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProtectCountDaily
	{
		get
		{
			return ProtectCountDaily_;
		}
		set
		{
			ProtectCountDaily_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProtectItemID
	{
		get
		{
			return ProtectItemID_;
		}
		set
		{
			ProtectItemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaProtectStarActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaProtectStarActivityInfo(ConfigDataPeakArenaProtectStarActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MinGrade_ = _1.MinGrade_;
		MaxGrade_ = _1.MaxGrade_;
		ProtectCountDaily_ = _1.ProtectCountDaily_;
		ProtectItemID_ = _1.ProtectItemID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaProtectStarActivityInfo Clone()
	{
		return new ConfigDataPeakArenaProtectStarActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaProtectStarActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaProtectStarActivityInfo _1)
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
		if (MinGrade != _1.MinGrade)
		{
			return false;
		}
		if (MaxGrade != _1.MaxGrade)
		{
			return false;
		}
		if (ProtectCountDaily != _1.ProtectCountDaily)
		{
			return false;
		}
		if (ProtectItemID != _1.ProtectItemID)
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
		if (MinGrade != 0)
		{
			num ^= MinGrade.GetHashCode();
		}
		if (MaxGrade != 0)
		{
			num ^= MaxGrade.GetHashCode();
		}
		if (ProtectCountDaily != 0)
		{
			num ^= ProtectCountDaily.GetHashCode();
		}
		if (ProtectItemID != 0)
		{
			num ^= ProtectItemID.GetHashCode();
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
		if (MinGrade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MinGrade);
		}
		if (MaxGrade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxGrade);
		}
		if (ProtectCountDaily != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ProtectCountDaily);
		}
		if (ProtectItemID != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ProtectItemID);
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
		if (MinGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinGrade);
		}
		if (MaxGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxGrade);
		}
		if (ProtectCountDaily != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProtectCountDaily);
		}
		if (ProtectItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProtectItemID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaProtectStarActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MinGrade != 0)
			{
				MinGrade = _1.MinGrade;
			}
			if (_1.MaxGrade != 0)
			{
				MaxGrade = _1.MaxGrade;
			}
			if (_1.ProtectCountDaily != 0)
			{
				ProtectCountDaily = _1.ProtectCountDaily;
			}
			if (_1.ProtectItemID != 0)
			{
				ProtectItemID = _1.ProtectItemID;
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
				MinGrade = _1.ReadInt32();
				break;
			case 32u:
				MaxGrade = _1.ReadInt32();
				break;
			case 40u:
				ProtectCountDaily = _1.ReadInt32();
				break;
			case 48u:
				ProtectItemID = _1.ReadInt32();
				break;
			}
		}
	}
}
