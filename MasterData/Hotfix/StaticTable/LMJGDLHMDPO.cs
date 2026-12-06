using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMJGDLHMDPO : FNJFJGIKAEC, IMessage<LMJGDLHMDPO>, IMessage, IEquatable<LMJGDLHMDPO>, IDeepCloneable<LMJGDLHMDPO>, OCKHJIPBLAO
{
	private static readonly MessageParser<LMJGDLHMDPO> MMNJJHHIGGP = new MessageParser<LMJGDLHMDPO>(() => new LMJGDLHMDPO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GHNLIAKHGBK = 3;

	private uint JHMOHIAAFDO;

	public const int KKJHBHBHHGC = 4;

	private uint EJANLFAKBLK;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KLMBHFGGBGL = 7;

	private uint ILMJGEDPJPN;

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	public const int KDNDIOKOEIB = 9;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int ADPNKPMOJBA = 10;

	private string NCMPPBGHBLJ = "";

	public const int PFHMMMMHOHD = 11;

	private bool EIIJJHKHLCM;

	public List<MPCAEBJJGFD> KGGHFKLHGOH;

	[DebuggerNonUserCode]
	public static MessageParser<LMJGDLHMDPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementDetailReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ICANGPPIFMF
	{
		get
		{
			return JHMOHIAAFDO;
		}
		set
		{
			JHMOHIAAFDO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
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
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public string KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool EJDNGDNKGOK
	{
		get
		{
			return EIIJJHKHLCM;
		}
		set
		{
			EIIJJHKHLCM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint FJMIGGHJDHN => ICANGPPIFMF;

	public uint LCHEENAAGGA => OBMPCABEPHF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public string LEEOJJADBJO => KEAADGMADJC;

	public bool DNMACKBJFKH => EJDNGDNKGOK;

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
		if (ICANGPPIFMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ICANGPPIFMF);
		}
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (KEAADGMADJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(KEAADGMADJC);
		}
		if (EJDNGDNKGOK)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(EJDNGDNKGOK);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMJGDLHMDPO);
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
		if (ICANGPPIFMF != 0)
		{
			num ^= ICANGPPIFMF.GetHashCode();
		}
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (KEAADGMADJC.Length != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		if (EJDNGDNKGOK)
		{
			num ^= EJDNGDNKGOK.GetHashCode();
		}
		return num;
	}

	public void Init()
	{
		KGGHFKLHGOH = (from r in LKPKEOCIFAI.EBEEOBOHJBG(AGIAEBKPEIM)
			orderby r.IMJMMNPMIEH descending
			select r).ToList();
	}

	[DebuggerNonUserCode]
	public bool Equals(LMJGDLHMDPO FAGMGGJEEDO)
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
		if (ICANGPPIFMF != FAGMGGJEEDO.ICANGPPIFMF)
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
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
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		if (EJDNGDNKGOK != FAGMGGJEEDO.EJDNGDNKGOK)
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
	public LMJGDLHMDPO(LMJGDLHMDPO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JHMOHIAAFDO = FAGMGGJEEDO.JHMOHIAAFDO;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
		EIIJJHKHLCM = FAGMGGJEEDO.EIIJJHKHLCM;
	}

	[DebuggerNonUserCode]
	public LMJGDLHMDPO()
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (ICANGPPIFMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICANGPPIFMF);
		}
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (KEAADGMADJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEAADGMADJC);
		}
		if (EJDNGDNKGOK)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMJGDLHMDPO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.ICANGPPIFMF != 0)
		{
			ICANGPPIFMF = FAGMGGJEEDO.ICANGPPIFMF;
		}
		if (FAGMGGJEEDO.OBMPCABEPHF != 0)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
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
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.KEAADGMADJC.Length != 0)
		{
			KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
		}
		if (FAGMGGJEEDO.EJDNGDNKGOK)
		{
			EJDNGDNKGOK = FAGMGGJEEDO.EJDNGDNKGOK;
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
				ICANGPPIFMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 56u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 82u:
				KEAADGMADJC = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				EJDNGDNKGOK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LMJGDLHMDPO Clone()
	{
		return new LMJGDLHMDPO(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
