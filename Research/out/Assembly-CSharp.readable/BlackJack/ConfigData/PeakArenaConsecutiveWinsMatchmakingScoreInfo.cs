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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(166);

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
	public PeakArenaConsecutiveWinsMatchmakingScoreInfo(PeakArenaConsecutiveWinsMatchmakingScoreInfo p1)
		: this()
	{
		Count_ = p1.Count_;
		ScoreAdjust_ = p1.ScoreAdjust_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWinsMatchmakingScoreInfo Clone()
	{
		return new PeakArenaConsecutiveWinsMatchmakingScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaConsecutiveWinsMatchmakingScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaConsecutiveWinsMatchmakingScoreInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (ScoreAdjust != p1.ScoreAdjust)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Count != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Count);
		}
		if (ScoreAdjust != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ScoreAdjust);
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
	public void MergeFrom(PeakArenaConsecutiveWinsMatchmakingScoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.ScoreAdjust != 0)
			{
				ScoreAdjust = p1.ScoreAdjust;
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
				Count = p1.ReadInt32();
				break;
			case 16u:
				ScoreAdjust = p1.ReadInt32();
				break;
			}
		}
	}
}
