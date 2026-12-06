using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PAFBAFAIPLO : FNJFJGIKAEC, IMessage<PAFBAFAIPLO>, IMessage, IEquatable<PAFBAFAIPLO>, IDeepCloneable<PAFBAFAIPLO>
{
	private static readonly MessageParser<PAFBAFAIPLO> MMNJJHHIGGP = new MessageParser<PAFBAFAIPLO>(() => new PAFBAFAIPLO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int BJDHLIFFNCO = 3;

	private bool JNIAODDCFCI;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PDIACCOECLD = 5;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 6;

	private string NBKKGNIBEBF = "";

	public const int JCBJNPOBPMP = 7;

	private string FPDOHAAEACJ = "";

	public const int EOHEDGBLBHD = 8;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 9;

	private JPKBLHJDOAI OELFEJLCEMO;

	public const int IOMNJEMHHCL = 10;

	private uint OHIOGICMEBD;

	public const int NFBAGIDFOPC = 11;

	private uint CBKKKGMNDPG;

	public const int HNBIFNDJOFJ = 12;

	private static readonly FieldCodec<string> CLMLNOMDMPG = FieldCodec.ForString(98u);

	private readonly RepeatedField<string> EFLFENHMJHJ = new RepeatedField<string>();

	public const int MDJEKHJLALL = 13;

	private string INEKBAHEFNF = "";

	public const int NIEKAADMDDK = 14;

	private double JPIFFBEIPIB;

	public const int AFNICOJLGEH = 15;

	private uint LKNDGNBKFLE;

	public const int EJNOINKOGGN = 16;

	private bool HCDKPLDKNLA;

	public const int LNLHMNHGJOG = 17;

	private uint AJOJAPHJLIL;

	public const int DFBKIGDHKNM = 18;

	private uint ONHDGBKMPFE;

	public const int BDDJMGDPKHJ = 19;

	private bool GCPDCJDBBLA;

	public const int LNPNPDOFDAN = 20;

	private uint ABMDFOFMHMA;

	public const int BGGHOLBCPKP = 21;

	private uint GEAGICEOAMA;

	public const int CNOIMELEPOM = 22;

	private uint EGEAANAONNO;

	[DebuggerNonUserCode]
	public static MessageParser<PAFBAFAIPLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSurveyTutorialReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PGCPEMEDFHF
	{
		get
		{
			return OHIOGICMEBD;
		}
		set
		{
			OHIOGICMEBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CLJMIKILMHA
	{
		get
		{
			return CBKKKGMNDPG;
		}
		set
		{
			CBKKKGMNDPG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> DLMGKJEOPEP => EFLFENHMJHJ;

	[DebuggerNonUserCode]
	public string LHGMLNPNEJD
	{
		get
		{
			return INEKBAHEFNF;
		}
		set
		{
			INEKBAHEFNF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public uint MAFCOOCCNNC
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
	public bool DDIJHOMJGFG
	{
		get
		{
			return HCDKPLDKNLA;
		}
		set
		{
			HCDKPLDKNLA = value;
		}
	}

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
	public bool MKFLEOLHPBN
	{
		get
		{
			return GCPDCJDBBLA;
		}
		set
		{
			GCPDCJDBBLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HIJKKAEFEIB
	{
		get
		{
			return ABMDFOFMHMA;
		}
		set
		{
			ABMDFOFMHMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BFDPPANBBNI
	{
		get
		{
			return GEAGICEOAMA;
		}
		set
		{
			GEAGICEOAMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPMHFINOLMK
	{
		get
		{
			return EGEAANAONNO;
		}
		set
		{
			EGEAANAONNO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public bool DJDDBFKLBIN => DGFNHEKFACP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public string DPPLNGGEECB => JINKPGKGOIF;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	public uint FFGEAHACJOF => PGCPEMEDFHF;

	public uint DEFLDLGEJPI => CLJMIKILMHA;

	public RepeatedField<string> JCOBENPOIGL => DLMGKJEOPEP;

	public string GJPFHCOIAPJ => LHGMLNPNEJD;

	public double LDFDKFBCNIF => MHNLELMDLHI;

	public uint JEILHDJCGGP => MAFCOOCCNNC;

	public bool PMGPMMAMGMO => DDIJHOMJGFG;

	public uint JLABFNHJJGM => PBKAEAIGMIM;

	public uint LLADCEENELE => IEGMBBIOBEE;

	public bool ONBFDFCHMMP => MKFLEOLHPBN;

	public uint KJBDFBNCGHO => HIJKKAEFEIB;

	public uint AKKGGLHGDMD => BFDPPANBBNI;

	public uint BEMFCAKFEIO => JPMHFINOLMK;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAFBAFAIPLO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PAFBAFAIPLO Clone()
	{
		return new PAFBAFAIPLO(this);
	}

	[DebuggerNonUserCode]
	public PAFBAFAIPLO(PAFBAFAIPLO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JNIAODDCFCI = FAGMGGJEEDO.JNIAODDCFCI;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		FPDOHAAEACJ = FAGMGGJEEDO.FPDOHAAEACJ;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
		OHIOGICMEBD = FAGMGGJEEDO.OHIOGICMEBD;
		CBKKKGMNDPG = FAGMGGJEEDO.CBKKKGMNDPG;
		EFLFENHMJHJ = FAGMGGJEEDO.EFLFENHMJHJ.Clone();
		INEKBAHEFNF = FAGMGGJEEDO.INEKBAHEFNF;
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
		LKNDGNBKFLE = FAGMGGJEEDO.LKNDGNBKFLE;
		HCDKPLDKNLA = FAGMGGJEEDO.HCDKPLDKNLA;
		AJOJAPHJLIL = FAGMGGJEEDO.AJOJAPHJLIL;
		ONHDGBKMPFE = FAGMGGJEEDO.ONHDGBKMPFE;
		GCPDCJDBBLA = FAGMGGJEEDO.GCPDCJDBBLA;
		ABMDFOFMHMA = FAGMGGJEEDO.ABMDFOFMHMA;
		GEAGICEOAMA = FAGMGGJEEDO.GEAGICEOAMA;
		EGEAANAONNO = FAGMGGJEEDO.EGEAANAONNO;
	}

	[DebuggerNonUserCode]
	public PAFBAFAIPLO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (DGFNHEKFACP)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(DGFNHEKFACP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
		if (PGCPEMEDFHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PGCPEMEDFHF);
		}
		if (CLJMIKILMHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CLJMIKILMHA);
		}
		EFLFENHMJHJ.WriteTo(PIDKCNDGKEF, CLMLNOMDMPG);
		if (LHGMLNPNEJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(LHGMLNPNEJD);
		}
		if (MHNLELMDLHI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(113);
			PIDKCNDGKEF.WriteDouble(MHNLELMDLHI);
		}
		if (MAFCOOCCNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MAFCOOCCNNC);
		}
		if (DDIJHOMJGFG)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(DDIJHOMJGFG);
		}
		if (PBKAEAIGMIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(IEGMBBIOBEE);
		}
		if (MKFLEOLHPBN)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(MKFLEOLHPBN);
		}
		if (HIJKKAEFEIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(HIJKKAEFEIB);
		}
		if (BFDPPANBBNI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(BFDPPANBBNI);
		}
		if (JPMHFINOLMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(JPMHFINOLMK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAFBAFAIPLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.DGFNHEKFACP)
		{
			DGFNHEKFACP = FAGMGGJEEDO.DGFNHEKFACP;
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
		if (FAGMGGJEEDO.PGCPEMEDFHF != 0)
		{
			PGCPEMEDFHF = FAGMGGJEEDO.PGCPEMEDFHF;
		}
		if (FAGMGGJEEDO.CLJMIKILMHA != 0)
		{
			CLJMIKILMHA = FAGMGGJEEDO.CLJMIKILMHA;
		}
		EFLFENHMJHJ.Add(FAGMGGJEEDO.EFLFENHMJHJ);
		if (FAGMGGJEEDO.LHGMLNPNEJD.Length != 0)
		{
			LHGMLNPNEJD = FAGMGGJEEDO.LHGMLNPNEJD;
		}
		if (FAGMGGJEEDO.MHNLELMDLHI != 0.0)
		{
			MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
		}
		if (FAGMGGJEEDO.MAFCOOCCNNC != 0)
		{
			MAFCOOCCNNC = FAGMGGJEEDO.MAFCOOCCNNC;
		}
		if (FAGMGGJEEDO.DDIJHOMJGFG)
		{
			DDIJHOMJGFG = FAGMGGJEEDO.DDIJHOMJGFG;
		}
		if (FAGMGGJEEDO.PBKAEAIGMIM != 0)
		{
			PBKAEAIGMIM = FAGMGGJEEDO.PBKAEAIGMIM;
		}
		if (FAGMGGJEEDO.IEGMBBIOBEE != 0)
		{
			IEGMBBIOBEE = FAGMGGJEEDO.IEGMBBIOBEE;
		}
		if (FAGMGGJEEDO.MKFLEOLHPBN)
		{
			MKFLEOLHPBN = FAGMGGJEEDO.MKFLEOLHPBN;
		}
		if (FAGMGGJEEDO.HIJKKAEFEIB != 0)
		{
			HIJKKAEFEIB = FAGMGGJEEDO.HIJKKAEFEIB;
		}
		if (FAGMGGJEEDO.BFDPPANBBNI != 0)
		{
			BFDPPANBBNI = FAGMGGJEEDO.BFDPPANBBNI;
		}
		if (FAGMGGJEEDO.JPMHFINOLMK != 0)
		{
			JPMHFINOLMK = FAGMGGJEEDO.JPMHFINOLMK;
		}
	}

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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DGFNHEKFACP = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				JINKPGKGOIF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 74u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			case 80u:
				PGCPEMEDFHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				CLJMIKILMHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				EFLFENHMJHJ.AddEntriesFrom(NJLELAOLJLP, CLMLNOMDMPG);
				break;
			case 106u:
				LHGMLNPNEJD = NJLELAOLJLP.ReadString();
				break;
			case 113u:
				MHNLELMDLHI = NJLELAOLJLP.ReadDouble();
				break;
			case 120u:
				MAFCOOCCNNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				DDIJHOMJGFG = NJLELAOLJLP.ReadBool();
				break;
			case 136u:
				PBKAEAIGMIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				IEGMBBIOBEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				MKFLEOLHPBN = NJLELAOLJLP.ReadBool();
				break;
			case 160u:
				HIJKKAEFEIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				BFDPPANBBNI = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				JPMHFINOLMK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (DGFNHEKFACP)
		{
			num ^= DGFNHEKFACP.GetHashCode();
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
		if (PGCPEMEDFHF != 0)
		{
			num ^= PGCPEMEDFHF.GetHashCode();
		}
		if (CLJMIKILMHA != 0)
		{
			num ^= CLJMIKILMHA.GetHashCode();
		}
		num ^= EFLFENHMJHJ.GetHashCode();
		if (LHGMLNPNEJD.Length != 0)
		{
			num ^= LHGMLNPNEJD.GetHashCode();
		}
		if (MHNLELMDLHI != 0.0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		if (MAFCOOCCNNC != 0)
		{
			num ^= MAFCOOCCNNC.GetHashCode();
		}
		if (DDIJHOMJGFG)
		{
			num ^= DDIJHOMJGFG.GetHashCode();
		}
		if (PBKAEAIGMIM != 0)
		{
			num ^= PBKAEAIGMIM.GetHashCode();
		}
		if (IEGMBBIOBEE != 0)
		{
			num ^= IEGMBBIOBEE.GetHashCode();
		}
		if (MKFLEOLHPBN)
		{
			num ^= MKFLEOLHPBN.GetHashCode();
		}
		if (HIJKKAEFEIB != 0)
		{
			num ^= HIJKKAEFEIB.GetHashCode();
		}
		if (BFDPPANBBNI != 0)
		{
			num ^= BFDPPANBBNI.GetHashCode();
		}
		if (JPMHFINOLMK != 0)
		{
			num ^= JPMHFINOLMK.GetHashCode();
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (DGFNHEKFACP)
		{
			num += 2;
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
		if (PGCPEMEDFHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGCPEMEDFHF);
		}
		if (CLJMIKILMHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLJMIKILMHA);
		}
		num += EFLFENHMJHJ.CalculateSize(CLMLNOMDMPG);
		if (LHGMLNPNEJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHGMLNPNEJD);
		}
		if (MHNLELMDLHI != 0.0)
		{
			num += 9;
		}
		if (MAFCOOCCNNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAFCOOCCNNC);
		}
		if (DDIJHOMJGFG)
		{
			num += 3;
		}
		if (PBKAEAIGMIM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IEGMBBIOBEE);
		}
		if (MKFLEOLHPBN)
		{
			num += 3;
		}
		if (HIJKKAEFEIB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HIJKKAEFEIB);
		}
		if (BFDPPANBBNI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BFDPPANBBNI);
		}
		if (JPMHFINOLMK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JPMHFINOLMK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PAFBAFAIPLO FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (DGFNHEKFACP != FAGMGGJEEDO.DGFNHEKFACP)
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
		if (PGCPEMEDFHF != FAGMGGJEEDO.PGCPEMEDFHF)
		{
			return false;
		}
		if (CLJMIKILMHA != FAGMGGJEEDO.CLJMIKILMHA)
		{
			return false;
		}
		if (!EFLFENHMJHJ.Equals(FAGMGGJEEDO.EFLFENHMJHJ))
		{
			return false;
		}
		if (LHGMLNPNEJD != FAGMGGJEEDO.LHGMLNPNEJD)
		{
			return false;
		}
		if (MHNLELMDLHI != FAGMGGJEEDO.MHNLELMDLHI)
		{
			return false;
		}
		if (MAFCOOCCNNC != FAGMGGJEEDO.MAFCOOCCNNC)
		{
			return false;
		}
		if (DDIJHOMJGFG != FAGMGGJEEDO.DDIJHOMJGFG)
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
		if (MKFLEOLHPBN != FAGMGGJEEDO.MKFLEOLHPBN)
		{
			return false;
		}
		if (HIJKKAEFEIB != FAGMGGJEEDO.HIJKKAEFEIB)
		{
			return false;
		}
		if (BFDPPANBBNI != FAGMGGJEEDO.BFDPPANBBNI)
		{
			return false;
		}
		if (JPMHFINOLMK != FAGMGGJEEDO.JPMHFINOLMK)
		{
			return false;
		}
		return true;
	}
}
