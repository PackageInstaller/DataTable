using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NLABCEOLKAI : IMessage<NLABCEOLKAI>, IMessage, IEquatable<NLABCEOLKAI>, IDeepCloneable<NLABCEOLKAI>, IBufferMessage
{
	private static readonly MessageParser<NLABCEOLKAI> MMNJJHHIGGP = new MessageParser<NLABCEOLKAI>(() => new NLABCEOLKAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int LHJBCCHLLHB = 3;

	private EDJOPMBLFLJ OABFILPBLDD;

	public const int MGFAEHFNJAE = 4;

	private uint FOJNPLLDKEH;

	public const int MEHMNJDGBPH = 5;

	private EHLNLGMDLCK CFJLNFPLJOE;

	public const int PMAAPNJJNGE = 7;

	private long OBDNOOOCDFE;

	public const int MPCMGFCKEEC = 8;

	private OIIGHEGBGJL EPCFPOBKKJP;

	public const int ADACFKHKIGN = 9;

	private static readonly FieldCodec<KCMIDGCNKOC> BGHBMKJJJCI = FieldCodec.ForMessage(74u, KCMIDGCNKOC.IDHIIDONIOL);

	private readonly RepeatedField<KCMIDGCNKOC> KMLCOLPPILI = new RepeatedField<KCMIDGCNKOC>();

	public const int PBFJGKPCFKL = 10;

	private uint FHAAJDBKMDJ;

	public const int KHAFFFDIKLE = 11;

	private HNLMDCFIFOG CENGHAKPGIK;

	public const int FMBDLMBALDK = 12;

	private ulong HFCAHOOKAMN;

	public const int PFIELAEEENK = 14;

	private ulong EFOHDOMPCKD;

	public const int CPJPPJNLALK = 15;

	private GEJGFKBMELI IIAOFEEEBNL;

	public const int PFODGMBBIPK = 16;

	private static readonly FieldCodec<uint> BCJNBDGJCKA = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> POJMGBPNDJG = new RepeatedField<uint>();

	public const int NGGDCFGJEBD = 17;

	private static readonly FieldCodec<uint> LODKJCBPMBO = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> LFGLLIGKECP = new RepeatedField<uint>();

	public const int BFOKDFBCJMP = 18;

	private EGLKFCPGDID OMNCJIFJPPL;

	public const int PAHNPJIDLOH = 19;

	private static readonly MapField<uint, uint>.Codec FMCANBHGCCK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 154u);

	private readonly MapField<uint, uint> AJJBALCPHGP = new MapField<uint, uint>();

	public const int CMPCAOICNMI = 20;

	private uint OKKDPAFGIMK;

	public const int LGNNCMDMNOJ = 21;

	private static readonly FieldCodec<uint> DAMMPOBILNA = FieldCodec.ForUInt32(170u);

	private readonly RepeatedField<uint> PIIDICCOOMI = new RepeatedField<uint>();

	public const int DCILLIIICGL = 22;

	private uint KNADIEOHLLP;

	public const int PHCONNFGAHF = 23;

	private static readonly MapField<uint, GHLGNOAFGLO>.Codec MNIFNMBCPAG = new MapField<uint, GHLGNOAFGLO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GHLGNOAFGLO.IDHIIDONIOL), 186u);

	private readonly MapField<uint, GHLGNOAFGLO> EDNIAMHOEGP = new MapField<uint, GHLGNOAFGLO>();

	public const int FHGABALJMPL = 24;

	private NANFLBACGLE IGHNCBPBPBG;

	public const int CNBBELJEHDO = 25;

	private long ECPGBLLACFN;

	public const int KFFMBDJNKKP = 26;

	private uint EACCAJKCJAG;

	public const int EDNADEEHONA = 27;

	private NMIHBHGFCGC PHODDHLMCPG;

	public const int CCOCJHECLBP = 28;

	private DAPOMGMJBBA NKPMPAEEHAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NLABCEOLKAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public EDJOPMBLFLJ BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PGAAODMFJEL
	{
		get
		{
			return FOJNPLLDKEH;
		}
		set
		{
			FOJNPLLDKEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHLNLGMDLCK FFBMNJKKICC
	{
		get
		{
			return CFJLNFPLJOE;
		}
		set
		{
			CFJLNFPLJOE = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIIGHEGBGJL HLGICBKMINE
	{
		get
		{
			return EPCFPOBKKJP;
		}
		set
		{
			EPCFPOBKKJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KCMIDGCNKOC> BJDAOKGEDCI => KMLCOLPPILI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFLPJDNIDME
	{
		get
		{
			return FHAAJDBKMDJ;
		}
		set
		{
			FHAAJDBKMDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNLMDCFIFOG CEFEFBPFNEF
	{
		get
		{
			return CENGHAKPGIK;
		}
		set
		{
			CENGHAKPGIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IJAIHKAPAJL
	{
		get
		{
			return HFCAHOOKAMN;
		}
		set
		{
			HFCAHOOKAMN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EBBGCGEHBAO
	{
		get
		{
			return EFOHDOMPCKD;
		}
		set
		{
			EFOHDOMPCKD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEJGFKBMELI FCECPNCENIM
	{
		get
		{
			return IIAOFEEEBNL;
		}
		set
		{
			IIAOFEEEBNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JBKAOFCGCNC => POJMGBPNDJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DCPIBFHOHJJ => LFGLLIGKECP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGLKFCPGDID GBIBBINAMME
	{
		get
		{
			return OMNCJIFJPPL;
		}
		set
		{
			OMNCJIFJPPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> JCPGAHAFIKP => AJJBALCPHGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AFHGNBBFJIB
	{
		get
		{
			return OKKDPAFGIMK;
		}
		set
		{
			OKKDPAFGIMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FGJEIPOIONN => PIIDICCOOMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ELIBGDIIPDP
	{
		get
		{
			return KNADIEOHLLP;
		}
		set
		{
			KNADIEOHLLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GHLGNOAFGLO> JPCAKPMBIJH => EDNIAMHOEGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NANFLBACGLE IELKOMJDCBL
	{
		get
		{
			return IGHNCBPBPBG;
		}
		set
		{
			IGHNCBPBPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OHPOFAAIFAM
	{
		get
		{
			return ECPGBLLACFN;
		}
		set
		{
			ECPGBLLACFN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIHBHGFCGC FGGOILCENPK
	{
		get
		{
			return PHODDHLMCPG;
		}
		set
		{
			PHODDHLMCPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAPOMGMJBBA CHFCNCABMBO
	{
		get
		{
			return NKPMPAEEHAO;
		}
		set
		{
			NKPMPAEEHAO = value;
		}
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
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (BFNMHCFDELN != EDJOPMBLFLJ.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (PGAAODMFJEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PGAAODMFJEL);
		}
		if (CFJLNFPLJOE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FFBMNJKKICC);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(JOGLHHDALBE);
		}
		if (EPCFPOBKKJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HLGICBKMINE);
		}
		KMLCOLPPILI.WriteTo(ref PIDKCNDGKEF, BGHBMKJJJCI);
		if (PFLPJDNIDME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PFLPJDNIDME);
		}
		if (CENGHAKPGIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(CEFEFBPFNEF);
		}
		if (IJAIHKAPAJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt64(IJAIHKAPAJL);
		}
		if (EBBGCGEHBAO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt64(EBBGCGEHBAO);
		}
		if (IIAOFEEEBNL != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(FCECPNCENIM);
		}
		POJMGBPNDJG.WriteTo(ref PIDKCNDGKEF, BCJNBDGJCKA);
		LFGLLIGKECP.WriteTo(ref PIDKCNDGKEF, LODKJCBPMBO);
		if (OMNCJIFJPPL != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(GBIBBINAMME);
		}
		AJJBALCPHGP.WriteTo(ref PIDKCNDGKEF, FMCANBHGCCK);
		if (AFHGNBBFJIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(AFHGNBBFJIB);
		}
		PIIDICCOOMI.WriteTo(ref PIDKCNDGKEF, DAMMPOBILNA);
		if (ELIBGDIIPDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(ELIBGDIIPDP);
		}
		EDNIAMHOEGP.WriteTo(ref PIDKCNDGKEF, MNIFNMBCPAG);
		if (IGHNCBPBPBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(IELKOMJDCBL);
		}
		if (OHPOFAAIFAM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteInt64(OHPOFAAIFAM);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (PHODDHLMCPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(FGGOILCENPK);
		}
		if (NKPMPAEEHAO != null)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteMessage(CHFCNCABMBO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NLABCEOLKAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != EDJOPMBLFLJ.Normal)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.PGAAODMFJEL != 0)
		{
			PGAAODMFJEL = FAGMGGJEEDO.PGAAODMFJEL;
		}
		if (FAGMGGJEEDO.CFJLNFPLJOE != null)
		{
			if (CFJLNFPLJOE == null)
			{
				FFBMNJKKICC = new EHLNLGMDLCK();
			}
			FFBMNJKKICC.MergeFrom(FAGMGGJEEDO.FFBMNJKKICC);
		}
		if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
		{
			JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
		}
		if (FAGMGGJEEDO.EPCFPOBKKJP != null)
		{
			if (EPCFPOBKKJP == null)
			{
				HLGICBKMINE = new OIIGHEGBGJL();
			}
			HLGICBKMINE.MergeFrom(FAGMGGJEEDO.HLGICBKMINE);
		}
		KMLCOLPPILI.Add(FAGMGGJEEDO.KMLCOLPPILI);
		if (FAGMGGJEEDO.PFLPJDNIDME != 0)
		{
			PFLPJDNIDME = FAGMGGJEEDO.PFLPJDNIDME;
		}
		if (FAGMGGJEEDO.CENGHAKPGIK != null)
		{
			if (CENGHAKPGIK == null)
			{
				CEFEFBPFNEF = new HNLMDCFIFOG();
			}
			CEFEFBPFNEF.MergeFrom(FAGMGGJEEDO.CEFEFBPFNEF);
		}
		if (FAGMGGJEEDO.IJAIHKAPAJL != 0L)
		{
			IJAIHKAPAJL = FAGMGGJEEDO.IJAIHKAPAJL;
		}
		if (FAGMGGJEEDO.EBBGCGEHBAO != 0L)
		{
			EBBGCGEHBAO = FAGMGGJEEDO.EBBGCGEHBAO;
		}
		if (FAGMGGJEEDO.IIAOFEEEBNL != null)
		{
			if (IIAOFEEEBNL == null)
			{
				FCECPNCENIM = new GEJGFKBMELI();
			}
			FCECPNCENIM.MergeFrom(FAGMGGJEEDO.FCECPNCENIM);
		}
		POJMGBPNDJG.Add(FAGMGGJEEDO.POJMGBPNDJG);
		LFGLLIGKECP.Add(FAGMGGJEEDO.LFGLLIGKECP);
		if (FAGMGGJEEDO.OMNCJIFJPPL != null)
		{
			if (OMNCJIFJPPL == null)
			{
				GBIBBINAMME = new EGLKFCPGDID();
			}
			GBIBBINAMME.MergeFrom(FAGMGGJEEDO.GBIBBINAMME);
		}
		AJJBALCPHGP.Add(FAGMGGJEEDO.AJJBALCPHGP);
		if (FAGMGGJEEDO.AFHGNBBFJIB != 0)
		{
			AFHGNBBFJIB = FAGMGGJEEDO.AFHGNBBFJIB;
		}
		PIIDICCOOMI.Add(FAGMGGJEEDO.PIIDICCOOMI);
		if (FAGMGGJEEDO.ELIBGDIIPDP != 0)
		{
			ELIBGDIIPDP = FAGMGGJEEDO.ELIBGDIIPDP;
		}
		EDNIAMHOEGP.Add(FAGMGGJEEDO.EDNIAMHOEGP);
		if (FAGMGGJEEDO.IGHNCBPBPBG != null)
		{
			if (IGHNCBPBPBG == null)
			{
				IELKOMJDCBL = new NANFLBACGLE();
			}
			IELKOMJDCBL.MergeFrom(FAGMGGJEEDO.IELKOMJDCBL);
		}
		if (FAGMGGJEEDO.OHPOFAAIFAM != 0L)
		{
			OHPOFAAIFAM = FAGMGGJEEDO.OHPOFAAIFAM;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.PHODDHLMCPG != null)
		{
			if (PHODDHLMCPG == null)
			{
				FGGOILCENPK = new NMIHBHGFCGC();
			}
			FGGOILCENPK.MergeFrom(FAGMGGJEEDO.FGGOILCENPK);
		}
		if (FAGMGGJEEDO.NKPMPAEEHAO != null)
		{
			if (NKPMPAEEHAO == null)
			{
				CHFCNCABMBO = new DAPOMGMJBBA();
			}
			CHFCNCABMBO.MergeFrom(FAGMGGJEEDO.CHFCNCABMBO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (BFNMHCFDELN != EDJOPMBLFLJ.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (PGAAODMFJEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGAAODMFJEL);
		}
		if (CFJLNFPLJOE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFBMNJKKICC);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JOGLHHDALBE);
		}
		if (EPCFPOBKKJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLGICBKMINE);
		}
		num += KMLCOLPPILI.CalculateSize(BGHBMKJJJCI);
		if (PFLPJDNIDME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFLPJDNIDME);
		}
		if (CENGHAKPGIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CEFEFBPFNEF);
		}
		if (IJAIHKAPAJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IJAIHKAPAJL);
		}
		if (EBBGCGEHBAO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EBBGCGEHBAO);
		}
		if (IIAOFEEEBNL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCECPNCENIM);
		}
		num += POJMGBPNDJG.CalculateSize(BCJNBDGJCKA);
		num += LFGLLIGKECP.CalculateSize(LODKJCBPMBO);
		if (OMNCJIFJPPL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GBIBBINAMME);
		}
		num += AJJBALCPHGP.CalculateSize(FMCANBHGCCK);
		if (AFHGNBBFJIB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AFHGNBBFJIB);
		}
		num += PIIDICCOOMI.CalculateSize(DAMMPOBILNA);
		if (ELIBGDIIPDP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ELIBGDIIPDP);
		}
		num += EDNIAMHOEGP.CalculateSize(MNIFNMBCPAG);
		if (IGHNCBPBPBG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IELKOMJDCBL);
		}
		if (OHPOFAAIFAM != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(OHPOFAAIFAM);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (PHODDHLMCPG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FGGOILCENPK);
		}
		if (NKPMPAEEHAO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CHFCNCABMBO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NLABCEOLKAI FAGMGGJEEDO)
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
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (PGAAODMFJEL != FAGMGGJEEDO.PGAAODMFJEL)
		{
			return false;
		}
		if (!object.Equals(FFBMNJKKICC, FAGMGGJEEDO.FFBMNJKKICC))
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (!object.Equals(HLGICBKMINE, FAGMGGJEEDO.HLGICBKMINE))
		{
			return false;
		}
		if (!KMLCOLPPILI.Equals(FAGMGGJEEDO.KMLCOLPPILI))
		{
			return false;
		}
		if (PFLPJDNIDME != FAGMGGJEEDO.PFLPJDNIDME)
		{
			return false;
		}
		if (!object.Equals(CEFEFBPFNEF, FAGMGGJEEDO.CEFEFBPFNEF))
		{
			return false;
		}
		if (IJAIHKAPAJL != FAGMGGJEEDO.IJAIHKAPAJL)
		{
			return false;
		}
		if (EBBGCGEHBAO != FAGMGGJEEDO.EBBGCGEHBAO)
		{
			return false;
		}
		if (!object.Equals(FCECPNCENIM, FAGMGGJEEDO.FCECPNCENIM))
		{
			return false;
		}
		if (!POJMGBPNDJG.Equals(FAGMGGJEEDO.POJMGBPNDJG))
		{
			return false;
		}
		if (!LFGLLIGKECP.Equals(FAGMGGJEEDO.LFGLLIGKECP))
		{
			return false;
		}
		if (!object.Equals(GBIBBINAMME, FAGMGGJEEDO.GBIBBINAMME))
		{
			return false;
		}
		if (!JCPGAHAFIKP.Equals(FAGMGGJEEDO.JCPGAHAFIKP))
		{
			return false;
		}
		if (AFHGNBBFJIB != FAGMGGJEEDO.AFHGNBBFJIB)
		{
			return false;
		}
		if (!PIIDICCOOMI.Equals(FAGMGGJEEDO.PIIDICCOOMI))
		{
			return false;
		}
		if (ELIBGDIIPDP != FAGMGGJEEDO.ELIBGDIIPDP)
		{
			return false;
		}
		if (!JPCAKPMBIJH.Equals(FAGMGGJEEDO.JPCAKPMBIJH))
		{
			return false;
		}
		if (!object.Equals(IELKOMJDCBL, FAGMGGJEEDO.IELKOMJDCBL))
		{
			return false;
		}
		if (OHPOFAAIFAM != FAGMGGJEEDO.OHPOFAAIFAM)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!object.Equals(FGGOILCENPK, FAGMGGJEEDO.FGGOILCENPK))
		{
			return false;
		}
		if (!object.Equals(CHFCNCABMBO, FAGMGGJEEDO.CHFCNCABMBO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLABCEOLKAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BFNMHCFDELN != EDJOPMBLFLJ.Normal)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (PGAAODMFJEL != 0)
		{
			num ^= PGAAODMFJEL.GetHashCode();
		}
		if (CFJLNFPLJOE != null)
		{
			num ^= FFBMNJKKICC.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (EPCFPOBKKJP != null)
		{
			num ^= HLGICBKMINE.GetHashCode();
		}
		num ^= KMLCOLPPILI.GetHashCode();
		if (PFLPJDNIDME != 0)
		{
			num ^= PFLPJDNIDME.GetHashCode();
		}
		if (CENGHAKPGIK != null)
		{
			num ^= CEFEFBPFNEF.GetHashCode();
		}
		if (IJAIHKAPAJL != 0L)
		{
			num ^= IJAIHKAPAJL.GetHashCode();
		}
		if (EBBGCGEHBAO != 0L)
		{
			num ^= EBBGCGEHBAO.GetHashCode();
		}
		if (IIAOFEEEBNL != null)
		{
			num ^= FCECPNCENIM.GetHashCode();
		}
		num ^= POJMGBPNDJG.GetHashCode();
		num ^= LFGLLIGKECP.GetHashCode();
		if (OMNCJIFJPPL != null)
		{
			num ^= GBIBBINAMME.GetHashCode();
		}
		num ^= JCPGAHAFIKP.GetHashCode();
		if (AFHGNBBFJIB != 0)
		{
			num ^= AFHGNBBFJIB.GetHashCode();
		}
		num ^= PIIDICCOOMI.GetHashCode();
		if (ELIBGDIIPDP != 0)
		{
			num ^= ELIBGDIIPDP.GetHashCode();
		}
		num ^= JPCAKPMBIJH.GetHashCode();
		if (IGHNCBPBPBG != null)
		{
			num ^= IELKOMJDCBL.GetHashCode();
		}
		if (OHPOFAAIFAM != 0L)
		{
			num ^= OHPOFAAIFAM.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (PHODDHLMCPG != null)
		{
			num ^= FGGOILCENPK.GetHashCode();
		}
		if (NKPMPAEEHAO != null)
		{
			num ^= CHFCNCABMBO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLABCEOLKAI Clone()
	{
		return new NLABCEOLKAI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLABCEOLKAI()
	{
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				BFNMHCFDELN = (EDJOPMBLFLJ)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				PGAAODMFJEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (CFJLNFPLJOE == null)
				{
					FFBMNJKKICC = new EHLNLGMDLCK();
				}
				NJLELAOLJLP.ReadMessage(FFBMNJKKICC);
				break;
			case 56u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			case 66u:
				if (EPCFPOBKKJP == null)
				{
					HLGICBKMINE = new OIIGHEGBGJL();
				}
				NJLELAOLJLP.ReadMessage(HLGICBKMINE);
				break;
			case 74u:
				KMLCOLPPILI.AddEntriesFrom(ref NJLELAOLJLP, BGHBMKJJJCI);
				break;
			case 80u:
				PFLPJDNIDME = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				if (CENGHAKPGIK == null)
				{
					CEFEFBPFNEF = new HNLMDCFIFOG();
				}
				NJLELAOLJLP.ReadMessage(CEFEFBPFNEF);
				break;
			case 96u:
				IJAIHKAPAJL = NJLELAOLJLP.ReadUInt64();
				break;
			case 112u:
				EBBGCGEHBAO = NJLELAOLJLP.ReadUInt64();
				break;
			case 122u:
				if (IIAOFEEEBNL == null)
				{
					FCECPNCENIM = new GEJGFKBMELI();
				}
				NJLELAOLJLP.ReadMessage(FCECPNCENIM);
				break;
			case 128u:
			case 130u:
				POJMGBPNDJG.AddEntriesFrom(ref NJLELAOLJLP, BCJNBDGJCKA);
				break;
			case 136u:
			case 138u:
				LFGLLIGKECP.AddEntriesFrom(ref NJLELAOLJLP, LODKJCBPMBO);
				break;
			case 146u:
				if (OMNCJIFJPPL == null)
				{
					GBIBBINAMME = new EGLKFCPGDID();
				}
				NJLELAOLJLP.ReadMessage(GBIBBINAMME);
				break;
			case 154u:
				AJJBALCPHGP.AddEntriesFrom(ref NJLELAOLJLP, FMCANBHGCCK);
				break;
			case 160u:
				AFHGNBBFJIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
			case 170u:
				PIIDICCOOMI.AddEntriesFrom(ref NJLELAOLJLP, DAMMPOBILNA);
				break;
			case 176u:
				ELIBGDIIPDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 186u:
				EDNIAMHOEGP.AddEntriesFrom(ref NJLELAOLJLP, MNIFNMBCPAG);
				break;
			case 194u:
				if (IGHNCBPBPBG == null)
				{
					IELKOMJDCBL = new NANFLBACGLE();
				}
				NJLELAOLJLP.ReadMessage(IELKOMJDCBL);
				break;
			case 200u:
				OHPOFAAIFAM = NJLELAOLJLP.ReadInt64();
				break;
			case 208u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 218u:
				if (PHODDHLMCPG == null)
				{
					FGGOILCENPK = new NMIHBHGFCGC();
				}
				NJLELAOLJLP.ReadMessage(FGGOILCENPK);
				break;
			case 226u:
				if (NKPMPAEEHAO == null)
				{
					CHFCNCABMBO = new DAPOMGMJBBA();
				}
				NJLELAOLJLP.ReadMessage(CHFCNCABMBO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLABCEOLKAI(NLABCEOLKAI FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		FOJNPLLDKEH = FAGMGGJEEDO.FOJNPLLDKEH;
		CFJLNFPLJOE = ((FAGMGGJEEDO.CFJLNFPLJOE != null) ? FAGMGGJEEDO.CFJLNFPLJOE.Clone() : null);
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		EPCFPOBKKJP = ((FAGMGGJEEDO.EPCFPOBKKJP != null) ? FAGMGGJEEDO.EPCFPOBKKJP.Clone() : null);
		KMLCOLPPILI = FAGMGGJEEDO.KMLCOLPPILI.Clone();
		FHAAJDBKMDJ = FAGMGGJEEDO.FHAAJDBKMDJ;
		CENGHAKPGIK = ((FAGMGGJEEDO.CENGHAKPGIK != null) ? FAGMGGJEEDO.CENGHAKPGIK.Clone() : null);
		HFCAHOOKAMN = FAGMGGJEEDO.HFCAHOOKAMN;
		EFOHDOMPCKD = FAGMGGJEEDO.EFOHDOMPCKD;
		IIAOFEEEBNL = ((FAGMGGJEEDO.IIAOFEEEBNL != null) ? FAGMGGJEEDO.IIAOFEEEBNL.Clone() : null);
		POJMGBPNDJG = FAGMGGJEEDO.POJMGBPNDJG.Clone();
		LFGLLIGKECP = FAGMGGJEEDO.LFGLLIGKECP.Clone();
		OMNCJIFJPPL = ((FAGMGGJEEDO.OMNCJIFJPPL != null) ? FAGMGGJEEDO.OMNCJIFJPPL.Clone() : null);
		AJJBALCPHGP = FAGMGGJEEDO.AJJBALCPHGP.Clone();
		OKKDPAFGIMK = FAGMGGJEEDO.OKKDPAFGIMK;
		PIIDICCOOMI = FAGMGGJEEDO.PIIDICCOOMI.Clone();
		KNADIEOHLLP = FAGMGGJEEDO.KNADIEOHLLP;
		EDNIAMHOEGP = FAGMGGJEEDO.EDNIAMHOEGP.Clone();
		IGHNCBPBPBG = ((FAGMGGJEEDO.IGHNCBPBPBG != null) ? FAGMGGJEEDO.IGHNCBPBPBG.Clone() : null);
		ECPGBLLACFN = FAGMGGJEEDO.ECPGBLLACFN;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		PHODDHLMCPG = ((FAGMGGJEEDO.PHODDHLMCPG != null) ? FAGMGGJEEDO.PHODDHLMCPG.Clone() : null);
		NKPMPAEEHAO = ((FAGMGGJEEDO.NKPMPAEEHAO != null) ? FAGMGGJEEDO.NKPMPAEEHAO.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
