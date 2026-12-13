using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaMatchupBet : IMessage<ProPeakArenaMatchupBet>, IMessage, IEquatable<ProPeakArenaMatchupBet>, IDeepCloneable<ProPeakArenaMatchupBet>
{
	private static readonly MessageParser<ProPeakArenaMatchupBet> _parser = new MessageParser<ProPeakArenaMatchupBet>(() => new ProPeakArenaMatchupBet());

	private UnknownFieldSet _unknownFields;

	public const int MatchupIdFieldNumber = 1;

	private int MatchupId_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int JettonFieldNumber = 3;

	private int Jetton_;

	public const int SettledFieldNumber = 4;

	private bool Settled_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaMatchupBet> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MatchupId
	{
		get
		{
			return MatchupId_;
		}
		set
		{
			MatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Jetton
	{
		get
		{
			return Jetton_;
		}
		set
		{
			Jetton_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Settled
	{
		get
		{
			return Settled_;
		}
		set
		{
			Settled_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchupBet()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchupBet(ProPeakArenaMatchupBet _1)
		: this()
	{
		MatchupId_ = _1.MatchupId_;
		UserId_ = _1.UserId_;
		Jetton_ = _1.Jetton_;
		Settled_ = _1.Settled_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchupBet Clone()
	{
		return new ProPeakArenaMatchupBet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaMatchupBet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaMatchupBet _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MatchupId != _1.MatchupId)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Jetton != _1.Jetton)
		{
			return false;
		}
		if (Settled != _1.Settled)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MatchupId != 0)
		{
			num ^= MatchupId.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Jetton != 0)
		{
			num ^= Jetton.GetHashCode();
		}
		if (Settled)
		{
			num ^= Settled.GetHashCode();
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
		if (MatchupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MatchupId);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (Jetton != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Jetton);
		}
		if (Settled)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(Settled);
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
		if (MatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchupId);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Jetton != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Jetton);
		}
		if (Settled)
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
	public void MergeFrom(ProPeakArenaMatchupBet _1)
	{
		if (_1 != null)
		{
			if (_1.MatchupId != 0)
			{
				MatchupId = _1.MatchupId;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Jetton != 0)
			{
				Jetton = _1.Jetton;
			}
			if (_1.Settled)
			{
				Settled = _1.Settled;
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
				MatchupId = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				Jetton = _1.ReadInt32();
				break;
			case 32u:
				Settled = _1.ReadBool();
				break;
			}
		}
	}
}
