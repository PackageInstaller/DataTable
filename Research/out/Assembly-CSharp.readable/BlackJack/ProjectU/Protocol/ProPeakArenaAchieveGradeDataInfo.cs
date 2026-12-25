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
	public ProPeakArenaAchieveGradeDataInfo(ProPeakArenaAchieveGradeDataInfo p1)
		: this()
	{
		Grade_ = p1.Grade_;
		WinStreak_ = p1.WinStreak_;
		WinStreakMax_ = p1.WinStreakMax_;
		FailStreak_ = p1.FailStreak_;
		FailStreakMax_ = p1.FailStreakMax_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveGradeDataInfo Clone()
	{
		return new ProPeakArenaAchieveGradeDataInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaAchieveGradeDataInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaAchieveGradeDataInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (WinStreak != p1.WinStreak)
		{
			return false;
		}
		if (WinStreakMax != p1.WinStreakMax)
		{
			return false;
		}
		if (FailStreak != p1.FailStreak)
		{
			return false;
		}
		if (FailStreakMax != p1.FailStreakMax)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Grade != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Grade);
		}
		if (WinStreak != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(WinStreak);
		}
		if (WinStreakMax != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WinStreakMax);
		}
		if (FailStreak != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FailStreak);
		}
		if (FailStreakMax != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FailStreakMax);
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
	public void MergeFrom(ProPeakArenaAchieveGradeDataInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.WinStreak != 0)
			{
				WinStreak = p1.WinStreak;
			}
			if (p1.WinStreakMax != 0)
			{
				WinStreakMax = p1.WinStreakMax;
			}
			if (p1.FailStreak != 0)
			{
				FailStreak = p1.FailStreak;
			}
			if (p1.FailStreakMax != 0)
			{
				FailStreakMax = p1.FailStreakMax;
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
			case 8u:
				Grade = p1.ReadInt32();
				break;
			case 16u:
				WinStreak = p1.ReadInt32();
				break;
			case 24u:
				WinStreakMax = p1.ReadInt32();
				break;
			case 32u:
				FailStreak = p1.ReadInt32();
				break;
			case 40u:
				FailStreakMax = p1.ReadInt32();
				break;
			}
		}
	}
}
