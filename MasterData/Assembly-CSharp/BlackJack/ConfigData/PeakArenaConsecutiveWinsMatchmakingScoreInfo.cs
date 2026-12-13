using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class PeakArenaConsecutiveWinsMatchmakingScoreInfo : IMessage<PeakArenaConsecutiveWinsMatchmakingScoreInfo>, IMessage, IEquatable<PeakArenaConsecutiveWinsMatchmakingScoreInfo>, IDeepCloneable<PeakArenaConsecutiveWinsMatchmakingScoreInfo>
{
	private static readonly MessageParser<PeakArenaConsecutiveWinsMatchmakingScoreInfo> _parser = new MessageParser<PeakArenaConsecutiveWinsMatchmakingScoreInfo>(() => new PeakArenaConsecutiveWinsMatchmakingScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int CountFieldNumber = 1;

	private int Count_;

	public const int ScoreAdjustFieldNumber = 2;

	private int ScoreAdjust_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaConsecutiveWinsMatchmakingScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(163);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreAdjust
	{
		get
		{
			return ScoreAdjust_;
		}
		set
		{
			ScoreAdjust_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWinsMatchmakingScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWinsMatchmakingScoreInfo(PeakArenaConsecutiveWinsMatchmakingScoreInfo _1)
		: this()
	{
		Count_ = _1.Count_;
		ScoreAdjust_ = _1.ScoreAdjust_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWinsMatchmakingScoreInfo Clone()
	{
		return new PeakArenaConsecutiveWinsMatchmakingScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaConsecutiveWinsMatchmakingScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaConsecutiveWinsMatchmakingScoreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (ScoreAdjust != _1.ScoreAdjust)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (ScoreAdjust != 0)
		{
			num ^= ScoreAdjust.GetHashCode();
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
		if (Count != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Count);
		}
		if (ScoreAdjust != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ScoreAdjust);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (ScoreAdjust != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreAdjust);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaConsecutiveWinsMatchmakingScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.ScoreAdjust != 0)
			{
				ScoreAdjust = _1.ScoreAdjust;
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
				Count = _1.ReadInt32();
				break;
			case 16u:
				ScoreAdjust = _1.ReadInt32();
				break;
			}
		}
	}
}
