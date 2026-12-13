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
	public ProGuildActivityInfo(ProGuildActivityInfo _1)
		: this()
	{
		ActivityType_ = _1.ActivityType_;
		ActivityId_ = _1.ActivityId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		InstanceId_ = _1.InstanceId_;
		ExpeditionInfo_ = ((_1.ExpeditionInfo_ != null) ? _1.ExpeditionInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildActivityInfo Clone()
	{
		return new ProGuildActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(ExpeditionInfo, _1.ExpeditionInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ActivityType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActivityType);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(EndTime);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteUInt64(InstanceId);
		}
		if (ExpeditionInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(ExpeditionInfo);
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
	public void MergeFrom(ProGuildActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ActivityType != 0)
		{
			ActivityType = _1.ActivityType;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.StartTime != 0L)
		{
			StartTime = _1.StartTime;
		}
		if (_1.EndTime != 0L)
		{
			EndTime = _1.EndTime;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.ExpeditionInfo_ != null)
		{
			if (ExpeditionInfo_ == null)
			{
				ExpeditionInfo_ = new ProGuildExpeditionActivityInfo();
			}
			ExpeditionInfo.MergeFrom(_1.ExpeditionInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				ActivityType = _1.ReadInt32();
				break;
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				StartTime = _1.ReadInt64();
				break;
			case 32u:
				EndTime = _1.ReadInt64();
				break;
			case 40u:
				InstanceId = _1.ReadUInt64();
				break;
			case 50u:
				if (ExpeditionInfo_ == null)
				{
					ExpeditionInfo_ = new ProGuildExpeditionActivityInfo();
				}
				_1.ReadMessage(ExpeditionInfo_);
				break;
			}
		}
	}
}
