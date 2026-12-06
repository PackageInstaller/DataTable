using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOLHHPKIEIJ : IMessage<JOLHHPKIEIJ>, IMessage, IEquatable<JOLHHPKIEIJ>, IDeepCloneable<JOLHHPKIEIJ>, IBufferMessage
{
	private static readonly MessageParser<JOLHHPKIEIJ> MMNJJHHIGGP = new MessageParser<JOLHHPKIEIJ>(() => new JOLHHPKIEIJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private MCJIIIFBLKJ CEKLNLFLDNM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int FLEDJNPFMOG = 3;

	private uint FCIODIIEKGJ;

	public const int NBMPHHFOHIN = 4;

	private uint ALMHLGMODGI;

	public const int KLAOKACMMFK = 5;

	private long FCOFHIKBPGD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JOLHHPKIEIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommonRankReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCJIIIFBLKJ ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PENDNGNNJIG
	{
		get
		{
			return FCIODIIEKGJ;
		}
		set
		{
			FCIODIIEKGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJPFEANHMPM
	{
		get
		{
			return ALMHLGMODGI;
		}
		set
		{
			ALMHLGMODGI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LHHNLIMKJJO
	{
		get
		{
			return FCOFHIKBPGD;
		}
		set
		{
			FCOFHIKBPGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (PENDNGNNJIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PENDNGNNJIG);
		}
		if (HJPFEANHMPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HJPFEANHMPM);
		}
		if (LHHNLIMKJJO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOLHHPKIEIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (PENDNGNNJIG != FAGMGGJEEDO.PENDNGNNJIG)
		{
			return false;
		}
		if (HJPFEANHMPM != FAGMGGJEEDO.HJPFEANHMPM)
		{
			return false;
		}
		if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (PENDNGNNJIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PENDNGNNJIG);
		}
		if (HJPFEANHMPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJPFEANHMPM);
		}
		if (LHHNLIMKJJO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new MCJIIIFBLKJ();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 16u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PENDNGNNJIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HJPFEANHMPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOLHHPKIEIJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOLHHPKIEIJ()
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
	public void MergeFrom(JOLHHPKIEIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new MCJIIIFBLKJ();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.PENDNGNNJIG != 0)
		{
			PENDNGNNJIG = FAGMGGJEEDO.PENDNGNNJIG;
		}
		if (FAGMGGJEEDO.HJPFEANHMPM != 0)
		{
			HJPFEANHMPM = FAGMGGJEEDO.HJPFEANHMPM;
		}
		if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
		{
			LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOLHHPKIEIJ Clone()
	{
		return new JOLHHPKIEIJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (PENDNGNNJIG != 0)
		{
			num ^= PENDNGNNJIG.GetHashCode();
		}
		if (HJPFEANHMPM != 0)
		{
			num ^= HJPFEANHMPM.GetHashCode();
		}
		if (LHHNLIMKJJO != 0L)
		{
			num ^= LHHNLIMKJJO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOLHHPKIEIJ(JOLHHPKIEIJ FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		FCIODIIEKGJ = FAGMGGJEEDO.FCIODIIEKGJ;
		ALMHLGMODGI = FAGMGGJEEDO.ALMHLGMODGI;
		FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
