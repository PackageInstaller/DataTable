using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaFlushOpponentsNtf : IMessage<ArenaFlushOpponentsNtf>, IMessage, IEquatable<ArenaFlushOpponentsNtf>, IDeepCloneable<ArenaFlushOpponentsNtf>
{
	private static readonly MessageParser<ArenaFlushOpponentsNtf> _parser = new MessageParser<ArenaFlushOpponentsNtf>(() => new ArenaFlushOpponentsNtf());

	private UnknownFieldSet _unknownFields;

	public const int OpponentsFieldNumber = 1;

	private static readonly FieldCodec<ProArenaPlayerSimpleInfo> _repeated_Opponents_codec = FieldCodec.ForMessage(10u, ProArenaPlayerSimpleInfo.Parser);

	private readonly RepeatedField<ProArenaPlayerSimpleInfo> Opponents_ = new RepeatedField<ProArenaPlayerSimpleInfo>();

	public const int NextFlushOpponentTimeFieldNumber = 2;

	private long NextFlushOpponentTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaFlushOpponentsNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaPlayerSimpleInfo> Opponents => Opponents_;

	[DebuggerNonUserCode]
	public long NextFlushOpponentTime
	{
		get
		{
			return NextFlushOpponentTime_;
		}
		set
		{
			NextFlushOpponentTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaFlushOpponentsNtf()
	{
	}

	[DebuggerNonUserCode]
	public ArenaFlushOpponentsNtf(ArenaFlushOpponentsNtf p1)
		: this()
	{
		Opponents_ = p1.Opponents_.Clone();
		NextFlushOpponentTime_ = p1.NextFlushOpponentTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaFlushOpponentsNtf Clone()
	{
		return new ArenaFlushOpponentsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaFlushOpponentsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaFlushOpponentsNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Opponents_.Equals(p1.Opponents_))
		{
			return false;
		}
		if (NextFlushOpponentTime != p1.NextFlushOpponentTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Opponents_.GetHashCode();
		if (NextFlushOpponentTime != 0L)
		{
			num ^= NextFlushOpponentTime.GetHashCode();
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
		Opponents_.WriteTo(p1, _repeated_Opponents_codec);
		if (NextFlushOpponentTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(NextFlushOpponentTime);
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
		num += Opponents_.CalculateSize(_repeated_Opponents_codec);
		if (NextFlushOpponentTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextFlushOpponentTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaFlushOpponentsNtf p1)
	{
		if (p1 != null)
		{
			Opponents_.Add(p1.Opponents_);
			if (p1.NextFlushOpponentTime != 0L)
			{
				NextFlushOpponentTime = p1.NextFlushOpponentTime;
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
			case 10u:
				Opponents_.AddEntriesFrom(p1, _repeated_Opponents_codec);
				break;
			case 16u:
				NextFlushOpponentTime = p1.ReadInt64();
				break;
			}
		}
	}
}
