using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EDMGCGEFLIO : IMessage<EDMGCGEFLIO>, IMessage, IEquatable<EDMGCGEFLIO>, IDeepCloneable<EDMGCGEFLIO>, IBufferMessage
{
	private static readonly MessageParser<EDMGCGEFLIO> MMNJJHHIGGP = new MessageParser<EDMGCGEFLIO>(() => new EDMGCGEFLIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int OEOAOFIOPNO = 2;

	private LOFHGBGKOJO OOGBFDJDAJL;

	public const int KKFJFFJGBML = 3;

	private LOFHGBGKOJO FKAIFHEAPMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EDMGCGEFLIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOFHGBGKOJO MGKENBOMABJ
	{
		get
		{
			return OOGBFDJDAJL;
		}
		set
		{
			OOGBFDJDAJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOFHGBGKOJO PNLGLJCACPE
	{
		get
		{
			return FKAIFHEAPMO;
		}
		set
		{
			FKAIFHEAPMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EDMGCGEFLIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (!object.Equals(MGKENBOMABJ, FAGMGGJEEDO.MGKENBOMABJ))
		{
			return false;
		}
		if (!object.Equals(PNLGLJCACPE, FAGMGGJEEDO.PNLGLJCACPE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EDMGCGEFLIO Clone()
	{
		return new EDMGCGEFLIO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EDMGCGEFLIO(EDMGCGEFLIO FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		OOGBFDJDAJL = ((FAGMGGJEEDO.OOGBFDJDAJL != null) ? FAGMGGJEEDO.OOGBFDJDAJL.Clone() : null);
		FKAIFHEAPMO = ((FAGMGGJEEDO.FKAIFHEAPMO != null) ? FAGMGGJEEDO.FKAIFHEAPMO.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (OOGBFDJDAJL == null)
				{
					MGKENBOMABJ = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(MGKENBOMABJ);
				break;
			case 26u:
				if (FKAIFHEAPMO == null)
				{
					PNLGLJCACPE = new LOFHGBGKOJO();
				}
				NJLELAOLJLP.ReadMessage(PNLGLJCACPE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EDMGCGEFLIO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDMGCGEFLIO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (OOGBFDJDAJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MGKENBOMABJ);
		}
		if (FKAIFHEAPMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PNLGLJCACPE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (OOGBFDJDAJL != null)
		{
			num ^= MGKENBOMABJ.GetHashCode();
		}
		if (FKAIFHEAPMO != null)
		{
			num ^= PNLGLJCACPE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EDMGCGEFLIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.OOGBFDJDAJL != null)
		{
			if (OOGBFDJDAJL == null)
			{
				MGKENBOMABJ = new LOFHGBGKOJO();
			}
			MGKENBOMABJ.MergeFrom(FAGMGGJEEDO.MGKENBOMABJ);
		}
		if (FAGMGGJEEDO.FKAIFHEAPMO != null)
		{
			if (FKAIFHEAPMO == null)
			{
				PNLGLJCACPE = new LOFHGBGKOJO();
			}
			PNLGLJCACPE.MergeFrom(FAGMGGJEEDO.PNLGLJCACPE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (OOGBFDJDAJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MGKENBOMABJ);
		}
		if (FKAIFHEAPMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PNLGLJCACPE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
