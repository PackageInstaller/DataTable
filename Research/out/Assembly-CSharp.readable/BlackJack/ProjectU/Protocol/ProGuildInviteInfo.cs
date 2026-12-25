using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildInviteInfo : IMessage<ProGuildInviteInfo>, IMessage, IEquatable<ProGuildInviteInfo>, IDeepCloneable<ProGuildInviteInfo>
{
	private static readonly MessageParser<ProGuildInviteInfo> _parser = new MessageParser<ProGuildInviteInfo>(() => new ProGuildInviteInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int ExpiredTimeFieldNumber = 2;

	private long ExpiredTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildInviteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(205);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpiredTime
	{
		get
		{
			return ExpiredTime_;
		}
		set
		{
			ExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildInviteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildInviteInfo(ProGuildInviteInfo p1)
		: this()
	{
		GuildId_ = p1.GuildId_;
		ExpiredTime_ = p1.ExpiredTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildInviteInfo Clone()
	{
		return new ProGuildInviteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildInviteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildInviteInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		if (ExpiredTime != p1.ExpiredTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (ExpiredTime != 0L)
		{
			num ^= ExpiredTime.GetHashCode();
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
		if (GuildId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GuildId);
		}
		if (ExpiredTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(ExpiredTime);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (ExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiredTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildInviteInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GuildId != 0L)
			{
				GuildId = p1.GuildId;
			}
			if (p1.ExpiredTime != 0L)
			{
				ExpiredTime = p1.ExpiredTime;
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
				GuildId = p1.ReadUInt64();
				break;
			case 16u:
				ExpiredTime = p1.ReadInt64();
				break;
			}
		}
	}
}
