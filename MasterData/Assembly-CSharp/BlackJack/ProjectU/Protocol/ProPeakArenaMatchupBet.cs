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
	public ProPeakArenaMatchupBet(ProPeakArenaMatchupBet p1)
		: this()
	{
		MatchupId_ = p1.MatchupId_;
		UserId_ = p1.UserId_;
		Jetton_ = p1.Jetton_;
		Settled_ = p1.Settled_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchupBet Clone()
	{
		return new ProPeakArenaMatchupBet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaMatchupBet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaMatchupBet p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MatchupId != p1.MatchupId)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Jetton != p1.Jetton)
		{
			return false;
		}
		if (Settled != p1.Settled)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MatchupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MatchupId);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (Jetton != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Jetton);
		}
		if (Settled)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(Settled);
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
	public void MergeFrom(ProPeakArenaMatchupBet p1)
	{
		if (p1 != null)
		{
			if (p1.MatchupId != 0)
			{
				MatchupId = p1.MatchupId;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.Jetton != 0)
			{
				Jetton = p1.Jetton;
			}
			if (p1.Settled)
			{
				Settled = p1.Settled;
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
				MatchupId = p1.ReadInt32();
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				Jetton = p1.ReadInt32();
				break;
			case 32u:
				Settled = p1.ReadBool();
				break;
			}
		}
	}
}
