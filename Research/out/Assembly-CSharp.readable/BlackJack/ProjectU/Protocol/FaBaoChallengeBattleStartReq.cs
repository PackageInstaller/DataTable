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
	public FaBaoChallengeBattleStartReq(FaBaoChallengeBattleStartReq p1)
		: this()
	{
		LevelDifficulty_ = p1.LevelDifficulty_;
		LevelNumber_ = p1.LevelNumber_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleStartReq Clone()
	{
		return new FaBaoChallengeBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoChallengeBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoChallengeBattleStartReq p1)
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
		if (LevelNumber != p1.LevelNumber)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LevelDifficulty != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelNumber);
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
	public void MergeFrom(FaBaoChallengeBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.LevelDifficulty != 0)
			{
				LevelDifficulty = p1.LevelDifficulty;
			}
			if (p1.LevelNumber != 0)
			{
				LevelNumber = p1.LevelNumber;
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
				LevelNumber = p1.ReadInt32();
				break;
			}
		}
	}
}
