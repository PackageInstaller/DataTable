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
	public ProFaBaoChallengeDifficultyInfo(ProFaBaoChallengeDifficultyInfo _1)
		: this()
	{
		LevelDifficulty_ = _1.LevelDifficulty_;
		HighestNumber_ = _1.HighestNumber_;
		FaBaoLevel_ = _1.FaBaoLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoChallengeDifficultyInfo Clone()
	{
		return new ProFaBaoChallengeDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFaBaoChallengeDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoChallengeDifficultyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelDifficulty != _1.LevelDifficulty)
		{
			return false;
		}
		if (HighestNumber != _1.HighestNumber)
		{
			return false;
		}
		if (FaBaoLevel != _1.FaBaoLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelDifficulty != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelDifficulty);
		}
		if (HighestNumber != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HighestNumber);
		}
		if (FaBaoLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FaBaoLevel);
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
	public void MergeFrom(ProFaBaoChallengeDifficultyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelDifficulty != 0)
			{
				LevelDifficulty = _1.LevelDifficulty;
			}
			if (_1.HighestNumber != 0)
			{
				HighestNumber = _1.HighestNumber;
			}
			if (_1.FaBaoLevel != 0)
			{
				FaBaoLevel = _1.FaBaoLevel;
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
				LevelDifficulty = _1.ReadInt32();
				break;
			case 16u:
				HighestNumber = _1.ReadInt32();
				break;
			case 24u:
				FaBaoLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
