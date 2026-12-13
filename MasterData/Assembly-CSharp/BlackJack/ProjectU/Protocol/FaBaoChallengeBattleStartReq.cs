using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoChallengeBattleStartReq : IMessage<FaBaoChallengeBattleStartReq>, IMessage, IEquatable<FaBaoChallengeBattleStartReq>, IDeepCloneable<FaBaoChallengeBattleStartReq>
{
	private static readonly MessageParser<FaBaoChallengeBattleStartReq> _parser = new MessageParser<FaBaoChallengeBattleStartReq>(() => new FaBaoChallengeBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelDifficultyFieldNumber = 1;

	private int LevelDifficulty_;

	public const int LevelNumberFieldNumber = 2;

	private int LevelNumber_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoChallengeBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoChallengeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelNumber
	{
		get
		{
			return LevelNumber_;
		}
		set
		{
			LevelNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleStartReq(FaBaoChallengeBattleStartReq _1)
		: this()
	{
		LevelDifficulty_ = _1.LevelDifficulty_;
		LevelNumber_ = _1.LevelNumber_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleStartReq Clone()
	{
		return new FaBaoChallengeBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoChallengeBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoChallengeBattleStartReq _1)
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
		if (LevelNumber != _1.LevelNumber)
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
		if (LevelNumber != 0)
		{
			num ^= LevelNumber.GetHashCode();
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
		if (LevelNumber != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelNumber);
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
		if (LevelNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelNumber);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoChallengeBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.LevelDifficulty != 0)
			{
				LevelDifficulty = _1.LevelDifficulty;
			}
			if (_1.LevelNumber != 0)
			{
				LevelNumber = _1.LevelNumber;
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
				LevelNumber = _1.ReadInt32();
				break;
			}
		}
	}
}
