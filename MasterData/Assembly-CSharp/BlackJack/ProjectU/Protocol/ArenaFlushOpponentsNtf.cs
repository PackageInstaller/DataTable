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
	public ArenaFlushOpponentsNtf(ArenaFlushOpponentsNtf _1)
		: this()
	{
		Opponents_ = _1.Opponents_.Clone();
		NextFlushOpponentTime_ = _1.NextFlushOpponentTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaFlushOpponentsNtf Clone()
	{
		return new ArenaFlushOpponentsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaFlushOpponentsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaFlushOpponentsNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Opponents_.Equals(_1.Opponents_))
		{
			return false;
		}
		if (NextFlushOpponentTime != _1.NextFlushOpponentTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		Opponents_.WriteTo(_1, _repeated_Opponents_codec);
		if (NextFlushOpponentTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(NextFlushOpponentTime);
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
	public void MergeFrom(ArenaFlushOpponentsNtf _1)
	{
		if (_1 != null)
		{
			Opponents_.Add(_1.Opponents_);
			if (_1.NextFlushOpponentTime != 0L)
			{
				NextFlushOpponentTime = _1.NextFlushOpponentTime;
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
			case 10u:
				Opponents_.AddEntriesFrom(_1, _repeated_Opponents_codec);
				break;
			case 16u:
				NextFlushOpponentTime = _1.ReadInt64();
				break;
			}
		}
	}
}
