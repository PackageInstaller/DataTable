using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameBattleRewardGetReq : IMessage<BotGameBattleRewardGetReq>, IMessage, IEquatable<BotGameBattleRewardGetReq>, IDeepCloneable<BotGameBattleRewardGetReq>
{
	private static readonly MessageParser<BotGameBattleRewardGetReq> _parser = new MessageParser<BotGameBattleRewardGetReq>(() => new BotGameBattleRewardGetReq());

	private UnknownFieldSet _unknownFields;

	public const int RewardScoreFieldNumber = 2;

	private int RewardScore_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameBattleRewardGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RewardScore
	{
		get
		{
			return RewardScore_;
		}
		set
		{
			RewardScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameBattleRewardGetReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameBattleRewardGetReq(BotGameBattleRewardGetReq _1)
		: this()
	{
		RewardScore_ = _1.RewardScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameBattleRewardGetReq Clone()
	{
		return new BotGameBattleRewardGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameBattleRewardGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameBattleRewardGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RewardScore != _1.RewardScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RewardScore != 0)
		{
			num ^= RewardScore.GetHashCode();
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
		if (RewardScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardScore);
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
		if (RewardScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameBattleRewardGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.RewardScore != 0)
			{
				RewardScore = _1.RewardScore;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				RewardScore = _1.ReadInt32();
			}
		}
	}
}
