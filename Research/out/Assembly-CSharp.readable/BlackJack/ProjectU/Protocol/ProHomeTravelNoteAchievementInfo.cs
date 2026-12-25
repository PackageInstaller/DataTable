using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelNoteAchievementInfo : IMessage<ProHomeTravelNoteAchievementInfo>, IMessage, IEquatable<ProHomeTravelNoteAchievementInfo>, IDeepCloneable<ProHomeTravelNoteAchievementInfo>
{
	private static readonly MessageParser<ProHomeTravelNoteAchievementInfo> _parser = new MessageParser<ProHomeTravelNoteAchievementInfo>(() => new ProHomeTravelNoteAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int AchievementIdFieldNumber = 1;

	private int AchievementId_;

	public const int CompleteTimeFieldNumber = 2;

	private long CompleteTime_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	public const int IsCompleteFieldNumber = 4;

	private bool IsComplete_;

	public const int IsReceiveRewardFieldNumber = 5;

	private bool IsReceiveReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelNoteAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(290);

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
	public long CompleteTime
	{
		get
		{
			return CompleteTime_;
		}
		set
		{
			CompleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsComplete
	{
		get
		{
			return IsComplete_;
		}
		set
		{
			IsComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsReceiveReward
	{
		get
		{
			return IsReceiveReward_;
		}
		set
		{
			IsReceiveReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteAchievementInfo(ProHomeTravelNoteAchievementInfo p1)
		: this()
	{
		AchievementId_ = p1.AchievementId_;
		CompleteTime_ = p1.CompleteTime_;
		CharacterId_ = p1.CharacterId_;
		IsComplete_ = p1.IsComplete_;
		IsReceiveReward_ = p1.IsReceiveReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteAchievementInfo Clone()
	{
		return new ProHomeTravelNoteAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelNoteAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelNoteAchievementInfo p1)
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
		if (CompleteTime != p1.CompleteTime)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (IsComplete != p1.IsComplete)
		{
			return false;
		}
		if (IsReceiveReward != p1.IsReceiveReward)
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
		if (CompleteTime != 0L)
		{
			num ^= CompleteTime.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (IsComplete)
		{
			num ^= IsComplete.GetHashCode();
		}
		if (IsReceiveReward)
		{
			num ^= IsReceiveReward.GetHashCode();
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
		if (CompleteTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(CompleteTime);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterId);
		}
		if (IsComplete)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsComplete);
		}
		if (IsReceiveReward)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsReceiveReward);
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
		if (CompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CompleteTime);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (IsComplete)
		{
			num += 2;
		}
		if (IsReceiveReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeTravelNoteAchievementInfo p1)
	{
		if (p1 != null)
		{
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
			}
			if (p1.CompleteTime != 0L)
			{
				CompleteTime = p1.CompleteTime;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.IsComplete)
			{
				IsComplete = p1.IsComplete;
			}
			if (p1.IsReceiveReward)
			{
				IsReceiveReward = p1.IsReceiveReward;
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
				AchievementId = p1.ReadInt32();
				break;
			case 16u:
				CompleteTime = p1.ReadInt64();
				break;
			case 24u:
				CharacterId = p1.ReadInt32();
				break;
			case 32u:
				IsComplete = p1.ReadBool();
				break;
			case 40u:
				IsReceiveReward = p1.ReadBool();
				break;
			}
		}
	}
}
