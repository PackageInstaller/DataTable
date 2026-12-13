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
	public ArenaPlayerInfoGetAck(ArenaPlayerInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ArenaPlayerInfo_ = ((_1.ArenaPlayerInfo_ != null) ? _1.ArenaPlayerInfo_.Clone() : null);
		ServerCreateTime_ = _1.ServerCreateTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaPlayerInfoGetAck Clone()
	{
		return new ArenaPlayerInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaPlayerInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaPlayerInfoGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(ArenaPlayerInfo, _1.ArenaPlayerInfo))
		{
			return false;
		}
		if (ServerCreateTime != _1.ServerCreateTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ArenaPlayerInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ArenaPlayerInfo);
		}
		if (ServerCreateTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(ServerCreateTime);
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
	public void MergeFrom(ArenaPlayerInfoGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ArenaPlayerInfo_ != null)
		{
			if (ArenaPlayerInfo_ == null)
			{
				ArenaPlayerInfo_ = new ProArenaPlayerInfo();
			}
			ArenaPlayerInfo.MergeFrom(_1.ArenaPlayerInfo);
		}
		if (_1.ServerCreateTime != 0L)
		{
			ServerCreateTime = _1.ServerCreateTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (ArenaPlayerInfo_ == null)
				{
					ArenaPlayerInfo_ = new ProArenaPlayerInfo();
				}
				_1.ReadMessage(ArenaPlayerInfo_);
				break;
			case 24u:
				ServerCreateTime = _1.ReadInt64();
				break;
			}
		}
	}
}
