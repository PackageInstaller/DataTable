using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EGMGADLHCKP : IMessage<EGMGADLHCKP>, IMessage, IEquatable<EGMGADLHCKP>, IDeepCloneable<EGMGADLHCKP>, IBufferMessage
{
	private static readonly MessageParser<EGMGADLHCKP> MMNJJHHIGGP = new MessageParser<EGMGADLHCKP>(() => new EGMGADLHCKP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int CJKOECBPOPO = 3;

	private uint JAFNAADDKAO;

	public const int PMAAPNJJNGE = 4;

	private long OBDNOOOCDFE;

	public const int PLLCHPNEMBG = 5;

	private long HCGLGGAJMLE;

	public const int MAIBCKJFMMJ = 6;

	private long EBFKAOFMEGP;

	public const int FACLBJJNHOP = 7;

	private long OLNPBMNCJAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EGMGADLHCKP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NJGKLIMANLD
	{
		get
		{
			return JAFNAADDKAO;
		}
		set
		{
			JAFNAADDKAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GFHAIGNPKOP
	{
		get
		{
			return HCGLGGAJMLE;
		}
		set
		{
			HCGLGGAJMLE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BMMHNGOILAN
	{
		get
		{
			return EBFKAOFMEGP;
		}
		set
		{
			EBFKAOFMEGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IPDEMOJAJFN
	{
		get
		{
			return OLNPBMNCJAC;
		}
		set
		{
			OLNPBMNCJAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGMGADLHCKP()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (NJGKLIMANLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NJGKLIMANLD);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(JOGLHHDALBE);
		}
		if (GFHAIGNPKOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(GFHAIGNPKOP);
		}
		if (BMMHNGOILAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(BMMHNGOILAN);
		}
		if (IPDEMOJAJFN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(IPDEMOJAJFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGMGADLHCKP(EGMGADLHCKP FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		JAFNAADDKAO = FAGMGGJEEDO.JAFNAADDKAO;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		HCGLGGAJMLE = FAGMGGJEEDO.HCGLGGAJMLE;
		EBFKAOFMEGP = FAGMGGJEEDO.EBFKAOFMEGP;
		OLNPBMNCJAC = FAGMGGJEEDO.OLNPBMNCJAC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGMGADLHCKP Clone()
	{
		return new EGMGADLHCKP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EGMGADLHCKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (NJGKLIMANLD != FAGMGGJEEDO.NJGKLIMANLD)
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (GFHAIGNPKOP != FAGMGGJEEDO.GFHAIGNPKOP)
		{
			return false;
		}
		if (BMMHNGOILAN != FAGMGGJEEDO.BMMHNGOILAN)
		{
			return false;
		}
		if (IPDEMOJAJFN != FAGMGGJEEDO.IPDEMOJAJFN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EGMGADLHCKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.NJGKLIMANLD != 0)
			{
				NJGKLIMANLD = FAGMGGJEEDO.NJGKLIMANLD;
			}
			if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
			{
				JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
			}
			if (FAGMGGJEEDO.GFHAIGNPKOP != 0L)
			{
				GFHAIGNPKOP = FAGMGGJEEDO.GFHAIGNPKOP;
			}
			if (FAGMGGJEEDO.BMMHNGOILAN != 0L)
			{
				BMMHNGOILAN = FAGMGGJEEDO.BMMHNGOILAN;
			}
			if (FAGMGGJEEDO.IPDEMOJAJFN != 0L)
			{
				IPDEMOJAJFN = FAGMGGJEEDO.IPDEMOJAJFN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NJGKLIMANLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				GFHAIGNPKOP = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				BMMHNGOILAN = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				IPDEMOJAJFN = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGMGADLHCKP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (NJGKLIMANLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJGKLIMANLD);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JOGLHHDALBE);
		}
		if (GFHAIGNPKOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFHAIGNPKOP);
		}
		if (BMMHNGOILAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BMMHNGOILAN);
		}
		if (IPDEMOJAJFN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IPDEMOJAJFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (NJGKLIMANLD != 0)
		{
			num ^= NJGKLIMANLD.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (GFHAIGNPKOP != 0L)
		{
			num ^= GFHAIGNPKOP.GetHashCode();
		}
		if (BMMHNGOILAN != 0L)
		{
			num ^= BMMHNGOILAN.GetHashCode();
		}
		if (IPDEMOJAJFN != 0L)
		{
			num ^= IPDEMOJAJFN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
