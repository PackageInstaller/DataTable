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
	public CelebrityStoryStartAck(CelebrityStoryStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		OriginIds_ = _1.OriginIds_.Clone();
		OriginProps_ = _1.OriginProps_.Clone();
		DoEventInfo_ = ((_1.DoEventInfo_ != null) ? _1.DoEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryStartAck Clone()
	{
		return new CelebrityStoryStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CelebrityStoryStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryStartAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!OriginIds_.Equals(_1.OriginIds_))
		{
			return false;
		}
		if (!OriginProps.Equals(_1.OriginProps))
		{
			return false;
		}
		if (!object.Equals(DoEventInfo, _1.DoEventInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		OriginIds_.WriteTo(_1, _repeated_OriginIds_codec);
		OriginProps_.WriteTo(_1, _map_OriginProps_codec);
		if (DoEventInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(DoEventInfo);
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
	public void MergeFrom(CelebrityStoryStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		OriginIds_.Add(_1.OriginIds_);
		OriginProps_.Add(_1.OriginProps_);
		if (_1.DoEventInfo_ != null)
		{
			if (DoEventInfo_ == null)
			{
				DoEventInfo_ = new ProCelebrityStoryEventInfo();
			}
			DoEventInfo.MergeFrom(_1.DoEventInfo);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				OriginIds_.AddEntriesFrom(_1, _repeated_OriginIds_codec);
				break;
			case 34u:
				OriginProps_.AddEntriesFrom(_1, _map_OriginProps_codec);
				break;
			case 42u:
				if (DoEventInfo_ == null)
				{
					DoEventInfo_ = new ProCelebrityStoryEventInfo();
				}
				_1.ReadMessage(DoEventInfo_);
				break;
			}
		}
	}
}
