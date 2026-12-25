using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SixXuanXuRankDetailQueryReq : IMessage<SixXuanXuRankDetailQueryReq>, IMessage, IEquatable<SixXuanXuRankDetailQueryReq>, IDeepCloneable<SixXuanXuRankDetailQueryReq>
{
	private static readonly MessageParser<SixXuanXuRankDetailQueryReq> _parser = new MessageParser<SixXuanXuRankDetailQueryReq>(() => new SixXuanXuRankDetailQueryReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SixXuanXuRankDetailQueryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(13);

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
	public SixXuanXuRankDetailQueryReq()
	{
	}

	[DebuggerNonUserCode]
	public SixXuanXuRankDetailQueryReq(SixXuanXuRankDetailQueryReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		UserId_ = p1.UserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SixXuanXuRankDetailQueryReq Clone()
	{
		return new SixXuanXuRankDetailQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SixXuanXuRankDetailQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SixXuanXuRankDetailQueryReq p1)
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
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SixXuanXuRankDetailQueryReq p1)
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
				EntryId = p1.ReadInt32();
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			}
		}
	}
}
