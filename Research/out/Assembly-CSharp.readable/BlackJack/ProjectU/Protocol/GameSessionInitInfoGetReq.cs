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
	public GameSessionInitInfoGetReq(GameSessionInitInfoGetReq p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionInitInfoGetReq Clone()
	{
		return new GameSessionInitInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GameSessionInitInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionInitInfoGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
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
	public void MergeFrom(GameSessionInitInfoGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GameSessionId = p1.ReadUInt64();
			}
		}
	}
}
