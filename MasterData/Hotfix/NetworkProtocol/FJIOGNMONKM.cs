using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FJIOGNMONKM : IMessage<FJIOGNMONKM>, IMessage, IEquatable<FJIOGNMONKM>, IDeepCloneable<FJIOGNMONKM>, IBufferMessage
{
	private static readonly MessageParser<FJIOGNMONKM> MMNJJHHIGGP = new MessageParser<FJIOGNMONKM>(() => new FJIOGNMONKM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PONOKGEPKOG = 1;

	private int ANKENFMPIKA;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int INPKBPDBKHO = 3;

	private bool LNHDJEIKPIP;

	public const int PGGOHJNLHEM = 4;

	private uint PNKKABJNFDI;

	public const int NMIMFEAFLCG = 5;

	private uint MOMIJHDELGA;

	public const int HIKGJEGBAEC = 6;

	private uint BFIDFKKKODG;

	public const int LMHKCINGMDI = 7;

	private uint EIHEOOOPAKH;

	public const int MGEEHBNACBC = 8;

	private uint ONHAJFDDIKK;

	public const int KNAAPMHBHDA = 9;

	private static readonly MapField<uint, uint>.Codec BMBFALFKEJC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> LDBCLKEICOM = new MapField<uint, uint>();

	public const int LEALHEBEGLO = 10;

	private bool NODJJJDHBDM;

	public const int HEEMJEIMHPI = 11;

	private bool FOCPPMENMDA;

	public const int OFMOOMLNHEB = 12;

	private bool AFCDHILNEBM;

	public const int HKLGPGBBGEP = 13;

	private uint MJPGMLOANAB;

	public const int NOMLOFEHAPB = 14;

	private uint FHNHJIAGHHC;

	public const int DIGDCEEACDF = 15;

	private ulong DGHLBIPJKKG;

	public const int PHEAKBMKAII = 16;

	private uint HNNNJHBEOPO;

	public const int KGAPDNNELLH = 17;

	private static readonly FieldCodec<uint> CMGJFIIGPDG = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> OGAHMFHPCEC = new RepeatedField<uint>();

	public const int NFFKLFNKNMN = 18;

	private static readonly FieldCodec<ulong> MLEKPBCBKKD = FieldCodec.ForUInt64(146u);

	private readonly RepeatedField<ulong> CFKNGNGLEOK = new RepeatedField<ulong>();

	public const int HGBKODHDNBH = 19;

	private static readonly FieldCodec<uint> NBAGAEFACGF = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> PLCFOFNDBIE = new RepeatedField<uint>();

	public const int CJDPNNHMBBM = 20;

	private uint IPCKJCCGCBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FJIOGNMONKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(54);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KKKCENBMFKI
	{
		get
		{
			return ANKENFMPIKA;
		}
		set
		{
			ANKENFMPIKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LMKHGDBNAJN
	{
		get
		{
			return LNHDJEIKPIP;
		}
		set
		{
			LNHDJEIKPIP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GFPNAAKGPPP
	{
		get
		{
			return PNKKABJNFDI;
		}
		set
		{
			PNKKABJNFDI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DBNOLCKIBFB
	{
		get
		{
			return MOMIJHDELGA;
		}
		set
		{
			MOMIJHDELGA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HBMKEGIHHNH
	{
		get
		{
			return BFIDFKKKODG;
		}
		set
		{
			BFIDFKKKODG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMGBOOKMEHN
	{
		get
		{
			return EIHEOOOPAKH;
		}
		set
		{
			EIHEOOOPAKH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIBHCOCOIEH
	{
		get
		{
			return ONHAJFDDIKK;
		}
		set
		{
			ONHAJFDDIKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GOKKPHDNOII => LDBCLKEICOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DKHIELGCFAC
	{
		get
		{
			return NODJJJDHBDM;
		}
		set
		{
			NODJJJDHBDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NKLCGMBBAJL
	{
		get
		{
			return FOCPPMENMDA;
		}
		set
		{
			FOCPPMENMDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OJGKLKGBOCC
	{
		get
		{
			return AFCDHILNEBM;
		}
		set
		{
			AFCDHILNEBM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CDKIMPJAELO
	{
		get
		{
			return MJPGMLOANAB;
		}
		set
		{
			MJPGMLOANAB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong PPPBHNNFAHA
	{
		get
		{
			return DGHLBIPJKKG;
		}
		set
		{
			DGHLBIPJKKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AJBKNKILCPL
	{
		get
		{
			return HNNNJHBEOPO;
		}
		set
		{
			HNNNJHBEOPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GKPFKAGLMBB => OGAHMFHPCEC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> LMCEFIBOBLK => CFKNGNGLEOK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NDKOMPHAFBJ => PLCFOFNDBIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IMMGCMOLODJ
	{
		get
		{
			return IPCKJCCGCBN;
		}
		set
		{
			IPCKJCCGCBN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJIOGNMONKM Clone()
	{
		return new FJIOGNMONKM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(KKKCENBMFKI);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (LMKHGDBNAJN)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(LMKHGDBNAJN);
		}
		if (GFPNAAKGPPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GFPNAAKGPPP);
		}
		if (DBNOLCKIBFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DBNOLCKIBFB);
		}
		if (HBMKEGIHHNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HBMKEGIHHNH);
		}
		if (PMGBOOKMEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PMGBOOKMEHN);
		}
		if (JIBHCOCOIEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JIBHCOCOIEH);
		}
		LDBCLKEICOM.WriteTo(ref PIDKCNDGKEF, BMBFALFKEJC);
		if (DKHIELGCFAC)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(DKHIELGCFAC);
		}
		if (NKLCGMBBAJL)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(NKLCGMBBAJL);
		}
		if (OJGKLKGBOCC)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(OJGKLKGBOCC);
		}
		if (CDKIMPJAELO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
		}
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (PPPBHNNFAHA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt64(PPPBHNNFAHA);
		}
		if (AJBKNKILCPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(AJBKNKILCPL);
		}
		OGAHMFHPCEC.WriteTo(ref PIDKCNDGKEF, CMGJFIIGPDG);
		CFKNGNGLEOK.WriteTo(ref PIDKCNDGKEF, MLEKPBCBKKD);
		PLCFOFNDBIE.WriteTo(ref PIDKCNDGKEF, NBAGAEFACGF);
		if (IMMGCMOLODJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(IMMGCMOLODJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FJIOGNMONKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KKKCENBMFKI != 0)
			{
				KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.LMKHGDBNAJN)
			{
				LMKHGDBNAJN = FAGMGGJEEDO.LMKHGDBNAJN;
			}
			if (FAGMGGJEEDO.GFPNAAKGPPP != 0)
			{
				GFPNAAKGPPP = FAGMGGJEEDO.GFPNAAKGPPP;
			}
			if (FAGMGGJEEDO.DBNOLCKIBFB != 0)
			{
				DBNOLCKIBFB = FAGMGGJEEDO.DBNOLCKIBFB;
			}
			if (FAGMGGJEEDO.HBMKEGIHHNH != 0)
			{
				HBMKEGIHHNH = FAGMGGJEEDO.HBMKEGIHHNH;
			}
			if (FAGMGGJEEDO.PMGBOOKMEHN != 0)
			{
				PMGBOOKMEHN = FAGMGGJEEDO.PMGBOOKMEHN;
			}
			if (FAGMGGJEEDO.JIBHCOCOIEH != 0)
			{
				JIBHCOCOIEH = FAGMGGJEEDO.JIBHCOCOIEH;
			}
			LDBCLKEICOM.Add(FAGMGGJEEDO.LDBCLKEICOM);
			if (FAGMGGJEEDO.DKHIELGCFAC)
			{
				DKHIELGCFAC = FAGMGGJEEDO.DKHIELGCFAC;
			}
			if (FAGMGGJEEDO.NKLCGMBBAJL)
			{
				NKLCGMBBAJL = FAGMGGJEEDO.NKLCGMBBAJL;
			}
			if (FAGMGGJEEDO.OJGKLKGBOCC)
			{
				OJGKLKGBOCC = FAGMGGJEEDO.OJGKLKGBOCC;
			}
			if (FAGMGGJEEDO.CDKIMPJAELO != 0)
			{
				CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
			}
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.PPPBHNNFAHA != 0L)
			{
				PPPBHNNFAHA = FAGMGGJEEDO.PPPBHNNFAHA;
			}
			if (FAGMGGJEEDO.AJBKNKILCPL != 0)
			{
				AJBKNKILCPL = FAGMGGJEEDO.AJBKNKILCPL;
			}
			OGAHMFHPCEC.Add(FAGMGGJEEDO.OGAHMFHPCEC);
			CFKNGNGLEOK.Add(FAGMGGJEEDO.CFKNGNGLEOK);
			PLCFOFNDBIE.Add(FAGMGGJEEDO.PLCFOFNDBIE);
			if (FAGMGGJEEDO.IMMGCMOLODJ != 0)
			{
				IMMGCMOLODJ = FAGMGGJEEDO.IMMGCMOLODJ;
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
				KKKCENBMFKI = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LMKHGDBNAJN = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				GFPNAAKGPPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DBNOLCKIBFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HBMKEGIHHNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PMGBOOKMEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JIBHCOCOIEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				LDBCLKEICOM.AddEntriesFrom(ref NJLELAOLJLP, BMBFALFKEJC);
				break;
			case 80u:
				DKHIELGCFAC = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				NKLCGMBBAJL = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				OJGKLKGBOCC = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				PPPBHNNFAHA = NJLELAOLJLP.ReadUInt64();
				break;
			case 128u:
				AJBKNKILCPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
			case 138u:
				OGAHMFHPCEC.AddEntriesFrom(ref NJLELAOLJLP, CMGJFIIGPDG);
				break;
			case 144u:
			case 146u:
				CFKNGNGLEOK.AddEntriesFrom(ref NJLELAOLJLP, MLEKPBCBKKD);
				break;
			case 152u:
			case 154u:
				PLCFOFNDBIE.AddEntriesFrom(ref NJLELAOLJLP, NBAGAEFACGF);
				break;
			case 160u:
				IMMGCMOLODJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJIOGNMONKM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJIOGNMONKM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJIOGNMONKM(FJIOGNMONKM FAGMGGJEEDO)
		: this()
	{
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LNHDJEIKPIP = FAGMGGJEEDO.LNHDJEIKPIP;
		PNKKABJNFDI = FAGMGGJEEDO.PNKKABJNFDI;
		MOMIJHDELGA = FAGMGGJEEDO.MOMIJHDELGA;
		BFIDFKKKODG = FAGMGGJEEDO.BFIDFKKKODG;
		EIHEOOOPAKH = FAGMGGJEEDO.EIHEOOOPAKH;
		ONHAJFDDIKK = FAGMGGJEEDO.ONHAJFDDIKK;
		LDBCLKEICOM = FAGMGGJEEDO.LDBCLKEICOM.Clone();
		NODJJJDHBDM = FAGMGGJEEDO.NODJJJDHBDM;
		FOCPPMENMDA = FAGMGGJEEDO.FOCPPMENMDA;
		AFCDHILNEBM = FAGMGGJEEDO.AFCDHILNEBM;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		DGHLBIPJKKG = FAGMGGJEEDO.DGHLBIPJKKG;
		HNNNJHBEOPO = FAGMGGJEEDO.HNNNJHBEOPO;
		OGAHMFHPCEC = FAGMGGJEEDO.OGAHMFHPCEC.Clone();
		CFKNGNGLEOK = FAGMGGJEEDO.CFKNGNGLEOK.Clone();
		PLCFOFNDBIE = FAGMGGJEEDO.PLCFOFNDBIE.Clone();
		IPCKJCCGCBN = FAGMGGJEEDO.IPCKJCCGCBN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKKCENBMFKI);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (LMKHGDBNAJN)
		{
			num += 2;
		}
		if (GFPNAAKGPPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFPNAAKGPPP);
		}
		if (DBNOLCKIBFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBNOLCKIBFB);
		}
		if (HBMKEGIHHNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBMKEGIHHNH);
		}
		if (PMGBOOKMEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMGBOOKMEHN);
		}
		if (JIBHCOCOIEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIBHCOCOIEH);
		}
		num += LDBCLKEICOM.CalculateSize(BMBFALFKEJC);
		if (DKHIELGCFAC)
		{
			num += 2;
		}
		if (NKLCGMBBAJL)
		{
			num += 2;
		}
		if (OJGKLKGBOCC)
		{
			num += 2;
		}
		if (CDKIMPJAELO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (PPPBHNNFAHA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PPPBHNNFAHA);
		}
		if (AJBKNKILCPL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AJBKNKILCPL);
		}
		num += OGAHMFHPCEC.CalculateSize(CMGJFIIGPDG);
		num += CFKNGNGLEOK.CalculateSize(MLEKPBCBKKD);
		num += PLCFOFNDBIE.CalculateSize(NBAGAEFACGF);
		if (IMMGCMOLODJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IMMGCMOLODJ);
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
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (LMKHGDBNAJN)
		{
			num ^= LMKHGDBNAJN.GetHashCode();
		}
		if (GFPNAAKGPPP != 0)
		{
			num ^= GFPNAAKGPPP.GetHashCode();
		}
		if (DBNOLCKIBFB != 0)
		{
			num ^= DBNOLCKIBFB.GetHashCode();
		}
		if (HBMKEGIHHNH != 0)
		{
			num ^= HBMKEGIHHNH.GetHashCode();
		}
		if (PMGBOOKMEHN != 0)
		{
			num ^= PMGBOOKMEHN.GetHashCode();
		}
		if (JIBHCOCOIEH != 0)
		{
			num ^= JIBHCOCOIEH.GetHashCode();
		}
		num ^= GOKKPHDNOII.GetHashCode();
		if (DKHIELGCFAC)
		{
			num ^= DKHIELGCFAC.GetHashCode();
		}
		if (NKLCGMBBAJL)
		{
			num ^= NKLCGMBBAJL.GetHashCode();
		}
		if (OJGKLKGBOCC)
		{
			num ^= OJGKLKGBOCC.GetHashCode();
		}
		if (CDKIMPJAELO != 0)
		{
			num ^= CDKIMPJAELO.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (PPPBHNNFAHA != 0L)
		{
			num ^= PPPBHNNFAHA.GetHashCode();
		}
		if (AJBKNKILCPL != 0)
		{
			num ^= AJBKNKILCPL.GetHashCode();
		}
		num ^= OGAHMFHPCEC.GetHashCode();
		num ^= CFKNGNGLEOK.GetHashCode();
		num ^= PLCFOFNDBIE.GetHashCode();
		if (IMMGCMOLODJ != 0)
		{
			num ^= IMMGCMOLODJ.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FJIOGNMONKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (LMKHGDBNAJN != FAGMGGJEEDO.LMKHGDBNAJN)
		{
			return false;
		}
		if (GFPNAAKGPPP != FAGMGGJEEDO.GFPNAAKGPPP)
		{
			return false;
		}
		if (DBNOLCKIBFB != FAGMGGJEEDO.DBNOLCKIBFB)
		{
			return false;
		}
		if (HBMKEGIHHNH != FAGMGGJEEDO.HBMKEGIHHNH)
		{
			return false;
		}
		if (PMGBOOKMEHN != FAGMGGJEEDO.PMGBOOKMEHN)
		{
			return false;
		}
		if (JIBHCOCOIEH != FAGMGGJEEDO.JIBHCOCOIEH)
		{
			return false;
		}
		if (!GOKKPHDNOII.Equals(FAGMGGJEEDO.GOKKPHDNOII))
		{
			return false;
		}
		if (DKHIELGCFAC != FAGMGGJEEDO.DKHIELGCFAC)
		{
			return false;
		}
		if (NKLCGMBBAJL != FAGMGGJEEDO.NKLCGMBBAJL)
		{
			return false;
		}
		if (OJGKLKGBOCC != FAGMGGJEEDO.OJGKLKGBOCC)
		{
			return false;
		}
		if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (PPPBHNNFAHA != FAGMGGJEEDO.PPPBHNNFAHA)
		{
			return false;
		}
		if (AJBKNKILCPL != FAGMGGJEEDO.AJBKNKILCPL)
		{
			return false;
		}
		if (!OGAHMFHPCEC.Equals(FAGMGGJEEDO.OGAHMFHPCEC))
		{
			return false;
		}
		if (!CFKNGNGLEOK.Equals(FAGMGGJEEDO.CFKNGNGLEOK))
		{
			return false;
		}
		if (!PLCFOFNDBIE.Equals(FAGMGGJEEDO.PLCFOFNDBIE))
		{
			return false;
		}
		if (IMMGCMOLODJ != FAGMGGJEEDO.IMMGCMOLODJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
