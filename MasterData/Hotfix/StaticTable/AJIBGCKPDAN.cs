using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJIBGCKPDAN : FNJFJGIKAEC, IMessage<AJIBGCKPDAN>, IMessage, IEquatable<AJIBGCKPDAN>, IDeepCloneable<AJIBGCKPDAN>
{
	private static readonly MessageParser<AJIBGCKPDAN> MMNJJHHIGGP = new MessageParser<AJIBGCKPDAN>(() => new AJIBGCKPDAN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GHPBKKKFKGM = 2;

	private DLCDMKCMHLJ LEPCBNKGFJC;

	public const int HLNHEPBLOBG = 3;

	private string OJMOLBCPNLJ = "";

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int BJDHLIFFNCO = 5;

	private bool JNIAODDCFCI;

	public const int FDENNGMODAM = 6;

	private static readonly MapField<uint, uint>.Codec GGPMFNJPALN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> DIFEMCAMAFC = new MapField<uint, uint>();

	public const int NIEKAADMDDK = 7;

	private double JPIFFBEIPIB;

	public const int AMJBCCFLIEG = 8;

	private double KPFCLJDAICA;

	public const int AFNICOJLGEH = 9;

	private int LKNDGNBKFLE;

	public const int GGOECJMOCLC = 10;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PDIACCOECLD = 11;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 12;

	private string NBKKGNIBEBF = "";

	public const int JCBJNPOBPMP = 13;

	private string FPDOHAAEACJ = "";

	public const int EOHEDGBLBHD = 14;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 15;

	private JPKBLHJDOAI OELFEJLCEMO;

	public const int ICHAKANMAFG = 16;

	private GHNOGMEJINH FOADKEDDGOG;

	public const int DNHGCJAHFLM = 17;

	private uint OAMDENFIOHL;

	public const int HNBIFNDJOFJ = 18;

	private static readonly FieldCodec<string> CLMLNOMDMPG = FieldCodec.ForString(146u);

	private readonly RepeatedField<string> EFLFENHMJHJ = new RepeatedField<string>();

	public const int IBCKKFHJMDF = 19;

	private bool HADPAHGFMMK;

	public const int FAOJDAKHMJA = 20;

	private bool MCPOCACPCBM;

	public const int MDJEKHJLALL = 21;

	private static readonly FieldCodec<uint> HDFIADAHOPP = FieldCodec.ForUInt32(170u);

	private readonly RepeatedField<uint> INEKBAHEFNF = new RepeatedField<uint>();

	public const int LNLHMNHGJOG = 22;

	private uint AJOJAPHJLIL;

	public const int DFBKIGDHKNM = 23;

	private uint ONHDGBKMPFE;

	public const int BPCIEEAAIPL = 24;

	private int FINHCNHIDLG;

	[DebuggerNonUserCode]
	public static MessageParser<AJIBGCKPDAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkTutorialPageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public DLCDMKCMHLJ HMIHLBLIIEH
	{
		get
		{
			return LEPCBNKGFJC;
		}
		set
		{
			LEPCBNKGFJC = value;
		}
	}

	[DebuggerNonUserCode]
	public string NHIIHKLLABF
	{
		get
		{
			return OJMOLBCPNLJ;
		}
		set
		{
			OJMOLBCPNLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DGFNHEKFACP
	{
		get
		{
			return JNIAODDCFCI;
		}
		set
		{
			JNIAODDCFCI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ABJNGLFKMGK => DIFEMCAMAFC;

	[DebuggerNonUserCode]
	public double MHNLELMDLHI
	{
		get
		{
			return JPIFFBEIPIB;
		}
		set
		{
			JPIFFBEIPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public double PPNDEGDCIIF
	{
		get
		{
			return KPFCLJDAICA;
		}
		set
		{
			KPFCLJDAICA = value;
		}
	}

	[DebuggerNonUserCode]
	public int MAFCOOCCNNC
	{
		get
		{
			return LKNDGNBKFLE;
		}
		set
		{
			LKNDGNBKFLE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FOBAMNDJMAL
	{
		get
		{
			return NBKKGNIBEBF;
		}
		set
		{
			NBKKGNIBEBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JINKPGKGOIF
	{
		get
		{
			return FPDOHAAEACJ;
		}
		set
		{
			FPDOHAAEACJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCGAKGFHJEA
	{
		get
		{
			return OELFEJLCEMO;
		}
		set
		{
			OELFEJLCEMO = value;
		}
	}

	[DebuggerNonUserCode]
	public GHNOGMEJINH CLKLKDNBDEC
	{
		get
		{
			return FOADKEDDGOG;
		}
		set
		{
			FOADKEDDGOG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BPJEFNJKEOB
	{
		get
		{
			return OAMDENFIOHL;
		}
		set
		{
			OAMDENFIOHL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> DLMGKJEOPEP => EFLFENHMJHJ;

	[DebuggerNonUserCode]
	public bool PMDKHFALEEJ
	{
		get
		{
			return HADPAHGFMMK;
		}
		set
		{
			HADPAHGFMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BNOMCGGPBKG
	{
		get
		{
			return MCPOCACPCBM;
		}
		set
		{
			MCPOCACPCBM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LHGMLNPNEJD => INEKBAHEFNF;

	[DebuggerNonUserCode]
	public uint PBKAEAIGMIM
	{
		get
		{
			return AJOJAPHJLIL;
		}
		set
		{
			AJOJAPHJLIL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEGMBBIOBEE
	{
		get
		{
			return ONHDGBKMPFE;
		}
		set
		{
			ONHDGBKMPFE = value;
		}
	}

	[DebuggerNonUserCode]
	public int KACBGHCLJJH
	{
		get
		{
			return FINHCNHIDLG;
		}
		set
		{
			FINHCNHIDLG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public DLCDMKCMHLJ JHKADEFJMDL => HMIHLBLIIEH;

	public string PEHDEMKFHEE => NHIIHKLLABF;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public bool DJDDBFKLBIN => DGFNHEKFACP;

	public MapField<uint, uint> DLJJIPNKNOD => ABJNGLFKMGK;

	public double LDFDKFBCNIF => MHNLELMDLHI;

	public double CNBHGJDBKBK => PPNDEGDCIIF;

	public int JEILHDJCGGP => MAFCOOCCNNC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public string DPPLNGGEECB => JINKPGKGOIF;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	public GHNOGMEJINH KFKDHPKDLFG => CLKLKDNBDEC;

	public uint MGCKMKAEAHD => BPJEFNJKEOB;

	public RepeatedField<string> JCOBENPOIGL => DLMGKJEOPEP;

	public bool FJEEMABMIGP => PMDKHFALEEJ;

	public bool AJHCCFJKBJN => BNOMCGGPBKG;

	public RepeatedField<uint> GJPFHCOIAPJ => LHGMLNPNEJD;

	public uint JLABFNHJJGM => PBKAEAIGMIM;

	public uint LLADCEENELE => IEGMBBIOBEE;

	public int GFEHNBBNAMJ => KACBGHCLJJH;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LEPCBNKGFJC = (DLCDMKCMHLJ)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				NHIIHKLLABF = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DGFNHEKFACP = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				DIFEMCAMAFC.AddEntriesFrom(NJLELAOLJLP, GGPMFNJPALN);
				break;
			case 57u:
				MHNLELMDLHI = NJLELAOLJLP.ReadDouble();
				break;
			case 65u:
				PPNDEGDCIIF = NJLELAOLJLP.ReadDouble();
				break;
			case 72u:
				MAFCOOCCNNC = NJLELAOLJLP.ReadInt32();
				break;
			case 82u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 90u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				JINKPGKGOIF = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 122u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			case 128u:
				FOADKEDDGOG = (GHNOGMEJINH)NJLELAOLJLP.ReadEnum();
				break;
			case 136u:
				BPJEFNJKEOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				EFLFENHMJHJ.AddEntriesFrom(NJLELAOLJLP, CLMLNOMDMPG);
				break;
			case 152u:
				PMDKHFALEEJ = NJLELAOLJLP.ReadBool();
				break;
			case 160u:
				BNOMCGGPBKG = NJLELAOLJLP.ReadBool();
				break;
			case 168u:
			case 170u:
				INEKBAHEFNF.AddEntriesFrom(NJLELAOLJLP, HDFIADAHOPP);
				break;
			case 176u:
				PBKAEAIGMIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				IEGMBBIOBEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				KACBGHCLJJH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJIBGCKPDAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HMIHLBLIIEH != DLCDMKCMHLJ.None)
		{
			HMIHLBLIIEH = FAGMGGJEEDO.HMIHLBLIIEH;
		}
		if (FAGMGGJEEDO.NHIIHKLLABF.Length != 0)
		{
			NHIIHKLLABF = FAGMGGJEEDO.NHIIHKLLABF;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.DGFNHEKFACP)
		{
			DGFNHEKFACP = FAGMGGJEEDO.DGFNHEKFACP;
		}
		DIFEMCAMAFC.Add(FAGMGGJEEDO.DIFEMCAMAFC);
		if (FAGMGGJEEDO.MHNLELMDLHI != 0.0)
		{
			MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
		}
		if (FAGMGGJEEDO.PPNDEGDCIIF != 0.0)
		{
			PPNDEGDCIIF = FAGMGGJEEDO.PPNDEGDCIIF;
		}
		if (FAGMGGJEEDO.MAFCOOCCNNC != 0)
		{
			MAFCOOCCNNC = FAGMGGJEEDO.MAFCOOCCNNC;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.FJFJHNBDGDA.Length != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.FOBAMNDJMAL.Length != 0)
		{
			FOBAMNDJMAL = FAGMGGJEEDO.FOBAMNDJMAL;
		}
		if (FAGMGGJEEDO.JINKPGKGOIF.Length != 0)
		{
			JINKPGKGOIF = FAGMGGJEEDO.JINKPGKGOIF;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.OELFEJLCEMO != null)
		{
			if (OELFEJLCEMO == null)
			{
				OELFEJLCEMO = new JPKBLHJDOAI();
			}
			MCGAKGFHJEA.MergeFrom(FAGMGGJEEDO.MCGAKGFHJEA);
		}
		if (FAGMGGJEEDO.CLKLKDNBDEC != GHNOGMEJINH.None)
		{
			CLKLKDNBDEC = FAGMGGJEEDO.CLKLKDNBDEC;
		}
		if (FAGMGGJEEDO.BPJEFNJKEOB != 0)
		{
			BPJEFNJKEOB = FAGMGGJEEDO.BPJEFNJKEOB;
		}
		EFLFENHMJHJ.Add(FAGMGGJEEDO.EFLFENHMJHJ);
		if (FAGMGGJEEDO.PMDKHFALEEJ)
		{
			PMDKHFALEEJ = FAGMGGJEEDO.PMDKHFALEEJ;
		}
		if (FAGMGGJEEDO.BNOMCGGPBKG)
		{
			BNOMCGGPBKG = FAGMGGJEEDO.BNOMCGGPBKG;
		}
		INEKBAHEFNF.Add(FAGMGGJEEDO.INEKBAHEFNF);
		if (FAGMGGJEEDO.PBKAEAIGMIM != 0)
		{
			PBKAEAIGMIM = FAGMGGJEEDO.PBKAEAIGMIM;
		}
		if (FAGMGGJEEDO.IEGMBBIOBEE != 0)
		{
			IEGMBBIOBEE = FAGMGGJEEDO.IEGMBBIOBEE;
		}
		if (FAGMGGJEEDO.KACBGHCLJJH != 0)
		{
			KACBGHCLJJH = FAGMGGJEEDO.KACBGHCLJJH;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AJIBGCKPDAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (HMIHLBLIIEH != FAGMGGJEEDO.HMIHLBLIIEH)
		{
			return false;
		}
		if (NHIIHKLLABF != FAGMGGJEEDO.NHIIHKLLABF)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (DGFNHEKFACP != FAGMGGJEEDO.DGFNHEKFACP)
		{
			return false;
		}
		if (!ABJNGLFKMGK.Equals(FAGMGGJEEDO.ABJNGLFKMGK))
		{
			return false;
		}
		if (MHNLELMDLHI != FAGMGGJEEDO.MHNLELMDLHI)
		{
			return false;
		}
		if (PPNDEGDCIIF != FAGMGGJEEDO.PPNDEGDCIIF)
		{
			return false;
		}
		if (MAFCOOCCNNC != FAGMGGJEEDO.MAFCOOCCNNC)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (FJFJHNBDGDA != FAGMGGJEEDO.FJFJHNBDGDA)
		{
			return false;
		}
		if (FOBAMNDJMAL != FAGMGGJEEDO.FOBAMNDJMAL)
		{
			return false;
		}
		if (JINKPGKGOIF != FAGMGGJEEDO.JINKPGKGOIF)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(MCGAKGFHJEA, FAGMGGJEEDO.MCGAKGFHJEA))
		{
			return false;
		}
		if (CLKLKDNBDEC != FAGMGGJEEDO.CLKLKDNBDEC)
		{
			return false;
		}
		if (BPJEFNJKEOB != FAGMGGJEEDO.BPJEFNJKEOB)
		{
			return false;
		}
		if (!EFLFENHMJHJ.Equals(FAGMGGJEEDO.EFLFENHMJHJ))
		{
			return false;
		}
		if (PMDKHFALEEJ != FAGMGGJEEDO.PMDKHFALEEJ)
		{
			return false;
		}
		if (BNOMCGGPBKG != FAGMGGJEEDO.BNOMCGGPBKG)
		{
			return false;
		}
		if (!INEKBAHEFNF.Equals(FAGMGGJEEDO.INEKBAHEFNF))
		{
			return false;
		}
		if (PBKAEAIGMIM != FAGMGGJEEDO.PBKAEAIGMIM)
		{
			return false;
		}
		if (IEGMBBIOBEE != FAGMGGJEEDO.IEGMBBIOBEE)
		{
			return false;
		}
		if (KACBGHCLJJH != FAGMGGJEEDO.KACBGHCLJJH)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AJIBGCKPDAN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HMIHLBLIIEH != DLCDMKCMHLJ.None)
		{
			num ^= HMIHLBLIIEH.GetHashCode();
		}
		if (NHIIHKLLABF.Length != 0)
		{
			num ^= NHIIHKLLABF.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (DGFNHEKFACP)
		{
			num ^= DGFNHEKFACP.GetHashCode();
		}
		num ^= ABJNGLFKMGK.GetHashCode();
		if (MHNLELMDLHI != 0.0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		if (PPNDEGDCIIF != 0.0)
		{
			num ^= PPNDEGDCIIF.GetHashCode();
		}
		if (MAFCOOCCNNC != 0)
		{
			num ^= MAFCOOCCNNC.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num ^= FOBAMNDJMAL.GetHashCode();
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num ^= JINKPGKGOIF.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OELFEJLCEMO != null)
		{
			num ^= MCGAKGFHJEA.GetHashCode();
		}
		if (CLKLKDNBDEC != GHNOGMEJINH.None)
		{
			num ^= CLKLKDNBDEC.GetHashCode();
		}
		if (BPJEFNJKEOB != 0)
		{
			num ^= BPJEFNJKEOB.GetHashCode();
		}
		num ^= EFLFENHMJHJ.GetHashCode();
		if (PMDKHFALEEJ)
		{
			num ^= PMDKHFALEEJ.GetHashCode();
		}
		if (BNOMCGGPBKG)
		{
			num ^= BNOMCGGPBKG.GetHashCode();
		}
		num ^= INEKBAHEFNF.GetHashCode();
		if (PBKAEAIGMIM != 0)
		{
			num ^= PBKAEAIGMIM.GetHashCode();
		}
		if (IEGMBBIOBEE != 0)
		{
			num ^= IEGMBBIOBEE.GetHashCode();
		}
		if (KACBGHCLJJH != 0)
		{
			num ^= KACBGHCLJJH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HMIHLBLIIEH != DLCDMKCMHLJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HMIHLBLIIEH);
		}
		if (NHIIHKLLABF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHIIHKLLABF);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (DGFNHEKFACP)
		{
			num += 2;
		}
		num += DIFEMCAMAFC.CalculateSize(GGPMFNJPALN);
		if (MHNLELMDLHI != 0.0)
		{
			num += 9;
		}
		if (PPNDEGDCIIF != 0.0)
		{
			num += 9;
		}
		if (MAFCOOCCNNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MAFCOOCCNNC);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOBAMNDJMAL);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCGAKGFHJEA);
		}
		if (CLKLKDNBDEC != GHNOGMEJINH.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CLKLKDNBDEC);
		}
		if (BPJEFNJKEOB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BPJEFNJKEOB);
		}
		num += EFLFENHMJHJ.CalculateSize(CLMLNOMDMPG);
		if (PMDKHFALEEJ)
		{
			num += 3;
		}
		if (BNOMCGGPBKG)
		{
			num += 3;
		}
		num += INEKBAHEFNF.CalculateSize(HDFIADAHOPP);
		if (PBKAEAIGMIM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IEGMBBIOBEE);
		}
		if (KACBGHCLJJH != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KACBGHCLJJH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJIBGCKPDAN);
	}

	[DebuggerNonUserCode]
	public AJIBGCKPDAN(AJIBGCKPDAN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LEPCBNKGFJC = FAGMGGJEEDO.LEPCBNKGFJC;
		OJMOLBCPNLJ = FAGMGGJEEDO.OJMOLBCPNLJ;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JNIAODDCFCI = FAGMGGJEEDO.JNIAODDCFCI;
		DIFEMCAMAFC = FAGMGGJEEDO.DIFEMCAMAFC.Clone();
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
		KPFCLJDAICA = FAGMGGJEEDO.KPFCLJDAICA;
		LKNDGNBKFLE = FAGMGGJEEDO.LKNDGNBKFLE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		FPDOHAAEACJ = FAGMGGJEEDO.FPDOHAAEACJ;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
		FOADKEDDGOG = FAGMGGJEEDO.FOADKEDDGOG;
		OAMDENFIOHL = FAGMGGJEEDO.OAMDENFIOHL;
		EFLFENHMJHJ = FAGMGGJEEDO.EFLFENHMJHJ.Clone();
		HADPAHGFMMK = FAGMGGJEEDO.HADPAHGFMMK;
		MCPOCACPCBM = FAGMGGJEEDO.MCPOCACPCBM;
		INEKBAHEFNF = FAGMGGJEEDO.INEKBAHEFNF.Clone();
		AJOJAPHJLIL = FAGMGGJEEDO.AJOJAPHJLIL;
		ONHDGBKMPFE = FAGMGGJEEDO.ONHDGBKMPFE;
		FINHCNHIDLG = FAGMGGJEEDO.FINHCNHIDLG;
	}

	[DebuggerNonUserCode]
	public AJIBGCKPDAN Clone()
	{
		return new AJIBGCKPDAN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HMIHLBLIIEH != DLCDMKCMHLJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)HMIHLBLIIEH);
		}
		if (NHIIHKLLABF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NHIIHKLLABF);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (DGFNHEKFACP)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(DGFNHEKFACP);
		}
		DIFEMCAMAFC.WriteTo(PIDKCNDGKEF, GGPMFNJPALN);
		if (MHNLELMDLHI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(MHNLELMDLHI);
		}
		if (PPNDEGDCIIF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(PPNDEGDCIIF);
		}
		if (MAFCOOCCNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(MAFCOOCCNNC);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
		if (CLKLKDNBDEC != GHNOGMEJINH.None)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteEnum((int)CLKLKDNBDEC);
		}
		if (BPJEFNJKEOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(BPJEFNJKEOB);
		}
		EFLFENHMJHJ.WriteTo(PIDKCNDGKEF, CLMLNOMDMPG);
		if (PMDKHFALEEJ)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(PMDKHFALEEJ);
		}
		if (BNOMCGGPBKG)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteBool(BNOMCGGPBKG);
		}
		INEKBAHEFNF.WriteTo(PIDKCNDGKEF, HDFIADAHOPP);
		if (PBKAEAIGMIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(IEGMBBIOBEE);
		}
		if (KACBGHCLJJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteInt32(KACBGHCLJJH);
		}
	}
}
