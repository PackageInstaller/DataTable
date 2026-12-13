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
	public ProCelebrityStoryEventInfo(ProCelebrityStoryEventInfo _1)
		: this()
	{
		DoneEffectIds_ = _1.DoneEffectIds_.Clone();
		StartAge_ = _1.StartAge_;
		EndAge_ = _1.EndAge_;
		RealEndAge_ = _1.RealEndAge_;
		EventId_ = _1.EventId_;
		RandomSeed_ = _1.RandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryEventInfo Clone()
	{
		return new ProCelebrityStoryEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCelebrityStoryEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCelebrityStoryEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!DoneEffectIds_.Equals(_1.DoneEffectIds_))
		{
			return false;
		}
		if (StartAge != _1.StartAge)
		{
			return false;
		}
		if (EndAge != _1.EndAge)
		{
			return false;
		}
		if (RealEndAge != _1.RealEndAge)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (RandomSeed != _1.RandomSeed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		DoneEffectIds_.WriteTo(_1, _repeated_DoneEffectIds_codec);
		if (StartAge != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StartAge);
		}
		if (EndAge != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EndAge);
		}
		if (RealEndAge != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RealEndAge);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EventId);
		}
		if (RandomSeed != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RandomSeed);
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
	public void MergeFrom(ProCelebrityStoryEventInfo _1)
	{
		if (_1 != null)
		{
			DoneEffectIds_.Add(_1.DoneEffectIds_);
			if (_1.StartAge != 0)
			{
				StartAge = _1.StartAge;
			}
			if (_1.EndAge != 0)
			{
				EndAge = _1.EndAge;
			}
			if (_1.RealEndAge != 0)
			{
				RealEndAge = _1.RealEndAge;
			}
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.RandomSeed != 0)
			{
				RandomSeed = _1.RandomSeed;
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
			case 10u:
				DoneEffectIds_.AddEntriesFrom(_1, _repeated_DoneEffectIds_codec);
				break;
			case 16u:
				StartAge = _1.ReadInt32();
				break;
			case 24u:
				EndAge = _1.ReadInt32();
				break;
			case 32u:
				RealEndAge = _1.ReadInt32();
				break;
			case 40u:
				EventId = _1.ReadInt32();
				break;
			case 48u:
				RandomSeed = _1.ReadInt32();
				break;
			}
		}
	}
}
