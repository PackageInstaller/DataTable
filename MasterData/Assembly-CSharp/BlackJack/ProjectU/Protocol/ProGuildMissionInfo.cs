using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMissionInfo : IMessage<ProGuildMissionInfo>, IMessage, IEquatable<ProGuildMissionInfo>, IDeepCloneable<ProGuildMissionInfo>
{
	private static readonly MessageParser<ProGuildMissionInfo> _parser = new MessageParser<ProGuildMissionInfo>(() => new ProGuildMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int MissionIdFieldNumber = 1;

	private int MissionId_;

	public const int EndTimeFieldNumber = 2;

	private long EndTime_;

	public const int CompleteCondProgressFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CompleteCondProgress_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CompleteCondProgress_ = new RepeatedField<int>();

	public const int IsCompletedFieldNumber = 4;

	private bool IsCompleted_;

	public const int GetRewardMembersFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_GetRewardMembers_codec = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> GetRewardMembers_ = new RepeatedField<string>();

	public const int FromScheduleIdFieldNumber = 6;

	private int FromScheduleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(8);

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
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteCondProgress => CompleteCondProgress_;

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
	public RepeatedField<string> GetRewardMembers => GetRewardMembers_;

	[DebuggerNonUserCode]
	public int FromScheduleId
	{
		get
		{
			return FromScheduleId_;
		}
		set
		{
			FromScheduleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMissionInfo(ProGuildMissionInfo _1)
		: this()
	{
		MissionId_ = _1.MissionId_;
		EndTime_ = _1.EndTime_;
		CompleteCondProgress_ = _1.CompleteCondProgress_.Clone();
		IsCompleted_ = _1.IsCompleted_;
		GetRewardMembers_ = _1.GetRewardMembers_.Clone();
		FromScheduleId_ = _1.FromScheduleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMissionInfo Clone()
	{
		return new ProGuildMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMissionInfo _1)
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
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (!CompleteCondProgress_.Equals(_1.CompleteCondProgress_))
		{
			return false;
		}
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		if (!GetRewardMembers_.Equals(_1.GetRewardMembers_))
		{
			return false;
		}
		if (FromScheduleId != _1.FromScheduleId)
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
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= CompleteCondProgress_.GetHashCode();
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		num ^= GetRewardMembers_.GetHashCode();
		if (FromScheduleId != 0)
		{
			num ^= FromScheduleId.GetHashCode();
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
		if (EndTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(EndTime);
		}
		CompleteCondProgress_.WriteTo(_1, _repeated_CompleteCondProgress_codec);
		if (IsCompleted)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsCompleted);
		}
		GetRewardMembers_.WriteTo(_1, _repeated_GetRewardMembers_codec);
		if (FromScheduleId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FromScheduleId);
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
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += CompleteCondProgress_.CalculateSize(_repeated_CompleteCondProgress_codec);
		if (IsCompleted)
		{
			num += 2;
		}
		num += GetRewardMembers_.CalculateSize(_repeated_GetRewardMembers_codec);
		if (FromScheduleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromScheduleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildMissionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MissionId != 0)
			{
				MissionId = _1.MissionId;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			CompleteCondProgress_.Add(_1.CompleteCondProgress_);
			if (_1.IsCompleted)
			{
				IsCompleted = _1.IsCompleted;
			}
			GetRewardMembers_.Add(_1.GetRewardMembers_);
			if (_1.FromScheduleId != 0)
			{
				FromScheduleId = _1.FromScheduleId;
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
				EndTime = _1.ReadInt64();
				break;
			case 24u:
			case 26u:
				CompleteCondProgress_.AddEntriesFrom(_1, _repeated_CompleteCondProgress_codec);
				break;
			case 32u:
				IsCompleted = _1.ReadBool();
				break;
			case 42u:
				GetRewardMembers_.AddEntriesFrom(_1, _repeated_GetRewardMembers_codec);
				break;
			case 48u:
				FromScheduleId = _1.ReadInt32();
				break;
			}
		}
	}
}
