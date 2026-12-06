using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CELONHEICEF : FNJFJGIKAEC, IMessage<CELONHEICEF>, IMessage, IEquatable<CELONHEICEF>, IDeepCloneable<CELONHEICEF>
{
	private static readonly MessageParser<CELONHEICEF> MMNJJHHIGGP = new MessageParser<CELONHEICEF>(() => new CELONHEICEF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EBFJIKCJFOD = 2;

	private uint JPKHHBEPBNO;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int EKLGOCAHKJC = 4;

	private long KIIDEBCGEEN;

	public const int HEPMFBFACKP = 5;

	private long EMHIPEPBJPG;

	public const int ALLFMMKEGPC = 6;

	private long OLGJPOIBPMM;

	public const int PGMKJJLIDKN = 7;

	private long NCMKPEIOGBH;

	public const int DDDIBKOKHKK = 8;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int NGJFBIHNBGI = 9;

	private uint MDLGOCBEDMD;

	public const int AJGEHDCKMLB = 10;

	private JPKBLHJDOAI AOOEDJNHKMC;

	public const int LKBIDOLAJLD = 11;

	private string MPGNAICHDAL = "";

	public const int JPPJAOJKKLE = 12;

	private JPKBLHJDOAI DHGGKOOOFJJ;

	[DebuggerNonUserCode]
	public static MessageParser<CELONHEICEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareRewardGoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GAGFDKCIFKI
	{
		get
		{
			return JPKHHBEPBNO;
		}
		set
		{
			JPKHHBEPBNO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public long JLIAMHDKKIP
	{
		get
		{
			return KIIDEBCGEEN;
		}
		set
		{
			KIIDEBCGEEN = value;
		}
	}

	[DebuggerNonUserCode]
	public long ODBDLOGKCGK
	{
		get
		{
			return EMHIPEPBJPG;
		}
		set
		{
			EMHIPEPBJPG = value;
		}
	}

	[DebuggerNonUserCode]
	public long INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public long ONICPOLHFEP
	{
		get
		{
			return NCMKPEIOGBH;
		}
		set
		{
			NCMKPEIOGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDIADAMEEDL
	{
		get
		{
			return MDLGOCBEDMD;
		}
		set
		{
			MDLGOCBEDMD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KCOLAOLGKEC
	{
		get
		{
			return AOOEDJNHKMC;
		}
		set
		{
			AOOEDJNHKMC = value;
		}
	}

	[DebuggerNonUserCode]
	public string MELBAKPCEAI
	{
		get
		{
			return MPGNAICHDAL;
		}
		set
		{
			MPGNAICHDAL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KMDOKMBABOM
	{
		get
		{
			return DHGGKOOOFJJ;
		}
		set
		{
			DHGGKOOOFJJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EOBBHLLGECD => GAGFDKCIFKI;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public long FJFPDMPPPNJ => JLIAMHDKKIP;

	public long KOOEIFPHDED => ODBDLOGKCGK;

	public long PJGLDKEOBNI => INGKKACELNO;

	public long DPNEGCDHJHI => ONICPOLHFEP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public uint JGHNOBAKAKE => BDIADAMEEDL;

	public JPKBLHJDOAI JAGEEFGNKND => KCOLAOLGKEC;

	public string OLJLFOAFPCB => MELBAKPCEAI;

	public JPKBLHJDOAI PIEEKBLDHKB => KMDOKMBABOM;

	[DebuggerNonUserCode]
	public bool Equals(CELONHEICEF FAGMGGJEEDO)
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
		if (GAGFDKCIFKI != FAGMGGJEEDO.GAGFDKCIFKI)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (JLIAMHDKKIP != FAGMGGJEEDO.JLIAMHDKKIP)
		{
			return false;
		}
		if (ODBDLOGKCGK != FAGMGGJEEDO.ODBDLOGKCGK)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (BDIADAMEEDL != FAGMGGJEEDO.BDIADAMEEDL)
		{
			return false;
		}
		if (!object.Equals(KCOLAOLGKEC, FAGMGGJEEDO.KCOLAOLGKEC))
		{
			return false;
		}
		if (MELBAKPCEAI != FAGMGGJEEDO.MELBAKPCEAI)
		{
			return false;
		}
		if (!object.Equals(KMDOKMBABOM, FAGMGGJEEDO.KMDOKMBABOM))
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
				GAGFDKCIFKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 32u:
				JLIAMHDKKIP = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				ODBDLOGKCGK = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				INGKKACELNO = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				ONICPOLHFEP = NJLELAOLJLP.ReadInt64();
				break;
			case 66u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 72u:
				BDIADAMEEDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (AOOEDJNHKMC == null)
				{
					AOOEDJNHKMC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AOOEDJNHKMC);
				break;
			case 90u:
				MELBAKPCEAI = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				if (DHGGKOOOFJJ == null)
				{
					DHGGKOOOFJJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DHGGKOOOFJJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CELONHEICEF(CELONHEICEF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JPKHHBEPBNO = FAGMGGJEEDO.JPKHHBEPBNO;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KIIDEBCGEEN = FAGMGGJEEDO.KIIDEBCGEEN;
		EMHIPEPBJPG = FAGMGGJEEDO.EMHIPEPBJPG;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		MDLGOCBEDMD = FAGMGGJEEDO.MDLGOCBEDMD;
		KCOLAOLGKEC = ((FAGMGGJEEDO.AOOEDJNHKMC != null) ? FAGMGGJEEDO.KCOLAOLGKEC.Clone() : null);
		MPGNAICHDAL = FAGMGGJEEDO.MPGNAICHDAL;
		KMDOKMBABOM = ((FAGMGGJEEDO.DHGGKOOOFJJ != null) ? FAGMGGJEEDO.KMDOKMBABOM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GAGFDKCIFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GAGFDKCIFKI);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (JLIAMHDKKIP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(JLIAMHDKKIP);
		}
		if (ODBDLOGKCGK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(ODBDLOGKCGK);
		}
		if (INGKKACELNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(ONICPOLHFEP);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (BDIADAMEEDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BDIADAMEEDL);
		}
		if (AOOEDJNHKMC != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(KCOLAOLGKEC);
		}
		if (MELBAKPCEAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(MELBAKPCEAI);
		}
		if (DHGGKOOOFJJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(KMDOKMBABOM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GAGFDKCIFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAGFDKCIFKI);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (JLIAMHDKKIP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JLIAMHDKKIP);
		}
		if (ODBDLOGKCGK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ODBDLOGKCGK);
		}
		if (INGKKACELNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ONICPOLHFEP);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (BDIADAMEEDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDIADAMEEDL);
		}
		if (AOOEDJNHKMC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KCOLAOLGKEC);
		}
		if (MELBAKPCEAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MELBAKPCEAI);
		}
		if (DHGGKOOOFJJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMDOKMBABOM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CELONHEICEF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CELONHEICEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GAGFDKCIFKI != 0)
		{
			GAGFDKCIFKI = FAGMGGJEEDO.GAGFDKCIFKI;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.JLIAMHDKKIP != 0L)
		{
			JLIAMHDKKIP = FAGMGGJEEDO.JLIAMHDKKIP;
		}
		if (FAGMGGJEEDO.ODBDLOGKCGK != 0L)
		{
			ODBDLOGKCGK = FAGMGGJEEDO.ODBDLOGKCGK;
		}
		if (FAGMGGJEEDO.INGKKACELNO != 0L)
		{
			INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
		}
		if (FAGMGGJEEDO.ONICPOLHFEP != 0L)
		{
			ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.BDIADAMEEDL != 0)
		{
			BDIADAMEEDL = FAGMGGJEEDO.BDIADAMEEDL;
		}
		if (FAGMGGJEEDO.AOOEDJNHKMC != null)
		{
			if (AOOEDJNHKMC == null)
			{
				AOOEDJNHKMC = new JPKBLHJDOAI();
			}
			KCOLAOLGKEC.MergeFrom(FAGMGGJEEDO.KCOLAOLGKEC);
		}
		if (FAGMGGJEEDO.MELBAKPCEAI.Length != 0)
		{
			MELBAKPCEAI = FAGMGGJEEDO.MELBAKPCEAI;
		}
		if (FAGMGGJEEDO.DHGGKOOOFJJ != null)
		{
			if (DHGGKOOOFJJ == null)
			{
				DHGGKOOOFJJ = new JPKBLHJDOAI();
			}
			KMDOKMBABOM.MergeFrom(FAGMGGJEEDO.KMDOKMBABOM);
		}
	}

	[DebuggerNonUserCode]
	public CELONHEICEF Clone()
	{
		return new CELONHEICEF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GAGFDKCIFKI != 0)
		{
			num ^= GAGFDKCIFKI.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (JLIAMHDKKIP != 0L)
		{
			num ^= JLIAMHDKKIP.GetHashCode();
		}
		if (ODBDLOGKCGK != 0L)
		{
			num ^= ODBDLOGKCGK.GetHashCode();
		}
		if (INGKKACELNO != 0L)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (ONICPOLHFEP != 0L)
		{
			num ^= ONICPOLHFEP.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (BDIADAMEEDL != 0)
		{
			num ^= BDIADAMEEDL.GetHashCode();
		}
		if (AOOEDJNHKMC != null)
		{
			num ^= KCOLAOLGKEC.GetHashCode();
		}
		if (MELBAKPCEAI.Length != 0)
		{
			num ^= MELBAKPCEAI.GetHashCode();
		}
		if (DHGGKOOOFJJ != null)
		{
			num ^= KMDOKMBABOM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CELONHEICEF()
	{
	}
}
