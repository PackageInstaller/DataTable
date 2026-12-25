using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LeftTime2ScoreRate : IMessage<LeftTime2ScoreRate>, IMessage, IEquatable<LeftTime2ScoreRate>, IDeepCloneable<LeftTime2ScoreRate>
{
	private static readonly MessageParser<LeftTime2ScoreRate> _parser = new MessageParser<LeftTime2ScoreRate>(() => new LeftTime2ScoreRate());

	private UnknownFieldSet _unknownFields;

	public const int TimeFieldNumber = 1;

	private int Time_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<LeftTime2ScoreRate> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(134);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LeftTime2ScoreRate()
	{
	}

	[DebuggerNonUserCode]
	public LeftTime2ScoreRate(LeftTime2ScoreRate p1)
		: this()
	{
		Time_ = p1.Time_;
		Score_ = p1.Score_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LeftTime2ScoreRate Clone()
	{
		return new LeftTime2ScoreRate(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LeftTime2ScoreRate);
	}

	[DebuggerNonUserCode]
	public bool Equals(LeftTime2ScoreRate p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Time != p1.Time)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Time != 0)
		{
			num ^= Time.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (Time != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Time);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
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
		if (Time != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Time);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LeftTime2ScoreRate p1)
	{
		if (p1 != null)
		{
			if (p1.Time != 0)
			{
				Time = p1.Time;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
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
				Time = p1.ReadInt32();
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			}
		}
	}
}
