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
	public ProGuildMissionInfo(ProGuildMissionInfo p1)
		: this()
	{
		MissionId_ = p1.MissionId_;
		EndTime_ = p1.EndTime_;
		CompleteCondProgress_ = p1.CompleteCondProgress_.Clone();
		IsCompleted_ = p1.IsCompleted_;
		GetRewardMembers_ = p1.GetRewardMembers_.Clone();
		FromScheduleId_ = p1.FromScheduleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMissionInfo Clone()
	{
		return new ProGuildMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMissionInfo p1)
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
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (!CompleteCondProgress_.Equals(p1.CompleteCondProgress_))
		{
			return false;
		}
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (!GetRewardMembers_.Equals(p1.GetRewardMembers_))
		{
			return false;
		}
		if (FromScheduleId != p1.FromScheduleId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MissionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MissionId);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(EndTime);
		}
		CompleteCondProgress_.WriteTo(p1, _repeated_CompleteCondProgress_codec);
		if (IsCompleted)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsCompleted);
		}
		GetRewardMembers_.WriteTo(p1, _repeated_GetRewardMembers_codec);
		if (FromScheduleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FromScheduleId);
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
	public void MergeFrom(ProGuildMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MissionId != 0)
			{
				MissionId = p1.MissionId;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			CompleteCondProgress_.Add(p1.CompleteCondProgress_);
			if (p1.IsCompleted)
			{
				IsCompleted = p1.IsCompleted;
			}
			GetRewardMembers_.Add(p1.GetRewardMembers_);
			if (p1.FromScheduleId != 0)
			{
				FromScheduleId = p1.FromScheduleId;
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
				EndTime = p1.ReadInt64();
				break;
			case 24u:
			case 26u:
				CompleteCondProgress_.AddEntriesFrom(p1, _repeated_CompleteCondProgress_codec);
				break;
			case 32u:
				IsCompleted = p1.ReadBool();
				break;
			case 42u:
				GetRewardMembers_.AddEntriesFrom(p1, _repeated_GetRewardMembers_codec);
				break;
			case 48u:
				FromScheduleId = p1.ReadInt32();
				break;
			}
		}
	}
}
