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
	public ProTurnDanmaku(ProTurnDanmaku p1)
		: this()
	{
		Turn_ = p1.Turn_;
		Entries_ = p1.Entries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTurnDanmaku Clone()
	{
		return new ProTurnDanmaku(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTurnDanmaku);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTurnDanmaku p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Turn != p1.Turn)
		{
			return false;
		}
		if (!Entries_.Equals(p1.Entries_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Turn != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Turn);
		}
		Entries_.WriteTo(p1, _repeated_Entries_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProTurnDanmaku p1)
	{
		if (p1 != null)
		{
			if (p1.Turn != 0)
			{
				Turn = p1.Turn;
			}
			Entries_.Add(p1.Entries_);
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
				Turn = p1.ReadInt32();
				break;
			case 26u:
				Entries_.AddEntriesFrom(p1, _repeated_Entries_codec);
				break;
			}
		}
	}
}
