using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SixXuanXuRankDetailQueryAck : IMessage<SixXuanXuRankDetailQueryAck>, IMessage, IEquatable<SixXuanXuRankDetailQueryAck>, IDeepCloneable<SixXuanXuRankDetailQueryAck>
{
	private static readonly MessageParser<SixXuanXuRankDetailQueryAck> _parser = new MessageParser<SixXuanXuRankDetailQueryAck>(() => new SixXuanXuRankDetailQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int RankDetailFieldNumber = 4;

	private ProSixXuanXuRankDetailInfo RankDetail_;

	[DebuggerNonUserCode]
	public static MessageParser<SixXuanXuRankDetailQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(14);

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
	public ProSixXuanXuRankDetailInfo RankDetail
	{
		get
		{
			return RankDetail_;
		}
		set
		{
			RankDetail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SixXuanXuRankDetailQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public SixXuanXuRankDetailQueryAck(SixXuanXuRankDetailQueryAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		UserId_ = p1.UserId_;
		RankDetail_ = ((p1.RankDetail_ != null) ? p1.RankDetail_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SixXuanXuRankDetailQueryAck Clone()
	{
		return new SixXuanXuRankDetailQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SixXuanXuRankDetailQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SixXuanXuRankDetailQueryAck p1)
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
		if (!object.Equals(RankDetail, p1.RankDetail))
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
		if (RankDetail_ != null)
		{
			num ^= RankDetail.GetHashCode();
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
		if (RankDetail_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(RankDetail);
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
		if (RankDetail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RankDetail);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SixXuanXuRankDetailQueryAck p1)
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
		if (p1.RankDetail_ != null)
		{
			if (RankDetail_ == null)
			{
				RankDetail_ = new ProSixXuanXuRankDetailInfo();
			}
			RankDetail.MergeFrom(p1.RankDetail);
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
			case 34u:
				if (RankDetail_ == null)
				{
					RankDetail_ = new ProSixXuanXuRankDetailInfo();
				}
				p1.ReadMessage(RankDetail_);
				break;
			}
		}
	}
}
