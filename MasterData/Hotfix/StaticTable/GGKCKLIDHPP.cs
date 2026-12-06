using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGKCKLIDHPP : FNJFJGIKAEC, IMessage<GGKCKLIDHPP>, IMessage, IEquatable<GGKCKLIDHPP>, IDeepCloneable<GGKCKLIDHPP>
{
	private static readonly MessageParser<GGKCKLIDHPP> MMNJJHHIGGP = new MessageParser<GGKCKLIDHPP>(() => new GGKCKLIDHPP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HJBJNINBLDH = 2;

	private uint CKJADDOFCEI;

	public const int KOBEAFDDOPA = 3;

	private uint IPMGCLLFHNJ;

	public const int AANJECNLAHO = 4;

	private uint NCDFLMIEHIG;

	public const int EIPBHFMPMDI = 5;

	private uint FCKMNOINKFO;

	public const int DLJPHHIFAEM = 6;

	private uint CGDKPIPLKMF;

	public const int JGBKCDDACBN = 7;

	private string IABHDFGEIKK = "";

	public const int DNOFFIMNANN = 8;

	private uint LDDAJOANOFE;

	public const int OGMOJNNENIC = 9;

	private static readonly MapField<uint, uint>.Codec INICDFEEGNL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> FFBJOPNKOIH = new MapField<uint, uint>();

	public const int DLBHLKIDKLN = 10;

	private uint IJAKLBKBCAA;

	public const int KJPAIFDOJHO = 11;

	private uint HGCAKJEPAIN;

	public const int BOPMBCCNOHL = 12;

	private JPKBLHJDOAI JKMKBHJKLKF;

	public const int FIPPJLNGBLK = 13;

	private JPKBLHJDOAI GOFLCMHHJFJ;

	public const int COOCALLNAJN = 14;

	private JPKBLHJDOAI DBNEBOAKDFD;

	public const int COKEFKMAEED = 15;

	private string INHKHJHLFGH = "";

	public const int CPHKEINOPMA = 16;

	private JPKBLHJDOAI NBHPKCKFIOI;

	public const int MHCJOJIKCNA = 17;

	private string PLFIAOIHLJK = "";

	[DebuggerNonUserCode]
	public static MessageParser<GGKCKLIDHPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonTalentNodeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFEKGHBPMJC
	{
		get
		{
			return CKJADDOFCEI;
		}
		set
		{
			CKJADDOFCEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPLHHPDKJNG
	{
		get
		{
			return IPMGCLLFHNJ;
		}
		set
		{
			IPMGCLLFHNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JGJGOCGDKLI
	{
		get
		{
			return NCDFLMIEHIG;
		}
		set
		{
			NCDFLMIEHIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOODIJJGNPB
	{
		get
		{
			return FCKMNOINKFO;
		}
		set
		{
			FCKMNOINKFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[DebuggerNonUserCode]
	public string OJCCLPHJJGB
	{
		get
		{
			return IABHDFGEIKK;
		}
		set
		{
			IABHDFGEIKK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ANDJIDGGKCO
	{
		get
		{
			return LDDAJOANOFE;
		}
		set
		{
			LDDAJOANOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MFLGAMGFFAL => FFBJOPNKOIH;

	[DebuggerNonUserCode]
	public uint MBPJJANHNBI
	{
		get
		{
			return IJAKLBKBCAA;
		}
		set
		{
			IJAKLBKBCAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PKKFIJEJBLB
	{
		get
		{
			return HGCAKJEPAIN;
		}
		set
		{
			HGCAKJEPAIN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KBECOHNLADG
	{
		get
		{
			return JKMKBHJKLKF;
		}
		set
		{
			JKMKBHJKLKF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KCMMMOBEFAA
	{
		get
		{
			return GOFLCMHHJFJ;
		}
		set
		{
			GOFLCMHHJFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DLOMCPNPKPL
	{
		get
		{
			return DBNEBOAKDFD;
		}
		set
		{
			DBNEBOAKDFD = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKKGFNKMKEH
	{
		get
		{
			return INHKHJHLFGH;
		}
		set
		{
			INHKHJHLFGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BPDBEANFOED
	{
		get
		{
			return NBHPKCKFIOI;
		}
		set
		{
			NBHPKCKFIOI = value;
		}
	}

	[DebuggerNonUserCode]
	public string MEAPJJCNAMJ
	{
		get
		{
			return PLFIAOIHLJK;
		}
		set
		{
			PLFIAOIHLJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EBJPGAIJMPF => FFEKGHBPMJC;

	public uint AGJDIIGPEPE => DPLHHPDKJNG;

	public uint OABIGPOECAM => JGJGOCGDKLI;

	public uint KKOLAKHIGDP => MOODIJJGNPB;

	public uint HFBGFMCKKFO => IHAAMANEKNM;

	public string ICMBLMOGINJ => OJCCLPHJJGB;

	public uint BPIMMMILAEC => ANDJIDGGKCO;

	public MapField<uint, uint> IMEAODHGMCO => MFLGAMGFFAL;

	public uint ELHGIHEDDJJ => MBPJJANHNBI;

	public uint PKDHLBAIBFK => PKKFIJEJBLB;

	public JPKBLHJDOAI IBHBPMOFIBF => KBECOHNLADG;

	public JPKBLHJDOAI ELPJJKIHGKB => KCMMMOBEFAA;

	public JPKBLHJDOAI GHBEIHIBKEA => DLOMCPNPKPL;

	public string AEBKKCMDGII => EKKGFNKMKEH;

	public JPKBLHJDOAI HMBHHBPCHIP => BPDBEANFOED;

	public string IIINOMNLMOI => MEAPJJCNAMJ;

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
				FFEKGHBPMJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DPLHHPDKJNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JGJGOCGDKLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MOODIJJGNPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OJCCLPHJJGB = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				ANDJIDGGKCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				FFBJOPNKOIH.AddEntriesFrom(NJLELAOLJLP, INICDFEEGNL);
				break;
			case 80u:
				MBPJJANHNBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PKKFIJEJBLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (JKMKBHJKLKF == null)
				{
					JKMKBHJKLKF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JKMKBHJKLKF);
				break;
			case 106u:
				if (GOFLCMHHJFJ == null)
				{
					GOFLCMHHJFJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GOFLCMHHJFJ);
				break;
			case 114u:
				if (DBNEBOAKDFD == null)
				{
					DBNEBOAKDFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DBNEBOAKDFD);
				break;
			case 122u:
				EKKGFNKMKEH = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				if (NBHPKCKFIOI == null)
				{
					NBHPKCKFIOI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NBHPKCKFIOI);
				break;
			case 138u:
				MEAPJJCNAMJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGKCKLIDHPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FFEKGHBPMJC != 0)
		{
			FFEKGHBPMJC = FAGMGGJEEDO.FFEKGHBPMJC;
		}
		if (FAGMGGJEEDO.DPLHHPDKJNG != 0)
		{
			DPLHHPDKJNG = FAGMGGJEEDO.DPLHHPDKJNG;
		}
		if (FAGMGGJEEDO.JGJGOCGDKLI != 0)
		{
			JGJGOCGDKLI = FAGMGGJEEDO.JGJGOCGDKLI;
		}
		if (FAGMGGJEEDO.MOODIJJGNPB != 0)
		{
			MOODIJJGNPB = FAGMGGJEEDO.MOODIJJGNPB;
		}
		if (FAGMGGJEEDO.IHAAMANEKNM != 0)
		{
			IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
		}
		if (FAGMGGJEEDO.OJCCLPHJJGB.Length != 0)
		{
			OJCCLPHJJGB = FAGMGGJEEDO.OJCCLPHJJGB;
		}
		if (FAGMGGJEEDO.ANDJIDGGKCO != 0)
		{
			ANDJIDGGKCO = FAGMGGJEEDO.ANDJIDGGKCO;
		}
		FFBJOPNKOIH.Add(FAGMGGJEEDO.FFBJOPNKOIH);
		if (FAGMGGJEEDO.MBPJJANHNBI != 0)
		{
			MBPJJANHNBI = FAGMGGJEEDO.MBPJJANHNBI;
		}
		if (FAGMGGJEEDO.PKKFIJEJBLB != 0)
		{
			PKKFIJEJBLB = FAGMGGJEEDO.PKKFIJEJBLB;
		}
		if (FAGMGGJEEDO.JKMKBHJKLKF != null)
		{
			if (JKMKBHJKLKF == null)
			{
				JKMKBHJKLKF = new JPKBLHJDOAI();
			}
			KBECOHNLADG.MergeFrom(FAGMGGJEEDO.KBECOHNLADG);
		}
		if (FAGMGGJEEDO.GOFLCMHHJFJ != null)
		{
			if (GOFLCMHHJFJ == null)
			{
				GOFLCMHHJFJ = new JPKBLHJDOAI();
			}
			KCMMMOBEFAA.MergeFrom(FAGMGGJEEDO.KCMMMOBEFAA);
		}
		if (FAGMGGJEEDO.DBNEBOAKDFD != null)
		{
			if (DBNEBOAKDFD == null)
			{
				DBNEBOAKDFD = new JPKBLHJDOAI();
			}
			DLOMCPNPKPL.MergeFrom(FAGMGGJEEDO.DLOMCPNPKPL);
		}
		if (FAGMGGJEEDO.EKKGFNKMKEH.Length != 0)
		{
			EKKGFNKMKEH = FAGMGGJEEDO.EKKGFNKMKEH;
		}
		if (FAGMGGJEEDO.NBHPKCKFIOI != null)
		{
			if (NBHPKCKFIOI == null)
			{
				NBHPKCKFIOI = new JPKBLHJDOAI();
			}
			BPDBEANFOED.MergeFrom(FAGMGGJEEDO.BPDBEANFOED);
		}
		if (FAGMGGJEEDO.MEAPJJCNAMJ.Length != 0)
		{
			MEAPJJCNAMJ = FAGMGGJEEDO.MEAPJJCNAMJ;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GGKCKLIDHPP FAGMGGJEEDO)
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
		if (FFEKGHBPMJC != FAGMGGJEEDO.FFEKGHBPMJC)
		{
			return false;
		}
		if (DPLHHPDKJNG != FAGMGGJEEDO.DPLHHPDKJNG)
		{
			return false;
		}
		if (JGJGOCGDKLI != FAGMGGJEEDO.JGJGOCGDKLI)
		{
			return false;
		}
		if (MOODIJJGNPB != FAGMGGJEEDO.MOODIJJGNPB)
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (OJCCLPHJJGB != FAGMGGJEEDO.OJCCLPHJJGB)
		{
			return false;
		}
		if (ANDJIDGGKCO != FAGMGGJEEDO.ANDJIDGGKCO)
		{
			return false;
		}
		if (!MFLGAMGFFAL.Equals(FAGMGGJEEDO.MFLGAMGFFAL))
		{
			return false;
		}
		if (MBPJJANHNBI != FAGMGGJEEDO.MBPJJANHNBI)
		{
			return false;
		}
		if (PKKFIJEJBLB != FAGMGGJEEDO.PKKFIJEJBLB)
		{
			return false;
		}
		if (!object.Equals(KBECOHNLADG, FAGMGGJEEDO.KBECOHNLADG))
		{
			return false;
		}
		if (!object.Equals(KCMMMOBEFAA, FAGMGGJEEDO.KCMMMOBEFAA))
		{
			return false;
		}
		if (!object.Equals(DLOMCPNPKPL, FAGMGGJEEDO.DLOMCPNPKPL))
		{
			return false;
		}
		if (EKKGFNKMKEH != FAGMGGJEEDO.EKKGFNKMKEH)
		{
			return false;
		}
		if (!object.Equals(BPDBEANFOED, FAGMGGJEEDO.BPDBEANFOED))
		{
			return false;
		}
		if (MEAPJJCNAMJ != FAGMGGJEEDO.MEAPJJCNAMJ)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FFEKGHBPMJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFEKGHBPMJC);
		}
		if (DPLHHPDKJNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DPLHHPDKJNG);
		}
		if (JGJGOCGDKLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JGJGOCGDKLI);
		}
		if (MOODIJJGNPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MOODIJJGNPB);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (OJCCLPHJJGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(OJCCLPHJJGB);
		}
		if (ANDJIDGGKCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ANDJIDGGKCO);
		}
		FFBJOPNKOIH.WriteTo(PIDKCNDGKEF, INICDFEEGNL);
		if (MBPJJANHNBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MBPJJANHNBI);
		}
		if (PKKFIJEJBLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PKKFIJEJBLB);
		}
		if (JKMKBHJKLKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(KBECOHNLADG);
		}
		if (GOFLCMHHJFJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(KCMMMOBEFAA);
		}
		if (DBNEBOAKDFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(DLOMCPNPKPL);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(EKKGFNKMKEH);
		}
		if (NBHPKCKFIOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(BPDBEANFOED);
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(MEAPJJCNAMJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFEKGHBPMJC != 0)
		{
			num ^= FFEKGHBPMJC.GetHashCode();
		}
		if (DPLHHPDKJNG != 0)
		{
			num ^= DPLHHPDKJNG.GetHashCode();
		}
		if (JGJGOCGDKLI != 0)
		{
			num ^= JGJGOCGDKLI.GetHashCode();
		}
		if (MOODIJJGNPB != 0)
		{
			num ^= MOODIJJGNPB.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (OJCCLPHJJGB.Length != 0)
		{
			num ^= OJCCLPHJJGB.GetHashCode();
		}
		if (ANDJIDGGKCO != 0)
		{
			num ^= ANDJIDGGKCO.GetHashCode();
		}
		num ^= MFLGAMGFFAL.GetHashCode();
		if (MBPJJANHNBI != 0)
		{
			num ^= MBPJJANHNBI.GetHashCode();
		}
		if (PKKFIJEJBLB != 0)
		{
			num ^= PKKFIJEJBLB.GetHashCode();
		}
		if (JKMKBHJKLKF != null)
		{
			num ^= KBECOHNLADG.GetHashCode();
		}
		if (GOFLCMHHJFJ != null)
		{
			num ^= KCMMMOBEFAA.GetHashCode();
		}
		if (DBNEBOAKDFD != null)
		{
			num ^= DLOMCPNPKPL.GetHashCode();
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num ^= EKKGFNKMKEH.GetHashCode();
		}
		if (NBHPKCKFIOI != null)
		{
			num ^= BPDBEANFOED.GetHashCode();
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			num ^= MEAPJJCNAMJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GGKCKLIDHPP Clone()
	{
		return new GGKCKLIDHPP(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGKCKLIDHPP);
	}

	[DebuggerNonUserCode]
	public GGKCKLIDHPP(GGKCKLIDHPP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI;
		IPMGCLLFHNJ = FAGMGGJEEDO.IPMGCLLFHNJ;
		NCDFLMIEHIG = FAGMGGJEEDO.NCDFLMIEHIG;
		FCKMNOINKFO = FAGMGGJEEDO.FCKMNOINKFO;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK;
		LDDAJOANOFE = FAGMGGJEEDO.LDDAJOANOFE;
		FFBJOPNKOIH = FAGMGGJEEDO.FFBJOPNKOIH.Clone();
		IJAKLBKBCAA = FAGMGGJEEDO.IJAKLBKBCAA;
		HGCAKJEPAIN = FAGMGGJEEDO.HGCAKJEPAIN;
		KBECOHNLADG = ((FAGMGGJEEDO.JKMKBHJKLKF != null) ? FAGMGGJEEDO.KBECOHNLADG.Clone() : null);
		KCMMMOBEFAA = ((FAGMGGJEEDO.GOFLCMHHJFJ != null) ? FAGMGGJEEDO.KCMMMOBEFAA.Clone() : null);
		DLOMCPNPKPL = ((FAGMGGJEEDO.DBNEBOAKDFD != null) ? FAGMGGJEEDO.DLOMCPNPKPL.Clone() : null);
		INHKHJHLFGH = FAGMGGJEEDO.INHKHJHLFGH;
		BPDBEANFOED = ((FAGMGGJEEDO.NBHPKCKFIOI != null) ? FAGMGGJEEDO.BPDBEANFOED.Clone() : null);
		PLFIAOIHLJK = FAGMGGJEEDO.PLFIAOIHLJK;
	}

	[DebuggerNonUserCode]
	public GGKCKLIDHPP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FFEKGHBPMJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFEKGHBPMJC);
		}
		if (DPLHHPDKJNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPLHHPDKJNG);
		}
		if (JGJGOCGDKLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGJGOCGDKLI);
		}
		if (MOODIJJGNPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOODIJJGNPB);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (OJCCLPHJJGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJCCLPHJJGB);
		}
		if (ANDJIDGGKCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANDJIDGGKCO);
		}
		num += FFBJOPNKOIH.CalculateSize(INICDFEEGNL);
		if (MBPJJANHNBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBPJJANHNBI);
		}
		if (PKKFIJEJBLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKKFIJEJBLB);
		}
		if (JKMKBHJKLKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBECOHNLADG);
		}
		if (GOFLCMHHJFJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KCMMMOBEFAA);
		}
		if (DBNEBOAKDFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLOMCPNPKPL);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKKGFNKMKEH);
		}
		if (NBHPKCKFIOI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BPDBEANFOED);
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MEAPJJCNAMJ);
		}
		return num;
	}
}
