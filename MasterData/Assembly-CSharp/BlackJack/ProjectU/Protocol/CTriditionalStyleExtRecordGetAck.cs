using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CTriditionalStyleExtRecordGetAck : IMessage<CTriditionalStyleExtRecordGetAck>, IMessage, IEquatable<CTriditionalStyleExtRecordGetAck>, IDeepCloneable<CTriditionalStyleExtRecordGetAck>
{
	private static readonly MessageParser<CTriditionalStyleExtRecordGetAck> _parser = new MessageParser<CTriditionalStyleExtRecordGetAck>(() => new CTriditionalStyleExtRecordGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int SubCatFieldNumber = 4;

	private int SubCat_;

	public const int CompleteInfoFieldNumber = 5;

	private ProCTriditionalStyleExtCompletedInfo CompleteInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CTriditionalStyleExtRecordGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CTriditionalStyleReflection.Descriptor.MessageTypes.get_Item(10);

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
	public int SubCat
	{
		get
		{
			return SubCat_;
		}
		set
		{
			SubCat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleExtCompletedInfo CompleteInfo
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
	public CTriditionalStyleExtRecordGetAck()
	{
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleExtRecordGetAck(CTriditionalStyleExtRecordGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		UserId_ = p1.UserId_;
		SubCat_ = p1.SubCat_;
		CompleteInfo_ = ((p1.CompleteInfo_ != null) ? p1.CompleteInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleExtRecordGetAck Clone()
	{
		return new CTriditionalStyleExtRecordGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CTriditionalStyleExtRecordGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CTriditionalStyleExtRecordGetAck p1)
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
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (SubCat != p1.SubCat)
		{
			return false;
		}
		if (!object.Equals(CompleteInfo, p1.CompleteInfo))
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (SubCat != 0)
		{
			num ^= SubCat.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(UserId);
		}
		if (SubCat != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SubCat);
		}
		if (CompleteInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CompleteInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (SubCat != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubCat);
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
	public void MergeFrom(CTriditionalStyleExtRecordGetAck p1)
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
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.SubCat != 0)
		{
			SubCat = p1.SubCat;
		}
		if (p1.CompleteInfo_ != null)
		{
			if (CompleteInfo_ == null)
			{
				CompleteInfo_ = new ProCTriditionalStyleExtCompletedInfo();
			}
			CompleteInfo.MergeFrom(p1.CompleteInfo);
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
			case 26u:
				UserId = p1.ReadString();
				break;
			case 32u:
				SubCat = p1.ReadInt32();
				break;
			case 42u:
				if (CompleteInfo_ == null)
				{
					CompleteInfo_ = new ProCTriditionalStyleExtCompletedInfo();
				}
				p1.ReadMessage(CompleteInfo_);
				break;
			}
		}
	}
}
