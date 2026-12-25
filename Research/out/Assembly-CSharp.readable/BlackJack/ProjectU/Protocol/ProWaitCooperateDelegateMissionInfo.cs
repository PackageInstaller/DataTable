using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWaitCooperateDelegateMissionInfo : IMessage<ProWaitCooperateDelegateMissionInfo>, IMessage, IEquatable<ProWaitCooperateDelegateMissionInfo>, IDeepCloneable<ProWaitCooperateDelegateMissionInfo>
{
	private static readonly MessageParser<ProWaitCooperateDelegateMissionInfo> _parser = new MessageParser<ProWaitCooperateDelegateMissionInfo>(() => new ProWaitCooperateDelegateMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int GuildSeqFieldNumber = 3;

	private ulong GuildSeq_;

	public const int NextAskCooperateTimeFieldNumber = 4;

	private long NextAskCooperateTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWaitCooperateDelegateMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(139);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public ulong GuildSeq
	{
		get
		{
			return GuildSeq_;
		}
		set
		{
			GuildSeq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextAskCooperateTime
	{
		get
		{
			return NextAskCooperateTime_;
		}
		set
		{
			NextAskCooperateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWaitCooperateDelegateMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWaitCooperateDelegateMissionInfo(ProWaitCooperateDelegateMissionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Characters_ = p1.Characters_.Clone();
		GuildSeq_ = p1.GuildSeq_;
		NextAskCooperateTime_ = p1.NextAskCooperateTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWaitCooperateDelegateMissionInfo Clone()
	{
		return new ProWaitCooperateDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWaitCooperateDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWaitCooperateDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (GuildSeq != p1.GuildSeq)
		{
			return false;
		}
		if (NextAskCooperateTime != p1.NextAskCooperateTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (GuildSeq != 0L)
		{
			num ^= GuildSeq.GetHashCode();
		}
		if (NextAskCooperateTime != 0L)
		{
			num ^= NextAskCooperateTime.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (GuildSeq != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(GuildSeq);
		}
		if (NextAskCooperateTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(NextAskCooperateTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (GuildSeq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildSeq);
		}
		if (NextAskCooperateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextAskCooperateTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWaitCooperateDelegateMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			Characters_.Add(p1.Characters_);
			if (p1.GuildSeq != 0L)
			{
				GuildSeq = p1.GuildSeq;
			}
			if (p1.NextAskCooperateTime != 0L)
			{
				NextAskCooperateTime = p1.NextAskCooperateTime;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 24u:
				GuildSeq = p1.ReadUInt64();
				break;
			case 32u:
				NextAskCooperateTime = p1.ReadInt64();
				break;
			}
		}
	}
}
