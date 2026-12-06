using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HJLNKFMHKOC : IMessage<HJLNKFMHKOC>, IMessage, IEquatable<HJLNKFMHKOC>, IDeepCloneable<HJLNKFMHKOC>, IBufferMessage
{
	private static readonly MessageParser<HJLNKFMHKOC> MMNJJHHIGGP = new MessageParser<HJLNKFMHKOC>(() => new HJLNKFMHKOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CMCCFDCPPBE = 1;

	private uint JMGIEHICMJF;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int GHLPGLMLKEG = 3;

	private uint AFIEKLAFENK;

	public const int OHDLDDKACKN = 4;

	private uint OHEKKFEFIIN;

	public const int JHNFLJGMLJN = 5;

	private uint OCCELBOOKHD;

	public const int AKMJIGFLBBB = 6;

	private bool BBHFBIOLMGE;

	public const int HEHLAIOFNPC = 7;

	private bool JJFGKKCIPAJ;

	public const int HDLBHMEPBHM = 8;

	private bool OILNJINLNCH;

	public const int LGJGEALGIBK = 9;

	private uint JCGGNJMJEHE;

	public const int CLIIDJJAKMP = 10;

	private uint JKFIGMDPLAC;

	public const int GJHOEAIHMIP = 11;

	private uint HMAPLHHOAJL;

	public const int MIFFBILCDDE = 12;

	private uint IAHMDEBMCGO;

	public const int EPOEAFDGDAH = 13;

	private uint AMLGLJECACO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HJLNKFMHKOC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(101);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NCOMDIFMKLO
	{
		get
		{
			return JMGIEHICMJF;
		}
		set
		{
			JMGIEHICMJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HHLPLOHEDFC
	{
		get
		{
			return BBHFBIOLMGE;
		}
		set
		{
			BBHFBIOLMGE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CEIMHKGLEAI
	{
		get
		{
			return JJFGKKCIPAJ;
		}
		set
		{
			JJFGKKCIPAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LNJFNONJOMG
	{
		get
		{
			return OILNJINLNCH;
		}
		set
		{
			OILNJINLNCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KMGIDJIJBOL
	{
		get
		{
			return JKFIGMDPLAC;
		}
		set
		{
			JKFIGMDPLAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ABFOPNOMIKG
	{
		get
		{
			return HMAPLHHOAJL;
		}
		set
		{
			HMAPLHHOAJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OAOIPMFIBMJ
	{
		get
		{
			return IAHMDEBMCGO;
		}
		set
		{
			IAHMDEBMCGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJBHBKNNKFC
	{
		get
		{
			return AMLGLJECACO;
		}
		set
		{
			AMLGLJECACO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJLNKFMHKOC(HJLNKFMHKOC FAGMGGJEEDO)
		: this()
	{
		JMGIEHICMJF = FAGMGGJEEDO.JMGIEHICMJF;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		BBHFBIOLMGE = FAGMGGJEEDO.BBHFBIOLMGE;
		JJFGKKCIPAJ = FAGMGGJEEDO.JJFGKKCIPAJ;
		OILNJINLNCH = FAGMGGJEEDO.OILNJINLNCH;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		JKFIGMDPLAC = FAGMGGJEEDO.JKFIGMDPLAC;
		HMAPLHHOAJL = FAGMGGJEEDO.HMAPLHHOAJL;
		IAHMDEBMCGO = FAGMGGJEEDO.IAHMDEBMCGO;
		AMLGLJECACO = FAGMGGJEEDO.AMLGLJECACO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJLNKFMHKOC Clone()
	{
		return new HJLNKFMHKOC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NCOMDIFMKLO != 0)
		{
			num ^= NCOMDIFMKLO.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (HHLPLOHEDFC)
		{
			num ^= HHLPLOHEDFC.GetHashCode();
		}
		if (CEIMHKGLEAI)
		{
			num ^= CEIMHKGLEAI.GetHashCode();
		}
		if (LNJFNONJOMG)
		{
			num ^= LNJFNONJOMG.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (KMGIDJIJBOL != 0)
		{
			num ^= KMGIDJIJBOL.GetHashCode();
		}
		if (ABFOPNOMIKG != 0)
		{
			num ^= ABFOPNOMIKG.GetHashCode();
		}
		if (OAOIPMFIBMJ != 0)
		{
			num ^= OAOIPMFIBMJ.GetHashCode();
		}
		if (EJBHBKNNKFC != 0)
		{
			num ^= EJBHBKNNKFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HJLNKFMHKOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NCOMDIFMKLO != FAGMGGJEEDO.NCOMDIFMKLO)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (HHLPLOHEDFC != FAGMGGJEEDO.HHLPLOHEDFC)
		{
			return false;
		}
		if (CEIMHKGLEAI != FAGMGGJEEDO.CEIMHKGLEAI)
		{
			return false;
		}
		if (LNJFNONJOMG != FAGMGGJEEDO.LNJFNONJOMG)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (KMGIDJIJBOL != FAGMGGJEEDO.KMGIDJIJBOL)
		{
			return false;
		}
		if (ABFOPNOMIKG != FAGMGGJEEDO.ABFOPNOMIKG)
		{
			return false;
		}
		if (OAOIPMFIBMJ != FAGMGGJEEDO.OAOIPMFIBMJ)
		{
			return false;
		}
		if (EJBHBKNNKFC != FAGMGGJEEDO.EJBHBKNNKFC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJLNKFMHKOC()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJLNKFMHKOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NCOMDIFMKLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NCOMDIFMKLO);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (HHLPLOHEDFC)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(HHLPLOHEDFC);
		}
		if (CEIMHKGLEAI)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(CEIMHKGLEAI);
		}
		if (LNJFNONJOMG)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(LNJFNONJOMG);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (KMGIDJIJBOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KMGIDJIJBOL);
		}
		if (ABFOPNOMIKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(ABFOPNOMIKG);
		}
		if (OAOIPMFIBMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OAOIPMFIBMJ);
		}
		if (EJBHBKNNKFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(EJBHBKNNKFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HJLNKFMHKOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NCOMDIFMKLO != 0)
			{
				NCOMDIFMKLO = FAGMGGJEEDO.NCOMDIFMKLO;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.HHLPLOHEDFC)
			{
				HHLPLOHEDFC = FAGMGGJEEDO.HHLPLOHEDFC;
			}
			if (FAGMGGJEEDO.CEIMHKGLEAI)
			{
				CEIMHKGLEAI = FAGMGGJEEDO.CEIMHKGLEAI;
			}
			if (FAGMGGJEEDO.LNJFNONJOMG)
			{
				LNJFNONJOMG = FAGMGGJEEDO.LNJFNONJOMG;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.KMGIDJIJBOL != 0)
			{
				KMGIDJIJBOL = FAGMGGJEEDO.KMGIDJIJBOL;
			}
			if (FAGMGGJEEDO.ABFOPNOMIKG != 0)
			{
				ABFOPNOMIKG = FAGMGGJEEDO.ABFOPNOMIKG;
			}
			if (FAGMGGJEEDO.OAOIPMFIBMJ != 0)
			{
				OAOIPMFIBMJ = FAGMGGJEEDO.OAOIPMFIBMJ;
			}
			if (FAGMGGJEEDO.EJBHBKNNKFC != 0)
			{
				EJBHBKNNKFC = FAGMGGJEEDO.EJBHBKNNKFC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				NCOMDIFMKLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HHLPLOHEDFC = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				CEIMHKGLEAI = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				LNJFNONJOMG = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KMGIDJIJBOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				ABFOPNOMIKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OAOIPMFIBMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				EJBHBKNNKFC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NCOMDIFMKLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOMDIFMKLO);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (HHLPLOHEDFC)
		{
			num += 2;
		}
		if (CEIMHKGLEAI)
		{
			num += 2;
		}
		if (LNJFNONJOMG)
		{
			num += 2;
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (KMGIDJIJBOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMGIDJIJBOL);
		}
		if (ABFOPNOMIKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABFOPNOMIKG);
		}
		if (OAOIPMFIBMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAOIPMFIBMJ);
		}
		if (EJBHBKNNKFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJBHBKNNKFC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
