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
	public ProHomeTravelNoteAchievementInfo(ProHomeTravelNoteAchievementInfo _1)
		: this()
	{
		AchievementId_ = _1.AchievementId_;
		CompleteTime_ = _1.CompleteTime_;
		CharacterId_ = _1.CharacterId_;
		IsComplete_ = _1.IsComplete_;
		IsReceiveReward_ = _1.IsReceiveReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteAchievementInfo Clone()
	{
		return new ProHomeTravelNoteAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeTravelNoteAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelNoteAchievementInfo _1)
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
		if (CompleteTime != _1.CompleteTime)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (IsComplete != _1.IsComplete)
		{
			return false;
		}
		if (IsReceiveReward != _1.IsReceiveReward)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AchievementId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AchievementId);
		}
		if (CompleteTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CompleteTime);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharacterId);
		}
		if (IsComplete)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsComplete);
		}
		if (IsReceiveReward)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsReceiveReward);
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
	public void MergeFrom(ProHomeTravelNoteAchievementInfo _1)
	{
		if (_1 != null)
		{
			if (_1.AchievementId != 0)
			{
				AchievementId = _1.AchievementId;
			}
			if (_1.CompleteTime != 0L)
			{
				CompleteTime = _1.CompleteTime;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.IsComplete)
			{
				IsComplete = _1.IsComplete;
			}
			if (_1.IsReceiveReward)
			{
				IsReceiveReward = _1.IsReceiveReward;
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
				AchievementId = _1.ReadInt32();
				break;
			case 16u:
				CompleteTime = _1.ReadInt64();
				break;
			case 24u:
				CharacterId = _1.ReadInt32();
				break;
			case 32u:
				IsComplete = _1.ReadBool();
				break;
			case 40u:
				IsReceiveReward = _1.ReadBool();
				break;
			}
		}
	}
}
