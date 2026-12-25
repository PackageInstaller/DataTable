using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoChallengeDifficultyInfo : IMessage<ProFaBaoChallengeDifficultyInfo>, IMessage, IEquatable<ProFaBaoChallengeDifficultyInfo>, IDeepCloneable<ProFaBaoChallengeDifficultyInfo>
{
	private static readonly MessageParser<ProFaBaoChallengeDifficultyInfo> _parser = new MessageParser<ProFaBaoChallengeDifficultyInfo>(() => new ProFaBaoChallengeDifficultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelDifficultyFieldNumber = 1;

	private int LevelDifficulty_;

	public const int HighestNumberFieldNumber = 2;

	private int HighestNumber_;

	public const int FaBaoLevelFieldNumber = 3;

	private int FaBaoLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoChallengeDifficultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(383);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelDifficulty
	{
		get
		{
			return LevelDifficulty_;
		}
		set
		{
			LevelDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighestNumber
	{
		get
		{
			return HighestNumber_;
		}
		set
		{
			HighestNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoLevel
	{
		get
		{
			return FaBaoLevel_;
		}
		set
		{
			FaBaoLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoChallengeDifficultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoChallengeDifficultyInfo(ProFaBaoChallengeDifficultyInfo p1)
		: this()
	{
		LevelDifficulty_ = p1.LevelDifficulty_;
		HighestNumber_ = p1.HighestNumber_;
		FaBaoLevel_ = p1.FaBaoLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoChallengeDifficultyInfo Clone()
	{
		return new ProFaBaoChallengeDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoChallengeDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoChallengeDifficultyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelDifficulty != p1.LevelDifficulty)
		{
			return false;
		}
		if (HighestNumber != p1.HighestNumber)
		{
			return false;
		}
		if (FaBaoLevel != p1.FaBaoLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelDifficulty != 0)
		{
			num ^= LevelDifficulty.GetHashCode();
		}
		if (HighestNumber != 0)
		{
			num ^= HighestNumber.GetHashCode();
		}
		if (FaBaoLevel != 0)
		{
			num ^= FaBaoLevel.GetHashCode();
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
		if (LevelDifficulty != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelDifficulty);
		}
		if (HighestNumber != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HighestNumber);
		}
		if (FaBaoLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FaBaoLevel);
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
		if (LevelDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelDifficulty);
		}
		if (HighestNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestNumber);
		}
		if (FaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoChallengeDifficultyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelDifficulty != 0)
			{
				LevelDifficulty = p1.LevelDifficulty;
			}
			if (p1.HighestNumber != 0)
			{
				HighestNumber = p1.HighestNumber;
			}
			if (p1.FaBaoLevel != 0)
			{
				FaBaoLevel = p1.FaBaoLevel;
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
				LevelDifficulty = p1.ReadInt32();
				break;
			case 16u:
				HighestNumber = p1.ReadInt32();
				break;
			case 24u:
				FaBaoLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
