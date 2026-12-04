using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailDetail : IMessage<MailDetail>, IMessage, IEquatable<MailDetail>, IDeepCloneable<MailDetail>
{
	private static readonly MessageParser<MailDetail> _parser = new MessageParser<MailDetail>(() => new MailDetail());

	private UnknownFieldSet _unknownFields;

	public const int MailIdFieldNumber = 1;

	private ulong mailId_;

	public const int InfoFieldNumber = 2;

	private MailInfo info_;

	public const int AttFieldNumber = 3;

	private MailAttachment att_;

	public const int ExpiredTmFieldNumber = 4;

	private long expiredTm_;

	public const int IsReadFieldNumber = 5;

	private bool isRead_;

	public const int AttachStatusFieldNumber = 6;

	private uint attachStatus_;

	public const int IsCollectFieldNumber = 7;

	private bool isCollect_;

	public const int CategoryFieldNumber = 8;

	private int category_;

	public const int DestUserFieldNumber = 10;

	private ulong destUser_;

	public const int ContentParamFieldNumber = 11;

	private MailContentParam contentParam_;

	[DebuggerNonUserCode]
	public static MessageParser<MailDetail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong MailId
	{
		get
		{
			return mailId_;
		}
		set
		{
			mailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailInfo Info
	{
		get
		{
			return info_;
		}
		set
		{
			info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailAttachment Att
	{
		get
		{
			return att_;
		}
		set
		{
			att_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpiredTm
	{
		get
		{
			return expiredTm_;
		}
		set
		{
			expiredTm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRead
	{
		get
		{
			return isRead_;
		}
		set
		{
			isRead_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AttachStatus
	{
		get
		{
			return attachStatus_;
		}
		set
		{
			attachStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCollect
	{
		get
		{
			return isCollect_;
		}
		set
		{
			isCollect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Category
	{
		get
		{
			return category_;
		}
		set
		{
			category_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong DestUser
	{
		get
		{
			return destUser_;
		}
		set
		{
			destUser_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailContentParam ContentParam
	{
		get
		{
			return contentParam_;
		}
		set
		{
			contentParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailDetail()
	{
	}

	[DebuggerNonUserCode]
	public MailDetail(MailDetail other)
		: this()
	{
		mailId_ = other.mailId_;
		info_ = ((other.info_ != null) ? other.info_.Clone() : null);
		att_ = ((other.att_ != null) ? other.att_.Clone() : null);
		expiredTm_ = other.expiredTm_;
		isRead_ = other.isRead_;
		attachStatus_ = other.attachStatus_;
		isCollect_ = other.isCollect_;
		category_ = other.category_;
		destUser_ = other.destUser_;
		contentParam_ = ((other.contentParam_ != null) ? other.contentParam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailDetail Clone()
	{
		return new MailDetail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailDetail);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailDetail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MailId != other.MailId)
		{
			return false;
		}
		if (!object.Equals(Info, other.Info))
		{
			return false;
		}
		if (!object.Equals(Att, other.Att))
		{
			return false;
		}
		if (ExpiredTm != other.ExpiredTm)
		{
			return false;
		}
		if (IsRead != other.IsRead)
		{
			return false;
		}
		if (AttachStatus != other.AttachStatus)
		{
			return false;
		}
		if (IsCollect != other.IsCollect)
		{
			return false;
		}
		if (Category != other.Category)
		{
			return false;
		}
		if (DestUser != other.DestUser)
		{
			return false;
		}
		if (!object.Equals(ContentParam, other.ContentParam))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MailId != 0L)
		{
			num ^= MailId.GetHashCode();
		}
		if (info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (att_ != null)
		{
			num ^= Att.GetHashCode();
		}
		if (ExpiredTm != 0L)
		{
			num ^= ExpiredTm.GetHashCode();
		}
		if (IsRead)
		{
			num ^= IsRead.GetHashCode();
		}
		if (AttachStatus != 0)
		{
			num ^= AttachStatus.GetHashCode();
		}
		if (IsCollect)
		{
			num ^= IsCollect.GetHashCode();
		}
		if (Category != 0)
		{
			num ^= Category.GetHashCode();
		}
		if (DestUser != 0L)
		{
			num ^= DestUser.GetHashCode();
		}
		if (contentParam_ != null)
		{
			num ^= ContentParam.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (MailId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(MailId);
		}
		if (info_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Info);
		}
		if (att_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Att);
		}
		if (ExpiredTm != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ExpiredTm);
		}
		if (IsRead)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsRead);
		}
		if (AttachStatus != 0)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(AttachStatus);
		}
		if (IsCollect)
		{
			output.WriteRawTag(56);
			output.WriteBool(IsCollect);
		}
		if (Category != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(Category);
		}
		if (DestUser != 0L)
		{
			output.WriteRawTag(80);
			output.WriteUInt64(DestUser);
		}
		if (contentParam_ != null)
		{
			output.WriteRawTag(90);
			output.WriteMessage(ContentParam);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MailId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MailId);
		}
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (att_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Att);
		}
		if (ExpiredTm != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiredTm);
		}
		if (IsRead)
		{
			num += 2;
		}
		if (AttachStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AttachStatus);
		}
		if (IsCollect)
		{
			num += 2;
		}
		if (Category != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Category);
		}
		if (DestUser != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DestUser);
		}
		if (contentParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ContentParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailDetail other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MailId != 0L)
		{
			MailId = other.MailId;
		}
		if (other.info_ != null)
		{
			if (info_ == null)
			{
				Info = new MailInfo();
			}
			Info.MergeFrom(other.Info);
		}
		if (other.att_ != null)
		{
			if (att_ == null)
			{
				Att = new MailAttachment();
			}
			Att.MergeFrom(other.Att);
		}
		if (other.ExpiredTm != 0L)
		{
			ExpiredTm = other.ExpiredTm;
		}
		if (other.IsRead)
		{
			IsRead = other.IsRead;
		}
		if (other.AttachStatus != 0)
		{
			AttachStatus = other.AttachStatus;
		}
		if (other.IsCollect)
		{
			IsCollect = other.IsCollect;
		}
		if (other.Category != 0)
		{
			Category = other.Category;
		}
		if (other.DestUser != 0L)
		{
			DestUser = other.DestUser;
		}
		if (other.contentParam_ != null)
		{
			if (contentParam_ == null)
			{
				ContentParam = new MailContentParam();
			}
			ContentParam.MergeFrom(other.ContentParam);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				MailId = input.ReadUInt64();
				break;
			case 18u:
				if (info_ == null)
				{
					Info = new MailInfo();
				}
				input.ReadMessage(Info);
				break;
			case 26u:
				if (att_ == null)
				{
					Att = new MailAttachment();
				}
				input.ReadMessage(Att);
				break;
			case 32u:
				ExpiredTm = input.ReadInt64();
				break;
			case 40u:
				IsRead = input.ReadBool();
				break;
			case 48u:
				AttachStatus = input.ReadUInt32();
				break;
			case 56u:
				IsCollect = input.ReadBool();
				break;
			case 64u:
				Category = input.ReadInt32();
				break;
			case 80u:
				DestUser = input.ReadUInt64();
				break;
			case 90u:
				if (contentParam_ == null)
				{
					ContentParam = new MailContentParam();
				}
				input.ReadMessage(ContentParam);
				break;
			}
		}
	}
}
