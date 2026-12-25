using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RefreshCooperateDelegateMissionAck : IMessage<RefreshCooperateDelegateMissionAck>, IMessage, IEquatable<RefreshCooperateDelegateMissionAck>, IDeepCloneable<RefreshCooperateDelegateMissionAck>
{
	private static readonly MessageParser<RefreshCooperateDelegateMissionAck> _parser = new MessageParser<RefreshCooperateDelegateMissionAck>(() => new RefreshCooperateDelegateMissionAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DelegateMissionIdFieldNumber = 2;

	private int DelegateMissionId_;

	public const int GuildSeqFieldNumber = 3;

	private ulong GuildSeq_;

	[DebuggerNonUserCode]
	public static MessageParser<RefreshCooperateDelegateMissionAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(17);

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
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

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
	public RefreshCooperateDelegateMissionAck()
	{
	}

	[DebuggerNonUserCode]
	public RefreshCooperateDelegateMissionAck(RefreshCooperateDelegateMissionAck p1)
		: this()
	{
		Result_ = p1.Result_;
		DelegateMissionId_ = p1.DelegateMissionId_;
		GuildSeq_ = p1.GuildSeq_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RefreshCooperateDelegateMissionAck Clone()
	{
		return new RefreshCooperateDelegateMissionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RefreshCooperateDelegateMissionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RefreshCooperateDelegateMissionAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (DelegateMissionId != p1.DelegateMissionId)
		{
			return false;
		}
		if (GuildSeq != p1.GuildSeq)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
		}
		if (GuildSeq != 0L)
		{
			num ^= GuildSeq.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DelegateMissionId);
		}
		if (GuildSeq != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(GuildSeq);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (GuildSeq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildSeq);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RefreshCooperateDelegateMissionAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.DelegateMissionId != 0)
			{
				DelegateMissionId = p1.DelegateMissionId;
			}
			if (p1.GuildSeq != 0L)
			{
				GuildSeq = p1.GuildSeq;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				DelegateMissionId = p1.ReadInt32();
				break;
			case 24u:
				GuildSeq = p1.ReadUInt64();
				break;
			}
		}
	}
}
