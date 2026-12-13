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
	public CTriditionalStyleExtRecordGetReq(CTriditionalStyleExtRecordGetReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		UserId_ = _1.UserId_;
		SubCat_ = _1.SubCat_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleExtRecordGetReq Clone()
	{
		return new CTriditionalStyleExtRecordGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CTriditionalStyleExtRecordGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CTriditionalStyleExtRecordGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (SubCat != _1.SubCat)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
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
		if (SubCat != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SubCat);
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
	public void MergeFrom(CTriditionalStyleExtRecordGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.SubCat != 0)
			{
				SubCat = _1.SubCat;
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
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 26u:
				UserId = _1.ReadString();
				break;
			case 32u:
				SubCat = _1.ReadInt32();
				break;
			}
		}
	}
}
