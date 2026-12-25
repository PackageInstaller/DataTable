using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBetReq : IMessage<PeakArenaBetReq>, IMessage, IEquatable<PeakArenaBetReq>, IDeepCloneable<PeakArenaBetReq>
{
	private static readonly MessageParser<PeakArenaBetReq> _parser = new MessageParser<PeakArenaBetReq>(() => new PeakArenaBetReq());

	private UnknownFieldSet _unknownFields;

	public const int MatchupIdFieldNumber = 1;

	private int MatchupId_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int JettonNumsFieldNumber = 3;

	private int JettonNums_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(65);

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
	public int JettonNums
	{
		get
		{
			return JettonNums_;
		}
		set
		{
			JettonNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBetReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBetReq(PeakArenaBetReq p1)
		: this()
	{
		MatchupId_ = p1.MatchupId_;
		UserId_ = p1.UserId_;
		JettonNums_ = p1.JettonNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBetReq Clone()
	{
		return new PeakArenaBetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBetReq p1)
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
		if (JettonNums != p1.JettonNums)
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
		if (JettonNums != 0)
		{
			num ^= JettonNums.GetHashCode();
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
		if (JettonNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(JettonNums);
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
		if (JettonNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JettonNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBetReq p1)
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
			if (p1.JettonNums != 0)
			{
				JettonNums = p1.JettonNums;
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
				JettonNums = p1.ReadInt32();
				break;
			}
		}
	}
}
