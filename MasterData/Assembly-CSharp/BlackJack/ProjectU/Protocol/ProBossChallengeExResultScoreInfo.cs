using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeExResultScoreInfo : IMessage<ProBossChallengeExResultScoreInfo>, IMessage, IEquatable<ProBossChallengeExResultScoreInfo>, IDeepCloneable<ProBossChallengeExResultScoreInfo>
{
	private static readonly MessageParser<ProBossChallengeExResultScoreInfo> _parser = new MessageParser<ProBossChallengeExResultScoreInfo>(() => new ProBossChallengeExResultScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int DifficultyFieldNumber = 1;

	private int Difficulty_;

	public const int RoundCountFieldNumber = 2;

	private int RoundCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeExResultScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(208);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundCount
	{
		get
		{
			return RoundCount_;
		}
		set
		{
			RoundCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultScoreInfo(ProBossChallengeExResultScoreInfo _1)
		: this()
	{
		Difficulty_ = _1.Difficulty_;
		RoundCount_ = _1.RoundCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultScoreInfo Clone()
	{
		return new ProBossChallengeExResultScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeExResultScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExResultScoreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (RoundCount != _1.RoundCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (RoundCount != 0)
		{
			num ^= RoundCount.GetHashCode();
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
		if (Difficulty != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Difficulty);
		}
		if (RoundCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RoundCount);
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
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (RoundCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeExResultScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Difficulty != 0)
			{
				Difficulty = _1.Difficulty;
			}
			if (_1.RoundCount != 0)
			{
				RoundCount = _1.RoundCount;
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
				Difficulty = _1.ReadInt32();
				break;
			case 16u:
				RoundCount = _1.ReadInt32();
				break;
			}
		}
	}
}
