using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CelebrityStoryNextYearAck : IMessage<CelebrityStoryNextYearAck>, IMessage, IEquatable<CelebrityStoryNextYearAck>, IDeepCloneable<CelebrityStoryNextYearAck>
{
	private static readonly MessageParser<CelebrityStoryNextYearAck> _parser = new MessageParser<CelebrityStoryNextYearAck>(() => new CelebrityStoryNextYearAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int DoEventInfoFieldNumber = 3;

	private ProCelebrityStoryEventInfo DoEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CelebrityStoryNextYearAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(5);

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
	public CelebrityStoryNextYearAck()
	{
	}

	[DebuggerNonUserCode]
	public CelebrityStoryNextYearAck(CelebrityStoryNextYearAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		DoEventInfo_ = ((_1.DoEventInfo_ != null) ? _1.DoEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryNextYearAck Clone()
	{
		return new CelebrityStoryNextYearAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CelebrityStoryNextYearAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryNextYearAck _1)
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
		if (DoEventInfo_ != null)
		{
			_1.WriteRawTag(26);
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
	public void MergeFrom(CelebrityStoryNextYearAck _1)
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
			case 26u:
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
