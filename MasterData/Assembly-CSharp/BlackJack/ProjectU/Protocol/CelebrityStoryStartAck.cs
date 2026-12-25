using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CelebrityStoryStartAck : IMessage<CelebrityStoryStartAck>, IMessage, IEquatable<CelebrityStoryStartAck>, IDeepCloneable<CelebrityStoryStartAck>
{
	private static readonly MessageParser<CelebrityStoryStartAck> _parser = new MessageParser<CelebrityStoryStartAck>(() => new CelebrityStoryStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int OriginIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_OriginIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> OriginIds_ = new RepeatedField<int>();

	public const int OriginPropsFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_OriginProps_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> OriginProps_ = new MapField<int, int>();

	public const int DoEventInfoFieldNumber = 5;

	private ProCelebrityStoryEventInfo DoEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CelebrityStoryStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OriginIds => OriginIds_;

	[DebuggerNonUserCode]
	public MapField<int, int> OriginProps => OriginProps_;

	[DebuggerNonUserCode]
	public ProCelebrityStoryEventInfo DoEventInfo
	{
		get
		{
			return DoEventInfo_;
		}
		set
		{
			DoEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CelebrityStoryStartAck()
	{
	}

	[DebuggerNonUserCode]
	public CelebrityStoryStartAck(CelebrityStoryStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		OriginIds_ = p1.OriginIds_.Clone();
		OriginProps_ = p1.OriginProps_.Clone();
		DoEventInfo_ = ((p1.DoEventInfo_ != null) ? p1.DoEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryStartAck Clone()
	{
		return new CelebrityStoryStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CelebrityStoryStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryStartAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!OriginIds_.Equals(p1.OriginIds_))
		{
			return false;
		}
		if (!OriginProps.Equals(p1.OriginProps))
		{
			return false;
		}
		if (!object.Equals(DoEventInfo, p1.DoEventInfo))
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		num ^= OriginIds_.GetHashCode();
		num ^= OriginProps.GetHashCode();
		if (DoEventInfo_ != null)
		{
			num ^= DoEventInfo.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		OriginIds_.WriteTo(p1, _repeated_OriginIds_codec);
		OriginProps_.WriteTo(p1, _map_OriginProps_codec);
		if (DoEventInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(DoEventInfo);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		num += OriginIds_.CalculateSize(_repeated_OriginIds_codec);
		num += OriginProps_.CalculateSize(_map_OriginProps_codec);
		if (DoEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DoEventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CelebrityStoryStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		OriginIds_.Add(p1.OriginIds_);
		OriginProps_.Add(p1.OriginProps_);
		if (p1.DoEventInfo_ != null)
		{
			if (DoEventInfo_ == null)
			{
				DoEventInfo_ = new ProCelebrityStoryEventInfo();
			}
			DoEventInfo.MergeFrom(p1.DoEventInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				OriginIds_.AddEntriesFrom(p1, _repeated_OriginIds_codec);
				break;
			case 34u:
				OriginProps_.AddEntriesFrom(p1, _map_OriginProps_codec);
				break;
			case 42u:
				if (DoEventInfo_ == null)
				{
					DoEventInfo_ = new ProCelebrityStoryEventInfo();
				}
				p1.ReadMessage(DoEventInfo_);
				break;
			}
		}
	}
}
