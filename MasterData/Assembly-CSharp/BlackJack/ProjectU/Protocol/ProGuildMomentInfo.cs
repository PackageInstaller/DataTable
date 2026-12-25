using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMomentInfo : IMessage<ProGuildMomentInfo>, IMessage, IEquatable<ProGuildMomentInfo>, IDeepCloneable<ProGuildMomentInfo>
{
	private static readonly MessageParser<ProGuildMomentInfo> _parser = new MessageParser<ProGuildMomentInfo>(() => new ProGuildMomentInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int SendTimeFieldNumber = 2;

	private long SendTime_;

	public const int SeqFieldNumber = 3;

	private ulong Seq_;

	public const int MomentTypeFieldNumber = 4;

	private int MomentType_;

	public const int MomentInfoFieldNumber = 5;

	private ByteString MomentInfo_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMomentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long SendTime
	{
		get
		{
			return SendTime_;
		}
		set
		{
			SendTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong Seq
	{
		get
		{
			return Seq_;
		}
		set
		{
			Seq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MomentType
	{
		get
		{
			return MomentType_;
		}
		set
		{
			MomentType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString MomentInfo
	{
		get
		{
			return MomentInfo_;
		}
		set
		{
			MomentInfo_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMomentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMomentInfo(ProGuildMomentInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		SendTime_ = p1.SendTime_;
		Seq_ = p1.Seq_;
		MomentType_ = p1.MomentType_;
		MomentInfo_ = p1.MomentInfo_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMomentInfo Clone()
	{
		return new ProGuildMomentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMomentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMomentInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (SendTime != p1.SendTime)
		{
			return false;
		}
		if (Seq != p1.Seq)
		{
			return false;
		}
		if (MomentType != p1.MomentType)
		{
			return false;
		}
		if (MomentInfo != p1.MomentInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (SendTime != 0L)
		{
			num ^= SendTime.GetHashCode();
		}
		if (Seq != 0L)
		{
			num ^= Seq.GetHashCode();
		}
		if (MomentType != 0)
		{
			num ^= MomentType.GetHashCode();
		}
		if (MomentInfo.Length != 0)
		{
			num ^= MomentInfo.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (SendTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(SendTime);
		}
		if (Seq != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(Seq);
		}
		if (MomentType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MomentType);
		}
		if (MomentInfo.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteBytes(MomentInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (SendTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SendTime);
		}
		if (Seq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Seq);
		}
		if (MomentType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MomentType);
		}
		if (MomentInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(MomentInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildMomentInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.SendTime != 0L)
			{
				SendTime = p1.SendTime;
			}
			if (p1.Seq != 0L)
			{
				Seq = p1.Seq;
			}
			if (p1.MomentType != 0)
			{
				MomentType = p1.MomentType;
			}
			if (p1.MomentInfo.Length != 0)
			{
				MomentInfo = p1.MomentInfo;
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				SendTime = p1.ReadInt64();
				break;
			case 24u:
				Seq = p1.ReadUInt64();
				break;
			case 32u:
				MomentType = p1.ReadInt32();
				break;
			case 42u:
				MomentInfo = p1.ReadBytes();
				break;
			}
		}
	}
}
