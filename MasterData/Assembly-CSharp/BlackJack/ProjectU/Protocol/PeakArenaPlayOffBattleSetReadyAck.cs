using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffBattleSetReadyAck : IMessage<PeakArenaPlayOffBattleSetReadyAck>, IMessage, IEquatable<PeakArenaPlayOffBattleSetReadyAck>, IDeepCloneable<PeakArenaPlayOffBattleSetReadyAck>
{
	private static readonly MessageParser<PeakArenaPlayOffBattleSetReadyAck> _parser = new MessageParser<PeakArenaPlayOffBattleSetReadyAck>(() => new PeakArenaPlayOffBattleSetReadyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IsReadyFieldNumber = 2;

	private bool IsReady_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffBattleSetReadyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(44);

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
	public PeakArenaPlayOffBattleSetReadyAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffBattleSetReadyAck(PeakArenaPlayOffBattleSetReadyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		IsReady_ = _1.IsReady_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffBattleSetReadyAck Clone()
	{
		return new PeakArenaPlayOffBattleSetReadyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayOffBattleSetReadyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffBattleSetReadyAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (IsReady)
		{
			_1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(PeakArenaPlayOffBattleSetReadyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				IsReady = _1.ReadBool();
				break;
			}
		}
	}
}
