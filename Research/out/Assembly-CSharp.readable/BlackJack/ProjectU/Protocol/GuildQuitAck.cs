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
	public GuildQuitAck(GuildQuitAck p1)
		: this()
	{
		Result_ = p1.Result_;
		NextJoinTime_ = p1.NextJoinTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildQuitAck Clone()
	{
		return new GuildQuitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildQuitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildQuitAck p1)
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
		if (NextJoinTime != p1.NextJoinTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (NextJoinTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(NextJoinTime);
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
	public void MergeFrom(GuildQuitAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.NextJoinTime != 0L)
			{
				NextJoinTime = p1.NextJoinTime;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				NextJoinTime = p1.ReadInt64();
				break;
			}
		}
	}
}
