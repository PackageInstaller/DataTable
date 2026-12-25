using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCelebrityStoryEventInfo : IMessage<ProCelebrityStoryEventInfo>, IMessage, IEquatable<ProCelebrityStoryEventInfo>, IDeepCloneable<ProCelebrityStoryEventInfo>
{
	private static readonly MessageParser<ProCelebrityStoryEventInfo> _parser = new MessageParser<ProCelebrityStoryEventInfo>(() => new ProCelebrityStoryEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int DoneEffectIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_DoneEffectIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> DoneEffectIds_ = new RepeatedField<int>();

	public const int StartAgeFieldNumber = 2;

	private int StartAge_;

	public const int EndAgeFieldNumber = 3;

	private int EndAge_;

	public const int RealEndAgeFieldNumber = 4;

	private int RealEndAge_;

	public const int EventIdFieldNumber = 5;

	private int EventId_;

	public const int RandomSeedFieldNumber = 6;

	private int RandomSeed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCelebrityStoryEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> DoneEffectIds => DoneEffectIds_;

	[DebuggerNonUserCode]
	public int StartAge
	{
		get
		{
			return StartAge_;
		}
		set
		{
			StartAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndAge
	{
		get
		{
			return EndAge_;
		}
		set
		{
			EndAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RealEndAge
	{
		get
		{
			return RealEndAge_;
		}
		set
		{
			RealEndAge_ = value;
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
	public int RandomSeed
	{
		get
		{
			return RandomSeed_;
		}
		set
		{
			RandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEventInfo(ProCelebrityStoryEventInfo p1)
		: this()
	{
		DoneEffectIds_ = p1.DoneEffectIds_.Clone();
		StartAge_ = p1.StartAge_;
		EndAge_ = p1.EndAge_;
		RealEndAge_ = p1.RealEndAge_;
		EventId_ = p1.EventId_;
		RandomSeed_ = p1.RandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEventInfo Clone()
	{
		return new ProCelebrityStoryEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCelebrityStoryEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCelebrityStoryEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!DoneEffectIds_.Equals(p1.DoneEffectIds_))
		{
			return false;
		}
		if (StartAge != p1.StartAge)
		{
			return false;
		}
		if (EndAge != p1.EndAge)
		{
			return false;
		}
		if (RealEndAge != p1.RealEndAge)
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (RandomSeed != p1.RandomSeed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DoneEffectIds_.GetHashCode();
		if (StartAge != 0)
		{
			num ^= StartAge.GetHashCode();
		}
		if (EndAge != 0)
		{
			num ^= EndAge.GetHashCode();
		}
		if (RealEndAge != 0)
		{
			num ^= RealEndAge.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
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
		DoneEffectIds_.WriteTo(p1, _repeated_DoneEffectIds_codec);
		if (StartAge != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StartAge);
		}
		if (EndAge != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EndAge);
		}
		if (RealEndAge != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RealEndAge);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EventId);
		}
		if (RandomSeed != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RandomSeed);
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
		num += DoneEffectIds_.CalculateSize(_repeated_DoneEffectIds_codec);
		if (StartAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartAge);
		}
		if (EndAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndAge);
		}
		if (RealEndAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RealEndAge);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCelebrityStoryEventInfo p1)
	{
		if (p1 != null)
		{
			DoneEffectIds_.Add(p1.DoneEffectIds_);
			if (p1.StartAge != 0)
			{
				StartAge = p1.StartAge;
			}
			if (p1.EndAge != 0)
			{
				EndAge = p1.EndAge;
			}
			if (p1.RealEndAge != 0)
			{
				RealEndAge = p1.RealEndAge;
			}
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.RandomSeed != 0)
			{
				RandomSeed = p1.RandomSeed;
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
			case 10u:
				DoneEffectIds_.AddEntriesFrom(p1, _repeated_DoneEffectIds_codec);
				break;
			case 16u:
				StartAge = p1.ReadInt32();
				break;
			case 24u:
				EndAge = p1.ReadInt32();
				break;
			case 32u:
				RealEndAge = p1.ReadInt32();
				break;
			case 40u:
				EventId = p1.ReadInt32();
				break;
			case 48u:
				RandomSeed = p1.ReadInt32();
				break;
			}
		}
	}
}
