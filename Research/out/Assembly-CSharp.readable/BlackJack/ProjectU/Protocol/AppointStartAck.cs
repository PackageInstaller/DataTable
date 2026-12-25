using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointStartAck : IMessage<AppointStartAck>, IMessage, IEquatable<AppointStartAck>, IDeepCloneable<AppointStartAck>
{
	private static readonly MessageParser<AppointStartAck> _parser = new MessageParser<AppointStartAck>(() => new AppointStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AppointIdFieldNumber = 2;

	private int AppointId_;

	public const int RoundFieldNumber = 3;

	private int Round_;

	public const int CharIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharIdList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CharIdList_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 5;

	private long StartTime_;

	public const int CompleteTimeSecFieldNumber = 6;

	private int CompleteTimeSec_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AppointId
	{
		get
		{
			return AppointId_;
		}
		set
		{
			AppointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIdList => CharIdList_;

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
	public int CompleteTimeSec
	{
		get
		{
			return CompleteTimeSec_;
		}
		set
		{
			CompleteTimeSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointStartAck()
	{
	}

	[DebuggerNonUserCode]
	public AppointStartAck(AppointStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AppointId_ = p1.AppointId_;
		Round_ = p1.Round_;
		CharIdList_ = p1.CharIdList_.Clone();
		StartTime_ = p1.StartTime_;
		CompleteTimeSec_ = p1.CompleteTimeSec_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointStartAck Clone()
	{
		return new AppointStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointStartAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (AppointId != p1.AppointId)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (!CharIdList_.Equals(p1.CharIdList_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (CompleteTimeSec != p1.CompleteTimeSec)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (AppointId != 0)
		{
			num ^= AppointId.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		num ^= CharIdList_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (CompleteTimeSec != 0)
		{
			num ^= CompleteTimeSec.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (AppointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AppointId);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Round);
		}
		CharIdList_.WriteTo(p1, _repeated_CharIdList_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(StartTime);
		}
		if (CompleteTimeSec != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CompleteTimeSec);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (AppointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AppointId);
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		num += CharIdList_.CalculateSize(_repeated_CharIdList_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (CompleteTimeSec != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteTimeSec);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointStartAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.AppointId != 0)
			{
				AppointId = p1.AppointId;
			}
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			CharIdList_.Add(p1.CharIdList_);
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.CompleteTimeSec != 0)
			{
				CompleteTimeSec = p1.CompleteTimeSec;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				AppointId = p1.ReadInt32();
				break;
			case 24u:
				Round = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CharIdList_.AddEntriesFrom(p1, _repeated_CharIdList_codec);
				break;
			case 40u:
				StartTime = p1.ReadInt64();
				break;
			case 48u:
				CompleteTimeSec = p1.ReadInt32();
				break;
			}
		}
	}
}
