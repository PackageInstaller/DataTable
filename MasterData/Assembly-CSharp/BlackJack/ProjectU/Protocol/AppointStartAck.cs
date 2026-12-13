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
	public AppointStartAck(AppointStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		AppointId_ = _1.AppointId_;
		Round_ = _1.Round_;
		CharIdList_ = _1.CharIdList_.Clone();
		StartTime_ = _1.StartTime_;
		CompleteTimeSec_ = _1.CompleteTimeSec_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointStartAck Clone()
	{
		return new AppointStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointStartAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (AppointId != _1.AppointId)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (!CharIdList_.Equals(_1.CharIdList_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (CompleteTimeSec != _1.CompleteTimeSec)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (AppointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AppointId);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Round);
		}
		CharIdList_.WriteTo(_1, _repeated_CharIdList_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(StartTime);
		}
		if (CompleteTimeSec != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CompleteTimeSec);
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
	public void MergeFrom(AppointStartAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.AppointId != 0)
			{
				AppointId = _1.AppointId;
			}
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			CharIdList_.Add(_1.CharIdList_);
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.CompleteTimeSec != 0)
			{
				CompleteTimeSec = _1.CompleteTimeSec;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				AppointId = _1.ReadInt32();
				break;
			case 24u:
				Round = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CharIdList_.AddEntriesFrom(_1, _repeated_CharIdList_codec);
				break;
			case 40u:
				StartTime = _1.ReadInt64();
				break;
			case 48u:
				CompleteTimeSec = _1.ReadInt32();
				break;
			}
		}
	}
}
