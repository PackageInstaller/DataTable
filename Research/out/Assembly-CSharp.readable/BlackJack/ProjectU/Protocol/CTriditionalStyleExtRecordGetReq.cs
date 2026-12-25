using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CTriditionalStyleExtRecordGetReq : IMessage<CTriditionalStyleExtRecordGetReq>, IMessage, IEquatable<CTriditionalStyleExtRecordGetReq>, IDeepCloneable<CTriditionalStyleExtRecordGetReq>
{
	private static readonly MessageParser<CTriditionalStyleExtRecordGetReq> _parser = new MessageParser<CTriditionalStyleExtRecordGetReq>(() => new CTriditionalStyleExtRecordGetReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int SubCatFieldNumber = 4;

	private int SubCat_;

	[DebuggerNonUserCode]
	public static MessageParser<CTriditionalStyleExtRecordGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CTriditionalStyleReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CTriditionalStyleExtRecordGetReq()
	{
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleExtRecordGetReq(CTriditionalStyleExtRecordGetReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		UserId_ = p1.UserId_;
		SubCat_ = p1.SubCat_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleExtRecordGetReq Clone()
	{
		return new CTriditionalStyleExtRecordGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CTriditionalStyleExtRecordGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CTriditionalStyleExtRecordGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CTriditionalStyleExtRecordGetReq p1)
	{
		if (p1 != null)
		{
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
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 26u:
				UserId = p1.ReadString();
				break;
			case 32u:
				SubCat = p1.ReadInt32();
				break;
			}
		}
	}
}
