using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AICBAHBNFCN : FNJFJGIKAEC, IMessage<AICBAHBNFCN>, IMessage, IEquatable<AICBAHBNFCN>, IDeepCloneable<AICBAHBNFCN>
{
	private static readonly MessageParser<AICBAHBNFCN> MMNJJHHIGGP = new MessageParser<AICBAHBNFCN>(() => new AICBAHBNFCN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int KGHOGEHPGEE = 3;

	private uint HDNGFFGHIND;

	public const int ABCEPOFBEIH = 4;

	private uint AJONEAMODMK;

	public const int PNOPNIDNHGK = 5;

	private uint CPBPPIHKEIB;

	public const int KNPLGCJIAMO = 6;

	private uint FNBDIEJNGMI;

	public const int AMBODCICNPG = 7;

	private uint MHBHNPBPHFD;

	public const int HCNHKENMPMB = 8;

	private uint IKMLKLODJBN;

	public const int ANCKBDDLBAH = 9;

	private uint HCPDBCCPBPA;

	public const int GDLKLKILGIK = 10;

	private uint IGENEPFGOLO;

	public const int BHCPHIJPMGP = 11;

	private uint EEIIMPOAHMG;

	public const int IMILFAKIEPB = 12;

	private static readonly FieldCodec<uint> NKFGHAJHHBP = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> MBBFAFENKPK = new RepeatedField<uint>();

	public const int POPEHLAOHCA = 13;

	private uint JJKAMMPMMJE;

	[DebuggerNonUserCode]
	public static MessageParser<AICBAHBNFCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NLoungeNpcReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BMFFFBEEDDC
	{
		get
		{
			return HDNGFFGHIND;
		}
		set
		{
			HDNGFFGHIND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AAPNJICBKCI
	{
		get
		{
			return AJONEAMODMK;
		}
		set
		{
			AJONEAMODMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHGOKPONGBG
	{
		get
		{
			return CPBPPIHKEIB;
		}
		set
		{
			CPBPPIHKEIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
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

	[DebuggerNonUserCode]
	public uint OPOECBEMENE
	{
		get
		{
			return MHBHNPBPHFD;
		}
		set
		{
			MHBHNPBPHFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJCALJHKGOO
	{
		get
		{
			return IKMLKLODJBN;
		}
		set
		{
			IKMLKLODJBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCBFFNDEPMO
	{
		get
		{
			return IGENEPFGOLO;
		}
		set
		{
			IGENEPFGOLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBDLIDFLLNH
	{
		get
		{
			return EEIIMPOAHMG;
		}
		set
		{
			EEIIMPOAHMG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MJJHONPPOHP => MBBFAFENKPK;

	[DebuggerNonUserCode]
	public uint GHIGEIKAFKC
	{
		get
		{
			return JJKAMMPMMJE;
		}
		set
		{
			JJKAMMPMMJE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint BGMKNLFNFCO => BMFFFBEEDDC;

	public uint PHGAMHAPDKD => AAPNJICBKCI;

	public uint DOAKDMDCKPC => KHGOKPONGBG;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public uint AAJGDDPNAPM => OPOECBEMENE;

	public uint NIHKADALOKM => BJCALJHKGOO;

	public uint IJGFEIPLPLK => PGGIPMNNIKI;

	public uint GAPEPLJMCAB => MCBFFNDEPMO;

	public uint PBFCPJFAAJP => LBDLIDFLLNH;

	public RepeatedField<uint> JPLKKNLBBNO => MJJHONPPOHP;

	public uint GHGJIJJCIDM => GHIGEIKAFKC;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (BMFFFBEEDDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMFFFBEEDDC);
		}
		if (AAPNJICBKCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AAPNJICBKCI);
		}
		if (KHGOKPONGBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHGOKPONGBG);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (OPOECBEMENE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPOECBEMENE);
		}
		if (BJCALJHKGOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJCALJHKGOO);
		}
		if (PGGIPMNNIKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGGIPMNNIKI);
		}
		if (MCBFFNDEPMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCBFFNDEPMO);
		}
		if (LBDLIDFLLNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBDLIDFLLNH);
		}
		num += MBBFAFENKPK.CalculateSize(NKFGHAJHHBP);
		if (GHIGEIKAFKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHIGEIKAFKC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AICBAHBNFCN FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (BMFFFBEEDDC != FAGMGGJEEDO.BMFFFBEEDDC)
		{
			return false;
		}
		if (AAPNJICBKCI != FAGMGGJEEDO.AAPNJICBKCI)
		{
			return false;
		}
		if (KHGOKPONGBG != FAGMGGJEEDO.KHGOKPONGBG)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OPOECBEMENE != FAGMGGJEEDO.OPOECBEMENE)
		{
			return false;
		}
		if (BJCALJHKGOO != FAGMGGJEEDO.BJCALJHKGOO)
		{
			return false;
		}
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
		{
			return false;
		}
		if (MCBFFNDEPMO != FAGMGGJEEDO.MCBFFNDEPMO)
		{
			return false;
		}
		if (LBDLIDFLLNH != FAGMGGJEEDO.LBDLIDFLLNH)
		{
			return false;
		}
		if (!MBBFAFENKPK.Equals(FAGMGGJEEDO.MBBFAFENKPK))
		{
			return false;
		}
		if (GHIGEIKAFKC != FAGMGGJEEDO.GHIGEIKAFKC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AICBAHBNFCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.BMFFFBEEDDC != 0)
			{
				BMFFFBEEDDC = FAGMGGJEEDO.BMFFFBEEDDC;
			}
			if (FAGMGGJEEDO.AAPNJICBKCI != 0)
			{
				AAPNJICBKCI = FAGMGGJEEDO.AAPNJICBKCI;
			}
			if (FAGMGGJEEDO.KHGOKPONGBG != 0)
			{
				KHGOKPONGBG = FAGMGGJEEDO.KHGOKPONGBG;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.OPOECBEMENE != 0)
			{
				OPOECBEMENE = FAGMGGJEEDO.OPOECBEMENE;
			}
			if (FAGMGGJEEDO.BJCALJHKGOO != 0)
			{
				BJCALJHKGOO = FAGMGGJEEDO.BJCALJHKGOO;
			}
			if (FAGMGGJEEDO.PGGIPMNNIKI != 0)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			if (FAGMGGJEEDO.MCBFFNDEPMO != 0)
			{
				MCBFFNDEPMO = FAGMGGJEEDO.MCBFFNDEPMO;
			}
			if (FAGMGGJEEDO.LBDLIDFLLNH != 0)
			{
				LBDLIDFLLNH = FAGMGGJEEDO.LBDLIDFLLNH;
			}
			MBBFAFENKPK.Add(FAGMGGJEEDO.MBBFAFENKPK);
			if (FAGMGGJEEDO.GHIGEIKAFKC != 0)
			{
				GHIGEIKAFKC = FAGMGGJEEDO.GHIGEIKAFKC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AICBAHBNFCN);
	}

	[DebuggerNonUserCode]
	public AICBAHBNFCN(AICBAHBNFCN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		HDNGFFGHIND = FAGMGGJEEDO.HDNGFFGHIND;
		AJONEAMODMK = FAGMGGJEEDO.AJONEAMODMK;
		CPBPPIHKEIB = FAGMGGJEEDO.CPBPPIHKEIB;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		MHBHNPBPHFD = FAGMGGJEEDO.MHBHNPBPHFD;
		IKMLKLODJBN = FAGMGGJEEDO.IKMLKLODJBN;
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		IGENEPFGOLO = FAGMGGJEEDO.IGENEPFGOLO;
		EEIIMPOAHMG = FAGMGGJEEDO.EEIIMPOAHMG;
		MBBFAFENKPK = FAGMGGJEEDO.MBBFAFENKPK.Clone();
		JJKAMMPMMJE = FAGMGGJEEDO.JJKAMMPMMJE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BMFFFBEEDDC != 0)
		{
			num ^= BMFFFBEEDDC.GetHashCode();
		}
		if (AAPNJICBKCI != 0)
		{
			num ^= AAPNJICBKCI.GetHashCode();
		}
		if (KHGOKPONGBG != 0)
		{
			num ^= KHGOKPONGBG.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OPOECBEMENE != 0)
		{
			num ^= OPOECBEMENE.GetHashCode();
		}
		if (BJCALJHKGOO != 0)
		{
			num ^= BJCALJHKGOO.GetHashCode();
		}
		if (PGGIPMNNIKI != 0)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		if (MCBFFNDEPMO != 0)
		{
			num ^= MCBFFNDEPMO.GetHashCode();
		}
		if (LBDLIDFLLNH != 0)
		{
			num ^= LBDLIDFLLNH.GetHashCode();
		}
		num ^= MBBFAFENKPK.GetHashCode();
		if (GHIGEIKAFKC != 0)
		{
			num ^= GHIGEIKAFKC.GetHashCode();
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (BMFFFBEEDDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BMFFFBEEDDC);
		}
		if (AAPNJICBKCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AAPNJICBKCI);
		}
		if (KHGOKPONGBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KHGOKPONGBG);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (OPOECBEMENE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OPOECBEMENE);
		}
		if (BJCALJHKGOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BJCALJHKGOO);
		}
		if (PGGIPMNNIKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PGGIPMNNIKI);
		}
		if (MCBFFNDEPMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MCBFFNDEPMO);
		}
		if (LBDLIDFLLNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LBDLIDFLLNH);
		}
		MBBFAFENKPK.WriteTo(PIDKCNDGKEF, NKFGHAJHHBP);
		if (GHIGEIKAFKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(GHIGEIKAFKC);
		}
	}

	[DebuggerNonUserCode]
	public AICBAHBNFCN()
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				BMFFFBEEDDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AAPNJICBKCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KHGOKPONGBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OPOECBEMENE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BJCALJHKGOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PGGIPMNNIKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MCBFFNDEPMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				LBDLIDFLLNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				MBBFAFENKPK.AddEntriesFrom(NJLELAOLJLP, NKFGHAJHHBP);
				break;
			case 104u:
				GHIGEIKAFKC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AICBAHBNFCN Clone()
	{
		return new AICBAHBNFCN(this);
	}
}
