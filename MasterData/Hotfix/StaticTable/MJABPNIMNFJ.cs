using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJABPNIMNFJ : FNJFJGIKAEC, IMessage<MJABPNIMNFJ>, IMessage, IEquatable<MJABPNIMNFJ>, IDeepCloneable<MJABPNIMNFJ>
{
	private static readonly MessageParser<MJABPNIMNFJ> MMNJJHHIGGP = new MessageParser<MJABPNIMNFJ>(() => new MJABPNIMNFJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FNODKMEILHA = 2;

	private uint NMCEODOLEKK;

	public const int BNKKNAFEJLO = 3;

	private uint ICFBKCJAPOK;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HIAOEBLILGI = 6;

	private uint BHLNOLNPFAI;

	public const int JKLEDCAFCJB = 7;

	private uint DKCPFLLHLAL;

	public const int LCEHGIOAGHE = 8;

	private uint CCPNOJPGNDI;

	public const int GGDPGAONKAO = 9;

	private uint AJMIOMJCKMH;

	public const int KDNDIOKOEIB = 10;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int NEGPJBDCHIN = 11;

	private string CEKMLFILJKH = "";

	public const int HCBEIFJLLCI = 12;

	private uint EABNMCPDGED;

	[DebuggerNonUserCode]
	public static MessageParser<MJABPNIMNFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2DifficultyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JODEHDHNCBK
	{
		get
		{
			return NMCEODOLEKK;
		}
		set
		{
			NMCEODOLEKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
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
	public uint JELGCODAICC
	{
		get
		{
			return BHLNOLNPFAI;
		}
		set
		{
			BHLNOLNPFAI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIHHAEEDEGI
	{
		get
		{
			return DKCPFLLHLAL;
		}
		set
		{
			DKCPFLLHLAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLBLCMNCHPF
	{
		get
		{
			return CCPNOJPGNDI;
		}
		set
		{
			CCPNOJPGNDI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EFLPBAFKCNO
	{
		get
		{
			return AJMIOMJCKMH;
		}
		set
		{
			AJMIOMJCKMH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public string EINFKHNPIFB
	{
		get
		{
			return CEKMLFILJKH;
		}
		set
		{
			CEKMLFILJKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PMKIDLDLLGG
	{
		get
		{
			return EABNMCPDGED;
		}
		set
		{
			EABNMCPDGED = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OCEIMFDPMDO => JODEHDHNCBK;

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint BEHMKEPMCJI => JELGCODAICC;

	public uint PDHMIFOADMN => MIHHAEEDEGI;

	public uint KKMMIFGPHDN => PLBLCMNCHPF;

	public uint CNOINAKEJBH => EFLPBAFKCNO;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public string LCOCDNFBOOB => EINFKHNPIFB;

	public uint CKKJHFLBMDM => PMKIDLDLLGG;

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
				JODEHDHNCBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 48u:
				JELGCODAICC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MIHHAEEDEGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PLBLCMNCHPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EFLPBAFKCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 90u:
				EINFKHNPIFB = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				PMKIDLDLLGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJABPNIMNFJ);
	}

	[DebuggerNonUserCode]
	public MJABPNIMNFJ(MJABPNIMNFJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NMCEODOLEKK = FAGMGGJEEDO.NMCEODOLEKK;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		BHLNOLNPFAI = FAGMGGJEEDO.BHLNOLNPFAI;
		DKCPFLLHLAL = FAGMGGJEEDO.DKCPFLLHLAL;
		CCPNOJPGNDI = FAGMGGJEEDO.CCPNOJPGNDI;
		AJMIOMJCKMH = FAGMGGJEEDO.AJMIOMJCKMH;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		CEKMLFILJKH = FAGMGGJEEDO.CEKMLFILJKH;
		EABNMCPDGED = FAGMGGJEEDO.EABNMCPDGED;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJABPNIMNFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JODEHDHNCBK != 0)
		{
			JODEHDHNCBK = FAGMGGJEEDO.JODEHDHNCBK;
		}
		if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
		{
			KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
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
		if (FAGMGGJEEDO.JELGCODAICC != 0)
		{
			JELGCODAICC = FAGMGGJEEDO.JELGCODAICC;
		}
		if (FAGMGGJEEDO.MIHHAEEDEGI != 0)
		{
			MIHHAEEDEGI = FAGMGGJEEDO.MIHHAEEDEGI;
		}
		if (FAGMGGJEEDO.PLBLCMNCHPF != 0)
		{
			PLBLCMNCHPF = FAGMGGJEEDO.PLBLCMNCHPF;
		}
		if (FAGMGGJEEDO.EFLPBAFKCNO != 0)
		{
			EFLPBAFKCNO = FAGMGGJEEDO.EFLPBAFKCNO;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.EINFKHNPIFB.Length != 0)
		{
			EINFKHNPIFB = FAGMGGJEEDO.EINFKHNPIFB;
		}
		if (FAGMGGJEEDO.PMKIDLDLLGG != 0)
		{
			PMKIDLDLLGG = FAGMGGJEEDO.PMKIDLDLLGG;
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
		if (JODEHDHNCBK != 0)
		{
			num ^= JODEHDHNCBK.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (JELGCODAICC != 0)
		{
			num ^= JELGCODAICC.GetHashCode();
		}
		if (MIHHAEEDEGI != 0)
		{
			num ^= MIHHAEEDEGI.GetHashCode();
		}
		if (PLBLCMNCHPF != 0)
		{
			num ^= PLBLCMNCHPF.GetHashCode();
		}
		if (EFLPBAFKCNO != 0)
		{
			num ^= EFLPBAFKCNO.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (EINFKHNPIFB.Length != 0)
		{
			num ^= EINFKHNPIFB.GetHashCode();
		}
		if (PMKIDLDLLGG != 0)
		{
			num ^= PMKIDLDLLGG.GetHashCode();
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
		if (JODEHDHNCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODEHDHNCBK);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (JELGCODAICC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JELGCODAICC);
		}
		if (MIHHAEEDEGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIHHAEEDEGI);
		}
		if (PLBLCMNCHPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLBLCMNCHPF);
		}
		if (EFLPBAFKCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFLPBAFKCNO);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (EINFKHNPIFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EINFKHNPIFB);
		}
		if (PMKIDLDLLGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKIDLDLLGG);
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
		if (JODEHDHNCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JODEHDHNCBK);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (JELGCODAICC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JELGCODAICC);
		}
		if (MIHHAEEDEGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MIHHAEEDEGI);
		}
		if (PLBLCMNCHPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PLBLCMNCHPF);
		}
		if (EFLPBAFKCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EFLPBAFKCNO);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (EINFKHNPIFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(EINFKHNPIFB);
		}
		if (PMKIDLDLLGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PMKIDLDLLGG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MJABPNIMNFJ FAGMGGJEEDO)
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
		if (JODEHDHNCBK != FAGMGGJEEDO.JODEHDHNCBK)
		{
			return false;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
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
		if (JELGCODAICC != FAGMGGJEEDO.JELGCODAICC)
		{
			return false;
		}
		if (MIHHAEEDEGI != FAGMGGJEEDO.MIHHAEEDEGI)
		{
			return false;
		}
		if (PLBLCMNCHPF != FAGMGGJEEDO.PLBLCMNCHPF)
		{
			return false;
		}
		if (EFLPBAFKCNO != FAGMGGJEEDO.EFLPBAFKCNO)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (EINFKHNPIFB != FAGMGGJEEDO.EINFKHNPIFB)
		{
			return false;
		}
		if (PMKIDLDLLGG != FAGMGGJEEDO.PMKIDLDLLGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MJABPNIMNFJ()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MJABPNIMNFJ Clone()
	{
		return new MJABPNIMNFJ(this);
	}
}
