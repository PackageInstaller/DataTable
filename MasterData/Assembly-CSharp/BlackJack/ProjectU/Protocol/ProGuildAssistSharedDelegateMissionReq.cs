using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildAssistSharedDelegateMissionReq : IMessage<ProGuildAssistSharedDelegateMissionReq>, IMessage, IEquatable<ProGuildAssistSharedDelegateMissionReq>, IDeepCloneable<ProGuildAssistSharedDelegateMissionReq>
{
	private static readonly MessageParser<ProGuildAssistSharedDelegateMissionReq> _parser = new MessageParser<ProGuildAssistSharedDelegateMissionReq>(() => new ProGuildAssistSharedDelegateMissionReq());

	private UnknownFieldSet _unknownFields;

	public const int MomentSeqFieldNumber = 1;

	private ulong MomentSeq_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildAssistSharedDelegateMissionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(112);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong MomentSeq
	{
		get
		{
			return MomentSeq_;
		}
		set
		{
			MomentSeq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildAssistSharedDelegateMissionReq()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildAssistSharedDelegateMissionReq(ProGuildAssistSharedDelegateMissionReq p1)
		: this()
	{
		MomentSeq_ = p1.MomentSeq_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildAssistSharedDelegateMissionReq Clone()
	{
		return new ProGuildAssistSharedDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildAssistSharedDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildAssistSharedDelegateMissionReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MomentSeq != p1.MomentSeq)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MomentSeq != 0L)
		{
			num ^= MomentSeq.GetHashCode();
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
		if (MomentSeq != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(MomentSeq);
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
		if (MomentSeq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MomentSeq);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildAssistSharedDelegateMissionReq p1)
	{
		if (p1 != null)
		{
			if (p1.MomentSeq != 0L)
			{
				MomentSeq = p1.MomentSeq;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				MomentSeq = p1.ReadUInt64();
			}
		}
	}
}
