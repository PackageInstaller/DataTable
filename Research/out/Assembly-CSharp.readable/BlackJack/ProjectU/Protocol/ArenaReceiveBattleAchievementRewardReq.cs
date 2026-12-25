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
	public ArenaReceiveBattleAchievementRewardReq(ArenaReceiveBattleAchievementRewardReq p1)
		: this()
	{
		AchievementId_ = p1.AchievementId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaReceiveBattleAchievementRewardReq Clone()
	{
		return new ArenaReceiveBattleAchievementRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaReceiveBattleAchievementRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaReceiveBattleAchievementRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AchievementId != p1.AchievementId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AchievementId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AchievementId);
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
	public void MergeFrom(ArenaReceiveBattleAchievementRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				AchievementId = p1.ReadInt32();
			}
		}
	}
}
