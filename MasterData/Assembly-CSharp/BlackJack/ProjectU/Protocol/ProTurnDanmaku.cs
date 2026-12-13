using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTurnDanmaku : IMessage<ProTurnDanmaku>, IMessage, IEquatable<ProTurnDanmaku>, IDeepCloneable<ProTurnDanmaku>
{
	private static readonly MessageParser<ProTurnDanmaku> _parser = new MessageParser<ProTurnDanmaku>(() => new ProTurnDanmaku());

	private UnknownFieldSet _unknownFields;

	public const int TurnFieldNumber = 1;

	private int Turn_;

	public const int EntriesFieldNumber = 3;

	private static readonly FieldCodec<ProDanmakuEntry> _repeated_Entries_codec = FieldCodec.ForMessage(26u, ProDanmakuEntry.Parser);

	private readonly RepeatedField<ProDanmakuEntry> Entries_ = new RepeatedField<ProDanmakuEntry>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTurnDanmaku> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(132);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Turn
	{
		get
		{
			return Turn_;
		}
		set
		{
			Turn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDanmakuEntry> Entries => Entries_;

	[DebuggerNonUserCode]
	public ProTurnDanmaku()
	{
	}

	[DebuggerNonUserCode]
	public ProTurnDanmaku(ProTurnDanmaku _1)
		: this()
	{
		Turn_ = _1.Turn_;
		Entries_ = _1.Entries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTurnDanmaku Clone()
	{
		return new ProTurnDanmaku(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTurnDanmaku);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTurnDanmaku _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Turn != _1.Turn)
		{
			return false;
		}
		if (!Entries_.Equals(_1.Entries_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Turn != 0)
		{
			num ^= Turn.GetHashCode();
		}
		num ^= Entries_.GetHashCode();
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
		if (Turn != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Turn);
		}
		Entries_.WriteTo(_1, _repeated_Entries_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Turn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Turn);
		}
		num += Entries_.CalculateSize(_repeated_Entries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTurnDanmaku _1)
	{
		if (_1 != null)
		{
			if (_1.Turn != 0)
			{
				Turn = _1.Turn;
			}
			Entries_.Add(_1.Entries_);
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
				Turn = _1.ReadInt32();
				break;
			case 26u:
				Entries_.AddEntriesFrom(_1, _repeated_Entries_codec);
				break;
			}
		}
	}
}
