using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class MailBaseInfo : IMessage<MailBaseInfo>, IMessage, IEquatable<MailBaseInfo>, IDeepCloneable<MailBaseInfo>
{
	private static readonly MessageParser<MailBaseInfo> _parser = new MessageParser<MailBaseInfo>(() => new MailBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int MailIdFieldNumber = 1;

	private ulong mailId_;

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

	private uint destUser_;

	public const int ExpireTypeFieldNumber = 11;

	private int expireType_;

	public const int ExpireParamFieldNumber = 12;

	private long expireParam_;

	public const int GlobalMailIdFieldNumber = 13;

	private ulong globalMailId_;

	[DebuggerNonUserCode]
	public static MessageParser<MailBaseInfo> Parser => _parser;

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
	public uint DestUser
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
	public int ExpireType
	{
		get
		{
			return expireType_;
		}
		set
		{
			expireType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpireParam
	{
		get
		{
			return expireParam_;
		}
		set
		{
			expireParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong GlobalMailId
	{
		get
		{
			return globalMailId_;
		}
		set
		{
			globalMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public MailBaseInfo(MailBaseInfo other)
		: this()
	{
		mailId_ = other.mailId_;
		expiredTm_ = other.expiredTm_;
		isRead_ = other.isRead_;
		attachStatus_ = other.attachStatus_;
		isCollect_ = other.isCollect_;
		category_ = other.category_;
		destUser_ = other.destUser_;
		expireType_ = other.expireType_;
		expireParam_ = other.expireParam_;
		globalMailId_ = other.globalMailId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailBaseInfo Clone()
	{
		return new MailBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailBaseInfo other)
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
		if (ExpireType != other.ExpireType)
		{
			return false;
		}
		if (ExpireParam != other.ExpireParam)
		{
			return false;
		}
		if (GlobalMailId != other.GlobalMailId)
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
		if (DestUser != 0)
		{
			num ^= DestUser.GetHashCode();
		}
		if (ExpireType != 0)
		{
			num ^= ExpireType.GetHashCode();
		}
		if (ExpireParam != 0L)
		{
			num ^= ExpireParam.GetHashCode();
		}
		if (GlobalMailId != 0L)
		{
			num ^= GlobalMailId.GetHashCode();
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
		if (DestUser != 0)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(DestUser);
		}
		if (ExpireType != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(ExpireType);
		}
		if (ExpireParam != 0L)
		{
			output.WriteRawTag(96);
			output.WriteInt64(ExpireParam);
		}
		if (GlobalMailId != 0L)
		{
			output.WriteRawTag(104);
			output.WriteUInt64(GlobalMailId);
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
		if (DestUser != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DestUser);
		}
		if (ExpireType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpireType);
		}
		if (ExpireParam != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireParam);
		}
		if (GlobalMailId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GlobalMailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailBaseInfo other)
	{
		if (other != null)
		{
			if (other.MailId != 0L)
			{
				MailId = other.MailId;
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
			if (other.DestUser != 0)
			{
				DestUser = other.DestUser;
			}
			if (other.ExpireType != 0)
			{
				ExpireType = other.ExpireType;
			}
			if (other.ExpireParam != 0L)
			{
				ExpireParam = other.ExpireParam;
			}
			if (other.GlobalMailId != 0L)
			{
				GlobalMailId = other.GlobalMailId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				DestUser = input.ReadUInt32();
				break;
			case 88u:
				ExpireType = input.ReadInt32();
				break;
			case 96u:
				ExpireParam = input.ReadInt64();
				break;
			case 104u:
				GlobalMailId = input.ReadUInt64();
				break;
			}
		}
	}
}
