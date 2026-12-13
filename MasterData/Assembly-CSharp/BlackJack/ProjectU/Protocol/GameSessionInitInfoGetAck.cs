using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionInitInfoGetAck : IMessage<GameSessionInitInfoGetAck>, IMessage, IEquatable<GameSessionInitInfoGetAck>, IDeepCloneable<GameSessionInitInfoGetAck>
{
	private static readonly MessageParser<GameSessionInitInfoGetAck> _parser = new MessageParser<GameSessionInitInfoGetAck>(() => new GameSessionInitInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GameSessionIdFieldNumber = 2;

	private ulong GameSessionId_;

	public const int InitInfoFieldNumber = 3;

	private ProGameSessionInitInfo InitInfo_;

	public const int GameSessionStartTimeFieldNumber = 4;

	private long GameSessionStartTime_;

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionInitInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(23);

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
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGameSessionInitInfo InitInfo
	{
		get
		{
			return InitInfo_;
		}
		set
		{
			InitInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GameSessionStartTime
	{
		get
		{
			return GameSessionStartTime_;
		}
		set
		{
			GameSessionStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameSessionInitInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionInitInfoGetAck(GameSessionInitInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GameSessionId_ = _1.GameSessionId_;
		InitInfo_ = ((_1.InitInfo_ != null) ? _1.InitInfo_.Clone() : null);
		GameSessionStartTime_ = _1.GameSessionStartTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionInitInfoGetAck Clone()
	{
		return new GameSessionInitInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionInitInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionInitInfoGetAck _1)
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
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (!object.Equals(InitInfo, _1.InitInfo))
		{
			return false;
		}
		if (GameSessionStartTime != _1.GameSessionStartTime)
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
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		if (InitInfo_ != null)
		{
			num ^= InitInfo.GetHashCode();
		}
		if (GameSessionStartTime != 0L)
		{
			num ^= GameSessionStartTime.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(GameSessionId);
		}
		if (InitInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(InitInfo);
		}
		if (GameSessionStartTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(GameSessionStartTime);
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
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (InitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InitInfo);
		}
		if (GameSessionStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GameSessionStartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionInitInfoGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
		}
		if (_1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProGameSessionInitInfo();
			}
			InitInfo.MergeFrom(_1.InitInfo);
		}
		if (_1.GameSessionStartTime != 0L)
		{
			GameSessionStartTime = _1.GameSessionStartTime;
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
			case 16u:
				GameSessionId = _1.ReadUInt64();
				break;
			case 26u:
				if (InitInfo_ == null)
				{
					InitInfo_ = new ProGameSessionInitInfo();
				}
				_1.ReadMessage(InitInfo_);
				break;
			case 32u:
				GameSessionStartTime = _1.ReadInt64();
				break;
			}
		}
	}
}
