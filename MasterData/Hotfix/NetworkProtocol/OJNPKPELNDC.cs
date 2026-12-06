using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJNPKPELNDC : IMessage<OJNPKPELNDC>, IMessage, IEquatable<OJNPKPELNDC>, IDeepCloneable<OJNPKPELNDC>, IBufferMessage
{
	private static readonly MessageParser<OJNPKPELNDC> MMNJJHHIGGP = new MessageParser<OJNPKPELNDC>(() => new OJNPKPELNDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int GHLPGLMLKEG = 2;

	private uint AFIEKLAFENK;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int JEKHOIJPCPI = 5;

	private uint PJHMMDAFNKL;

	public const int OHDLDDKACKN = 6;

	private uint OHEKKFEFIIN;

	public const int DACPKBFJEJK = 7;

	private uint BFPKBMJMIMO;

	public const int FFGJLPNKGKB = 8;

	private uint NAKIDIGKCAE;

	public const int PEIIKENJKFB = 9;

	private uint DHJHBOOKGGJ;

	public const int NPLDAGIPMHO = 10;

	private ulong LOGJHFKHMBL;

	public const int LGJGEALGIBK = 11;

	private uint JCGGNJMJEHE;

	public const int HEOMBDEAFMF = 12;

	private uint IGDNINKCJNK;

	public const int OAGMJJIGLHF = 13;

	private uint EMPOALIKOMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJNPKPELNDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(89);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEMNABNBKMI
	{
		get
		{
			return PJHMMDAFNKL;
		}
		set
		{
			PJHMMDAFNKL = value;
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
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APEDAHFFBEK
	{
		get
		{
			return NAKIDIGKCAE;
		}
		set
		{
			NAKIDIGKCAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MMEEKIOMPOL
	{
		get
		{
			return DHJHBOOKGGJ;
		}
		set
		{
			DHJHBOOKGGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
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
	public uint DBJPOIACDII
	{
		get
		{
			return IGDNINKCJNK;
		}
		set
		{
			IGDNINKCJNK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GEMNABNBKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				APEDAHFFBEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MMEEKIOMPOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 88u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DBJPOIACDII = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJNPKPELNDC()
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
	public void MergeFrom(OJNPKPELNDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.GEMNABNBKMI != 0)
			{
				GEMNABNBKMI = FAGMGGJEEDO.GEMNABNBKMI;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.APEDAHFFBEK != 0)
			{
				APEDAHFFBEK = FAGMGGJEEDO.APEDAHFFBEK;
			}
			if (FAGMGGJEEDO.MMEEKIOMPOL != 0)
			{
				MMEEKIOMPOL = FAGMGGJEEDO.MMEEKIOMPOL;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.DBJPOIACDII != 0)
			{
				DBJPOIACDII = FAGMGGJEEDO.DBJPOIACDII;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OJNPKPELNDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (GEMNABNBKMI != FAGMGGJEEDO.GEMNABNBKMI)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (APEDAHFFBEK != FAGMGGJEEDO.APEDAHFFBEK)
		{
			return false;
		}
		if (MMEEKIOMPOL != FAGMGGJEEDO.MMEEKIOMPOL)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (DBJPOIACDII != FAGMGGJEEDO.DBJPOIACDII)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (GEMNABNBKMI != 0)
		{
			num ^= GEMNABNBKMI.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (APEDAHFFBEK != 0)
		{
			num ^= APEDAHFFBEK.GetHashCode();
		}
		if (MMEEKIOMPOL != 0)
		{
			num ^= MMEEKIOMPOL.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (DBJPOIACDII != 0)
		{
			num ^= DBJPOIACDII.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (GEMNABNBKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GEMNABNBKMI);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (APEDAHFFBEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(APEDAHFFBEK);
		}
		if (MMEEKIOMPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MMEEKIOMPOL);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (DBJPOIACDII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DBJPOIACDII);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJNPKPELNDC(OJNPKPELNDC FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		NAKIDIGKCAE = FAGMGGJEEDO.NAKIDIGKCAE;
		DHJHBOOKGGJ = FAGMGGJEEDO.DHJHBOOKGGJ;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		IGDNINKCJNK = FAGMGGJEEDO.IGDNINKCJNK;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJNPKPELNDC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (GEMNABNBKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEMNABNBKMI);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (APEDAHFFBEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APEDAHFFBEK);
		}
		if (MMEEKIOMPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMEEKIOMPOL);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (DBJPOIACDII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBJPOIACDII);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJNPKPELNDC Clone()
	{
		return new OJNPKPELNDC(this);
	}
}
