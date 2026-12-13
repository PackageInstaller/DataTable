using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildQuitAck : IMessage<GuildQuitAck>, IMessage, IEquatable<GuildQuitAck>, IDeepCloneable<GuildQuitAck>
{
	private static readonly MessageParser<GuildQuitAck> _parser = new MessageParser<GuildQuitAck>(() => new GuildQuitAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NextJoinTimeFieldNumber = 2;

	private long NextJoinTime_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildQuitAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(38);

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
	public long NextJoinTime
	{
		get
		{
			return NextJoinTime_;
		}
		set
		{
			NextJoinTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildQuitAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildQuitAck(GuildQuitAck _1)
		: this()
	{
		Result_ = _1.Result_;
		NextJoinTime_ = _1.NextJoinTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildQuitAck Clone()
	{
		return new GuildQuitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildQuitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildQuitAck _1)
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
		if (NextJoinTime != _1.NextJoinTime)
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
		if (NextJoinTime != 0L)
		{
			num ^= NextJoinTime.GetHashCode();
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
		if (NextJoinTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(NextJoinTime);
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
		if (NextJoinTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextJoinTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildQuitAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.NextJoinTime != 0L)
			{
				NextJoinTime = _1.NextJoinTime;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				NextJoinTime = _1.ReadInt64();
				break;
			}
		}
	}
}
