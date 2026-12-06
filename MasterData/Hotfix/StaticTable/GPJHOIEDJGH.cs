using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GPJHOIEDJGH : FNJFJGIKAEC, IMessage<GPJHOIEDJGH>, IMessage, IEquatable<GPJHOIEDJGH>, IDeepCloneable<GPJHOIEDJGH>
{
	private static readonly MessageParser<GPJHOIEDJGH> MMNJJHHIGGP = new MessageParser<GPJHOIEDJGH>(() => new GPJHOIEDJGH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int NCJIMOABHAD = 3;

	private uint KLBJGLPMCCN;

	public const int DBOCCJKIKBE = 4;

	private uint GHMHEGOFLCK;

	public const int LAJALFJENKH = 5;

	private uint PIHDDFKBLJN;

	public const int LLDJHBCHNKF = 6;

	private uint KPPGHNCOCBC;

	public const int IBEHNKHBKIB = 7;

	private uint KKIAGANJJEI;

	public const int AJEICFBIEOG = 8;

	private JPKBLHJDOAI IABMKEBDEJA;

	public const int LPCKKEKKAGK = 9;

	private uint MEKEJGJDFKF;

	public const int CMCCKOEHDOL = 10;

	private bool ILHPKKMLNMF;

	public const int NCCKKJLPGCD = 11;

	private bool BHKNLGDOFCH;

	public const int PBMGGFAPMGP = 12;

	private bool KMNPBFMEGAM;

	public const int JGPHEKGLLCF = 13;

	private bool CHICPAEGGKD;

	public const int CKDHNDAGHPK = 14;

	private uint EFMDBIMDJKE;

	public const int HMEHLFJEBDD = 15;

	private uint AMCCJJIJIHD;

	public const int AGIIIDFPOJO = 16;

	private uint PKPKDELCOAM;

	public const int DFPEFAEIKNA = 17;

	private static readonly MapField<uint, uint>.Codec LGEMGEHALLE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 138u);

	private readonly MapField<uint, uint> OPHIDPICIML = new MapField<uint, uint>();

	public const int LANJKODNKOD = 18;

	private bool JELCLCGDEOB;

	[DebuggerNonUserCode]
	public static MessageParser<GPJHOIEDJGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemTypeDescReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KNHFMJMDENE
	{
		get
		{
			return KLBJGLPMCCN;
		}
		set
		{
			KLBJGLPMCCN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBEOGLFFEKK
	{
		get
		{
			return GHMHEGOFLCK;
		}
		set
		{
			GHMHEGOFLCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHBIBKFEMNE
	{
		get
		{
			return KPPGHNCOCBC;
		}
		set
		{
			KPPGHNCOCBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDHMKBHMFFF
	{
		get
		{
			return KKIAGANJJEI;
		}
		set
		{
			KKIAGANJJEI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GHCKJDNPOPP
	{
		get
		{
			return IABMKEBDEJA;
		}
		set
		{
			IABMKEBDEJA = value;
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
	public bool MEEAEMGDPEJ
	{
		get
		{
			return ILHPKKMLNMF;
		}
		set
		{
			ILHPKKMLNMF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool POKPCLFGBKM
	{
		get
		{
			return BHKNLGDOFCH;
		}
		set
		{
			BHKNLGDOFCH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HNGKDAPPMPG
	{
		get
		{
			return KMNPBFMEGAM;
		}
		set
		{
			KMNPBFMEGAM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MEKIIJJDJGB
	{
		get
		{
			return CHICPAEGGKD;
		}
		set
		{
			CHICPAEGGKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOPNNNELGOO
	{
		get
		{
			return EFMDBIMDJKE;
		}
		set
		{
			EFMDBIMDJKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAJHFHAIOLJ
	{
		get
		{
			return AMCCJJIJIHD;
		}
		set
		{
			AMCCJJIJIHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLCOMEDKIEM
	{
		get
		{
			return PKPKDELCOAM;
		}
		set
		{
			PKPKDELCOAM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CCBNPLGLOGB => OPHIDPICIML;

	[DebuggerNonUserCode]
	public bool CJPDCFBKEGL
	{
		get
		{
			return JELCLCGDEOB;
		}
		set
		{
			JELCLCGDEOB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint EADNPJLIFGG => KNHFMJMDENE;

	public uint GPOMDCDLLJJ => CBEOGLFFEKK;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint HIOLAOAHEHF => KHBIBKFEMNE;

	public uint AFAHNCGOFFK => HDHMKBHMFFF;

	public JPKBLHJDOAI MCOBJKIDCFN => GHCKJDNPOPP;

	public uint HJKPCMBFLKK => KKGLEBGLMLO;

	public bool DMJHOIKLPJB => MEEAEMGDPEJ;

	public bool PBGCNPNCGLD => POKPCLFGBKM;

	public bool EKMHAOCKHCJ => HNGKDAPPMPG;

	public bool AJPLFKLPHCN => MEKIIJJDJGB;

	public uint NHHOLOKCLFP => LOPNNNELGOO;

	public uint GDOMFAOOJPD => HAJHFHAIOLJ;

	public uint DGDCCAGKKNN => HLCOMEDKIEM;

	public MapField<uint, uint> LLOECHJCHKN => CCBNPLGLOGB;

	public bool NAAFLGGJGPB => CJPDCFBKEGL;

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
		if (KNHFMJMDENE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNHFMJMDENE);
		}
		if (CBEOGLFFEKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBEOGLFFEKK);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (KHBIBKFEMNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHBIBKFEMNE);
		}
		if (HDHMKBHMFFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDHMKBHMFFF);
		}
		if (IABMKEBDEJA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GHCKJDNPOPP);
		}
		if (KKGLEBGLMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGLEBGLMLO);
		}
		if (MEEAEMGDPEJ)
		{
			num += 2;
		}
		if (POKPCLFGBKM)
		{
			num += 2;
		}
		if (HNGKDAPPMPG)
		{
			num += 2;
		}
		if (MEKIIJJDJGB)
		{
			num += 2;
		}
		if (LOPNNNELGOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOPNNNELGOO);
		}
		if (HAJHFHAIOLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAJHFHAIOLJ);
		}
		if (HLCOMEDKIEM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HLCOMEDKIEM);
		}
		num += OPHIDPICIML.CalculateSize(LGEMGEHALLE);
		if (CJPDCFBKEGL)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GPJHOIEDJGH(GPJHOIEDJGH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KLBJGLPMCCN = FAGMGGJEEDO.KLBJGLPMCCN;
		GHMHEGOFLCK = FAGMGGJEEDO.GHMHEGOFLCK;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		KPPGHNCOCBC = FAGMGGJEEDO.KPPGHNCOCBC;
		KKIAGANJJEI = FAGMGGJEEDO.KKIAGANJJEI;
		GHCKJDNPOPP = ((FAGMGGJEEDO.IABMKEBDEJA != null) ? FAGMGGJEEDO.GHCKJDNPOPP.Clone() : null);
		MEKEJGJDFKF = FAGMGGJEEDO.MEKEJGJDFKF;
		ILHPKKMLNMF = FAGMGGJEEDO.ILHPKKMLNMF;
		BHKNLGDOFCH = FAGMGGJEEDO.BHKNLGDOFCH;
		KMNPBFMEGAM = FAGMGGJEEDO.KMNPBFMEGAM;
		CHICPAEGGKD = FAGMGGJEEDO.CHICPAEGGKD;
		EFMDBIMDJKE = FAGMGGJEEDO.EFMDBIMDJKE;
		AMCCJJIJIHD = FAGMGGJEEDO.AMCCJJIJIHD;
		PKPKDELCOAM = FAGMGGJEEDO.PKPKDELCOAM;
		OPHIDPICIML = FAGMGGJEEDO.OPHIDPICIML.Clone();
		JELCLCGDEOB = FAGMGGJEEDO.JELCLCGDEOB;
	}

	[DebuggerNonUserCode]
	public GPJHOIEDJGH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GPJHOIEDJGH FAGMGGJEEDO)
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
		if (KNHFMJMDENE != FAGMGGJEEDO.KNHFMJMDENE)
		{
			return false;
		}
		if (CBEOGLFFEKK != FAGMGGJEEDO.CBEOGLFFEKK)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (KHBIBKFEMNE != FAGMGGJEEDO.KHBIBKFEMNE)
		{
			return false;
		}
		if (HDHMKBHMFFF != FAGMGGJEEDO.HDHMKBHMFFF)
		{
			return false;
		}
		if (!object.Equals(GHCKJDNPOPP, FAGMGGJEEDO.GHCKJDNPOPP))
		{
			return false;
		}
		if (KKGLEBGLMLO != FAGMGGJEEDO.KKGLEBGLMLO)
		{
			return false;
		}
		if (MEEAEMGDPEJ != FAGMGGJEEDO.MEEAEMGDPEJ)
		{
			return false;
		}
		if (POKPCLFGBKM != FAGMGGJEEDO.POKPCLFGBKM)
		{
			return false;
		}
		if (HNGKDAPPMPG != FAGMGGJEEDO.HNGKDAPPMPG)
		{
			return false;
		}
		if (MEKIIJJDJGB != FAGMGGJEEDO.MEKIIJJDJGB)
		{
			return false;
		}
		if (LOPNNNELGOO != FAGMGGJEEDO.LOPNNNELGOO)
		{
			return false;
		}
		if (HAJHFHAIOLJ != FAGMGGJEEDO.HAJHFHAIOLJ)
		{
			return false;
		}
		if (HLCOMEDKIEM != FAGMGGJEEDO.HLCOMEDKIEM)
		{
			return false;
		}
		if (!CCBNPLGLOGB.Equals(FAGMGGJEEDO.CCBNPLGLOGB))
		{
			return false;
		}
		if (CJPDCFBKEGL != FAGMGGJEEDO.CJPDCFBKEGL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPJHOIEDJGH);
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
		if (KNHFMJMDENE != 0)
		{
			num ^= KNHFMJMDENE.GetHashCode();
		}
		if (CBEOGLFFEKK != 0)
		{
			num ^= CBEOGLFFEKK.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (KHBIBKFEMNE != 0)
		{
			num ^= KHBIBKFEMNE.GetHashCode();
		}
		if (HDHMKBHMFFF != 0)
		{
			num ^= HDHMKBHMFFF.GetHashCode();
		}
		if (IABMKEBDEJA != null)
		{
			num ^= GHCKJDNPOPP.GetHashCode();
		}
		if (KKGLEBGLMLO != 0)
		{
			num ^= KKGLEBGLMLO.GetHashCode();
		}
		if (MEEAEMGDPEJ)
		{
			num ^= MEEAEMGDPEJ.GetHashCode();
		}
		if (POKPCLFGBKM)
		{
			num ^= POKPCLFGBKM.GetHashCode();
		}
		if (HNGKDAPPMPG)
		{
			num ^= HNGKDAPPMPG.GetHashCode();
		}
		if (MEKIIJJDJGB)
		{
			num ^= MEKIIJJDJGB.GetHashCode();
		}
		if (LOPNNNELGOO != 0)
		{
			num ^= LOPNNNELGOO.GetHashCode();
		}
		if (HAJHFHAIOLJ != 0)
		{
			num ^= HAJHFHAIOLJ.GetHashCode();
		}
		if (HLCOMEDKIEM != 0)
		{
			num ^= HLCOMEDKIEM.GetHashCode();
		}
		num ^= CCBNPLGLOGB.GetHashCode();
		if (CJPDCFBKEGL)
		{
			num ^= CJPDCFBKEGL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GPJHOIEDJGH Clone()
	{
		return new GPJHOIEDJGH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 24u:
				KNHFMJMDENE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBEOGLFFEKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KHBIBKFEMNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HDHMKBHMFFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (IABMKEBDEJA == null)
				{
					IABMKEBDEJA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IABMKEBDEJA);
				break;
			case 72u:
				KKGLEBGLMLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MEEAEMGDPEJ = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				POKPCLFGBKM = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				HNGKDAPPMPG = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				MEKIIJJDJGB = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				LOPNNNELGOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				HAJHFHAIOLJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				HLCOMEDKIEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				OPHIDPICIML.AddEntriesFrom(NJLELAOLJLP, LGEMGEHALLE);
				break;
			case 144u:
				CJPDCFBKEGL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPJHOIEDJGH FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.KNHFMJMDENE != 0)
		{
			KNHFMJMDENE = FAGMGGJEEDO.KNHFMJMDENE;
		}
		if (FAGMGGJEEDO.CBEOGLFFEKK != 0)
		{
			CBEOGLFFEKK = FAGMGGJEEDO.CBEOGLFFEKK;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.KHBIBKFEMNE != 0)
		{
			KHBIBKFEMNE = FAGMGGJEEDO.KHBIBKFEMNE;
		}
		if (FAGMGGJEEDO.HDHMKBHMFFF != 0)
		{
			HDHMKBHMFFF = FAGMGGJEEDO.HDHMKBHMFFF;
		}
		if (FAGMGGJEEDO.IABMKEBDEJA != null)
		{
			if (IABMKEBDEJA == null)
			{
				IABMKEBDEJA = new JPKBLHJDOAI();
			}
			GHCKJDNPOPP.MergeFrom(FAGMGGJEEDO.GHCKJDNPOPP);
		}
		if (FAGMGGJEEDO.KKGLEBGLMLO != 0)
		{
			KKGLEBGLMLO = FAGMGGJEEDO.KKGLEBGLMLO;
		}
		if (FAGMGGJEEDO.MEEAEMGDPEJ)
		{
			MEEAEMGDPEJ = FAGMGGJEEDO.MEEAEMGDPEJ;
		}
		if (FAGMGGJEEDO.POKPCLFGBKM)
		{
			POKPCLFGBKM = FAGMGGJEEDO.POKPCLFGBKM;
		}
		if (FAGMGGJEEDO.HNGKDAPPMPG)
		{
			HNGKDAPPMPG = FAGMGGJEEDO.HNGKDAPPMPG;
		}
		if (FAGMGGJEEDO.MEKIIJJDJGB)
		{
			MEKIIJJDJGB = FAGMGGJEEDO.MEKIIJJDJGB;
		}
		if (FAGMGGJEEDO.LOPNNNELGOO != 0)
		{
			LOPNNNELGOO = FAGMGGJEEDO.LOPNNNELGOO;
		}
		if (FAGMGGJEEDO.HAJHFHAIOLJ != 0)
		{
			HAJHFHAIOLJ = FAGMGGJEEDO.HAJHFHAIOLJ;
		}
		if (FAGMGGJEEDO.HLCOMEDKIEM != 0)
		{
			HLCOMEDKIEM = FAGMGGJEEDO.HLCOMEDKIEM;
		}
		OPHIDPICIML.Add(FAGMGGJEEDO.OPHIDPICIML);
		if (FAGMGGJEEDO.CJPDCFBKEGL)
		{
			CJPDCFBKEGL = FAGMGGJEEDO.CJPDCFBKEGL;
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KNHFMJMDENE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KNHFMJMDENE);
		}
		if (CBEOGLFFEKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBEOGLFFEKK);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (KHBIBKFEMNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KHBIBKFEMNE);
		}
		if (HDHMKBHMFFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HDHMKBHMFFF);
		}
		if (IABMKEBDEJA != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GHCKJDNPOPP);
		}
		if (KKGLEBGLMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KKGLEBGLMLO);
		}
		if (MEEAEMGDPEJ)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(MEEAEMGDPEJ);
		}
		if (POKPCLFGBKM)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(POKPCLFGBKM);
		}
		if (HNGKDAPPMPG)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(HNGKDAPPMPG);
		}
		if (MEKIIJJDJGB)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(MEKIIJJDJGB);
		}
		if (LOPNNNELGOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LOPNNNELGOO);
		}
		if (HAJHFHAIOLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(HAJHFHAIOLJ);
		}
		if (HLCOMEDKIEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(HLCOMEDKIEM);
		}
		OPHIDPICIML.WriteTo(PIDKCNDGKEF, LGEMGEHALLE);
		if (CJPDCFBKEGL)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteBool(CJPDCFBKEGL);
		}
	}
}
