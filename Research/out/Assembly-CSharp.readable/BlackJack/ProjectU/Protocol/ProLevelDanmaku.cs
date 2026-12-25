using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProLevelDanmaku : IMessage<ProLevelDanmaku>, IMessage, IEquatable<ProLevelDanmaku>, IDeepCloneable<ProLevelDanmaku>
{
	private static readonly MessageParser<ProLevelDanmaku> _parser = new MessageParser<ProLevelDanmaku>(() => new ProLevelDanmaku());

	private UnknownFieldSet _unknownFields;

	public const int TurnDanmakusFieldNumber = 1;

	private static readonly FieldCodec<ProTurnDanmaku> _repeated_TurnDanmakus_codec = FieldCodec.ForMessage(10u, ProTurnDanmaku.Parser);

	private readonly RepeatedField<ProTurnDanmaku> TurnDanmakus_ = new RepeatedField<ProTurnDanmaku>();

	[DebuggerNonUserCode]
	public static MessageParser<ProLevelDanmaku> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(131);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTurnDanmaku> TurnDanmakus => TurnDanmakus_;

	[DebuggerNonUserCode]
	public ProLevelDanmaku()
	{
	}

	[DebuggerNonUserCode]
	public ProLevelDanmaku(ProLevelDanmaku p1)
		: this()
	{
		TurnDanmakus_ = p1.TurnDanmakus_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLevelDanmaku Clone()
	{
		return new ProLevelDanmaku(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProLevelDanmaku);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLevelDanmaku p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!TurnDanmakus_.Equals(p1.TurnDanmakus_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= TurnDanmakus_.GetHashCode();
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
		TurnDanmakus_.WriteTo(p1, _repeated_TurnDanmakus_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += TurnDanmakus_.CalculateSize(_repeated_TurnDanmakus_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProLevelDanmaku p1)
	{
		if (p1 != null)
		{
			TurnDanmakus_.Add(p1.TurnDanmakus_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TurnDanmakus_.AddEntriesFrom(p1, _repeated_TurnDanmakus_codec);
			}
		}
	}
}
