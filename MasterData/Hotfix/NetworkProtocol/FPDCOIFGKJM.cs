using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FPDCOIFGKJM : IMessage<FPDCOIFGKJM>, IMessage, IEquatable<FPDCOIFGKJM>, IDeepCloneable<FPDCOIFGKJM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FPDCOIFGKJM> MMNJJHHIGGP = new MessageParser<FPDCOIFGKJM>(() => new FPDCOIFGKJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MLOJNCGACPL = 1;

	private KIMLPPOMOIG PBPALJAHBHP;

	public const int OLELFKJAJEO = 2;

	private AGPGDMPEEFN LIFKCPAMMNO;

	public const int JMCJEGIBDFJ = 3;

	private FDBKJONNMOI ENNAGGKPKNC;

	public const int LKPBJFDBGIJ = 5;

	private static readonly FieldCodec<GDHAKPPDOJN> CDJAKNNAJPL = FieldCodec.ForMessage(42u, GDHAKPPDOJN.IDHIIDONIOL);

	private readonly RepeatedField<GDHAKPPDOJN> BBNALJPIKLN = new RepeatedField<GDHAKPPDOJN>();

	public const int EODDBFJCJAD = 6;

	private AICDBACFKLC EDOHCKMAFJI;

	public const int AGNEJFBGMNM = 7;

	private uint GOLHNJKLLFO;

	public const int HINKGPMEOMP = 8;

	private JOPHGEFNGLN DOEHBOONIDA;

	public const int JHMGPPILMMF = 10;

	private static readonly MapField<uint, GMPCEBHIIIA>.Codec BLIBMPFAJLL = new MapField<uint, GMPCEBHIIIA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GMPCEBHIIIA.IDHIIDONIOL), 82u);

	private readonly MapField<uint, GMPCEBHIIIA> HFHMEONJFMH = new MapField<uint, GMPCEBHIIIA>();

	public const int HCJCLOOMJLF = 11;

	private BINPFOCFNGJ MGCIFCPHJPO;

	public const int ELNPPDKMJMG = 12;

	private GNJGPOOLAJD ICOICFLAOAN;

	public const int GJJHHHCNAFJ = 13;

	private BEIHPAEDLFI JMBFFEBNIPI;

	public const int FCAFAIPFKFO = 14;

	private JPKHEEDPKOP ADHFOLEIDON;

	public const int HFGGEOJDIKB = 15;

	private bool DKFNELMCEPC;

	public const int HIBBCKPDICA = 16;

	private static readonly MapField<uint, uint>.Codec MOOAJCGNIFJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 130u);

	private readonly MapField<uint, uint> JPOMLBFNCPP = new MapField<uint, uint>();

	public const int NPGIFDPDABG = 18;

	private uint LFMLMGIENDK;

	public const int HBEHKHIFPDO = 19;

	private static readonly MapField<uint, bool>.Codec CJOIELIABCM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 154u);

	private readonly MapField<uint, bool> KHIEFDGGAKC = new MapField<uint, bool>();

	public const int CCOCJHECLBP = 20;

	private DAPOMGMJBBA NKPMPAEEHAO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FPDCOIFGKJM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIMLPPOMOIG MNNKBJFLKEN
	{
		get
		{
			return PBPALJAHBHP;
		}
		set
		{
			PBPALJAHBHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGPGDMPEEFN HJPKPEDKABM
	{
		get
		{
			return LIFKCPAMMNO;
		}
		set
		{
			LIFKCPAMMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDBKJONNMOI HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GDHAKPPDOJN> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AICDBACFKLC MOMMBKHJCOP
	{
		get
		{
			return EDOHCKMAFJI;
		}
		set
		{
			EDOHCKMAFJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OJAMJHDEFBP
	{
		get
		{
			return GOLHNJKLLFO;
		}
		set
		{
			GOLHNJKLLFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOPHGEFNGLN OMKMEFEFCGA
	{
		get
		{
			return DOEHBOONIDA;
		}
		set
		{
			DOEHBOONIDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GMPCEBHIIIA> GABPGNPJIBD => HFHMEONJFMH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BINPFOCFNGJ CPFACOEBHLF
	{
		get
		{
			return MGCIFCPHJPO;
		}
		set
		{
			MGCIFCPHJPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNJGPOOLAJD ECCEOLGDNBA
	{
		get
		{
			return ICOICFLAOAN;
		}
		set
		{
			ICOICFLAOAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEIHPAEDLFI MEFJMGAHFDG
	{
		get
		{
			return JMBFFEBNIPI;
		}
		set
		{
			JMBFFEBNIPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPKHEEDPKOP GOGEHHKEBLD
	{
		get
		{
			return ADHFOLEIDON;
		}
		set
		{
			ADHFOLEIDON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EFOIMHNAKMF
	{
		get
		{
			return DKFNELMCEPC;
		}
		set
		{
			DKFNELMCEPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DDLLAJJCKPI => JPOMLBFNCPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ENFICPLKPBP
	{
		get
		{
			return LFMLMGIENDK;
		}
		set
		{
			LFMLMGIENDK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> PLNKADFPLOE => KHIEFDGGAKC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PBPALJAHBHP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MNNKBJFLKEN);
		}
		if (LIFKCPAMMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (EDOHCKMAFJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOMMBKHJCOP);
		}
		if (OJAMJHDEFBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OJAMJHDEFBP);
		}
		if (DOEHBOONIDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OMKMEFEFCGA);
		}
		HFHMEONJFMH.WriteTo(ref PIDKCNDGKEF, BLIBMPFAJLL);
		if (MGCIFCPHJPO != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(CPFACOEBHLF);
		}
		if (ICOICFLAOAN != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(ECCEOLGDNBA);
		}
		if (JMBFFEBNIPI != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(MEFJMGAHFDG);
		}
		if (ADHFOLEIDON != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(GOGEHHKEBLD);
		}
		if (EFOIMHNAKMF)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteBool(EFOIMHNAKMF);
		}
		JPOMLBFNCPP.WriteTo(ref PIDKCNDGKEF, MOOAJCGNIFJ);
		if (ENFICPLKPBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(ENFICPLKPBP);
		}
		KHIEFDGGAKC.WriteTo(ref PIDKCNDGKEF, CJOIELIABCM);
		if (NKPMPAEEHAO != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPDCOIFGKJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MNNKBJFLKEN, FAGMGGJEEDO.MNNKBJFLKEN))
		{
			return false;
		}
		if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(MOMMBKHJCOP, FAGMGGJEEDO.MOMMBKHJCOP))
		{
			return false;
		}
		if (OJAMJHDEFBP != FAGMGGJEEDO.OJAMJHDEFBP)
		{
			return false;
		}
		if (!object.Equals(OMKMEFEFCGA, FAGMGGJEEDO.OMKMEFEFCGA))
		{
			return false;
		}
		if (!GABPGNPJIBD.Equals(FAGMGGJEEDO.GABPGNPJIBD))
		{
			return false;
		}
		if (!object.Equals(CPFACOEBHLF, FAGMGGJEEDO.CPFACOEBHLF))
		{
			return false;
		}
		if (!object.Equals(ECCEOLGDNBA, FAGMGGJEEDO.ECCEOLGDNBA))
		{
			return false;
		}
		if (!object.Equals(MEFJMGAHFDG, FAGMGGJEEDO.MEFJMGAHFDG))
		{
			return false;
		}
		if (!object.Equals(GOGEHHKEBLD, FAGMGGJEEDO.GOGEHHKEBLD))
		{
			return false;
		}
		if (EFOIMHNAKMF != FAGMGGJEEDO.EFOIMHNAKMF)
		{
			return false;
		}
		if (!DDLLAJJCKPI.Equals(FAGMGGJEEDO.DDLLAJJCKPI))
		{
			return false;
		}
		if (ENFICPLKPBP != FAGMGGJEEDO.ENFICPLKPBP)
		{
			return false;
		}
		if (!PLNKADFPLOE.Equals(FAGMGGJEEDO.PLNKADFPLOE))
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
	public void MergeFrom(FPDCOIFGKJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PBPALJAHBHP != null)
		{
			if (PBPALJAHBHP == null)
			{
				MNNKBJFLKEN = new KIMLPPOMOIG();
			}
			MNNKBJFLKEN.MergeFrom(FAGMGGJEEDO.MNNKBJFLKEN);
		}
		if (FAGMGGJEEDO.LIFKCPAMMNO != null)
		{
			if (LIFKCPAMMNO == null)
			{
				HJPKPEDKABM = new AGPGDMPEEFN();
			}
			HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new FDBKJONNMOI();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.EDOHCKMAFJI != null)
		{
			if (EDOHCKMAFJI == null)
			{
				MOMMBKHJCOP = new AICDBACFKLC();
			}
			MOMMBKHJCOP.MergeFrom(FAGMGGJEEDO.MOMMBKHJCOP);
		}
		if (FAGMGGJEEDO.OJAMJHDEFBP != 0)
		{
			OJAMJHDEFBP = FAGMGGJEEDO.OJAMJHDEFBP;
		}
		if (FAGMGGJEEDO.DOEHBOONIDA != null)
		{
			if (DOEHBOONIDA == null)
			{
				OMKMEFEFCGA = new JOPHGEFNGLN();
			}
			OMKMEFEFCGA.MergeFrom(FAGMGGJEEDO.OMKMEFEFCGA);
		}
		HFHMEONJFMH.Add(FAGMGGJEEDO.HFHMEONJFMH);
		if (FAGMGGJEEDO.MGCIFCPHJPO != null)
		{
			if (MGCIFCPHJPO == null)
			{
				CPFACOEBHLF = new BINPFOCFNGJ();
			}
			CPFACOEBHLF.MergeFrom(FAGMGGJEEDO.CPFACOEBHLF);
		}
		if (FAGMGGJEEDO.ICOICFLAOAN != null)
		{
			if (ICOICFLAOAN == null)
			{
				ECCEOLGDNBA = new GNJGPOOLAJD();
			}
			ECCEOLGDNBA.MergeFrom(FAGMGGJEEDO.ECCEOLGDNBA);
		}
		if (FAGMGGJEEDO.JMBFFEBNIPI != null)
		{
			if (JMBFFEBNIPI == null)
			{
				MEFJMGAHFDG = new BEIHPAEDLFI();
			}
			MEFJMGAHFDG.MergeFrom(FAGMGGJEEDO.MEFJMGAHFDG);
		}
		if (FAGMGGJEEDO.ADHFOLEIDON != null)
		{
			if (ADHFOLEIDON == null)
			{
				GOGEHHKEBLD = new JPKHEEDPKOP();
			}
			GOGEHHKEBLD.MergeFrom(FAGMGGJEEDO.GOGEHHKEBLD);
		}
		if (FAGMGGJEEDO.EFOIMHNAKMF)
		{
			EFOIMHNAKMF = FAGMGGJEEDO.EFOIMHNAKMF;
		}
		JPOMLBFNCPP.Add(FAGMGGJEEDO.JPOMLBFNCPP);
		if (FAGMGGJEEDO.ENFICPLKPBP != 0)
		{
			ENFICPLKPBP = FAGMGGJEEDO.ENFICPLKPBP;
		}
		KHIEFDGGAKC.Add(FAGMGGJEEDO.KHIEFDGGAKC);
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
	public FPDCOIFGKJM Clone()
	{
		return new FPDCOIFGKJM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PBPALJAHBHP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MNNKBJFLKEN);
		}
		if (LIFKCPAMMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (EDOHCKMAFJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOMMBKHJCOP);
		}
		if (OJAMJHDEFBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJAMJHDEFBP);
		}
		if (DOEHBOONIDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMKMEFEFCGA);
		}
		num += HFHMEONJFMH.CalculateSize(BLIBMPFAJLL);
		if (MGCIFCPHJPO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CPFACOEBHLF);
		}
		if (ICOICFLAOAN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECCEOLGDNBA);
		}
		if (JMBFFEBNIPI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MEFJMGAHFDG);
		}
		if (ADHFOLEIDON != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOGEHHKEBLD);
		}
		if (EFOIMHNAKMF)
		{
			num += 2;
		}
		num += JPOMLBFNCPP.CalculateSize(MOOAJCGNIFJ);
		if (ENFICPLKPBP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ENFICPLKPBP);
		}
		num += KHIEFDGGAKC.CalculateSize(CJOIELIABCM);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPDCOIFGKJM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26001u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PBPALJAHBHP != null)
		{
			num ^= MNNKBJFLKEN.GetHashCode();
		}
		if (LIFKCPAMMNO != null)
		{
			num ^= HJPKPEDKABM.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (EDOHCKMAFJI != null)
		{
			num ^= MOMMBKHJCOP.GetHashCode();
		}
		if (OJAMJHDEFBP != 0)
		{
			num ^= OJAMJHDEFBP.GetHashCode();
		}
		if (DOEHBOONIDA != null)
		{
			num ^= OMKMEFEFCGA.GetHashCode();
		}
		num ^= GABPGNPJIBD.GetHashCode();
		if (MGCIFCPHJPO != null)
		{
			num ^= CPFACOEBHLF.GetHashCode();
		}
		if (ICOICFLAOAN != null)
		{
			num ^= ECCEOLGDNBA.GetHashCode();
		}
		if (JMBFFEBNIPI != null)
		{
			num ^= MEFJMGAHFDG.GetHashCode();
		}
		if (ADHFOLEIDON != null)
		{
			num ^= GOGEHHKEBLD.GetHashCode();
		}
		if (EFOIMHNAKMF)
		{
			num ^= EFOIMHNAKMF.GetHashCode();
		}
		num ^= DDLLAJJCKPI.GetHashCode();
		if (ENFICPLKPBP != 0)
		{
			num ^= ENFICPLKPBP.GetHashCode();
		}
		num ^= PLNKADFPLOE.GetHashCode();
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
	public FPDCOIFGKJM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPDCOIFGKJM(FPDCOIFGKJM FAGMGGJEEDO)
		: this()
	{
		PBPALJAHBHP = ((FAGMGGJEEDO.PBPALJAHBHP != null) ? FAGMGGJEEDO.PBPALJAHBHP.Clone() : null);
		LIFKCPAMMNO = ((FAGMGGJEEDO.LIFKCPAMMNO != null) ? FAGMGGJEEDO.LIFKCPAMMNO.Clone() : null);
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		EDOHCKMAFJI = ((FAGMGGJEEDO.EDOHCKMAFJI != null) ? FAGMGGJEEDO.EDOHCKMAFJI.Clone() : null);
		GOLHNJKLLFO = FAGMGGJEEDO.GOLHNJKLLFO;
		DOEHBOONIDA = ((FAGMGGJEEDO.DOEHBOONIDA != null) ? FAGMGGJEEDO.DOEHBOONIDA.Clone() : null);
		HFHMEONJFMH = FAGMGGJEEDO.HFHMEONJFMH.Clone();
		MGCIFCPHJPO = ((FAGMGGJEEDO.MGCIFCPHJPO != null) ? FAGMGGJEEDO.MGCIFCPHJPO.Clone() : null);
		ICOICFLAOAN = ((FAGMGGJEEDO.ICOICFLAOAN != null) ? FAGMGGJEEDO.ICOICFLAOAN.Clone() : null);
		JMBFFEBNIPI = ((FAGMGGJEEDO.JMBFFEBNIPI != null) ? FAGMGGJEEDO.JMBFFEBNIPI.Clone() : null);
		ADHFOLEIDON = ((FAGMGGJEEDO.ADHFOLEIDON != null) ? FAGMGGJEEDO.ADHFOLEIDON.Clone() : null);
		DKFNELMCEPC = FAGMGGJEEDO.DKFNELMCEPC;
		JPOMLBFNCPP = FAGMGGJEEDO.JPOMLBFNCPP.Clone();
		LFMLMGIENDK = FAGMGGJEEDO.LFMLMGIENDK;
		KHIEFDGGAKC = FAGMGGJEEDO.KHIEFDGGAKC.Clone();
		NKPMPAEEHAO = ((FAGMGGJEEDO.NKPMPAEEHAO != null) ? FAGMGGJEEDO.NKPMPAEEHAO.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (PBPALJAHBHP == null)
				{
					MNNKBJFLKEN = new KIMLPPOMOIG();
				}
				NJLELAOLJLP.ReadMessage(MNNKBJFLKEN);
				break;
			case 18u:
				if (LIFKCPAMMNO == null)
				{
					HJPKPEDKABM = new AGPGDMPEEFN();
				}
				NJLELAOLJLP.ReadMessage(HJPKPEDKABM);
				break;
			case 26u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new FDBKJONNMOI();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 42u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 50u:
				if (EDOHCKMAFJI == null)
				{
					MOMMBKHJCOP = new AICDBACFKLC();
				}
				NJLELAOLJLP.ReadMessage(MOMMBKHJCOP);
				break;
			case 56u:
				OJAMJHDEFBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (DOEHBOONIDA == null)
				{
					OMKMEFEFCGA = new JOPHGEFNGLN();
				}
				NJLELAOLJLP.ReadMessage(OMKMEFEFCGA);
				break;
			case 82u:
				HFHMEONJFMH.AddEntriesFrom(ref NJLELAOLJLP, BLIBMPFAJLL);
				break;
			case 90u:
				if (MGCIFCPHJPO == null)
				{
					CPFACOEBHLF = new BINPFOCFNGJ();
				}
				NJLELAOLJLP.ReadMessage(CPFACOEBHLF);
				break;
			case 98u:
				if (ICOICFLAOAN == null)
				{
					ECCEOLGDNBA = new GNJGPOOLAJD();
				}
				NJLELAOLJLP.ReadMessage(ECCEOLGDNBA);
				break;
			case 106u:
				if (JMBFFEBNIPI == null)
				{
					MEFJMGAHFDG = new BEIHPAEDLFI();
				}
				NJLELAOLJLP.ReadMessage(MEFJMGAHFDG);
				break;
			case 114u:
				if (ADHFOLEIDON == null)
				{
					GOGEHHKEBLD = new JPKHEEDPKOP();
				}
				NJLELAOLJLP.ReadMessage(GOGEHHKEBLD);
				break;
			case 120u:
				EFOIMHNAKMF = NJLELAOLJLP.ReadBool();
				break;
			case 130u:
				JPOMLBFNCPP.AddEntriesFrom(ref NJLELAOLJLP, MOOAJCGNIFJ);
				break;
			case 144u:
				ENFICPLKPBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				KHIEFDGGAKC.AddEntriesFrom(ref NJLELAOLJLP, CJOIELIABCM);
				break;
			case 162u:
				if (NKPMPAEEHAO == null)
				{
					CHFCNCABMBO = new DAPOMGMJBBA();
				}
				NJLELAOLJLP.ReadMessage(CHFCNCABMBO);
				break;
			}
		}
	}
}
