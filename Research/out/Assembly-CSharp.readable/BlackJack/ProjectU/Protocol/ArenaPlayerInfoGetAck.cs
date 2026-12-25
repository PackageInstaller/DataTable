using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaPlayerInfoGetAck : IMessage<ArenaPlayerInfoGetAck>, IMessage, IEquatable<ArenaPlayerInfoGetAck>, IDeepCloneable<ArenaPlayerInfoGetAck>
{
	private static readonly MessageParser<ArenaPlayerInfoGetAck> _parser = new MessageParser<ArenaPlayerInfoGetAck>(() => new ArenaPlayerInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ArenaPlayerInfoFieldNumber = 2;

	private ProArenaPlayerInfo ArenaPlayerInfo_;

	public const int ServerCreateTimeFieldNumber = 3;

	private long ServerCreateTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaPlayerInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProArenaPlayerInfo ArenaPlayerInfo
	{
		get
		{
			return ArenaPlayerInfo_;
		}
		set
		{
			ArenaPlayerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ServerCreateTime
	{
		get
		{
			return ServerCreateTime_;
		}
		set
		{
			ServerCreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaPlayerInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaPlayerInfoGetAck(ArenaPlayerInfoGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ArenaPlayerInfo_ = ((p1.ArenaPlayerInfo_ != null) ? p1.ArenaPlayerInfo_.Clone() : null);
		ServerCreateTime_ = p1.ServerCreateTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaPlayerInfoGetAck Clone()
	{
		return new ArenaPlayerInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaPlayerInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaPlayerInfoGetAck p1)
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
		if (!object.Equals(ArenaPlayerInfo, p1.ArenaPlayerInfo))
		{
			return false;
		}
		if (ServerCreateTime != p1.ServerCreateTime)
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
		if (ArenaPlayerInfo_ != null)
		{
			num ^= ArenaPlayerInfo.GetHashCode();
		}
		if (ServerCreateTime != 0L)
		{
			num ^= ServerCreateTime.GetHashCode();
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
		if (ArenaPlayerInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(ArenaPlayerInfo);
		}
		if (ServerCreateTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ServerCreateTime);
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
		if (ArenaPlayerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ArenaPlayerInfo);
		}
		if (ServerCreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerCreateTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaPlayerInfoGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ArenaPlayerInfo_ != null)
		{
			if (ArenaPlayerInfo_ == null)
			{
				ArenaPlayerInfo_ = new ProArenaPlayerInfo();
			}
			ArenaPlayerInfo.MergeFrom(p1.ArenaPlayerInfo);
		}
		if (p1.ServerCreateTime != 0L)
		{
			ServerCreateTime = p1.ServerCreateTime;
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
			case 18u:
				if (ArenaPlayerInfo_ == null)
				{
					ArenaPlayerInfo_ = new ProArenaPlayerInfo();
				}
				p1.ReadMessage(ArenaPlayerInfo_);
				break;
			case 24u:
				ServerCreateTime = p1.ReadInt64();
				break;
			}
		}
	}
}
