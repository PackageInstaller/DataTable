using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OLHHFICLEKO : IMessage<OLHHFICLEKO>, IMessage, IEquatable<OLHHFICLEKO>, IDeepCloneable<OLHHFICLEKO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OLHHFICLEKO> MMNJJHHIGGP = new MessageParser<OLHHFICLEKO>(() => new OLHHFICLEKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int CHOMLOOPHPO = 2;

	private uint OMKFLKCPMHH;

	public const int PLOMKJNABHL = 3;

	private long IOIOEPPHIIM;

	public const int LDKKKPNPEBH = 4;

	private long PBPOADGFBPD;

	public const int NBBECNBECHH = 5;

	private long GAKBHONFMGA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OLHHFICLEKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(72);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLHHFICLEKO Clone()
	{
		return new OLHHFICLEKO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (GIGMOCIIPNP != 0)
		{
			num ^= GIGMOCIIPNP.GetHashCode();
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
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 26011u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OLHHFICLEKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.GIGMOCIIPNP != 0)
			{
				GIGMOCIIPNP = FAGMGGJEEDO.GIGMOCIIPNP;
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
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		if (GIGMOCIIPNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GIGMOCIIPNP);
		}
		if (BKAGOCOOCAE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(BKAGOCOOCAE);
		}
		if (KHEBMNDGKHN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(KHEBMNDGKHN);
		}
		if (FDLFCLPKGFD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(FDLFCLPKGFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLHHFICLEKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLHHFICLEKO()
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
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (GIGMOCIIPNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIGMOCIIPNP);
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
			case 8u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				GIGMOCIIPNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BKAGOCOOCAE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				KHEBMNDGKHN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				FDLFCLPKGFD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLHHFICLEKO(OLHHFICLEKO FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		OMKFLKCPMHH = FAGMGGJEEDO.OMKFLKCPMHH;
		IOIOEPPHIIM = FAGMGGJEEDO.IOIOEPPHIIM;
		PBPOADGFBPD = FAGMGGJEEDO.PBPOADGFBPD;
		GAKBHONFMGA = FAGMGGJEEDO.GAKBHONFMGA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OLHHFICLEKO FAGMGGJEEDO)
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
		if (GIGMOCIIPNP != FAGMGGJEEDO.GIGMOCIIPNP)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
