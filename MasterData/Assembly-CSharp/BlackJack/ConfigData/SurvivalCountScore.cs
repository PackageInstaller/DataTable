using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SurvivalCountScore : IMessage<SurvivalCountScore>, IMessage, IEquatable<SurvivalCountScore>, IDeepCloneable<SurvivalCountScore>
{
	private static readonly MessageParser<SurvivalCountScore> _parser = new MessageParser<SurvivalCountScore>(() => new SurvivalCountScore());

	private UnknownFieldSet _unknownFields;

	public const int SurvivalCountFieldNumber = 1;

	private int SurvivalCount_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<SurvivalCountScore> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(213);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SurvivalCount
	{
		get
		{
			return SurvivalCount_;
		}
		set
		{
			SurvivalCount_ = value;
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
	public SurvivalCountScore()
	{
	}

	[DebuggerNonUserCode]
	public SurvivalCountScore(SurvivalCountScore p1)
		: this()
	{
		SurvivalCount_ = p1.SurvivalCount_;
		Score_ = p1.Score_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SurvivalCountScore Clone()
	{
		return new SurvivalCountScore(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SurvivalCountScore);
	}

	[DebuggerNonUserCode]
	public bool Equals(SurvivalCountScore p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SurvivalCount != p1.SurvivalCount)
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
		if (SurvivalCount != 0)
		{
			num ^= SurvivalCount.GetHashCode();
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
		if (SurvivalCount != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SurvivalCount);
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
		if (SurvivalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SurvivalCount);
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
	public void MergeFrom(SurvivalCountScore p1)
	{
		if (p1 != null)
		{
			if (p1.SurvivalCount != 0)
			{
				SurvivalCount = p1.SurvivalCount;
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
				SurvivalCount = p1.ReadInt32();
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			}
		}
	}
}
