using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomePlantSeedEventInfo : IMessage<ProHomePlantSeedEventInfo>, IMessage, IEquatable<ProHomePlantSeedEventInfo>, IDeepCloneable<ProHomePlantSeedEventInfo>
{
	private static readonly MessageParser<ProHomePlantSeedEventInfo> _parser = new MessageParser<ProHomePlantSeedEventInfo>(() => new ProHomePlantSeedEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int SeedIdFieldNumber = 2;

	private int SeedId_;

	public const int EventIdFieldNumber = 3;

	private int EventId_;

	public const int StartTimeFieldNumber = 4;

	private long StartTime_;

	public const int EndTimeFieldNumber = 5;

	private long EndTime_;

	public const int IsCompleteFieldNumber = 6;

	private bool IsComplete_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomePlantSeedEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(281);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeedId
	{
		get
		{
			return SeedId_;
		}
		set
		{
			SeedId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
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
	public bool IsComplete
	{
		get
		{
			return IsComplete_;
		}
		set
		{
			IsComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomePlantSeedEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomePlantSeedEventInfo(ProHomePlantSeedEventInfo p1)
		: this()
	{
		Index_ = p1.Index_;
		SeedId_ = p1.SeedId_;
		EventId_ = p1.EventId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		IsComplete_ = p1.IsComplete_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomePlantSeedEventInfo Clone()
	{
		return new ProHomePlantSeedEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomePlantSeedEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomePlantSeedEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (SeedId != p1.SeedId)
		{
			return false;
		}
		if (EventId != p1.EventId)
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
		if (IsComplete != p1.IsComplete)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SeedId != 0)
		{
			num ^= SeedId.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (IsComplete)
		{
			num ^= IsComplete.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (SeedId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SeedId);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EventId);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(EndTime);
		}
		if (IsComplete)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsComplete);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SeedId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeedId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (IsComplete)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomePlantSeedEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.SeedId != 0)
			{
				SeedId = p1.SeedId;
			}
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			if (p1.IsComplete)
			{
				IsComplete = p1.IsComplete;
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
				Index = p1.ReadInt32();
				break;
			case 16u:
				SeedId = p1.ReadInt32();
				break;
			case 24u:
				EventId = p1.ReadInt32();
				break;
			case 32u:
				StartTime = p1.ReadInt64();
				break;
			case 40u:
				EndTime = p1.ReadInt64();
				break;
			case 48u:
				IsComplete = p1.ReadBool();
				break;
			}
		}
	}
}
