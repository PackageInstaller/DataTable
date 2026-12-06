using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJCHAEBHHIM : FNJFJGIKAEC, IMessage<KJCHAEBHHIM>, IMessage, IEquatable<KJCHAEBHHIM>, IDeepCloneable<KJCHAEBHHIM>
{
	private static readonly MessageParser<KJCHAEBHHIM> MMNJJHHIGGP = new MessageParser<KJCHAEBHHIM>(() => new KJCHAEBHHIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int CILIMEJFIJD = 5;

	private uint GLIELKLMPMO;

	public const int LEDMKFNOLLP = 6;

	private uint NPACPFEEKAE;

	public const int IIKELDLOOFM = 7;

	private uint IHHBEMMENOH;

	public const int BBDJJICJJPA = 8;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 9;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 10;

	private int LJECEHADFGE;

	public const int BHFJEENIMAH = 11;

	private int BHDNJECHABP;

	public const int PFPBEEMBPMA = 12;

	private int KJMAHCLANJM;

	public const int CKOMCLJOJFI = 13;

	private int KGDMOLJLJHB;

	public const int HEJDNPFJAJD = 14;

	private static readonly FieldCodec<string> KDGDFGHDFGC = FieldCodec.ForString(114u);

	private readonly RepeatedField<string> OMGJGEFHFGD = new RepeatedField<string>();

	public const int MDCFIHIILLO = 15;

	private string LJKNFLPAMMN = "";

	[DebuggerNonUserCode]
	public static MessageParser<KJCHAEBHHIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FPJJABOICKC
	{
		get
		{
			return NPACPFEEKAE;
		}
		set
		{
			NPACPFEEKAE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public int OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public int AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public int HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[DebuggerNonUserCode]
	public int IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> BAAFFGEDLBK => OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public string CGLOBFDDGLJ
	{
		get
		{
			return LJKNFLPAMMN;
		}
		set
		{
			LJKNFLPAMMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint CKGCAOMHEGM => EJINJNLEOFD;

	public uint FLMKOCLGOBG => FPJJABOICKC;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public int KCPPDJDPNHJ => OKDAGLLAMKB;

	public int NMILCOEHABC => AEPHFEFIGGM;

	public int GGJKEBCKKLP => HEGBFAIENNA;

	public int DOFMPDKOKCL => IJIGKJONFIF;

	public RepeatedField<string> EMPMEEGDDMO => BAAFFGEDLBK;

	public string HDJGHIGNODI => CGLOBFDDGLJ;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (FPJJABOICKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPJJABOICKC);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJIGKJONFIF);
		}
		num += OMGJGEFHFGD.CalculateSize(KDGDFGHDFGC);
		if (CGLOBFDDGLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGLOBFDDGLJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (FPJJABOICKC != 0)
		{
			num ^= FPJJABOICKC.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
		}
		num ^= OMGJGEFHFGD.GetHashCode();
		if (CGLOBFDDGLJ.Length != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (FPJJABOICKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FPJJABOICKC);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(IJIGKJONFIF);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, KDGDFGHDFGC);
		if (CGLOBFDDGLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(CGLOBFDDGLJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KJCHAEBHHIM FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (FPJJABOICKC != FAGMGGJEEDO.FPJJABOICKC)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
		{
			return false;
		}
		if (!OMGJGEFHFGD.Equals(FAGMGGJEEDO.OMGJGEFHFGD))
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJCHAEBHHIM);
	}

	[DebuggerNonUserCode]
	public KJCHAEBHHIM Clone()
	{
		return new KJCHAEBHHIM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJCHAEBHHIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		if (FAGMGGJEEDO.FPJJABOICKC != 0)
		{
			FPJJABOICKC = FAGMGGJEEDO.FPJJABOICKC;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
		{
			OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
		}
		if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
		{
			AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
		}
		if (FAGMGGJEEDO.HEGBFAIENNA != 0)
		{
			HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
		}
		if (FAGMGGJEEDO.IJIGKJONFIF != 0)
		{
			IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
		}
		OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
		if (FAGMGGJEEDO.CGLOBFDDGLJ.Length != 0)
		{
			CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
		}
	}

	[DebuggerNonUserCode]
	public KJCHAEBHHIM()
	{
	}

	[DebuggerNonUserCode]
	public KJCHAEBHHIM(KJCHAEBHHIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		NPACPFEEKAE = FAGMGGJEEDO.NPACPFEEKAE;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 40u:
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FPJJABOICKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				HEGBFAIENNA = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				IJIGKJONFIF = NJLELAOLJLP.ReadInt32();
				break;
			case 114u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, KDGDFGHDFGC);
				break;
			case 122u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
