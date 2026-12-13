using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaAchieveGradeDataInfo : IMessage<ProPeakArenaAchieveGradeDataInfo>, IMessage, IEquatable<ProPeakArenaAchieveGradeDataInfo>, IDeepCloneable<ProPeakArenaAchieveGradeDataInfo>
{
	private static readonly MessageParser<ProPeakArenaAchieveGradeDataInfo> _parser = new MessageParser<ProPeakArenaAchieveGradeDataInfo>(() => new ProPeakArenaAchieveGradeDataInfo());

	private UnknownFieldSet _unknownFields;

	public const int GradeFieldNumber = 1;

	private int Grade_;

	public const int WinStreakFieldNumber = 2;

	private int WinStreak_;

	public const int WinStreakMaxFieldNumber = 3;

	private int WinStreakMax_;

	public const int FailStreakFieldNumber = 4;

	private int FailStreak_;

	public const int FailStreakMaxFieldNumber = 5;

	private int FailStreakMax_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaAchieveGradeDataInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(77);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinStreak
	{
		get
		{
			return WinStreak_;
		}
		set
		{
			WinStreak_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinStreakMax
	{
		get
		{
			return WinStreakMax_;
		}
		set
		{
			WinStreakMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailStreak
	{
		get
		{
			return FailStreak_;
		}
		set
		{
			FailStreak_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailStreakMax
	{
		get
		{
			return FailStreakMax_;
		}
		set
		{
			FailStreakMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveGradeDataInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveGradeDataInfo(ProPeakArenaAchieveGradeDataInfo _1)
		: this()
	{
		Grade_ = _1.Grade_;
		WinStreak_ = _1.WinStreak_;
		WinStreakMax_ = _1.WinStreakMax_;
		FailStreak_ = _1.FailStreak_;
		FailStreakMax_ = _1.FailStreakMax_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveGradeDataInfo Clone()
	{
		return new ProPeakArenaAchieveGradeDataInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaAchieveGradeDataInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaAchieveGradeDataInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (WinStreak != _1.WinStreak)
		{
			return false;
		}
		if (WinStreakMax != _1.WinStreakMax)
		{
			return false;
		}
		if (FailStreak != _1.FailStreak)
		{
			return false;
		}
		if (FailStreakMax != _1.FailStreakMax)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (WinStreak != 0)
		{
			num ^= WinStreak.GetHashCode();
		}
		if (WinStreakMax != 0)
		{
			num ^= WinStreakMax.GetHashCode();
		}
		if (FailStreak != 0)
		{
			num ^= FailStreak.GetHashCode();
		}
		if (FailStreakMax != 0)
		{
			num ^= FailStreakMax.GetHashCode();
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
		if (Grade != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Grade);
		}
		if (WinStreak != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(WinStreak);
		}
		if (WinStreakMax != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WinStreakMax);
		}
		if (FailStreak != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FailStreak);
		}
		if (FailStreakMax != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FailStreakMax);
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
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (WinStreak != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinStreak);
		}
		if (WinStreakMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinStreakMax);
		}
		if (FailStreak != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailStreak);
		}
		if (FailStreakMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailStreakMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaAchieveGradeDataInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.WinStreak != 0)
			{
				WinStreak = _1.WinStreak;
			}
			if (_1.WinStreakMax != 0)
			{
				WinStreakMax = _1.WinStreakMax;
			}
			if (_1.FailStreak != 0)
			{
				FailStreak = _1.FailStreak;
			}
			if (_1.FailStreakMax != 0)
			{
				FailStreakMax = _1.FailStreakMax;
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
			case 8u:
				Grade = _1.ReadInt32();
				break;
			case 16u:
				WinStreak = _1.ReadInt32();
				break;
			case 24u:
				WinStreakMax = _1.ReadInt32();
				break;
			case 32u:
				FailStreak = _1.ReadInt32();
				break;
			case 40u:
				FailStreakMax = _1.ReadInt32();
				break;
			}
		}
	}
}
