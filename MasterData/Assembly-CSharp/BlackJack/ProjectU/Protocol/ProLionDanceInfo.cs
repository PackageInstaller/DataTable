using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProLionDanceInfo : IMessage<ProLionDanceInfo>, IMessage, IEquatable<ProLionDanceInfo>, IDeepCloneable<ProLionDanceInfo>
{
	private static readonly MessageParser<ProLionDanceInfo> _parser = new MessageParser<ProLionDanceInfo>(() => new ProLionDanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int LionDanceSongsFieldNumber = 1;

	private static readonly FieldCodec<ProLionDanceSongInfo> _repeated_LionDanceSongs_codec = FieldCodec.ForMessage(10u, ProLionDanceSongInfo.Parser);

	private readonly RepeatedField<ProLionDanceSongInfo> LionDanceSongs_ = new RepeatedField<ProLionDanceSongInfo>();

	public const int TodayPlayTimesFieldNumber = 2;

	private int TodayPlayTimes_;

	public const int AccumulateCompletedCountFieldNumber = 3;

	private int AccumulateCompletedCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProLionDanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(155);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProLionDanceSongInfo> LionDanceSongs => LionDanceSongs_;

	[DebuggerNonUserCode]
	public int TodayPlayTimes
	{
		get
		{
			return TodayPlayTimes_;
		}
		set
		{
			TodayPlayTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateCompletedCount
	{
		get
		{
			return AccumulateCompletedCount_;
		}
		set
		{
			AccumulateCompletedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProLionDanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProLionDanceInfo(ProLionDanceInfo p1)
		: this()
	{
		LionDanceSongs_ = p1.LionDanceSongs_.Clone();
		TodayPlayTimes_ = p1.TodayPlayTimes_;
		AccumulateCompletedCount_ = p1.AccumulateCompletedCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLionDanceInfo Clone()
	{
		return new ProLionDanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProLionDanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLionDanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!LionDanceSongs_.Equals(p1.LionDanceSongs_))
		{
			return false;
		}
		if (TodayPlayTimes != p1.TodayPlayTimes)
		{
			return false;
		}
		if (AccumulateCompletedCount != p1.AccumulateCompletedCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LionDanceSongs_.GetHashCode();
		if (TodayPlayTimes != 0)
		{
			num ^= TodayPlayTimes.GetHashCode();
		}
		if (AccumulateCompletedCount != 0)
		{
			num ^= AccumulateCompletedCount.GetHashCode();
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
		LionDanceSongs_.WriteTo(p1, _repeated_LionDanceSongs_codec);
		if (TodayPlayTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TodayPlayTimes);
		}
		if (AccumulateCompletedCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AccumulateCompletedCount);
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
		num += LionDanceSongs_.CalculateSize(_repeated_LionDanceSongs_codec);
		if (TodayPlayTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayPlayTimes);
		}
		if (AccumulateCompletedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateCompletedCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProLionDanceInfo p1)
	{
		if (p1 != null)
		{
			LionDanceSongs_.Add(p1.LionDanceSongs_);
			if (p1.TodayPlayTimes != 0)
			{
				TodayPlayTimes = p1.TodayPlayTimes;
			}
			if (p1.AccumulateCompletedCount != 0)
			{
				AccumulateCompletedCount = p1.AccumulateCompletedCount;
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
			case 10u:
				LionDanceSongs_.AddEntriesFrom(p1, _repeated_LionDanceSongs_codec);
				break;
			case 16u:
				TodayPlayTimes = p1.ReadInt32();
				break;
			case 24u:
				AccumulateCompletedCount = p1.ReadInt32();
				break;
			}
		}
	}
}
