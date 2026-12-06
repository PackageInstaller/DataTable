using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NPPEDAMPGMG : FNJFJGIKAEC, IMessage<NPPEDAMPGMG>, IMessage, IEquatable<NPPEDAMPGMG>, IDeepCloneable<NPPEDAMPGMG>
{
	private static readonly MessageParser<NPPEDAMPGMG> MMNJJHHIGGP = new MessageParser<NPPEDAMPGMG>(() => new NPPEDAMPGMG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PMMMDFOIHNI = 3;

	private uint HMGIEDNLHGD;

	public const int PEFBGGNLMFE = 4;

	private uint GFOBOJGICGN;

	public const int CGNNEPFCHOO = 5;

	private uint KCLFNBNBGPJ;

	public const int GBFGEJDEBFG = 6;

	private uint JOOILLIGHMI;

	public const int CJNAAJNBDDD = 7;

	private uint NIIEPDKCAGH;

	public const int BLNFIGHDPOO = 8;

	private uint POPCMMIMHHN;

	public const int LFJHANPJBLM = 9;

	private uint KBFLONLPNDB;

	public const int EOHMEFKHDHM = 10;

	private uint HFKHJNBOIJB;

	[DebuggerNonUserCode]
	public static MessageParser<NPPEDAMPGMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DBDHBLGKOII
	{
		get
		{
			return HMGIEDNLHGD;
		}
		set
		{
			HMGIEDNLHGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOOFKHDJAPG
	{
		get
		{
			return GFOBOJGICGN;
		}
		set
		{
			GFOBOJGICGN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKFCJKEFDIC
	{
		get
		{
			return KCLFNBNBGPJ;
		}
		set
		{
			KCLFNBNBGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOMEEMMKFJF
	{
		get
		{
			return JOOILLIGHMI;
		}
		set
		{
			JOOILLIGHMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JGPDBMAKINA
	{
		get
		{
			return POPCMMIMHHN;
		}
		set
		{
			POPCMMIMHHN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCHEFFOMKFH
	{
		get
		{
			return KBFLONLPNDB;
		}
		set
		{
			KBFLONLPNDB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKMFOJFPCCC
	{
		get
		{
			return HFKHJNBOIJB;
		}
		set
		{
			HFKHJNBOIJB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint HJHDBGNNLJO => DBDHBLGKOII;

	public uint GIJDFHKGHDN => BOOFKHDJAPG;

	public uint EMLDFNOFMEA => NKFCJKEFDIC;

	public uint GIIJHDAGFBA => BOMEEMMKFJF;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public uint BJILEMKHJJJ => JGPDBMAKINA;

	public uint BMGGDOGOJOC => NCHEFFOMKFH;

	public uint FJAFCMHMDML => BKMFOJFPCCC;

	[DebuggerNonUserCode]
	public NPPEDAMPGMG Clone()
	{
		return new NPPEDAMPGMG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPPEDAMPGMG);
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
		if (DBDHBLGKOII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DBDHBLGKOII);
		}
		if (BOOFKHDJAPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BOOFKHDJAPG);
		}
		if (NKFCJKEFDIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NKFCJKEFDIC);
		}
		if (BOMEEMMKFJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BOMEEMMKFJF);
		}
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (JGPDBMAKINA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JGPDBMAKINA);
		}
		if (NCHEFFOMKFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NCHEFFOMKFH);
		}
		if (BKMFOJFPCCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(BKMFOJFPCCC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPPEDAMPGMG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.DBDHBLGKOII != 0)
		{
			DBDHBLGKOII = FAGMGGJEEDO.DBDHBLGKOII;
		}
		if (FAGMGGJEEDO.BOOFKHDJAPG != 0)
		{
			BOOFKHDJAPG = FAGMGGJEEDO.BOOFKHDJAPG;
		}
		if (FAGMGGJEEDO.NKFCJKEFDIC != 0)
		{
			NKFCJKEFDIC = FAGMGGJEEDO.NKFCJKEFDIC;
		}
		if (FAGMGGJEEDO.BOMEEMMKFJF != 0)
		{
			BOMEEMMKFJF = FAGMGGJEEDO.BOMEEMMKFJF;
		}
		if (FAGMGGJEEDO.JIIEFKICIIB != 0)
		{
			JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
		}
		if (FAGMGGJEEDO.JGPDBMAKINA != 0)
		{
			JGPDBMAKINA = FAGMGGJEEDO.JGPDBMAKINA;
		}
		if (FAGMGGJEEDO.NCHEFFOMKFH != 0)
		{
			NCHEFFOMKFH = FAGMGGJEEDO.NCHEFFOMKFH;
		}
		if (FAGMGGJEEDO.BKMFOJFPCCC != 0)
		{
			BKMFOJFPCCC = FAGMGGJEEDO.BKMFOJFPCCC;
		}
	}

	[DebuggerNonUserCode]
	public NPPEDAMPGMG(NPPEDAMPGMG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HMGIEDNLHGD = FAGMGGJEEDO.HMGIEDNLHGD;
		GFOBOJGICGN = FAGMGGJEEDO.GFOBOJGICGN;
		KCLFNBNBGPJ = FAGMGGJEEDO.KCLFNBNBGPJ;
		JOOILLIGHMI = FAGMGGJEEDO.JOOILLIGHMI;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		POPCMMIMHHN = FAGMGGJEEDO.POPCMMIMHHN;
		KBFLONLPNDB = FAGMGGJEEDO.KBFLONLPNDB;
		HFKHJNBOIJB = FAGMGGJEEDO.HFKHJNBOIJB;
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
		if (DBDHBLGKOII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBDHBLGKOII);
		}
		if (BOOFKHDJAPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOOFKHDJAPG);
		}
		if (NKFCJKEFDIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFCJKEFDIC);
		}
		if (BOMEEMMKFJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOMEEMMKFJF);
		}
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (JGPDBMAKINA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGPDBMAKINA);
		}
		if (NCHEFFOMKFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCHEFFOMKFH);
		}
		if (BKMFOJFPCCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKMFOJFPCCC);
		}
		return num;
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
				DBDHBLGKOII = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BOOFKHDJAPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NKFCJKEFDIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BOMEEMMKFJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JGPDBMAKINA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NCHEFFOMKFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				BKMFOJFPCCC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NPPEDAMPGMG()
	{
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
		if (DBDHBLGKOII != 0)
		{
			num ^= DBDHBLGKOII.GetHashCode();
		}
		if (BOOFKHDJAPG != 0)
		{
			num ^= BOOFKHDJAPG.GetHashCode();
		}
		if (NKFCJKEFDIC != 0)
		{
			num ^= NKFCJKEFDIC.GetHashCode();
		}
		if (BOMEEMMKFJF != 0)
		{
			num ^= BOMEEMMKFJF.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (JGPDBMAKINA != 0)
		{
			num ^= JGPDBMAKINA.GetHashCode();
		}
		if (NCHEFFOMKFH != 0)
		{
			num ^= NCHEFFOMKFH.GetHashCode();
		}
		if (BKMFOJFPCCC != 0)
		{
			num ^= BKMFOJFPCCC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(NPPEDAMPGMG FAGMGGJEEDO)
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
		if (DBDHBLGKOII != FAGMGGJEEDO.DBDHBLGKOII)
		{
			return false;
		}
		if (BOOFKHDJAPG != FAGMGGJEEDO.BOOFKHDJAPG)
		{
			return false;
		}
		if (NKFCJKEFDIC != FAGMGGJEEDO.NKFCJKEFDIC)
		{
			return false;
		}
		if (BOMEEMMKFJF != FAGMGGJEEDO.BOMEEMMKFJF)
		{
			return false;
		}
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (JGPDBMAKINA != FAGMGGJEEDO.JGPDBMAKINA)
		{
			return false;
		}
		if (NCHEFFOMKFH != FAGMGGJEEDO.NCHEFFOMKFH)
		{
			return false;
		}
		if (BKMFOJFPCCC != FAGMGGJEEDO.BKMFOJFPCCC)
		{
			return false;
		}
		return true;
	}
}
