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
	public ArenaSeasonInfoCopreationTaskList(ArenaSeasonInfoCopreationTaskList _1)
		: this()
	{
		MissionId_ = _1.MissionId_;
		RewardLockTime_ = _1.RewardLockTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSeasonInfoCopreationTaskList Clone()
	{
		return new ArenaSeasonInfoCopreationTaskList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaSeasonInfoCopreationTaskList);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSeasonInfoCopreationTaskList _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MissionId != _1.MissionId)
		{
			return false;
		}
		if (RewardLockTime != _1.RewardLockTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MissionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MissionId);
		}
		if (RewardLockTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardLockTime);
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
	public void MergeFrom(ArenaSeasonInfoCopreationTaskList _1)
	{
		if (_1 != null)
		{
			if (_1.MissionId != 0)
			{
				MissionId = _1.MissionId;
			}
			if (_1.RewardLockTime != 0)
			{
				RewardLockTime = _1.RewardLockTime;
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
				MissionId = _1.ReadInt32();
				break;
			case 16u:
				RewardLockTime = _1.ReadInt32();
				break;
			}
		}
	}
}
