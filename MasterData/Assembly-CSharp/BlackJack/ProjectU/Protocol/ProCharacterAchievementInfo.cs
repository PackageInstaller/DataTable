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
	public ProCharacterAchievementInfo(ProCharacterAchievementInfo _1)
		: this()
	{
		AchievementId_ = _1.AchievementId_;
		IsCompleted_ = _1.IsCompleted_;
		IsGetReward_ = _1.IsGetReward_;
		Progress_ = _1.Progress_;
		ParentAchievementId_ = _1.ParentAchievementId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterAchievementInfo Clone()
	{
		return new ProCharacterAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterAchievementInfo _1)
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
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		if (IsGetReward != _1.IsGetReward)
		{
			return false;
		}
		if (Progress != _1.Progress)
		{
			return false;
		}
		if (ParentAchievementId != _1.ParentAchievementId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AchievementId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AchievementId);
		}
		if (IsCompleted)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsCompleted);
		}
		if (IsGetReward)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsGetReward);
		}
		if (Progress != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Progress);
		}
		if (ParentAchievementId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ParentAchievementId);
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
	public void MergeFrom(ProCharacterAchievementInfo _1)
	{
		if (_1 != null)
		{
			if (_1.AchievementId != 0)
			{
				AchievementId = _1.AchievementId;
			}
			if (_1.IsCompleted)
			{
				IsCompleted = _1.IsCompleted;
			}
			if (_1.IsGetReward)
			{
				IsGetReward = _1.IsGetReward;
			}
			if (_1.Progress != 0)
			{
				Progress = _1.Progress;
			}
			if (_1.ParentAchievementId != 0)
			{
				ParentAchievementId = _1.ParentAchievementId;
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
				IsCompleted = _1.ReadBool();
				break;
			case 24u:
				IsGetReward = _1.ReadBool();
				break;
			case 32u:
				Progress = _1.ReadInt32();
				break;
			case 40u:
				ParentAchievementId = _1.ReadInt32();
				break;
			}
		}
	}
}
