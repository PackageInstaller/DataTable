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
	public ProGuildInviteInfo(ProGuildInviteInfo _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		ExpiredTime_ = _1.ExpiredTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildInviteInfo Clone()
	{
		return new ProGuildInviteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildInviteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildInviteInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (ExpiredTime != _1.ExpiredTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
		}
		if (ExpiredTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(ExpiredTime);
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
	public void MergeFrom(ProGuildInviteInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GuildId != 0L)
			{
				GuildId = _1.GuildId;
			}
			if (_1.ExpiredTime != 0L)
			{
				ExpiredTime = _1.ExpiredTime;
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
			case 8u:
				GuildId = _1.ReadUInt64();
				break;
			case 16u:
				ExpiredTime = _1.ReadInt64();
				break;
			}
		}
	}
}
