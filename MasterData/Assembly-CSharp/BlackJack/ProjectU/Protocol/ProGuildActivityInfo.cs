using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildActivityInfo : IMessage<ProGuildActivityInfo>, IMessage, IEquatable<ProGuildActivityInfo>, IDeepCloneable<ProGuildActivityInfo>
{
	private static readonly MessageParser<ProGuildActivityInfo> _parser = new MessageParser<ProGuildActivityInfo>(() => new ProGuildActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityTypeFieldNumber = 1;

	private int ActivityType_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int StartTimeFieldNumber = 3;

	private long StartTime_;

	public const int EndTimeFieldNumber = 4;

	private long EndTime_;

	public const int InstanceIdFieldNumber = 5;

	private ulong InstanceId_;

	public const int ExpeditionInfoFieldNumber = 6;

	private ProGuildExpeditionActivityInfo ExpeditionInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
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
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionActivityInfo ExpeditionInfo
	{
		get
		{
			return ExpeditionInfo_;
		}
		set
		{
			ExpeditionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildActivityInfo(ProGuildActivityInfo p1)
		: this()
	{
		ActivityType_ = p1.ActivityType_;
		ActivityId_ = p1.ActivityId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		InstanceId_ = p1.InstanceId_;
		ExpeditionInfo_ = ((p1.ExpeditionInfo_ != null) ? p1.ExpeditionInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildActivityInfo Clone()
	{
		return new ProGuildActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(ExpeditionInfo, p1.ExpeditionInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityType != 0)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ExpeditionInfo_ != null)
		{
			num ^= ExpeditionInfo.GetHashCode();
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
		if (ActivityType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityType);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(EndTime);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteUInt64(InstanceId);
		}
		if (ExpeditionInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(ExpeditionInfo);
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
		if (ActivityType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityType);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (ExpeditionInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ExpeditionInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ActivityType != 0)
		{
			ActivityType = p1.ActivityType;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (p1.StartTime != 0L)
		{
			StartTime = p1.StartTime;
		}
		if (p1.EndTime != 0L)
		{
			EndTime = p1.EndTime;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.ExpeditionInfo_ != null)
		{
			if (ExpeditionInfo_ == null)
			{
				ExpeditionInfo_ = new ProGuildExpeditionActivityInfo();
			}
			ExpeditionInfo.MergeFrom(p1.ExpeditionInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ActivityType = p1.ReadInt32();
				break;
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				StartTime = p1.ReadInt64();
				break;
			case 32u:
				EndTime = p1.ReadInt64();
				break;
			case 40u:
				InstanceId = p1.ReadUInt64();
				break;
			case 50u:
				if (ExpeditionInfo_ == null)
				{
					ExpeditionInfo_ = new ProGuildExpeditionActivityInfo();
				}
				p1.ReadMessage(ExpeditionInfo_);
				break;
			}
		}
	}
}
