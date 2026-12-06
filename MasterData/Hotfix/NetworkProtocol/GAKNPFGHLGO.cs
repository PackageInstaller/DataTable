using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GAKNPFGHLGO : IMessage<GAKNPFGHLGO>, IMessage, IEquatable<GAKNPFGHLGO>, IDeepCloneable<GAKNPFGHLGO>, IBufferMessage
{
	private static readonly MessageParser<GAKNPFGHLGO> MMNJJHHIGGP = new MessageParser<GAKNPFGHLGO>(() => new GAKNPFGHLGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJCFCNHONPB = 1;

	private long BJPIIPEAKMP;

	public const int JHNFLJGMLJN = 2;

	private int OCCELBOOKHD;

	public const int LANMEMFACCD = 3;

	private int DAHEAEFMDLJ;

	public const int EKIKLBIANNJ = 4;

	private uint COILFEHKBLF;

	public const int DBOLNPOPFDH = 5;

	private uint BMJIHBGOGJD;

	public const int ANGGMLICCNP = 6;

	private uint BBAMGKDNIMI;

	public const int FLLHELPGJAF = 7;

	private bool FGKBFNOABGD;

	public const int CKALBIKEMJL = 8;

	private bool KNJDDMFKNDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GAKNPFGHLGO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DPKIFEBIKEK
	{
		get
		{
			return BJPIIPEAKMP;
		}
		set
		{
			BJPIIPEAKMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IDNKGDBHDHK
	{
		get
		{
			return DAHEAEFMDLJ;
		}
		set
		{
			DAHEAEFMDLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HDCOOJCBMDD
	{
		get
		{
			return COILFEHKBLF;
		}
		set
		{
			COILFEHKBLF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MINALEJLDHM
	{
		get
		{
			return BMJIHBGOGJD;
		}
		set
		{
			BMJIHBGOGJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PNCDLEAKKAN
	{
		get
		{
			return BBAMGKDNIMI;
		}
		set
		{
			BBAMGKDNIMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KBHOCHMLGGM
	{
		get
		{
			return FGKBFNOABGD;
		}
		set
		{
			FGKBFNOABGD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LDJKPOJCJLE
	{
		get
		{
			return KNJDDMFKNDL;
		}
		set
		{
			KNJDDMFKNDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAKNPFGHLGO(GAKNPFGHLGO FAGMGGJEEDO)
		: this()
	{
		BJPIIPEAKMP = FAGMGGJEEDO.BJPIIPEAKMP;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		DAHEAEFMDLJ = FAGMGGJEEDO.DAHEAEFMDLJ;
		COILFEHKBLF = FAGMGGJEEDO.COILFEHKBLF;
		BMJIHBGOGJD = FAGMGGJEEDO.BMJIHBGOGJD;
		BBAMGKDNIMI = FAGMGGJEEDO.BBAMGKDNIMI;
		FGKBFNOABGD = FAGMGGJEEDO.FGKBFNOABGD;
		KNJDDMFKNDL = FAGMGGJEEDO.KNJDDMFKNDL;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GAKNPFGHLGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DPKIFEBIKEK != FAGMGGJEEDO.DPKIFEBIKEK)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (IDNKGDBHDHK != FAGMGGJEEDO.IDNKGDBHDHK)
		{
			return false;
		}
		if (HDCOOJCBMDD != FAGMGGJEEDO.HDCOOJCBMDD)
		{
			return false;
		}
		if (MINALEJLDHM != FAGMGGJEEDO.MINALEJLDHM)
		{
			return false;
		}
		if (PNCDLEAKKAN != FAGMGGJEEDO.PNCDLEAKKAN)
		{
			return false;
		}
		if (KBHOCHMLGGM != FAGMGGJEEDO.KBHOCHMLGGM)
		{
			return false;
		}
		if (LDJKPOJCJLE != FAGMGGJEEDO.LDJKPOJCJLE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAKNPFGHLGO()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (DPKIFEBIKEK != 0L)
		{
			num ^= DPKIFEBIKEK.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (IDNKGDBHDHK != 0)
		{
			num ^= IDNKGDBHDHK.GetHashCode();
		}
		if (HDCOOJCBMDD != 0)
		{
			num ^= HDCOOJCBMDD.GetHashCode();
		}
		if (MINALEJLDHM != 0)
		{
			num ^= MINALEJLDHM.GetHashCode();
		}
		if (PNCDLEAKKAN != 0)
		{
			num ^= PNCDLEAKKAN.GetHashCode();
		}
		if (KBHOCHMLGGM)
		{
			num ^= KBHOCHMLGGM.GetHashCode();
		}
		if (LDJKPOJCJLE)
		{
			num ^= LDJKPOJCJLE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GAKNPFGHLGO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DPKIFEBIKEK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(DPKIFEBIKEK);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FHGFCABIMMN);
		}
		if (IDNKGDBHDHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IDNKGDBHDHK);
		}
		if (HDCOOJCBMDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HDCOOJCBMDD);
		}
		if (MINALEJLDHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MINALEJLDHM);
		}
		if (PNCDLEAKKAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PNCDLEAKKAN);
		}
		if (KBHOCHMLGGM)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(KBHOCHMLGGM);
		}
		if (LDJKPOJCJLE)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(LDJKPOJCJLE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GAKNPFGHLGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DPKIFEBIKEK != 0L)
			{
				DPKIFEBIKEK = FAGMGGJEEDO.DPKIFEBIKEK;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.IDNKGDBHDHK != 0)
			{
				IDNKGDBHDHK = FAGMGGJEEDO.IDNKGDBHDHK;
			}
			if (FAGMGGJEEDO.HDCOOJCBMDD != 0)
			{
				HDCOOJCBMDD = FAGMGGJEEDO.HDCOOJCBMDD;
			}
			if (FAGMGGJEEDO.MINALEJLDHM != 0)
			{
				MINALEJLDHM = FAGMGGJEEDO.MINALEJLDHM;
			}
			if (FAGMGGJEEDO.PNCDLEAKKAN != 0)
			{
				PNCDLEAKKAN = FAGMGGJEEDO.PNCDLEAKKAN;
			}
			if (FAGMGGJEEDO.KBHOCHMLGGM)
			{
				KBHOCHMLGGM = FAGMGGJEEDO.KBHOCHMLGGM;
			}
			if (FAGMGGJEEDO.LDJKPOJCJLE)
			{
				LDJKPOJCJLE = FAGMGGJEEDO.LDJKPOJCJLE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAKNPFGHLGO Clone()
	{
		return new GAKNPFGHLGO(this);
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
				DPKIFEBIKEK = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				FHGFCABIMMN = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IDNKGDBHDHK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				HDCOOJCBMDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MINALEJLDHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PNCDLEAKKAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KBHOCHMLGGM = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				LDJKPOJCJLE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DPKIFEBIKEK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DPKIFEBIKEK);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FHGFCABIMMN);
		}
		if (IDNKGDBHDHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDNKGDBHDHK);
		}
		if (HDCOOJCBMDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDCOOJCBMDD);
		}
		if (MINALEJLDHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MINALEJLDHM);
		}
		if (PNCDLEAKKAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNCDLEAKKAN);
		}
		if (KBHOCHMLGGM)
		{
			num += 2;
		}
		if (LDJKPOJCJLE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
