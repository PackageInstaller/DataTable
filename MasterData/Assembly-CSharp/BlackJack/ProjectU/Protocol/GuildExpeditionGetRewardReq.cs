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
	public GuildExpeditionGetRewardReq(GuildExpeditionGetRewardReq _1)
		: this()
	{
		ActivityInstanceId_ = _1.ActivityInstanceId_;
		BossId_ = _1.BossId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildExpeditionGetRewardReq Clone()
	{
		return new GuildExpeditionGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildExpeditionGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildExpeditionGetRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityInstanceId != _1.ActivityInstanceId)
		{
			return false;
		}
		if (BossId != _1.BossId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ActivityInstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BossId);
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
	public void MergeFrom(GuildExpeditionGetRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityInstanceId != 0L)
			{
				ActivityInstanceId = _1.ActivityInstanceId;
			}
			if (_1.BossId != 0)
			{
				BossId = _1.BossId;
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
				ActivityInstanceId = _1.ReadUInt64();
				break;
			case 16u:
				BossId = _1.ReadInt32();
				break;
			}
		}
	}
}
