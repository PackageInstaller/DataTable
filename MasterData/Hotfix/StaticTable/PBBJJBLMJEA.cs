using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBBJJBLMJEA : FNJFJGIKAEC, IMessage<PBBJJBLMJEA>, IMessage, IEquatable<PBBJJBLMJEA>, IDeepCloneable<PBBJJBLMJEA>
{
	private static readonly MessageParser<PBBJJBLMJEA> MMNJJHHIGGP = new MessageParser<PBBJJBLMJEA>(() => new PBBJJBLMJEA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KMEKHIJCFFI = 3;

	private JPKBLHJDOAI CFBKIGCEBBL;

	public const int KJPBANOBJKO = 4;

	private JPKBLHJDOAI PPBHICPMKMC;

	public const int FKJGFAKOJPC = 5;

	private JPKBLHJDOAI FCMHKGDNDBC;

	public const int OMMBCEHLCNK = 6;

	private JPKBLHJDOAI ENINANHHEOI;

	public const int MHCJOJIKCNA = 7;

	private uint PLFIAOIHLJK;

	public const int KIKFNFNMGKB = 8;

	private string JMFOEKLGFCI = "";

	public const int LIOBPPJEABO = 9;

	private uint HMLIFLGHPCI;

	public const int BFNNBCEAKKN = 10;

	private string MPPLNAMJNOG = "";

	public const int EMFHGFMOPBK = 11;

	private static readonly FieldCodec<int> JMALJLBBFCL = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> DBPDBDBKGKJ = new RepeatedField<int>();

	public const int INFAFDOBFAC = 12;

	private int BGMPEHBAIBC;

	public const int FEEBLNLAHNE = 13;

	private uint FALAOHEEDDL;

	public const int LJGMONLGCCF = 14;

	private uint NHPIBFNCMLG;

	public const int MMCAPMGKCOO = 15;

	private string PHDKBGBGMAP = "";

	public const int HBGOFNHFGNK = 16;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<PBBJJBLMJEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleTacticSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI BJLHMOBMAMJ
	{
		get
		{
			return CFBKIGCEBBL;
		}
		set
		{
			CFBKIGCEBBL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HPIGAGAJMOG
	{
		get
		{
			return PPBHICPMKMC;
		}
		set
		{
			PPBHICPMKMC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NOGKAAPIKFP
	{
		get
		{
			return FCMHKGDNDBC;
		}
		set
		{
			FCMHKGDNDBC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OPPKDCCPGMG
	{
		get
		{
			return ENINANHHEOI;
		}
		set
		{
			ENINANHHEOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEAPJJCNAMJ
	{
		get
		{
			return PLFIAOIHLJK;
		}
		set
		{
			PLFIAOIHLJK = value;
		}
	}

	[DebuggerNonUserCode]
	public string DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CHOEKEBCMEL
	{
		get
		{
			return HMLIFLGHPCI;
		}
		set
		{
			HMLIFLGHPCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string GLPNEBOOPKP
	{
		get
		{
			return MPPLNAMJNOG;
		}
		set
		{
			MPPLNAMJNOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> INPCOFHJHIA => DBPDBDBKGKJ;

	[DebuggerNonUserCode]
	public int NBOCNKOEJOG
	{
		get
		{
			return BGMPEHBAIBC;
		}
		set
		{
			BGMPEHBAIBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFMLLFFDMOF
	{
		get
		{
			return FALAOHEEDDL;
		}
		set
		{
			FALAOHEEDDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DLOAGIMEPDF
	{
		get
		{
			return NHPIBFNCMLG;
		}
		set
		{
			NHPIBFNCMLG = value;
		}
	}

	[DebuggerNonUserCode]
	public string ALODDBLOHII
	{
		get
		{
			return PHDKBGBGMAP;
		}
		set
		{
			PHDKBGBGMAP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI GLGNFCLLIKL => BJLHMOBMAMJ;

	public JPKBLHJDOAI OLCEPMPOFGP => HPIGAGAJMOG;

	public JPKBLHJDOAI JPINLMMEIFF => NOGKAAPIKFP;

	public JPKBLHJDOAI DEANFICNIPE => OPPKDCCPGMG;

	public uint IIINOMNLMOI => MEAPJJCNAMJ;

	public string HKPFCJPBJHF => DFIBHFFIEDF;

	public uint NBKOHMKKJII => CHOEKEBCMEL;

	public string BBMNEBPFMPL => GLPNEBOOPKP;

	public RepeatedField<int> AFOODPIFHKD => INPCOFHJHIA;

	public int NPCGAPOLDOF => NBOCNKOEJOG;

	public uint JCIHGPDKJCM => NFMLLFFDMOF;

	public uint COABMBEAKKN => DLOAGIMEPDF;

	public string MODJLNFBHEH => ALODDBLOHII;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public void MergeFrom(PBBJJBLMJEA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CFBKIGCEBBL != null)
		{
			if (CFBKIGCEBBL == null)
			{
				CFBKIGCEBBL = new JPKBLHJDOAI();
			}
			BJLHMOBMAMJ.MergeFrom(FAGMGGJEEDO.BJLHMOBMAMJ);
		}
		if (FAGMGGJEEDO.PPBHICPMKMC != null)
		{
			if (PPBHICPMKMC == null)
			{
				PPBHICPMKMC = new JPKBLHJDOAI();
			}
			HPIGAGAJMOG.MergeFrom(FAGMGGJEEDO.HPIGAGAJMOG);
		}
		if (FAGMGGJEEDO.FCMHKGDNDBC != null)
		{
			if (FCMHKGDNDBC == null)
			{
				FCMHKGDNDBC = new JPKBLHJDOAI();
			}
			NOGKAAPIKFP.MergeFrom(FAGMGGJEEDO.NOGKAAPIKFP);
		}
		if (FAGMGGJEEDO.ENINANHHEOI != null)
		{
			if (ENINANHHEOI == null)
			{
				ENINANHHEOI = new JPKBLHJDOAI();
			}
			OPPKDCCPGMG.MergeFrom(FAGMGGJEEDO.OPPKDCCPGMG);
		}
		if (FAGMGGJEEDO.MEAPJJCNAMJ != 0)
		{
			MEAPJJCNAMJ = FAGMGGJEEDO.MEAPJJCNAMJ;
		}
		if (FAGMGGJEEDO.DFIBHFFIEDF.Length != 0)
		{
			DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
		}
		if (FAGMGGJEEDO.CHOEKEBCMEL != 0)
		{
			CHOEKEBCMEL = FAGMGGJEEDO.CHOEKEBCMEL;
		}
		if (FAGMGGJEEDO.GLPNEBOOPKP.Length != 0)
		{
			GLPNEBOOPKP = FAGMGGJEEDO.GLPNEBOOPKP;
		}
		DBPDBDBKGKJ.Add(FAGMGGJEEDO.DBPDBDBKGKJ);
		if (FAGMGGJEEDO.NBOCNKOEJOG != 0)
		{
			NBOCNKOEJOG = FAGMGGJEEDO.NBOCNKOEJOG;
		}
		if (FAGMGGJEEDO.NFMLLFFDMOF != 0)
		{
			NFMLLFFDMOF = FAGMGGJEEDO.NFMLLFFDMOF;
		}
		if (FAGMGGJEEDO.DLOAGIMEPDF != 0)
		{
			DLOAGIMEPDF = FAGMGGJEEDO.DLOAGIMEPDF;
		}
		if (FAGMGGJEEDO.ALODDBLOHII.Length != 0)
		{
			ALODDBLOHII = FAGMGGJEEDO.ALODDBLOHII;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PBBJJBLMJEA FAGMGGJEEDO)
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
		if (!object.Equals(BJLHMOBMAMJ, FAGMGGJEEDO.BJLHMOBMAMJ))
		{
			return false;
		}
		if (!object.Equals(HPIGAGAJMOG, FAGMGGJEEDO.HPIGAGAJMOG))
		{
			return false;
		}
		if (!object.Equals(NOGKAAPIKFP, FAGMGGJEEDO.NOGKAAPIKFP))
		{
			return false;
		}
		if (!object.Equals(OPPKDCCPGMG, FAGMGGJEEDO.OPPKDCCPGMG))
		{
			return false;
		}
		if (MEAPJJCNAMJ != FAGMGGJEEDO.MEAPJJCNAMJ)
		{
			return false;
		}
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (CHOEKEBCMEL != FAGMGGJEEDO.CHOEKEBCMEL)
		{
			return false;
		}
		if (GLPNEBOOPKP != FAGMGGJEEDO.GLPNEBOOPKP)
		{
			return false;
		}
		if (!DBPDBDBKGKJ.Equals(FAGMGGJEEDO.DBPDBDBKGKJ))
		{
			return false;
		}
		if (NBOCNKOEJOG != FAGMGGJEEDO.NBOCNKOEJOG)
		{
			return false;
		}
		if (NFMLLFFDMOF != FAGMGGJEEDO.NFMLLFFDMOF)
		{
			return false;
		}
		if (DLOAGIMEPDF != FAGMGGJEEDO.DLOAGIMEPDF)
		{
			return false;
		}
		if (ALODDBLOHII != FAGMGGJEEDO.ALODDBLOHII)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		return true;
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
		if (CFBKIGCEBBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BJLHMOBMAMJ);
		}
		if (PPBHICPMKMC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HPIGAGAJMOG);
		}
		if (FCMHKGDNDBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NOGKAAPIKFP);
		}
		if (ENINANHHEOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OPPKDCCPGMG);
		}
		if (MEAPJJCNAMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MEAPJJCNAMJ);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DFIBHFFIEDF);
		}
		if (CHOEKEBCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CHOEKEBCMEL);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(GLPNEBOOPKP);
		}
		DBPDBDBKGKJ.WriteTo(PIDKCNDGKEF, JMALJLBBFCL);
		if (NBOCNKOEJOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(NBOCNKOEJOG);
		}
		if (NFMLLFFDMOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NFMLLFFDMOF);
		}
		if (DLOAGIMEPDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(DLOAGIMEPDF);
		}
		if (ALODDBLOHII.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(ALODDBLOHII);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public PBBJJBLMJEA Clone()
	{
		return new PBBJJBLMJEA(this);
	}

	[DebuggerNonUserCode]
	public PBBJJBLMJEA()
	{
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (CFBKIGCEBBL == null)
				{
					CFBKIGCEBBL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CFBKIGCEBBL);
				break;
			case 34u:
				if (PPBHICPMKMC == null)
				{
					PPBHICPMKMC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PPBHICPMKMC);
				break;
			case 42u:
				if (FCMHKGDNDBC == null)
				{
					FCMHKGDNDBC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FCMHKGDNDBC);
				break;
			case 50u:
				if (ENINANHHEOI == null)
				{
					ENINANHHEOI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENINANHHEOI);
				break;
			case 56u:
				MEAPJJCNAMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				CHOEKEBCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				GLPNEBOOPKP = NJLELAOLJLP.ReadString();
				break;
			case 88u:
			case 90u:
				DBPDBDBKGKJ.AddEntriesFrom(NJLELAOLJLP, JMALJLBBFCL);
				break;
			case 96u:
				NBOCNKOEJOG = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				NFMLLFFDMOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				DLOAGIMEPDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				ALODDBLOHII = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (CFBKIGCEBBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJLHMOBMAMJ);
		}
		if (PPBHICPMKMC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HPIGAGAJMOG);
		}
		if (FCMHKGDNDBC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOGKAAPIKFP);
		}
		if (ENINANHHEOI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OPPKDCCPGMG);
		}
		if (MEAPJJCNAMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEAPJJCNAMJ);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFIBHFFIEDF);
		}
		if (CHOEKEBCMEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHOEKEBCMEL);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLPNEBOOPKP);
		}
		num += DBPDBDBKGKJ.CalculateSize(JMALJLBBFCL);
		if (NBOCNKOEJOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NBOCNKOEJOG);
		}
		if (NFMLLFFDMOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFMLLFFDMOF);
		}
		if (DLOAGIMEPDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLOAGIMEPDF);
		}
		if (ALODDBLOHII.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ALODDBLOHII);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBBJJBLMJEA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PBBJJBLMJEA(PBBJJBLMJEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BJLHMOBMAMJ = ((FAGMGGJEEDO.CFBKIGCEBBL != null) ? FAGMGGJEEDO.BJLHMOBMAMJ.Clone() : null);
		HPIGAGAJMOG = ((FAGMGGJEEDO.PPBHICPMKMC != null) ? FAGMGGJEEDO.HPIGAGAJMOG.Clone() : null);
		NOGKAAPIKFP = ((FAGMGGJEEDO.FCMHKGDNDBC != null) ? FAGMGGJEEDO.NOGKAAPIKFP.Clone() : null);
		OPPKDCCPGMG = ((FAGMGGJEEDO.ENINANHHEOI != null) ? FAGMGGJEEDO.OPPKDCCPGMG.Clone() : null);
		PLFIAOIHLJK = FAGMGGJEEDO.PLFIAOIHLJK;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		HMLIFLGHPCI = FAGMGGJEEDO.HMLIFLGHPCI;
		MPPLNAMJNOG = FAGMGGJEEDO.MPPLNAMJNOG;
		DBPDBDBKGKJ = FAGMGGJEEDO.DBPDBDBKGKJ.Clone();
		BGMPEHBAIBC = FAGMGGJEEDO.BGMPEHBAIBC;
		FALAOHEEDDL = FAGMGGJEEDO.FALAOHEEDDL;
		NHPIBFNCMLG = FAGMGGJEEDO.NHPIBFNCMLG;
		PHDKBGBGMAP = FAGMGGJEEDO.PHDKBGBGMAP;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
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
		if (CFBKIGCEBBL != null)
		{
			num ^= BJLHMOBMAMJ.GetHashCode();
		}
		if (PPBHICPMKMC != null)
		{
			num ^= HPIGAGAJMOG.GetHashCode();
		}
		if (FCMHKGDNDBC != null)
		{
			num ^= NOGKAAPIKFP.GetHashCode();
		}
		if (ENINANHHEOI != null)
		{
			num ^= OPPKDCCPGMG.GetHashCode();
		}
		if (MEAPJJCNAMJ != 0)
		{
			num ^= MEAPJJCNAMJ.GetHashCode();
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		if (CHOEKEBCMEL != 0)
		{
			num ^= CHOEKEBCMEL.GetHashCode();
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num ^= GLPNEBOOPKP.GetHashCode();
		}
		num ^= DBPDBDBKGKJ.GetHashCode();
		if (NBOCNKOEJOG != 0)
		{
			num ^= NBOCNKOEJOG.GetHashCode();
		}
		if (NFMLLFFDMOF != 0)
		{
			num ^= NFMLLFFDMOF.GetHashCode();
		}
		if (DLOAGIMEPDF != 0)
		{
			num ^= DLOAGIMEPDF.GetHashCode();
		}
		if (ALODDBLOHII.Length != 0)
		{
			num ^= ALODDBLOHII.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}
}
