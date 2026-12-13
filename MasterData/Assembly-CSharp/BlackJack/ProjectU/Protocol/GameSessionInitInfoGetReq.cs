using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionInitInfoGetReq : IMessage<GameSessionInitInfoGetReq>, IMessage, IEquatable<GameSessionInitInfoGetReq>, IDeepCloneable<GameSessionInitInfoGetReq>
{
	private static readonly MessageParser<GameSessionInitInfoGetReq> _parser = new MessageParser<GameSessionInitInfoGetReq>(() => new GameSessionInitInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionInitInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GameSessionInitInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionInitInfoGetReq(GameSessionInitInfoGetReq _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionInitInfoGetReq Clone()
	{
		return new GameSessionInitInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionInitInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionInitInfoGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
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
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionInitInfoGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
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
				GameSessionId = _1.ReadUInt64();
			}
		}
	}
}
