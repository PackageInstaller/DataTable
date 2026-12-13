using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffBattleSetReadyReq : IMessage<PeakArenaPlayOffBattleSetReadyReq>, IMessage, IEquatable<PeakArenaPlayOffBattleSetReadyReq>, IDeepCloneable<PeakArenaPlayOffBattleSetReadyReq>
{
	private static readonly MessageParser<PeakArenaPlayOffBattleSetReadyReq> _parser = new MessageParser<PeakArenaPlayOffBattleSetReadyReq>(() => new PeakArenaPlayOffBattleSetReadyReq());

	private UnknownFieldSet _unknownFields;

	public const int IsReadyFieldNumber = 1;

	private bool IsReady_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffBattleSetReadyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsReady
	{
		get
		{
			return IsReady_;
		}
		set
		{
			IsReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffBattleSetReadyReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffBattleSetReadyReq(PeakArenaPlayOffBattleSetReadyReq _1)
		: this()
	{
		IsReady_ = _1.IsReady_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffBattleSetReadyReq Clone()
	{
		return new PeakArenaPlayOffBattleSetReadyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayOffBattleSetReadyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffBattleSetReadyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsReady != _1.IsReady)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsReady)
		{
			num ^= IsReady.GetHashCode();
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
		if (IsReady)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsReady);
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
		if (IsReady)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayOffBattleSetReadyReq _1)
	{
		if (_1 != null)
		{
			if (_1.IsReady)
			{
				IsReady = _1.IsReady;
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
				IsReady = _1.ReadBool();
			}
		}
	}
}
