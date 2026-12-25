using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ArenaSeasonInfoCopreationTaskList : IMessage<ArenaSeasonInfoCopreationTaskList>, IMessage, IEquatable<ArenaSeasonInfoCopreationTaskList>, IDeepCloneable<ArenaSeasonInfoCopreationTaskList>
{
	private static readonly MessageParser<ArenaSeasonInfoCopreationTaskList> _parser = new MessageParser<ArenaSeasonInfoCopreationTaskList>(() => new ArenaSeasonInfoCopreationTaskList());

	private UnknownFieldSet _unknownFields;

	public const int MissionIdFieldNumber = 1;

	private int MissionId_;

	public const int RewardLockTimeFieldNumber = 2;

	private int RewardLockTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaSeasonInfoCopreationTaskList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MissionId
	{
		get
		{
			return MissionId_;
		}
		set
		{
			MissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardLockTime
	{
		get
		{
			return RewardLockTime_;
		}
		set
		{
			RewardLockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaSeasonInfoCopreationTaskList()
	{
	}

	[DebuggerNonUserCode]
	public ArenaSeasonInfoCopreationTaskList(ArenaSeasonInfoCopreationTaskList p1)
		: this()
	{
		MissionId_ = p1.MissionId_;
		RewardLockTime_ = p1.RewardLockTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSeasonInfoCopreationTaskList Clone()
	{
		return new ArenaSeasonInfoCopreationTaskList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaSeasonInfoCopreationTaskList);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSeasonInfoCopreationTaskList p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MissionId != p1.MissionId)
		{
			return false;
		}
		if (RewardLockTime != p1.RewardLockTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
		}
		if (RewardLockTime != 0)
		{
			num ^= RewardLockTime.GetHashCode();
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
		if (MissionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MissionId);
		}
		if (RewardLockTime != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardLockTime);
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
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (RewardLockTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardLockTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaSeasonInfoCopreationTaskList p1)
	{
		if (p1 != null)
		{
			if (p1.MissionId != 0)
			{
				MissionId = p1.MissionId;
			}
			if (p1.RewardLockTime != 0)
			{
				RewardLockTime = p1.RewardLockTime;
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
				MissionId = p1.ReadInt32();
				break;
			case 16u:
				RewardLockTime = p1.ReadInt32();
				break;
			}
		}
	}
}
