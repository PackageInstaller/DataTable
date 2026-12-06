using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGDJMAHFKNC : FNJFJGIKAEC, IMessage<GGDJMAHFKNC>, IMessage, IEquatable<GGDJMAHFKNC>, IDeepCloneable<GGDJMAHFKNC>
{
	private static readonly MessageParser<GGDJMAHFKNC> MMNJJHHIGGP = new MessageParser<GGDJMAHFKNC>(() => new GGDJMAHFKNC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HKHMBGLMDGE = 2;

	private uint HFFPFCCNKJH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int IJAPLAAPJFL = 6;

	private uint IOLOCFJPAIN;

	public const int JEHBGGCEHOF = 7;

	private uint OHJDOFKDJEO;

	public const int OMGIHBDPKLA = 8;

	private string HNJNDOOFJEO = "";

	public const int OBKLCNDHEBC = 9;

	private uint AFDAKIJFIGB;

	[DebuggerNonUserCode]
	public static MessageParser<GGDJMAHFKNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossBattleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AKPJPCPAPMN
	{
		get
		{
			return HFFPFCCNKJH;
		}
		set
		{
			HFFPFCCNKJH = value;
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
	public uint ALOCEIOBFPD
	{
		get
		{
			return IOLOCFJPAIN;
		}
		set
		{
			IOLOCFJPAIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DLOEHOBKFME
	{
		get
		{
			return OHJDOFKDJEO;
		}
		set
		{
			OHJDOFKDJEO = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JMMBCAFFMFE
	{
		get
		{
			return AFDAKIJFIGB;
		}
		set
		{
			AFDAKIJFIGB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AOILNOHCNJL => AKPJPCPAPMN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint HPNOMAPHPOM => ALOCEIOBFPD;

	public uint HLPCDOIANDO => DLOEHOBKFME;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public uint GEEGCDFMLFE => JMMBCAFFMFE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AKPJPCPAPMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKPJPCPAPMN);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (ALOCEIOBFPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALOCEIOBFPD);
		}
		if (DLOEHOBKFME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLOEHOBKFME);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (JMMBCAFFMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GGDJMAHFKNC FAGMGGJEEDO)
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
		if (AKPJPCPAPMN != FAGMGGJEEDO.AKPJPCPAPMN)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (ALOCEIOBFPD != FAGMGGJEEDO.ALOCEIOBFPD)
		{
			return false;
		}
		if (DLOEHOBKFME != FAGMGGJEEDO.DLOEHOBKFME)
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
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
	public GGDJMAHFKNC Clone()
	{
		return new GGDJMAHFKNC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGDJMAHFKNC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGDJMAHFKNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AKPJPCPAPMN != 0)
		{
			AKPJPCPAPMN = FAGMGGJEEDO.AKPJPCPAPMN;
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
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.ALOCEIOBFPD != 0)
		{
			ALOCEIOBFPD = FAGMGGJEEDO.ALOCEIOBFPD;
		}
		if (FAGMGGJEEDO.DLOEHOBKFME != 0)
		{
			DLOEHOBKFME = FAGMGGJEEDO.DLOEHOBKFME;
		}
		if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
		{
			PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
		}
		if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
		{
			JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
		}
	}

	[DebuggerNonUserCode]
	public GGDJMAHFKNC(GGDJMAHFKNC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HFFPFCCNKJH = FAGMGGJEEDO.HFFPFCCNKJH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		IOLOCFJPAIN = FAGMGGJEEDO.IOLOCFJPAIN;
		OHJDOFKDJEO = FAGMGGJEEDO.OHJDOFKDJEO;
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AKPJPCPAPMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AKPJPCPAPMN);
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
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (ALOCEIOBFPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ALOCEIOBFPD);
		}
		if (DLOEHOBKFME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DLOEHOBKFME);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (JMMBCAFFMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
		}
	}

	[DebuggerNonUserCode]
	public GGDJMAHFKNC()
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
			case 16u:
				AKPJPCPAPMN = NJLELAOLJLP.ReadUInt32();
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
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				ALOCEIOBFPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DLOEHOBKFME = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AKPJPCPAPMN != 0)
		{
			num ^= AKPJPCPAPMN.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (ALOCEIOBFPD != 0)
		{
			num ^= ALOCEIOBFPD.GetHashCode();
		}
		if (DLOEHOBKFME != 0)
		{
			num ^= DLOEHOBKFME.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (JMMBCAFFMFE != 0)
		{
			num ^= JMMBCAFFMFE.GetHashCode();
		}
		return num;
	}
}
