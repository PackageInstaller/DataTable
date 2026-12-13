using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CTriditionalStyleRecordGetAck : IMessage<CTriditionalStyleRecordGetAck>, IMessage, IEquatable<CTriditionalStyleRecordGetAck>, IDeepCloneable<CTriditionalStyleRecordGetAck>
{
	private static readonly MessageParser<CTriditionalStyleRecordGetAck> _parser = new MessageParser<CTriditionalStyleRecordGetAck>(() => new CTriditionalStyleRecordGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int CompleteInfoFieldNumber = 4;

	private ProCTriditionalStyleCompletedInfo CompleteInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CTriditionalStyleRecordGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CTriditionalStyleReflection.Descriptor.MessageTypes.get_Item(8);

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
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleCompletedInfo CompleteInfo
	{
		get
		{
			return CompleteInfo_;
		}
		set
		{
			CompleteInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleRecordGetAck()
	{
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleRecordGetAck(CTriditionalStyleRecordGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		UserId_ = _1.UserId_;
		CompleteInfo_ = ((_1.CompleteInfo_ != null) ? _1.CompleteInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleRecordGetAck Clone()
	{
		return new CTriditionalStyleRecordGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CTriditionalStyleRecordGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CTriditionalStyleRecordGetAck _1)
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
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (!object.Equals(CompleteInfo, _1.CompleteInfo))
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CompleteInfo_ != null)
		{
			num ^= CompleteInfo.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UserId);
		}
		if (CompleteInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CompleteInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CompleteInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CompleteInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CTriditionalStyleRecordGetAck _1)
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
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.CompleteInfo_ != null)
		{
			if (CompleteInfo_ == null)
			{
				CompleteInfo_ = new ProCTriditionalStyleCompletedInfo();
			}
			CompleteInfo.MergeFrom(_1.CompleteInfo);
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
				UserId = _1.ReadString();
				break;
			case 34u:
				if (CompleteInfo_ == null)
				{
					CompleteInfo_ = new ProCTriditionalStyleCompletedInfo();
				}
				_1.ReadMessage(CompleteInfo_);
				break;
			}
		}
	}
}
