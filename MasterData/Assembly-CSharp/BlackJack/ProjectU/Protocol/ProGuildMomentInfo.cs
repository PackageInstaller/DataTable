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
	public ProGuildMomentInfo(ProGuildMomentInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		SendTime_ = _1.SendTime_;
		Seq_ = _1.Seq_;
		MomentType_ = _1.MomentType_;
		MomentInfo_ = _1.MomentInfo_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMomentInfo Clone()
	{
		return new ProGuildMomentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildMomentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMomentInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (SendTime != _1.SendTime)
		{
			return false;
		}
		if (Seq != _1.Seq)
		{
			return false;
		}
		if (MomentType != _1.MomentType)
		{
			return false;
		}
		if (MomentInfo != _1.MomentInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (SendTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SendTime);
		}
		if (Seq != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(Seq);
		}
		if (MomentType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MomentType);
		}
		if (MomentInfo.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteBytes(MomentInfo);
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
	public void MergeFrom(ProGuildMomentInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.SendTime != 0L)
			{
				SendTime = _1.SendTime;
			}
			if (_1.Seq != 0L)
			{
				Seq = _1.Seq;
			}
			if (_1.MomentType != 0)
			{
				MomentType = _1.MomentType;
			}
			if (_1.MomentInfo.Length != 0)
			{
				MomentInfo = _1.MomentInfo;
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				SendTime = _1.ReadInt64();
				break;
			case 24u:
				Seq = _1.ReadUInt64();
				break;
			case 32u:
				MomentType = _1.ReadInt32();
				break;
			case 42u:
				MomentInfo = _1.ReadBytes();
				break;
			}
		}
	}
}
