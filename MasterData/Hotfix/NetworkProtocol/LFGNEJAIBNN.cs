using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LFGNEJAIBNN : IMessage<LFGNEJAIBNN>, IMessage, IEquatable<LFGNEJAIBNN>, IDeepCloneable<LFGNEJAIBNN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LFGNEJAIBNN> MMNJJHHIGGP = new MessageParser<LFGNEJAIBNN>(() => new LFGNEJAIBNN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int CIJMAKJKAII = 2;

	private ODPJMGHFJEJ CIOIFFBLMDL;

	public const int CHOMLOOPHPO = 3;

	private uint OMKFLKCPMHH;

	public const int CFLPNFMOMKK = 4;

	private uint OEHJILFDODM;

	public const int PLOMKJNABHL = 5;

	private long IOIOEPPHIIM;

	public const int LDKKKPNPEBH = 6;

	private long PBPOADGFBPD;

	public const int NBBECNBECHH = 7;

	private long GAKBHONFMGA;

	public const int MGIADCJAJEM = 8;

	private HNNANBFLGEE KCCFELLIDHE;

	public const int MBJOMHAIHMJ = 9;

	private PIFFJBEOKFA MBJABJNHOCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LFGNEJAIBNN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(66);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODPJMGHFJEJ EIAINCANFIJ
	{
		get
		{
			return CIOIFFBLMDL;
		}
		set
		{
			CIOIFFBLMDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GIGMOCIIPNP
	{
		get
		{
			return OMKFLKCPMHH;
		}
		set
		{
			OMKFLKCPMHH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JDBDEHBAPIG
	{
		get
		{
			return OEHJILFDODM;
		}
		set
		{
			OEHJILFDODM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BKAGOCOOCAE
	{
		get
		{
			return IOIOEPPHIIM;
		}
		set
		{
			IOIOEPPHIIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KHEBMNDGKHN
	{
		get
		{
			return PBPOADGFBPD;
		}
		set
		{
			PBPOADGFBPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FDLFCLPKGFD
	{
		get
		{
			return GAKBHONFMGA;
		}
		set
		{
			GAKBHONFMGA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNNANBFLGEE PFJHNNMCGNO
	{
		get
		{
			return KCCFELLIDHE;
		}
		set
		{
			KCCFELLIDHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIFFJBEOKFA PIOPBIMMFFL
	{
		get
		{
			return MBJABJNHOCF;
		}
		set
		{
			MBJABJNHOCF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LFGNEJAIBNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.CIOIFFBLMDL != null)
		{
			if (CIOIFFBLMDL == null)
			{
				EIAINCANFIJ = new ODPJMGHFJEJ();
			}
			EIAINCANFIJ.MergeFrom(FAGMGGJEEDO.EIAINCANFIJ);
		}
		if (FAGMGGJEEDO.GIGMOCIIPNP != 0)
		{
			GIGMOCIIPNP = FAGMGGJEEDO.GIGMOCIIPNP;
		}
		if (FAGMGGJEEDO.JDBDEHBAPIG != 0)
		{
			JDBDEHBAPIG = FAGMGGJEEDO.JDBDEHBAPIG;
		}
		if (FAGMGGJEEDO.BKAGOCOOCAE != 0L)
		{
			BKAGOCOOCAE = FAGMGGJEEDO.BKAGOCOOCAE;
		}
		if (FAGMGGJEEDO.KHEBMNDGKHN != 0L)
		{
			KHEBMNDGKHN = FAGMGGJEEDO.KHEBMNDGKHN;
		}
		if (FAGMGGJEEDO.FDLFCLPKGFD != 0L)
		{
			FDLFCLPKGFD = FAGMGGJEEDO.FDLFCLPKGFD;
		}
		if (FAGMGGJEEDO.KCCFELLIDHE != null)
		{
			if (KCCFELLIDHE == null)
			{
				PFJHNNMCGNO = new HNNANBFLGEE();
			}
			PFJHNNMCGNO.MergeFrom(FAGMGGJEEDO.PFJHNNMCGNO);
		}
		if (FAGMGGJEEDO.MBJABJNHOCF != null)
		{
			if (MBJABJNHOCF == null)
			{
				PIOPBIMMFFL = new PIFFJBEOKFA();
			}
			PIOPBIMMFFL.MergeFrom(FAGMGGJEEDO.PIOPBIMMFFL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (CIOIFFBLMDL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EIAINCANFIJ);
		}
		if (GIGMOCIIPNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GIGMOCIIPNP);
		}
		if (JDBDEHBAPIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JDBDEHBAPIG);
		}
		if (BKAGOCOOCAE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(BKAGOCOOCAE);
		}
		if (KHEBMNDGKHN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(KHEBMNDGKHN);
		}
		if (FDLFCLPKGFD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(FDLFCLPKGFD);
		}
		if (KCCFELLIDHE != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(PFJHNNMCGNO);
		}
		if (MBJABJNHOCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(PIOPBIMMFFL);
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
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (CIOIFFBLMDL != null)
		{
			num ^= EIAINCANFIJ.GetHashCode();
		}
		if (GIGMOCIIPNP != 0)
		{
			num ^= GIGMOCIIPNP.GetHashCode();
		}
		if (JDBDEHBAPIG != 0)
		{
			num ^= JDBDEHBAPIG.GetHashCode();
		}
		if (BKAGOCOOCAE != 0L)
		{
			num ^= BKAGOCOOCAE.GetHashCode();
		}
		if (KHEBMNDGKHN != 0L)
		{
			num ^= KHEBMNDGKHN.GetHashCode();
		}
		if (FDLFCLPKGFD != 0L)
		{
			num ^= FDLFCLPKGFD.GetHashCode();
		}
		if (KCCFELLIDHE != null)
		{
			num ^= PFJHNNMCGNO.GetHashCode();
		}
		if (MBJABJNHOCF != null)
		{
			num ^= PIOPBIMMFFL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFGNEJAIBNN()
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
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (CIOIFFBLMDL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIAINCANFIJ);
		}
		if (GIGMOCIIPNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIGMOCIIPNP);
		}
		if (JDBDEHBAPIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDBDEHBAPIG);
		}
		if (BKAGOCOOCAE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BKAGOCOOCAE);
		}
		if (KHEBMNDGKHN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KHEBMNDGKHN);
		}
		if (FDLFCLPKGFD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FDLFCLPKGFD);
		}
		if (KCCFELLIDHE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PFJHNNMCGNO);
		}
		if (MBJABJNHOCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PIOPBIMMFFL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 26009u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFGNEJAIBNN(LFGNEJAIBNN FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		CIOIFFBLMDL = ((FAGMGGJEEDO.CIOIFFBLMDL != null) ? FAGMGGJEEDO.CIOIFFBLMDL.Clone() : null);
		OMKFLKCPMHH = FAGMGGJEEDO.OMKFLKCPMHH;
		OEHJILFDODM = FAGMGGJEEDO.OEHJILFDODM;
		IOIOEPPHIIM = FAGMGGJEEDO.IOIOEPPHIIM;
		PBPOADGFBPD = FAGMGGJEEDO.PBPOADGFBPD;
		GAKBHONFMGA = FAGMGGJEEDO.GAKBHONFMGA;
		KCCFELLIDHE = ((FAGMGGJEEDO.KCCFELLIDHE != null) ? FAGMGGJEEDO.KCCFELLIDHE.Clone() : null);
		MBJABJNHOCF = ((FAGMGGJEEDO.MBJABJNHOCF != null) ? FAGMGGJEEDO.MBJABJNHOCF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFGNEJAIBNN Clone()
	{
		return new LFGNEJAIBNN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LFGNEJAIBNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (!object.Equals(EIAINCANFIJ, FAGMGGJEEDO.EIAINCANFIJ))
		{
			return false;
		}
		if (GIGMOCIIPNP != FAGMGGJEEDO.GIGMOCIIPNP)
		{
			return false;
		}
		if (JDBDEHBAPIG != FAGMGGJEEDO.JDBDEHBAPIG)
		{
			return false;
		}
		if (BKAGOCOOCAE != FAGMGGJEEDO.BKAGOCOOCAE)
		{
			return false;
		}
		if (KHEBMNDGKHN != FAGMGGJEEDO.KHEBMNDGKHN)
		{
			return false;
		}
		if (FDLFCLPKGFD != FAGMGGJEEDO.FDLFCLPKGFD)
		{
			return false;
		}
		if (!object.Equals(PFJHNNMCGNO, FAGMGGJEEDO.PFJHNNMCGNO))
		{
			return false;
		}
		if (!object.Equals(PIOPBIMMFFL, FAGMGGJEEDO.PIOPBIMMFFL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFGNEJAIBNN);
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (CIOIFFBLMDL == null)
				{
					EIAINCANFIJ = new ODPJMGHFJEJ();
				}
				NJLELAOLJLP.ReadMessage(EIAINCANFIJ);
				break;
			case 24u:
				GIGMOCIIPNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JDBDEHBAPIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BKAGOCOOCAE = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				KHEBMNDGKHN = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				FDLFCLPKGFD = NJLELAOLJLP.ReadInt64();
				break;
			case 66u:
				if (KCCFELLIDHE == null)
				{
					PFJHNNMCGNO = new HNNANBFLGEE();
				}
				NJLELAOLJLP.ReadMessage(PFJHNNMCGNO);
				break;
			case 74u:
				if (MBJABJNHOCF == null)
				{
					PIOPBIMMFFL = new PIFFJBEOKFA();
				}
				NJLELAOLJLP.ReadMessage(PIOPBIMMFFL);
				break;
			}
		}
	}
}
