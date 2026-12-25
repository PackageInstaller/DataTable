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
	public ProBossChallengeExResultScoreInfo(ProBossChallengeExResultScoreInfo p1)
		: this()
	{
		Difficulty_ = p1.Difficulty_;
		RoundCount_ = p1.RoundCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultScoreInfo Clone()
	{
		return new ProBossChallengeExResultScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBossChallengeExResultScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExResultScoreInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (RoundCount != p1.RoundCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Difficulty != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Difficulty);
		}
		if (RoundCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RoundCount);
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
	public void MergeFrom(ProBossChallengeExResultScoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.RoundCount != 0)
			{
				RoundCount = p1.RoundCount;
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
				Difficulty = p1.ReadInt32();
				break;
			case 16u:
				RoundCount = p1.ReadInt32();
				break;
			}
		}
	}
}
