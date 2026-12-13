using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaReceiveBattleAchievementRewardReq : IMessage<ArenaReceiveBattleAchievementRewardReq>, IMessage, IEquatable<ArenaReceiveBattleAchievementRewardReq>, IDeepCloneable<ArenaReceiveBattleAchievementRewardReq>
{
	private static readonly MessageParser<ArenaReceiveBattleAchievementRewardReq> _parser = new MessageParser<ArenaReceiveBattleAchievementRewardReq>(() => new ArenaReceiveBattleAchievementRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int AchievementIdFieldNumber = 1;

	private int AchievementId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaReceiveBattleAchievementRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AchievementId
	{
		get
		{
			return AchievementId_;
		}
		set
		{
			AchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaReceiveBattleAchievementRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaReceiveBattleAchievementRewardReq(ArenaReceiveBattleAchievementRewardReq _1)
		: this()
	{
		AchievementId_ = _1.AchievementId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaReceiveBattleAchievementRewardReq Clone()
	{
		return new ArenaReceiveBattleAchievementRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaReceiveBattleAchievementRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaReceiveBattleAchievementRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AchievementId != _1.AchievementId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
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
		if (AchievementId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AchievementId);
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
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaReceiveBattleAchievementRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.AchievementId != 0)
			{
				AchievementId = _1.AchievementId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AchievementId = _1.ReadInt32();
			}
		}
	}
}
