using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JMCMHEGNPGH : IMessage<JMCMHEGNPGH>, IMessage, IEquatable<JMCMHEGNPGH>, IDeepCloneable<JMCMHEGNPGH>, IBufferMessage
{
	private static readonly MessageParser<JMCMHEGNPGH> MMNJJHHIGGP = new MessageParser<JMCMHEGNPGH>(() => new JMCMHEGNPGH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KEOIKNKOFNC = 1;

	private long FNPMLEMHJGL;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int DACPKBFJEJK = 3;

	private uint BFPKBMJMIMO;

	public const int OHDLDDKACKN = 4;

	private uint OHEKKFEFIIN;

	public const int BGFGCOLMJCA = 5;

	private long LDMAIEMDPMH;

	public const int JLDBGEENCDM = 6;

	private uint IANHGHHEEEP;

	public const int KNPLGCJIAMO = 7;

	private ulong FNBDIEJNGMI;

	public const int EAJAAJCJIPE = 8;

	private uint JAGCAKOHMGF;

	public const int POGAANBALDK = 9;

	private static readonly MapField<uint, FJIOGNMONKM>.Codec DMGLFBDHEKG = new MapField<uint, FJIOGNMONKM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FJIOGNMONKM.IDHIIDONIOL), 74u);

	private readonly MapField<uint, FJIOGNMONKM> EKIICIPLDOK = new MapField<uint, FJIOGNMONKM>();

	public const int HPHFIDLIGHO = 11;

	private bool EHNFPKOCEJF;

	public const int KAPFLDAODCJ = 12;

	private bool CFPGMINJHLJ;

	public const int LGJGEALGIBK = 13;

	private uint JCGGNJMJEHE;

	public const int AJNEOICBJFB = 14;

	private uint AHIKOAKHLMM;

	public const int EDMOKIKPGGK = 15;

	private uint KPJGKHJOJKB;

	public const int AODHGCGLFHI = 16;

	private uint MJCLADKKJIE;

	public const int PMOAJGIJJLJ = 17;

	private uint HBMOMFIOGPC;

	public const int LOIOIJNDGPC = 18;

	private ulong EPGCEJDPOIN;

	public const int EBMOKELPHAO = 19;

	private uint LPCFGNHJLJP;

	public const int NPLDAGIPMHO = 20;

	private ulong LOGJHFKHMBL;

	public const int IFALMJGHKMF = 21;

	private uint OMBMENCPEAC;

	public const int GIHFDJJCFMJ = 22;

	private uint LGDLNOLEMOB;

	public const int LOHBEBANHDD = 23;

	private static readonly MapField<uint, IJMMPKPPIAB>.Codec KDDKKCBMLGH = new MapField<uint, IJMMPKPPIAB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IJMMPKPPIAB.IDHIIDONIOL), 186u);

	private readonly MapField<uint, IJMMPKPPIAB> DKJEODBHOFI = new MapField<uint, IJMMPKPPIAB>();

	public const int JLBLNCDEAAI = 24;

	private uint DMMPCKJEIBM;

	public const int EGFFCPBLFIN = 25;

	private bool GNHBKJJIKLM;

	public const int JPKIIKCJGGM = 26;

	private uint KCLLJLLJJHD;

	public const int HGGGOHCANCF = 27;

	private uint KMJENMFPABO;

	public const int AJLCCLLIHCF = 28;

	private bool FAFPBHOPBBF;

	public const int KNACGAIALMB = 29;

	private uint MEBGGHICNEI;

	public const int BMNCJIOLBFJ = 30;

	private OFHGFNJFNBP GBANFAABBEP;

	public const int FNKNPNGKFKM = 31;

	private static readonly FieldCodec<uint> IPKCLLDEPKK = FieldCodec.ForUInt32(250u);

	private readonly RepeatedField<uint> NKBMOCHGIKP = new RepeatedField<uint>();

	public const int OJKJICMFCAN = 32;

	private uint KAPGPGMAAPL;

	public const int CFIKHIBCKCI = 33;

	private uint LOJNGGLGEEC;

	public const int KKGIKDHCEPO = 34;

	private uint MLPJBBLGCDF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JMCMHEGNPGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(53);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EINLJKCLLCC
	{
		get
		{
			return LDMAIEMDPMH;
		}
		set
		{
			LDMAIEMDPMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CIACNDBLIAD
	{
		get
		{
			return IANHGHHEEEP;
		}
		set
		{
			IANHGHHEEEP = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMEIDPOBFAE
	{
		get
		{
			return JAGCAKOHMGF;
		}
		set
		{
			JAGCAKOHMGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FJIOGNMONKM> PFHOELLBLBF => EKIICIPLDOK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OOGABEDNGJK
	{
		get
		{
			return EHNFPKOCEJF;
		}
		set
		{
			EHNFPKOCEJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AMIMBJODCHH
	{
		get
		{
			return CFPGMINJHLJ;
		}
		set
		{
			CFPGMINJHLJ = value;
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
	public uint NAPHBPCIIHM
	{
		get
		{
			return AHIKOAKHLMM;
		}
		set
		{
			AHIKOAKHLMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JCGILBILHAN
	{
		get
		{
			return KPJGKHJOJKB;
		}
		set
		{
			KPJGKHJOJKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LLNENBPPBDG
	{
		get
		{
			return MJCLADKKJIE;
		}
		set
		{
			MJCLADKKJIE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BBAODINDEPL
	{
		get
		{
			return HBMOMFIOGPC;
		}
		set
		{
			HBMOMFIOGPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong KIBKDGHGCCI
	{
		get
		{
			return EPGCEJDPOIN;
		}
		set
		{
			EPGCEJDPOIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FJKPJMGFIOP
	{
		get
		{
			return LPCFGNHJLJP;
		}
		set
		{
			LPCFGNHJLJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAFIEFCALKF
	{
		get
		{
			return OMBMENCPEAC;
		}
		set
		{
			OMBMENCPEAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMNKFDFKNGM
	{
		get
		{
			return LGDLNOLEMOB;
		}
		set
		{
			LGDLNOLEMOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, IJMMPKPPIAB> HGPKOOLGONH => DKJEODBHOFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IEHCLLGJEOP
	{
		get
		{
			return DMMPCKJEIBM;
		}
		set
		{
			DMMPCKJEIBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AFLDINDGDGD
	{
		get
		{
			return GNHBKJJIKLM;
		}
		set
		{
			GNHBKJJIKLM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCEBEABDII
	{
		get
		{
			return KCLLJLLJJHD;
		}
		set
		{
			KCLLJLLJJHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJIPGJONPLG
	{
		get
		{
			return KMJENMFPABO;
		}
		set
		{
			KMJENMFPABO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NBBFFJLIFIC
	{
		get
		{
			return FAFPBHOPBBF;
		}
		set
		{
			FAFPBHOPBBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BIPBBEBJNMN
	{
		get
		{
			return MEBGGHICNEI;
		}
		set
		{
			MEBGGHICNEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFHGFNJFNBP IIBEEHBKFDG
	{
		get
		{
			return GBANFAABBEP;
		}
		set
		{
			GBANFAABBEP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FMLJGICGJPJ => NKBMOCHGIKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MIABIJBFLBE
	{
		get
		{
			return KAPGPGMAAPL;
		}
		set
		{
			KAPGPGMAAPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJOKACKLMNH
	{
		get
		{
			return MLPJBBLGCDF;
		}
		set
		{
			MLPJBBLGCDF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMCMHEGNPGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (EINLJKCLLCC != FAGMGGJEEDO.EINLJKCLLCC)
		{
			return false;
		}
		if (CIACNDBLIAD != FAGMGGJEEDO.CIACNDBLIAD)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
		{
			return false;
		}
		if (!PFHOELLBLBF.Equals(FAGMGGJEEDO.PFHOELLBLBF))
		{
			return false;
		}
		if (OOGABEDNGJK != FAGMGGJEEDO.OOGABEDNGJK)
		{
			return false;
		}
		if (AMIMBJODCHH != FAGMGGJEEDO.AMIMBJODCHH)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (NAPHBPCIIHM != FAGMGGJEEDO.NAPHBPCIIHM)
		{
			return false;
		}
		if (JCGILBILHAN != FAGMGGJEEDO.JCGILBILHAN)
		{
			return false;
		}
		if (LLNENBPPBDG != FAGMGGJEEDO.LLNENBPPBDG)
		{
			return false;
		}
		if (BBAODINDEPL != FAGMGGJEEDO.BBAODINDEPL)
		{
			return false;
		}
		if (KIBKDGHGCCI != FAGMGGJEEDO.KIBKDGHGCCI)
		{
			return false;
		}
		if (FJKPJMGFIOP != FAGMGGJEEDO.FJKPJMGFIOP)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (JAFIEFCALKF != FAGMGGJEEDO.JAFIEFCALKF)
		{
			return false;
		}
		if (MMNKFDFKNGM != FAGMGGJEEDO.MMNKFDFKNGM)
		{
			return false;
		}
		if (!HGPKOOLGONH.Equals(FAGMGGJEEDO.HGPKOOLGONH))
		{
			return false;
		}
		if (IEHCLLGJEOP != FAGMGGJEEDO.IEHCLLGJEOP)
		{
			return false;
		}
		if (AFLDINDGDGD != FAGMGGJEEDO.AFLDINDGDGD)
		{
			return false;
		}
		if (OBCEBEABDII != FAGMGGJEEDO.OBCEBEABDII)
		{
			return false;
		}
		if (HJIPGJONPLG != FAGMGGJEEDO.HJIPGJONPLG)
		{
			return false;
		}
		if (NBBFFJLIFIC != FAGMGGJEEDO.NBBFFJLIFIC)
		{
			return false;
		}
		if (BIPBBEBJNMN != FAGMGGJEEDO.BIPBBEBJNMN)
		{
			return false;
		}
		if (IIBEEHBKFDG != FAGMGGJEEDO.IIBEEHBKFDG)
		{
			return false;
		}
		if (!NKBMOCHGIKP.Equals(FAGMGGJEEDO.NKBMOCHGIKP))
		{
			return false;
		}
		if (MIABIJBFLBE != FAGMGGJEEDO.MIABIJBFLBE)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (HJOKACKLMNH != FAGMGGJEEDO.HJOKACKLMNH)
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
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEPCHPLIGJL);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (EINLJKCLLCC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EINLJKCLLCC);
		}
		if (CIACNDBLIAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIACNDBLIAD);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (BMEIDPOBFAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
		}
		num += EKIICIPLDOK.CalculateSize(DMGLFBDHEKG);
		if (OOGABEDNGJK)
		{
			num += 2;
		}
		if (AMIMBJODCHH)
		{
			num += 2;
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (NAPHBPCIIHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAPHBPCIIHM);
		}
		if (JCGILBILHAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCGILBILHAN);
		}
		if (LLNENBPPBDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LLNENBPPBDG);
		}
		if (BBAODINDEPL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BBAODINDEPL);
		}
		if (KIBKDGHGCCI != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(KIBKDGHGCCI);
		}
		if (FJKPJMGFIOP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FJKPJMGFIOP);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (JAFIEFCALKF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JAFIEFCALKF);
		}
		if (MMNKFDFKNGM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MMNKFDFKNGM);
		}
		num += DKJEODBHOFI.CalculateSize(KDDKKCBMLGH);
		if (IEHCLLGJEOP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IEHCLLGJEOP);
		}
		if (AFLDINDGDGD)
		{
			num += 3;
		}
		if (OBCEBEABDII != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OBCEBEABDII);
		}
		if (HJIPGJONPLG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HJIPGJONPLG);
		}
		if (NBBFFJLIFIC)
		{
			num += 3;
		}
		if (BIPBBEBJNMN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BIPBBEBJNMN);
		}
		if (IIBEEHBKFDG != OFHGFNJFNBP.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)IIBEEHBKFDG);
		}
		num += NKBMOCHGIKP.CalculateSize(IPKCLLDEPKK);
		if (MIABIJBFLBE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MIABIJBFLBE);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (HJOKACKLMNH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HJOKACKLMNH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMCMHEGNPGH(JMCMHEGNPGH FAGMGGJEEDO)
		: this()
	{
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		LDMAIEMDPMH = FAGMGGJEEDO.LDMAIEMDPMH;
		IANHGHHEEEP = FAGMGGJEEDO.IANHGHHEEEP;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
		EKIICIPLDOK = FAGMGGJEEDO.EKIICIPLDOK.Clone();
		EHNFPKOCEJF = FAGMGGJEEDO.EHNFPKOCEJF;
		CFPGMINJHLJ = FAGMGGJEEDO.CFPGMINJHLJ;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		AHIKOAKHLMM = FAGMGGJEEDO.AHIKOAKHLMM;
		KPJGKHJOJKB = FAGMGGJEEDO.KPJGKHJOJKB;
		MJCLADKKJIE = FAGMGGJEEDO.MJCLADKKJIE;
		HBMOMFIOGPC = FAGMGGJEEDO.HBMOMFIOGPC;
		EPGCEJDPOIN = FAGMGGJEEDO.EPGCEJDPOIN;
		LPCFGNHJLJP = FAGMGGJEEDO.LPCFGNHJLJP;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		OMBMENCPEAC = FAGMGGJEEDO.OMBMENCPEAC;
		LGDLNOLEMOB = FAGMGGJEEDO.LGDLNOLEMOB;
		DKJEODBHOFI = FAGMGGJEEDO.DKJEODBHOFI.Clone();
		DMMPCKJEIBM = FAGMGGJEEDO.DMMPCKJEIBM;
		GNHBKJJIKLM = FAGMGGJEEDO.GNHBKJJIKLM;
		KCLLJLLJJHD = FAGMGGJEEDO.KCLLJLLJJHD;
		KMJENMFPABO = FAGMGGJEEDO.KMJENMFPABO;
		FAFPBHOPBBF = FAGMGGJEEDO.FAFPBHOPBBF;
		MEBGGHICNEI = FAGMGGJEEDO.MEBGGHICNEI;
		GBANFAABBEP = FAGMGGJEEDO.GBANFAABBEP;
		NKBMOCHGIKP = FAGMGGJEEDO.NKBMOCHGIKP.Clone();
		KAPGPGMAAPL = FAGMGGJEEDO.KAPGPGMAAPL;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		MLPJBBLGCDF = FAGMGGJEEDO.MLPJBBLGCDF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMCMHEGNPGH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				IEPCHPLIGJL = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EINLJKCLLCC = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				CIACNDBLIAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 64u:
				BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				EKIICIPLDOK.AddEntriesFrom(ref NJLELAOLJLP, DMGLFBDHEKG);
				break;
			case 88u:
				OOGABEDNGJK = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				AMIMBJODCHH = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				NAPHBPCIIHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				JCGILBILHAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				LLNENBPPBDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				BBAODINDEPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				KIBKDGHGCCI = NJLELAOLJLP.ReadUInt64();
				break;
			case 152u:
				FJKPJMGFIOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 168u:
				JAFIEFCALKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				MMNKFDFKNGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 186u:
				DKJEODBHOFI.AddEntriesFrom(ref NJLELAOLJLP, KDDKKCBMLGH);
				break;
			case 192u:
				IEHCLLGJEOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				AFLDINDGDGD = NJLELAOLJLP.ReadBool();
				break;
			case 208u:
				OBCEBEABDII = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				HJIPGJONPLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				NBBFFJLIFIC = NJLELAOLJLP.ReadBool();
				break;
			case 232u:
				BIPBBEBJNMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				IIBEEHBKFDG = (OFHGFNJFNBP)NJLELAOLJLP.ReadEnum();
				break;
			case 248u:
			case 250u:
				NKBMOCHGIKP.AddEntriesFrom(ref NJLELAOLJLP, IPKCLLDEPKK);
				break;
			case 256u:
				MIABIJBFLBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 264u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 272u:
				HJOKACKLMNH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JMCMHEGNPGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
			{
				IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.EINLJKCLLCC != 0L)
			{
				EINLJKCLLCC = FAGMGGJEEDO.EINLJKCLLCC;
			}
			if (FAGMGGJEEDO.CIACNDBLIAD != 0)
			{
				CIACNDBLIAD = FAGMGGJEEDO.CIACNDBLIAD;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
			{
				BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
			}
			EKIICIPLDOK.Add(FAGMGGJEEDO.EKIICIPLDOK);
			if (FAGMGGJEEDO.OOGABEDNGJK)
			{
				OOGABEDNGJK = FAGMGGJEEDO.OOGABEDNGJK;
			}
			if (FAGMGGJEEDO.AMIMBJODCHH)
			{
				AMIMBJODCHH = FAGMGGJEEDO.AMIMBJODCHH;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.NAPHBPCIIHM != 0)
			{
				NAPHBPCIIHM = FAGMGGJEEDO.NAPHBPCIIHM;
			}
			if (FAGMGGJEEDO.JCGILBILHAN != 0)
			{
				JCGILBILHAN = FAGMGGJEEDO.JCGILBILHAN;
			}
			if (FAGMGGJEEDO.LLNENBPPBDG != 0)
			{
				LLNENBPPBDG = FAGMGGJEEDO.LLNENBPPBDG;
			}
			if (FAGMGGJEEDO.BBAODINDEPL != 0)
			{
				BBAODINDEPL = FAGMGGJEEDO.BBAODINDEPL;
			}
			if (FAGMGGJEEDO.KIBKDGHGCCI != 0L)
			{
				KIBKDGHGCCI = FAGMGGJEEDO.KIBKDGHGCCI;
			}
			if (FAGMGGJEEDO.FJKPJMGFIOP != 0)
			{
				FJKPJMGFIOP = FAGMGGJEEDO.FJKPJMGFIOP;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.JAFIEFCALKF != 0)
			{
				JAFIEFCALKF = FAGMGGJEEDO.JAFIEFCALKF;
			}
			if (FAGMGGJEEDO.MMNKFDFKNGM != 0)
			{
				MMNKFDFKNGM = FAGMGGJEEDO.MMNKFDFKNGM;
			}
			DKJEODBHOFI.Add(FAGMGGJEEDO.DKJEODBHOFI);
			if (FAGMGGJEEDO.IEHCLLGJEOP != 0)
			{
				IEHCLLGJEOP = FAGMGGJEEDO.IEHCLLGJEOP;
			}
			if (FAGMGGJEEDO.AFLDINDGDGD)
			{
				AFLDINDGDGD = FAGMGGJEEDO.AFLDINDGDGD;
			}
			if (FAGMGGJEEDO.OBCEBEABDII != 0)
			{
				OBCEBEABDII = FAGMGGJEEDO.OBCEBEABDII;
			}
			if (FAGMGGJEEDO.HJIPGJONPLG != 0)
			{
				HJIPGJONPLG = FAGMGGJEEDO.HJIPGJONPLG;
			}
			if (FAGMGGJEEDO.NBBFFJLIFIC)
			{
				NBBFFJLIFIC = FAGMGGJEEDO.NBBFFJLIFIC;
			}
			if (FAGMGGJEEDO.BIPBBEBJNMN != 0)
			{
				BIPBBEBJNMN = FAGMGGJEEDO.BIPBBEBJNMN;
			}
			if (FAGMGGJEEDO.IIBEEHBKFDG != OFHGFNJFNBP.None)
			{
				IIBEEHBKFDG = FAGMGGJEEDO.IIBEEHBKFDG;
			}
			NKBMOCHGIKP.Add(FAGMGGJEEDO.NKBMOCHGIKP);
			if (FAGMGGJEEDO.MIABIJBFLBE != 0)
			{
				MIABIJBFLBE = FAGMGGJEEDO.MIABIJBFLBE;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			if (FAGMGGJEEDO.HJOKACKLMNH != 0)
			{
				HJOKACKLMNH = FAGMGGJEEDO.HJOKACKLMNH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (EINLJKCLLCC != 0L)
		{
			num ^= EINLJKCLLCC.GetHashCode();
		}
		if (CIACNDBLIAD != 0)
		{
			num ^= CIACNDBLIAD.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BMEIDPOBFAE != 0)
		{
			num ^= BMEIDPOBFAE.GetHashCode();
		}
		num ^= PFHOELLBLBF.GetHashCode();
		if (OOGABEDNGJK)
		{
			num ^= OOGABEDNGJK.GetHashCode();
		}
		if (AMIMBJODCHH)
		{
			num ^= AMIMBJODCHH.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (NAPHBPCIIHM != 0)
		{
			num ^= NAPHBPCIIHM.GetHashCode();
		}
		if (JCGILBILHAN != 0)
		{
			num ^= JCGILBILHAN.GetHashCode();
		}
		if (LLNENBPPBDG != 0)
		{
			num ^= LLNENBPPBDG.GetHashCode();
		}
		if (BBAODINDEPL != 0)
		{
			num ^= BBAODINDEPL.GetHashCode();
		}
		if (KIBKDGHGCCI != 0L)
		{
			num ^= KIBKDGHGCCI.GetHashCode();
		}
		if (FJKPJMGFIOP != 0)
		{
			num ^= FJKPJMGFIOP.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (JAFIEFCALKF != 0)
		{
			num ^= JAFIEFCALKF.GetHashCode();
		}
		if (MMNKFDFKNGM != 0)
		{
			num ^= MMNKFDFKNGM.GetHashCode();
		}
		num ^= HGPKOOLGONH.GetHashCode();
		if (IEHCLLGJEOP != 0)
		{
			num ^= IEHCLLGJEOP.GetHashCode();
		}
		if (AFLDINDGDGD)
		{
			num ^= AFLDINDGDGD.GetHashCode();
		}
		if (OBCEBEABDII != 0)
		{
			num ^= OBCEBEABDII.GetHashCode();
		}
		if (HJIPGJONPLG != 0)
		{
			num ^= HJIPGJONPLG.GetHashCode();
		}
		if (NBBFFJLIFIC)
		{
			num ^= NBBFFJLIFIC.GetHashCode();
		}
		if (BIPBBEBJNMN != 0)
		{
			num ^= BIPBBEBJNMN.GetHashCode();
		}
		if (IIBEEHBKFDG != OFHGFNJFNBP.None)
		{
			num ^= IIBEEHBKFDG.GetHashCode();
		}
		num ^= NKBMOCHGIKP.GetHashCode();
		if (MIABIJBFLBE != 0)
		{
			num ^= MIABIJBFLBE.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (HJOKACKLMNH != 0)
		{
			num ^= HJOKACKLMNH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMCMHEGNPGH Clone()
	{
		return new JMCMHEGNPGH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEPCHPLIGJL);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (EINLJKCLLCC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(EINLJKCLLCC);
		}
		if (CIACNDBLIAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CIACNDBLIAD);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (BMEIDPOBFAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
		}
		EKIICIPLDOK.WriteTo(ref PIDKCNDGKEF, DMGLFBDHEKG);
		if (OOGABEDNGJK)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(OOGABEDNGJK);
		}
		if (AMIMBJODCHH)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(AMIMBJODCHH);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (NAPHBPCIIHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(NAPHBPCIIHM);
		}
		if (JCGILBILHAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(JCGILBILHAN);
		}
		if (LLNENBPPBDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(LLNENBPPBDG);
		}
		if (BBAODINDEPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(BBAODINDEPL);
		}
		if (KIBKDGHGCCI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt64(KIBKDGHGCCI);
		}
		if (FJKPJMGFIOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(FJKPJMGFIOP);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (JAFIEFCALKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(JAFIEFCALKF);
		}
		if (MMNKFDFKNGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(MMNKFDFKNGM);
		}
		DKJEODBHOFI.WriteTo(ref PIDKCNDGKEF, KDDKKCBMLGH);
		if (IEHCLLGJEOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(IEHCLLGJEOP);
		}
		if (AFLDINDGDGD)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteBool(AFLDINDGDGD);
		}
		if (OBCEBEABDII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(OBCEBEABDII);
		}
		if (HJIPGJONPLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(HJIPGJONPLG);
		}
		if (NBBFFJLIFIC)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteBool(NBBFFJLIFIC);
		}
		if (BIPBBEBJNMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(BIPBBEBJNMN);
		}
		if (IIBEEHBKFDG != OFHGFNJFNBP.None)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteEnum((int)IIBEEHBKFDG);
		}
		NKBMOCHGIKP.WriteTo(ref PIDKCNDGKEF, IPKCLLDEPKK);
		if (MIABIJBFLBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(MIABIJBFLBE);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (HJOKACKLMNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(HJOKACKLMNH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMCMHEGNPGH()
	{
	}
}
