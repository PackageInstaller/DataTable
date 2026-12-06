using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AOBEADGOILL : FNJFJGIKAEC, IMessage<AOBEADGOILL>, IMessage, IEquatable<AOBEADGOILL>, IDeepCloneable<AOBEADGOILL>
{
	private static readonly MessageParser<AOBEADGOILL> MMNJJHHIGGP = new MessageParser<AOBEADGOILL>(() => new AOBEADGOILL());

	public const int GBONFPEBIBE = 1;

	private long BDDMKIKMFMK;

	[DebuggerNonUserCode]
	public static MessageParser<AOBEADGOILL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStoreConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long KKLIONGCPIB
	{
		get
		{
			return BDDMKIKMFMK;
		}
		set
		{
			BDDMKIKMFMK = value;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KKLIONGCPIB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(KKLIONGCPIB);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KKLIONGCPIB != 0L)
		{
			num ^= KKLIONGCPIB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOBEADGOILL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOBEADGOILL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && FAGMGGJEEDO.KKLIONGCPIB != 0L)
		{
			KKLIONGCPIB = FAGMGGJEEDO.KKLIONGCPIB;
		}
	}

	[DebuggerNonUserCode]
	public AOBEADGOILL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AOBEADGOILL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KKLIONGCPIB != FAGMGGJEEDO.KKLIONGCPIB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				KKLIONGCPIB = NJLELAOLJLP.ReadInt64();
			}
		}
	}

	[DebuggerNonUserCode]
	public AOBEADGOILL(AOBEADGOILL FAGMGGJEEDO)
		: this()
	{
		BDDMKIKMFMK = FAGMGGJEEDO.BDDMKIKMFMK;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KKLIONGCPIB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KKLIONGCPIB);
		}
		return num;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public AOBEADGOILL Clone()
	{
		return new AOBEADGOILL(this);
	}
}
