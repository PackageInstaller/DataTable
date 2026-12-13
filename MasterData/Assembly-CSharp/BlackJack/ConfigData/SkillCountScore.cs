using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SkillCountScore : IMessage<SkillCountScore>, IMessage, IEquatable<SkillCountScore>, IDeepCloneable<SkillCountScore>
{
	private static readonly MessageParser<SkillCountScore> _parser = new MessageParser<SkillCountScore>(() => new SkillCountScore());

	private UnknownFieldSet _unknownFields;

	public const int SkillCountFieldNumber = 1;

	private int SkillCount_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<SkillCountScore> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(189);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SkillCount
	{
		get
		{
			return SkillCount_;
		}
		set
		{
			SkillCount_ = value;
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
	public SkillCountScore()
	{
	}

	[DebuggerNonUserCode]
	public SkillCountScore(SkillCountScore _1)
		: this()
	{
		SkillCount_ = _1.SkillCount_;
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SkillCountScore Clone()
	{
		return new SkillCountScore(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SkillCountScore);
	}

	[DebuggerNonUserCode]
	public bool Equals(SkillCountScore _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SkillCount != _1.SkillCount)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SkillCount != 0)
		{
			num ^= SkillCount.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SkillCount != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SkillCount);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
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
		if (SkillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillCount);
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
	public void MergeFrom(SkillCountScore _1)
	{
		if (_1 != null)
		{
			if (_1.SkillCount != 0)
			{
				SkillCount = _1.SkillCount;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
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
				SkillCount = _1.ReadInt32();
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
