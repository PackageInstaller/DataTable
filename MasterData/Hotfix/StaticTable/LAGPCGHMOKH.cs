using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LAGPCGHMOKH : FNJFJGIKAEC, IMessage<LAGPCGHMOKH>, IMessage, IEquatable<LAGPCGHMOKH>, IDeepCloneable<LAGPCGHMOKH>
{
	private static readonly MessageParser<LAGPCGHMOKH> MMNJJHHIGGP = new MessageParser<LAGPCGHMOKH>(() => new LAGPCGHMOKH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int EBPKCGOHPKD = 4;

	private uint ADIGBNCLOPB;

	public const int KCKONBBNMJN = 5;

	private static readonly FieldCodec<uint> AMGGDPPOKBO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OPMHAAHKKDB = new RepeatedField<uint>();

	public const int LFFOEBKFKLM = 6;

	private uint MDDFJFOGMKA;

	public const int DEMIPLKNAHM = 7;

	private uint PFJODKDACFA;

	public const int OGBGFJPDKIJ = 8;

	private uint CMEIEFAOKII;

	public const int CPKCPKGGDDN = 9;

	private uint JENNEMNDKCF;

	public const int KJLJKAHDIDP = 10;

	private uint PMPHDMGBPFH;

	public const int OMGIDJFAMLA = 11;

	private uint KOFJPOAFEAK;

	public const int CMMOOLLICPB = 12;

	private uint FNLHDKDHHNF;

	public const int JPGPMFIFAIA = 13;

	private uint EOEOHDHOICP;

	public const int OCNAMJPAEID = 14;

	private uint MGIFOJOBFJG;

	public const int MKJKEPBCMLO = 15;

	private string HKECFJECLKD = "";

	public const int CAJGCHDACIP = 16;

	private string KBDHNIPOIBD = "";

	public const int OHGOFAENLKJ = 17;

	private string DLJADMCGBPP = "";

	[DebuggerNonUserCode]
	public static MessageParser<LAGPCGHMOKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DMNFLGOJGPC => OPMHAAHKKDB;

	[DebuggerNonUserCode]
	public uint LHBPAFJEEJE
	{
		get
		{
			return MDDFJFOGMKA;
		}
		set
		{
			MDDFJFOGMKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDDEBPFFKBD
	{
		get
		{
			return PFJODKDACFA;
		}
		set
		{
			PFJODKDACFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBINAGMDAJD
	{
		get
		{
			return CMEIEFAOKII;
		}
		set
		{
			CMEIEFAOKII = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIKFPGAMKNC
	{
		get
		{
			return JENNEMNDKCF;
		}
		set
		{
			JENNEMNDKCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKEMOLEALNM
	{
		get
		{
			return PMPHDMGBPFH;
		}
		set
		{
			PMPHDMGBPFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INOBEMMIPDH
	{
		get
		{
			return KOFJPOAFEAK;
		}
		set
		{
			KOFJPOAFEAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OFKNDLBNLNH
	{
		get
		{
			return FNLHDKDHHNF;
		}
		set
		{
			FNLHDKDHHNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PEGEEBPIAMC
	{
		get
		{
			return EOEOHDHOICP;
		}
		set
		{
			EOEOHDHOICP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BPKPJADKPJM
	{
		get
		{
			return MGIFOJOBFJG;
		}
		set
		{
			MGIFOJOBFJG = value;
		}
	}

	[DebuggerNonUserCode]
	public string NKJEEDKALFJ
	{
		get
		{
			return HKECFJECLKD;
		}
		set
		{
			HKECFJECLKD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NMFLNBIBAJH
	{
		get
		{
			return KBDHNIPOIBD;
		}
		set
		{
			KBDHNIPOIBD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KIEFDGIPKJK
	{
		get
		{
			return DLJADMCGBPP;
		}
		set
		{
			DLJADMCGBPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public RepeatedField<uint> LIIAEDJDEMG => DMNFLGOJGPC;

	public uint GPEDCDLEGIO => LHBPAFJEEJE;

	public uint BALFBOJAFPP => EDDEBPFFKBD;

	public uint JDGPHBJLGDN => JBINAGMDAJD;

	public uint NKKEFCJNGJJ => JIKFPGAMKNC;

	public uint CNCKBLJDCCM => OKEMOLEALNM;

	public uint EMPPKNHJFGL => INOBEMMIPDH;

	public uint HMLCNBHLMBP => OFKNDLBNLNH;

	public uint CHPBIJOBICN => PEGEEBPIAMC;

	public uint IKLHENIIDDH => BPKPJADKPJM;

	public string KAOGBPNFODN => NKJEEDKALFJ;

	public string KHBLLOBIMPO => NMFLNBIBAJH;

	public string ABDDPJFFCGP => KIEFDGIPKJK;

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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				OPMHAAHKKDB.AddEntriesFrom(NJLELAOLJLP, AMGGDPPOKBO);
				break;
			case 48u:
				LHBPAFJEEJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EDDEBPFFKBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JBINAGMDAJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JIKFPGAMKNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OKEMOLEALNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				INOBEMMIPDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OFKNDLBNLNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				PEGEEBPIAMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				BPKPJADKPJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				NKJEEDKALFJ = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				NMFLNBIBAJH = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				KIEFDGIPKJK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAGPCGHMOKH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		num ^= OPMHAAHKKDB.GetHashCode();
		if (LHBPAFJEEJE != 0)
		{
			num ^= LHBPAFJEEJE.GetHashCode();
		}
		if (EDDEBPFFKBD != 0)
		{
			num ^= EDDEBPFFKBD.GetHashCode();
		}
		if (JBINAGMDAJD != 0)
		{
			num ^= JBINAGMDAJD.GetHashCode();
		}
		if (JIKFPGAMKNC != 0)
		{
			num ^= JIKFPGAMKNC.GetHashCode();
		}
		if (OKEMOLEALNM != 0)
		{
			num ^= OKEMOLEALNM.GetHashCode();
		}
		if (INOBEMMIPDH != 0)
		{
			num ^= INOBEMMIPDH.GetHashCode();
		}
		if (OFKNDLBNLNH != 0)
		{
			num ^= OFKNDLBNLNH.GetHashCode();
		}
		if (PEGEEBPIAMC != 0)
		{
			num ^= PEGEEBPIAMC.GetHashCode();
		}
		if (BPKPJADKPJM != 0)
		{
			num ^= BPKPJADKPJM.GetHashCode();
		}
		if (NKJEEDKALFJ.Length != 0)
		{
			num ^= NKJEEDKALFJ.GetHashCode();
		}
		if (NMFLNBIBAJH.Length != 0)
		{
			num ^= NMFLNBIBAJH.GetHashCode();
		}
		if (KIEFDGIPKJK.Length != 0)
		{
			num ^= KIEFDGIPKJK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LAGPCGHMOKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		OPMHAAHKKDB.Add(FAGMGGJEEDO.OPMHAAHKKDB);
		if (FAGMGGJEEDO.LHBPAFJEEJE != 0)
		{
			LHBPAFJEEJE = FAGMGGJEEDO.LHBPAFJEEJE;
		}
		if (FAGMGGJEEDO.EDDEBPFFKBD != 0)
		{
			EDDEBPFFKBD = FAGMGGJEEDO.EDDEBPFFKBD;
		}
		if (FAGMGGJEEDO.JBINAGMDAJD != 0)
		{
			JBINAGMDAJD = FAGMGGJEEDO.JBINAGMDAJD;
		}
		if (FAGMGGJEEDO.JIKFPGAMKNC != 0)
		{
			JIKFPGAMKNC = FAGMGGJEEDO.JIKFPGAMKNC;
		}
		if (FAGMGGJEEDO.OKEMOLEALNM != 0)
		{
			OKEMOLEALNM = FAGMGGJEEDO.OKEMOLEALNM;
		}
		if (FAGMGGJEEDO.INOBEMMIPDH != 0)
		{
			INOBEMMIPDH = FAGMGGJEEDO.INOBEMMIPDH;
		}
		if (FAGMGGJEEDO.OFKNDLBNLNH != 0)
		{
			OFKNDLBNLNH = FAGMGGJEEDO.OFKNDLBNLNH;
		}
		if (FAGMGGJEEDO.PEGEEBPIAMC != 0)
		{
			PEGEEBPIAMC = FAGMGGJEEDO.PEGEEBPIAMC;
		}
		if (FAGMGGJEEDO.BPKPJADKPJM != 0)
		{
			BPKPJADKPJM = FAGMGGJEEDO.BPKPJADKPJM;
		}
		if (FAGMGGJEEDO.NKJEEDKALFJ.Length != 0)
		{
			NKJEEDKALFJ = FAGMGGJEEDO.NKJEEDKALFJ;
		}
		if (FAGMGGJEEDO.NMFLNBIBAJH.Length != 0)
		{
			NMFLNBIBAJH = FAGMGGJEEDO.NMFLNBIBAJH;
		}
		if (FAGMGGJEEDO.KIEFDGIPKJK.Length != 0)
		{
			KIEFDGIPKJK = FAGMGGJEEDO.KIEFDGIPKJK;
		}
	}

	[DebuggerNonUserCode]
	public LAGPCGHMOKH Clone()
	{
		return new LAGPCGHMOKH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		OPMHAAHKKDB.WriteTo(PIDKCNDGKEF, AMGGDPPOKBO);
		if (LHBPAFJEEJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LHBPAFJEEJE);
		}
		if (EDDEBPFFKBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EDDEBPFFKBD);
		}
		if (JBINAGMDAJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JBINAGMDAJD);
		}
		if (JIKFPGAMKNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JIKFPGAMKNC);
		}
		if (OKEMOLEALNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OKEMOLEALNM);
		}
		if (INOBEMMIPDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(INOBEMMIPDH);
		}
		if (OFKNDLBNLNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OFKNDLBNLNH);
		}
		if (PEGEEBPIAMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(PEGEEBPIAMC);
		}
		if (BPKPJADKPJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(BPKPJADKPJM);
		}
		if (NKJEEDKALFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(NKJEEDKALFJ);
		}
		if (NMFLNBIBAJH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(NMFLNBIBAJH);
		}
		if (KIEFDGIPKJK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(KIEFDGIPKJK);
		}
	}

	[DebuggerNonUserCode]
	public LAGPCGHMOKH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LAGPCGHMOKH FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!OPMHAAHKKDB.Equals(FAGMGGJEEDO.OPMHAAHKKDB))
		{
			return false;
		}
		if (LHBPAFJEEJE != FAGMGGJEEDO.LHBPAFJEEJE)
		{
			return false;
		}
		if (EDDEBPFFKBD != FAGMGGJEEDO.EDDEBPFFKBD)
		{
			return false;
		}
		if (JBINAGMDAJD != FAGMGGJEEDO.JBINAGMDAJD)
		{
			return false;
		}
		if (JIKFPGAMKNC != FAGMGGJEEDO.JIKFPGAMKNC)
		{
			return false;
		}
		if (OKEMOLEALNM != FAGMGGJEEDO.OKEMOLEALNM)
		{
			return false;
		}
		if (INOBEMMIPDH != FAGMGGJEEDO.INOBEMMIPDH)
		{
			return false;
		}
		if (OFKNDLBNLNH != FAGMGGJEEDO.OFKNDLBNLNH)
		{
			return false;
		}
		if (PEGEEBPIAMC != FAGMGGJEEDO.PEGEEBPIAMC)
		{
			return false;
		}
		if (BPKPJADKPJM != FAGMGGJEEDO.BPKPJADKPJM)
		{
			return false;
		}
		if (NKJEEDKALFJ != FAGMGGJEEDO.NKJEEDKALFJ)
		{
			return false;
		}
		if (NMFLNBIBAJH != FAGMGGJEEDO.NMFLNBIBAJH)
		{
			return false;
		}
		if (KIEFDGIPKJK != FAGMGGJEEDO.KIEFDGIPKJK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		num += OPMHAAHKKDB.CalculateSize(AMGGDPPOKBO);
		if (LHBPAFJEEJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHBPAFJEEJE);
		}
		if (EDDEBPFFKBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDDEBPFFKBD);
		}
		if (JBINAGMDAJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBINAGMDAJD);
		}
		if (JIKFPGAMKNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIKFPGAMKNC);
		}
		if (OKEMOLEALNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKEMOLEALNM);
		}
		if (INOBEMMIPDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INOBEMMIPDH);
		}
		if (OFKNDLBNLNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFKNDLBNLNH);
		}
		if (PEGEEBPIAMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEGEEBPIAMC);
		}
		if (BPKPJADKPJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPKPJADKPJM);
		}
		if (NKJEEDKALFJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NKJEEDKALFJ);
		}
		if (NMFLNBIBAJH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NMFLNBIBAJH);
		}
		if (KIEFDGIPKJK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KIEFDGIPKJK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LAGPCGHMOKH(LAGPCGHMOKH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		OPMHAAHKKDB = FAGMGGJEEDO.OPMHAAHKKDB.Clone();
		MDDFJFOGMKA = FAGMGGJEEDO.MDDFJFOGMKA;
		PFJODKDACFA = FAGMGGJEEDO.PFJODKDACFA;
		CMEIEFAOKII = FAGMGGJEEDO.CMEIEFAOKII;
		JENNEMNDKCF = FAGMGGJEEDO.JENNEMNDKCF;
		PMPHDMGBPFH = FAGMGGJEEDO.PMPHDMGBPFH;
		KOFJPOAFEAK = FAGMGGJEEDO.KOFJPOAFEAK;
		FNLHDKDHHNF = FAGMGGJEEDO.FNLHDKDHHNF;
		EOEOHDHOICP = FAGMGGJEEDO.EOEOHDHOICP;
		MGIFOJOBFJG = FAGMGGJEEDO.MGIFOJOBFJG;
		HKECFJECLKD = FAGMGGJEEDO.HKECFJECLKD;
		KBDHNIPOIBD = FAGMGGJEEDO.KBDHNIPOIBD;
		DLJADMCGBPP = FAGMGGJEEDO.DLJADMCGBPP;
	}
}
