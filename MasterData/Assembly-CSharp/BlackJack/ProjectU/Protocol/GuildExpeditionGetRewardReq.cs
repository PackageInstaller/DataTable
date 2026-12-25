using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildExpeditionGetRewardReq : IMessage<GuildExpeditionGetRewardReq>, IMessage, IEquatable<GuildExpeditionGetRewardReq>, IDeepCloneable<GuildExpeditionGetRewardReq>
{
	private static readonly MessageParser<GuildExpeditionGetRewardReq> _parser = new MessageParser<GuildExpeditionGetRewardReq>(() => new GuildExpeditionGetRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityInstanceIdFieldNumber = 1;

	private ulong ActivityInstanceId_;

	public const int BossIdFieldNumber = 2;

	private int BossId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildExpeditionGetRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(83);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong ActivityInstanceId
	{
		get
		{
			return ActivityInstanceId_;
		}
		set
		{
			ActivityInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossId
	{
		get
		{
			return BossId_;
		}
		set
		{
			BossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildExpeditionGetRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildExpeditionGetRewardReq(GuildExpeditionGetRewardReq p1)
		: this()
	{
		ActivityInstanceId_ = p1.ActivityInstanceId_;
		BossId_ = p1.BossId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildExpeditionGetRewardReq Clone()
	{
		return new GuildExpeditionGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildExpeditionGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildExpeditionGetRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityInstanceId != p1.ActivityInstanceId)
		{
			return false;
		}
		if (BossId != p1.BossId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityInstanceId != 0L)
		{
			num ^= ActivityInstanceId.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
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
		if (ActivityInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BossId);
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
		if (ActivityInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildExpeditionGetRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityInstanceId != 0L)
			{
				ActivityInstanceId = p1.ActivityInstanceId;
			}
			if (p1.BossId != 0)
			{
				BossId = p1.BossId;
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
				ActivityInstanceId = p1.ReadUInt64();
				break;
			case 16u:
				BossId = p1.ReadInt32();
				break;
			}
		}
	}
}
