using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterAchievementInfo : IMessage<ProCharacterAchievementInfo>, IMessage, IEquatable<ProCharacterAchievementInfo>, IDeepCloneable<ProCharacterAchievementInfo>
{
	private static readonly MessageParser<ProCharacterAchievementInfo> _parser = new MessageParser<ProCharacterAchievementInfo>(() => new ProCharacterAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int AchievementIdFieldNumber = 1;

	private int AchievementId_;

	public const int IsCompletedFieldNumber = 2;

	private bool IsCompleted_;

	public const int IsGetRewardFieldNumber = 3;

	private bool IsGetReward_;

	public const int ProgressFieldNumber = 4;

	private int Progress_;

	public const int ParentAchievementIdFieldNumber = 5;

	private int ParentAchievementId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(15);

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
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGetReward
	{
		get
		{
			return IsGetReward_;
		}
		set
		{
			IsGetReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Progress
	{
		get
		{
			return Progress_;
		}
		set
		{
			Progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParentAchievementId
	{
		get
		{
			return ParentAchievementId_;
		}
		set
		{
			ParentAchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterAchievementInfo(ProCharacterAchievementInfo p1)
		: this()
	{
		AchievementId_ = p1.AchievementId_;
		IsCompleted_ = p1.IsCompleted_;
		IsGetReward_ = p1.IsGetReward_;
		Progress_ = p1.Progress_;
		ParentAchievementId_ = p1.ParentAchievementId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterAchievementInfo Clone()
	{
		return new ProCharacterAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterAchievementInfo p1)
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
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (IsGetReward != p1.IsGetReward)
		{
			return false;
		}
		if (Progress != p1.Progress)
		{
			return false;
		}
		if (ParentAchievementId != p1.ParentAchievementId)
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
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (IsGetReward)
		{
			num ^= IsGetReward.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (ParentAchievementId != 0)
		{
			num ^= ParentAchievementId.GetHashCode();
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
		if (IsCompleted)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsCompleted);
		}
		if (IsGetReward)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsGetReward);
		}
		if (Progress != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Progress);
		}
		if (ParentAchievementId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ParentAchievementId);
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
		if (IsCompleted)
		{
			num += 2;
		}
		if (IsGetReward)
		{
			num += 2;
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (ParentAchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParentAchievementId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterAchievementInfo p1)
	{
		if (p1 != null)
		{
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
			}
			if (p1.IsCompleted)
			{
				IsCompleted = p1.IsCompleted;
			}
			if (p1.IsGetReward)
			{
				IsGetReward = p1.IsGetReward;
			}
			if (p1.Progress != 0)
			{
				Progress = p1.Progress;
			}
			if (p1.ParentAchievementId != 0)
			{
				ParentAchievementId = p1.ParentAchievementId;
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
				IsCompleted = p1.ReadBool();
				break;
			case 24u:
				IsGetReward = p1.ReadBool();
				break;
			case 32u:
				Progress = p1.ReadInt32();
				break;
			case 40u:
				ParentAchievementId = p1.ReadInt32();
				break;
			}
		}
	}
}
