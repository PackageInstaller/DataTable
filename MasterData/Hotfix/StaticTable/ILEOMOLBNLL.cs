using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ILEOMOLBNLL : FNJFJGIKAEC, IMessage<ILEOMOLBNLL>, IMessage, IEquatable<ILEOMOLBNLL>, IDeepCloneable<ILEOMOLBNLL>
{
	private static readonly MessageParser<ILEOMOLBNLL> MMNJJHHIGGP = new MessageParser<ILEOMOLBNLL>(() => new ILEOMOLBNLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	public const int CDHAHFHMKMJ = 3;

	private string KAEDFKPDEKH = "";

	public const int LCOBEFDAKAN = 4;

	private uint KODMJOBGLHD;

	public const int LPCKKEKKAGK = 5;

	private uint MEKEJGJDFKF;

	public const int NJJKKGFHHHB = 6;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int EJBNJJJBCNN = 7;

	private uint CEBGBEEJJOD;

	public const int DGHGLFFGJLA = 8;

	private uint LPADHMECBPK;

	public const int KHJLDEGMBPK = 9;

	private uint NONADLJIBJH;

	public const int NBFGKJIKNMN = 10;

	private bool OHLOCBFJNHA;

	public const int CCBOBJKIHAN = 11;

	private bool HMELEGPDAPJ;

	public const int HDNHGKJFNOL = 12;

	private uint PHJPKGBDBKD;

	public const int EDJPEIBPJBP = 13;

	private JPKBLHJDOAI PKOMGKEKBGB;

	[DebuggerNonUserCode]
	public static MessageParser<ILEOMOLBNLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HeadFrameReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EABNHIIBLEE
	{
		get
		{
			return KODMJOBGLHD;
		}
		set
		{
			KODMJOBGLHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGLEBGLMLO
	{
		get
		{
			return MEKEJGJDFKF;
		}
		set
		{
			MEKEJGJDFKF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEPGDNOECMM
	{
		get
		{
			return CEBGBEEJJOD;
		}
		set
		{
			CEBGBEEJJOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHKFDEPFJBG
	{
		get
		{
			return LPADHMECBPK;
		}
		set
		{
			LPADHMECBPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GLGAOEHNDPB
	{
		get
		{
			return OHLOCBFJNHA;
		}
		set
		{
			OHLOCBFJNHA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKCKMFIFDGD
	{
		get
		{
			return PHJPKGBDBKD;
		}
		set
		{
			PHJPKGBDBKD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BGLENAPENAE
	{
		get
		{
			return PKOMGKEKBGB;
		}
		set
		{
			PKOMGKEKBGB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public uint LCCNOAHKELO => EABNHIIBLEE;

	public uint HJKPCMBFLKK => KKGLEBGLMLO;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public uint DJKLINDEHIN => FEPGDNOECMM;

	public uint IFNPDCOLLDA => LHKFDEPFJBG;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public bool KOFHBELEBAE => GLGAOEHNDPB;

	public bool BDOACHPHOKE => PGFBCNEONGP;

	public uint PIBBACCGMAL => FKCKMFIFDGD;

	public JPKBLHJDOAI GFCMAHLLLCG => BGLENAPENAE;

	[DebuggerNonUserCode]
	public bool Equals(ILEOMOLBNLL FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (EABNHIIBLEE != FAGMGGJEEDO.EABNHIIBLEE)
		{
			return false;
		}
		if (KKGLEBGLMLO != FAGMGGJEEDO.KKGLEBGLMLO)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (FEPGDNOECMM != FAGMGGJEEDO.FEPGDNOECMM)
		{
			return false;
		}
		if (LHKFDEPFJBG != FAGMGGJEEDO.LHKFDEPFJBG)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (GLGAOEHNDPB != FAGMGGJEEDO.GLGAOEHNDPB)
		{
			return false;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		if (FKCKMFIFDGD != FAGMGGJEEDO.FKCKMFIFDGD)
		{
			return false;
		}
		if (!object.Equals(BGLENAPENAE, FAGMGGJEEDO.BGLENAPENAE))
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILEOMOLBNLL);
	}

	[DebuggerNonUserCode]
	public ILEOMOLBNLL(ILEOMOLBNLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		KODMJOBGLHD = FAGMGGJEEDO.KODMJOBGLHD;
		MEKEJGJDFKF = FAGMGGJEEDO.MEKEJGJDFKF;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		CEBGBEEJJOD = FAGMGGJEEDO.CEBGBEEJJOD;
		LPADHMECBPK = FAGMGGJEEDO.LPADHMECBPK;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		OHLOCBFJNHA = FAGMGGJEEDO.OHLOCBFJNHA;
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
		PHJPKGBDBKD = FAGMGGJEEDO.PHJPKGBDBKD;
		BGLENAPENAE = ((FAGMGGJEEDO.PKOMGKEKBGB != null) ? FAGMGGJEEDO.BGLENAPENAE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (EABNHIIBLEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EABNHIIBLEE);
		}
		if (KKGLEBGLMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGLEBGLMLO);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (FEPGDNOECMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEPGDNOECMM);
		}
		if (LHKFDEPFJBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHKFDEPFJBG);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (GLGAOEHNDPB)
		{
			num += 2;
		}
		if (PGFBCNEONGP)
		{
			num += 2;
		}
		if (FKCKMFIFDGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCKMFIFDGD);
		}
		if (PKOMGKEKBGB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BGLENAPENAE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ILEOMOLBNLL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ILEOMOLBNLL Clone()
	{
		return new ILEOMOLBNLL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (EABNHIIBLEE != 0)
		{
			num ^= EABNHIIBLEE.GetHashCode();
		}
		if (KKGLEBGLMLO != 0)
		{
			num ^= KKGLEBGLMLO.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (FEPGDNOECMM != 0)
		{
			num ^= FEPGDNOECMM.GetHashCode();
		}
		if (LHKFDEPFJBG != 0)
		{
			num ^= LHKFDEPFJBG.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (GLGAOEHNDPB)
		{
			num ^= GLGAOEHNDPB.GetHashCode();
		}
		if (PGFBCNEONGP)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		if (FKCKMFIFDGD != 0)
		{
			num ^= FKCKMFIFDGD.GetHashCode();
		}
		if (PKOMGKEKBGB != null)
		{
			num ^= BGLENAPENAE.GetHashCode();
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
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (EABNHIIBLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EABNHIIBLEE);
		}
		if (KKGLEBGLMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KKGLEBGLMLO);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (FEPGDNOECMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FEPGDNOECMM);
		}
		if (LHKFDEPFJBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LHKFDEPFJBG);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (GLGAOEHNDPB)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(GLGAOEHNDPB);
		}
		if (PGFBCNEONGP)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(PGFBCNEONGP);
		}
		if (FKCKMFIFDGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FKCKMFIFDGD);
		}
		if (PKOMGKEKBGB != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(BGLENAPENAE);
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
			case 18u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				EABNHIIBLEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KKGLEBGLMLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 56u:
				FEPGDNOECMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LHKFDEPFJBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				GLGAOEHNDPB = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				PGFBCNEONGP = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				FKCKMFIFDGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				if (PKOMGKEKBGB == null)
				{
					PKOMGKEKBGB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PKOMGKEKBGB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILEOMOLBNLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
		{
			OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
		}
		if (FAGMGGJEEDO.EABNHIIBLEE != 0)
		{
			EABNHIIBLEE = FAGMGGJEEDO.EABNHIIBLEE;
		}
		if (FAGMGGJEEDO.KKGLEBGLMLO != 0)
		{
			KKGLEBGLMLO = FAGMGGJEEDO.KKGLEBGLMLO;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.FEPGDNOECMM != 0)
		{
			FEPGDNOECMM = FAGMGGJEEDO.FEPGDNOECMM;
		}
		if (FAGMGGJEEDO.LHKFDEPFJBG != 0)
		{
			LHKFDEPFJBG = FAGMGGJEEDO.LHKFDEPFJBG;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.GLGAOEHNDPB)
		{
			GLGAOEHNDPB = FAGMGGJEEDO.GLGAOEHNDPB;
		}
		if (FAGMGGJEEDO.PGFBCNEONGP)
		{
			PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
		}
		if (FAGMGGJEEDO.FKCKMFIFDGD != 0)
		{
			FKCKMFIFDGD = FAGMGGJEEDO.FKCKMFIFDGD;
		}
		if (FAGMGGJEEDO.PKOMGKEKBGB != null)
		{
			if (PKOMGKEKBGB == null)
			{
				PKOMGKEKBGB = new JPKBLHJDOAI();
			}
			BGLENAPENAE.MergeFrom(FAGMGGJEEDO.BGLENAPENAE);
		}
	}
}
