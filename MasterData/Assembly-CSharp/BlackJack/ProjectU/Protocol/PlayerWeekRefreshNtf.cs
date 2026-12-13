using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerWeekRefreshNtf : IMessage<PlayerWeekRefreshNtf>, IMessage, IEquatable<PlayerWeekRefreshNtf>, IDeepCloneable<PlayerWeekRefreshNtf>
{
	private static readonly MessageParser<PlayerWeekRefreshNtf> _parser = new MessageParser<PlayerWeekRefreshNtf>(() => new PlayerWeekRefreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int ServerTimeFieldNumber = 1;

	private long ServerTime_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerWeekRefreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long ServerTime
	{
		get
		{
			return ServerTime_;
		}
		set
		{
			ServerTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayerWeekRefreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public PlayerWeekRefreshNtf(PlayerWeekRefreshNtf _1)
		: this()
	{
		ServerTime_ = _1.ServerTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerWeekRefreshNtf Clone()
	{
		return new PlayerWeekRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayerWeekRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerWeekRefreshNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ServerTime != _1.ServerTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ServerTime != 0L)
		{
			num ^= ServerTime.GetHashCode();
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
		if (ServerTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(ServerTime);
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
		if (ServerTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerWeekRefreshNtf _1)
	{
		if (_1 != null)
		{
			if (_1.ServerTime != 0L)
			{
				ServerTime = _1.ServerTime;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ServerTime = _1.ReadInt64();
			}
		}
	}
}
