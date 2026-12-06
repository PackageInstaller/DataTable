using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BCIDMEPMAIE : FNJFJGIKAEC, IMessage<BCIDMEPMAIE>, IMessage, IEquatable<BCIDMEPMAIE>, IDeepCloneable<BCIDMEPMAIE>
{
	private static readonly MessageParser<BCIDMEPMAIE> MMNJJHHIGGP = new MessageParser<BCIDMEPMAIE>(() => new BCIDMEPMAIE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LHMJGOPOMOJ = 2;

	private uint OEGBMAMAHHB;

	public const int MNJFAMFLFJI = 3;

	private uint JBKDNAAEPKF;

	public const int BFEKECMOGIM = 4;

	private uint HNNNJNLJHGA;

	public const int LBOEILIMDPF = 5;

	private uint OMBGEHLFAGA;

	public const int OOKHANDLPJC = 6;

	private uint CMPPJJPODLC;

	public const int APMGEKPKAHF = 7;

	private uint KDHPKJJFKPD;

	public const int PFIGEIAOBIO = 8;

	private uint EKEIANDLIKC;

	public const int JNMAGIFDFFC = 9;

	private uint GLBELMNIHJG;

	public const int CKKPGGIMGIP = 10;

	private uint CIMHEKMGEKO;

	public const int IOMHOLABMOE = 11;

	private uint ENKMEMLNODL;

	public const int GIGHKDBBPIC = 12;

	private uint HPCEFIPCGLK;

	public const int NCKEKKBBDOJ = 13;

	private uint AOBJABBFKBH;

	public const int POODKOGAACN = 14;

	private uint DGAIBHAMPPH;

	[DebuggerNonUserCode]
	public static MessageParser<BCIDMEPMAIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemAudioReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GCOMOELLLIF
	{
		get
		{
			return OEGBMAMAHHB;
		}
		set
		{
			OEGBMAMAHHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJBDNEOOOBL
	{
		get
		{
			return JBKDNAAEPKF;
		}
		set
		{
			JBKDNAAEPKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPMMILICPHG
	{
		get
		{
			return HNNNJNLJHGA;
		}
		set
		{
			HNNNJNLJHGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLLMDJIMHBK
	{
		get
		{
			return OMBGEHLFAGA;
		}
		set
		{
			OMBGEHLFAGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOOEFFBJFDK
	{
		get
		{
			return CMPPJJPODLC;
		}
		set
		{
			CMPPJJPODLC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICIAGOEBPPD
	{
		get
		{
			return KDHPKJJFKPD;
		}
		set
		{
			KDHPKJJFKPD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LPCPGKDEKFB
	{
		get
		{
			return EKEIANDLIKC;
		}
		set
		{
			EKEIANDLIKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJEDODFHKPJ
	{
		get
		{
			return GLBELMNIHJG;
		}
		set
		{
			GLBELMNIHJG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ONBLMBBMPLD
	{
		get
		{
			return CIMHEKMGEKO;
		}
		set
		{
			CIMHEKMGEKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPNNLHEOGGL
	{
		get
		{
			return ENKMEMLNODL;
		}
		set
		{
			ENKMEMLNODL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFBBBBHICIN
	{
		get
		{
			return HPCEFIPCGLK;
		}
		set
		{
			HPCEFIPCGLK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HOPHEDCGGAK
	{
		get
		{
			return AOBJABBFKBH;
		}
		set
		{
			AOBJABBFKBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JNGBBFLNKAI
	{
		get
		{
			return DGAIBHAMPPH;
		}
		set
		{
			DGAIBHAMPPH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EPPGFNADOHI => GCOMOELLLIF;

	public uint LMGFHGMABEJ => EJBDNEOOOBL;

	public uint EONIFBDAIKG => JPMMILICPHG;

	public uint PDADLEONFAB => PLLMDJIMHBK;

	public uint IJBNNHBLMGB => MOOEFFBJFDK;

	public uint ELHIACNDBBO => ICIAGOEBPPD;

	public uint PBGLCKCOBPF => LPCPGKDEKFB;

	public uint DJDLBGHLPDJ => FJEDODFHKPJ;

	public uint KCJJCNHDPAJ => ONBLMBBMPLD;

	public uint LLMCJLMJCFI => DPNNLHEOGGL;

	public uint MIIPANBPAFK => NFBBBBHICIN;

	public uint COIJFALPIFA => HOPHEDCGGAK;

	public uint JLPHJAJFFIP => JNGBBFLNKAI;

	[DebuggerNonUserCode]
	public BCIDMEPMAIE Clone()
	{
		return new BCIDMEPMAIE(this);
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
				GCOMOELLLIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EJBDNEOOOBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JPMMILICPHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PLLMDJIMHBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MOOEFFBJFDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ICIAGOEBPPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LPCPGKDEKFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FJEDODFHKPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ONBLMBBMPLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				DPNNLHEOGGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NFBBBBHICIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				HOPHEDCGGAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				JNGBBFLNKAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GCOMOELLLIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GCOMOELLLIF);
		}
		if (EJBDNEOOOBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EJBDNEOOOBL);
		}
		if (JPMMILICPHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPMMILICPHG);
		}
		if (PLLMDJIMHBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PLLMDJIMHBK);
		}
		if (MOOEFFBJFDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MOOEFFBJFDK);
		}
		if (ICIAGOEBPPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ICIAGOEBPPD);
		}
		if (LPCPGKDEKFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LPCPGKDEKFB);
		}
		if (FJEDODFHKPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FJEDODFHKPJ);
		}
		if (ONBLMBBMPLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ONBLMBBMPLD);
		}
		if (DPNNLHEOGGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DPNNLHEOGGL);
		}
		if (NFBBBBHICIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NFBBBBHICIN);
		}
		if (HOPHEDCGGAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(HOPHEDCGGAK);
		}
		if (JNGBBFLNKAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(JNGBBFLNKAI);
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
		if (GCOMOELLLIF != 0)
		{
			num ^= GCOMOELLLIF.GetHashCode();
		}
		if (EJBDNEOOOBL != 0)
		{
			num ^= EJBDNEOOOBL.GetHashCode();
		}
		if (JPMMILICPHG != 0)
		{
			num ^= JPMMILICPHG.GetHashCode();
		}
		if (PLLMDJIMHBK != 0)
		{
			num ^= PLLMDJIMHBK.GetHashCode();
		}
		if (MOOEFFBJFDK != 0)
		{
			num ^= MOOEFFBJFDK.GetHashCode();
		}
		if (ICIAGOEBPPD != 0)
		{
			num ^= ICIAGOEBPPD.GetHashCode();
		}
		if (LPCPGKDEKFB != 0)
		{
			num ^= LPCPGKDEKFB.GetHashCode();
		}
		if (FJEDODFHKPJ != 0)
		{
			num ^= FJEDODFHKPJ.GetHashCode();
		}
		if (ONBLMBBMPLD != 0)
		{
			num ^= ONBLMBBMPLD.GetHashCode();
		}
		if (DPNNLHEOGGL != 0)
		{
			num ^= DPNNLHEOGGL.GetHashCode();
		}
		if (NFBBBBHICIN != 0)
		{
			num ^= NFBBBBHICIN.GetHashCode();
		}
		if (HOPHEDCGGAK != 0)
		{
			num ^= HOPHEDCGGAK.GetHashCode();
		}
		if (JNGBBFLNKAI != 0)
		{
			num ^= JNGBBFLNKAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCIDMEPMAIE);
	}

	[DebuggerNonUserCode]
	public bool Equals(BCIDMEPMAIE FAGMGGJEEDO)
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
		if (GCOMOELLLIF != FAGMGGJEEDO.GCOMOELLLIF)
		{
			return false;
		}
		if (EJBDNEOOOBL != FAGMGGJEEDO.EJBDNEOOOBL)
		{
			return false;
		}
		if (JPMMILICPHG != FAGMGGJEEDO.JPMMILICPHG)
		{
			return false;
		}
		if (PLLMDJIMHBK != FAGMGGJEEDO.PLLMDJIMHBK)
		{
			return false;
		}
		if (MOOEFFBJFDK != FAGMGGJEEDO.MOOEFFBJFDK)
		{
			return false;
		}
		if (ICIAGOEBPPD != FAGMGGJEEDO.ICIAGOEBPPD)
		{
			return false;
		}
		if (LPCPGKDEKFB != FAGMGGJEEDO.LPCPGKDEKFB)
		{
			return false;
		}
		if (FJEDODFHKPJ != FAGMGGJEEDO.FJEDODFHKPJ)
		{
			return false;
		}
		if (ONBLMBBMPLD != FAGMGGJEEDO.ONBLMBBMPLD)
		{
			return false;
		}
		if (DPNNLHEOGGL != FAGMGGJEEDO.DPNNLHEOGGL)
		{
			return false;
		}
		if (NFBBBBHICIN != FAGMGGJEEDO.NFBBBBHICIN)
		{
			return false;
		}
		if (HOPHEDCGGAK != FAGMGGJEEDO.HOPHEDCGGAK)
		{
			return false;
		}
		if (JNGBBFLNKAI != FAGMGGJEEDO.JNGBBFLNKAI)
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
	public BCIDMEPMAIE(BCIDMEPMAIE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OEGBMAMAHHB = FAGMGGJEEDO.OEGBMAMAHHB;
		JBKDNAAEPKF = FAGMGGJEEDO.JBKDNAAEPKF;
		HNNNJNLJHGA = FAGMGGJEEDO.HNNNJNLJHGA;
		OMBGEHLFAGA = FAGMGGJEEDO.OMBGEHLFAGA;
		CMPPJJPODLC = FAGMGGJEEDO.CMPPJJPODLC;
		KDHPKJJFKPD = FAGMGGJEEDO.KDHPKJJFKPD;
		EKEIANDLIKC = FAGMGGJEEDO.EKEIANDLIKC;
		GLBELMNIHJG = FAGMGGJEEDO.GLBELMNIHJG;
		CIMHEKMGEKO = FAGMGGJEEDO.CIMHEKMGEKO;
		ENKMEMLNODL = FAGMGGJEEDO.ENKMEMLNODL;
		HPCEFIPCGLK = FAGMGGJEEDO.HPCEFIPCGLK;
		AOBJABBFKBH = FAGMGGJEEDO.AOBJABBFKBH;
		DGAIBHAMPPH = FAGMGGJEEDO.DGAIBHAMPPH;
	}

	[DebuggerNonUserCode]
	public BCIDMEPMAIE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BCIDMEPMAIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GCOMOELLLIF != 0)
			{
				GCOMOELLLIF = FAGMGGJEEDO.GCOMOELLLIF;
			}
			if (FAGMGGJEEDO.EJBDNEOOOBL != 0)
			{
				EJBDNEOOOBL = FAGMGGJEEDO.EJBDNEOOOBL;
			}
			if (FAGMGGJEEDO.JPMMILICPHG != 0)
			{
				JPMMILICPHG = FAGMGGJEEDO.JPMMILICPHG;
			}
			if (FAGMGGJEEDO.PLLMDJIMHBK != 0)
			{
				PLLMDJIMHBK = FAGMGGJEEDO.PLLMDJIMHBK;
			}
			if (FAGMGGJEEDO.MOOEFFBJFDK != 0)
			{
				MOOEFFBJFDK = FAGMGGJEEDO.MOOEFFBJFDK;
			}
			if (FAGMGGJEEDO.ICIAGOEBPPD != 0)
			{
				ICIAGOEBPPD = FAGMGGJEEDO.ICIAGOEBPPD;
			}
			if (FAGMGGJEEDO.LPCPGKDEKFB != 0)
			{
				LPCPGKDEKFB = FAGMGGJEEDO.LPCPGKDEKFB;
			}
			if (FAGMGGJEEDO.FJEDODFHKPJ != 0)
			{
				FJEDODFHKPJ = FAGMGGJEEDO.FJEDODFHKPJ;
			}
			if (FAGMGGJEEDO.ONBLMBBMPLD != 0)
			{
				ONBLMBBMPLD = FAGMGGJEEDO.ONBLMBBMPLD;
			}
			if (FAGMGGJEEDO.DPNNLHEOGGL != 0)
			{
				DPNNLHEOGGL = FAGMGGJEEDO.DPNNLHEOGGL;
			}
			if (FAGMGGJEEDO.NFBBBBHICIN != 0)
			{
				NFBBBBHICIN = FAGMGGJEEDO.NFBBBBHICIN;
			}
			if (FAGMGGJEEDO.HOPHEDCGGAK != 0)
			{
				HOPHEDCGGAK = FAGMGGJEEDO.HOPHEDCGGAK;
			}
			if (FAGMGGJEEDO.JNGBBFLNKAI != 0)
			{
				JNGBBFLNKAI = FAGMGGJEEDO.JNGBBFLNKAI;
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
		if (GCOMOELLLIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCOMOELLLIF);
		}
		if (EJBDNEOOOBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJBDNEOOOBL);
		}
		if (JPMMILICPHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPMMILICPHG);
		}
		if (PLLMDJIMHBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLLMDJIMHBK);
		}
		if (MOOEFFBJFDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOOEFFBJFDK);
		}
		if (ICIAGOEBPPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICIAGOEBPPD);
		}
		if (LPCPGKDEKFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCPGKDEKFB);
		}
		if (FJEDODFHKPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJEDODFHKPJ);
		}
		if (ONBLMBBMPLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONBLMBBMPLD);
		}
		if (DPNNLHEOGGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPNNLHEOGGL);
		}
		if (NFBBBBHICIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFBBBBHICIN);
		}
		if (HOPHEDCGGAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOPHEDCGGAK);
		}
		if (JNGBBFLNKAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNGBBFLNKAI);
		}
		return num;
	}
}
