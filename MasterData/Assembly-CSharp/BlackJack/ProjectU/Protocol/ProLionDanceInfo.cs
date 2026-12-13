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
	public ProLionDanceInfo(ProLionDanceInfo _1)
		: this()
	{
		LionDanceSongs_ = _1.LionDanceSongs_.Clone();
		TodayPlayTimes_ = _1.TodayPlayTimes_;
		AccumulateCompletedCount_ = _1.AccumulateCompletedCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLionDanceInfo Clone()
	{
		return new ProLionDanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProLionDanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLionDanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!LionDanceSongs_.Equals(_1.LionDanceSongs_))
		{
			return false;
		}
		if (TodayPlayTimes != _1.TodayPlayTimes)
		{
			return false;
		}
		if (AccumulateCompletedCount != _1.AccumulateCompletedCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		LionDanceSongs_.WriteTo(_1, _repeated_LionDanceSongs_codec);
		if (TodayPlayTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TodayPlayTimes);
		}
		if (AccumulateCompletedCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AccumulateCompletedCount);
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
	public void MergeFrom(ProLionDanceInfo _1)
	{
		if (_1 != null)
		{
			LionDanceSongs_.Add(_1.LionDanceSongs_);
			if (_1.TodayPlayTimes != 0)
			{
				TodayPlayTimes = _1.TodayPlayTimes;
			}
			if (_1.AccumulateCompletedCount != 0)
			{
				AccumulateCompletedCount = _1.AccumulateCompletedCount;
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
			case 10u:
				LionDanceSongs_.AddEntriesFrom(_1, _repeated_LionDanceSongs_codec);
				break;
			case 16u:
				TodayPlayTimes = _1.ReadInt32();
				break;
			case 24u:
				AccumulateCompletedCount = _1.ReadInt32();
				break;
			}
		}
	}
}
