using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMMFOOOJLPO : FNJFJGIKAEC, IMessage<NMMFOOOJLPO>, IMessage, IEquatable<NMMFOOOJLPO>, IDeepCloneable<NMMFOOOJLPO>
{
	private static readonly MessageParser<NMMFOOOJLPO> MMNJJHHIGGP = new MessageParser<NMMFOOOJLPO>(() => new NMMFOOOJLPO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int LAJALFJENKH = 3;

	private int PIHDDFKBLJN;

	public const int MBKDANLEPDK = 4;

	private int GCMIOPOCHGH;

	public const int DCNILFMJKJN = 5;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int JMGEACOOBLE = 6;

	private string KEEEMNPIOKE = "";

	public const int ACJOIOJCNFI = 7;

	private uint OHHNPFCDMGA;

	public const int OIOIAIJKDPD = 8;

	private uint PBIAOLFIJOP;

	public const int ILBBHNCHACP = 9;

	private uint DLAIHLONEDH;

	public const int PAFPEPPBKHG = 10;

	private static readonly FieldCodec<uint> FDFOKCBHABJ = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> IPGGAHHACHJ = new RepeatedField<uint>();

	public const int CGMCGNDPJNB = 11;

	private uint DOBJILKCAHJ;

	public const int GFDJCHHCLPO = 12;

	private uint DCGPAAJHMOO;

	public const int IFHLEIIDLBI = 13;

	private uint OJDADOCHGJH;

	public const int AMMFGHJBPKF = 14;

	private uint NLCNAJOLDNP;

	[DebuggerNonUserCode]
	public static MessageParser<NMMFOOOJLPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UavArmReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IILPPJKCLIO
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
	public int NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string IJAPOAHAAJM
	{
		get
		{
			return KEEEMNPIOKE;
		}
		set
		{
			KEEEMNPIOKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJJAJOADEGG
	{
		get
		{
			return DLAIHLONEDH;
		}
		set
		{
			DLAIHLONEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LFMLJDALFEK => IPGGAHHACHJ;

	[DebuggerNonUserCode]
	public uint LLGHPMIPGFJ
	{
		get
		{
			return DOBJILKCAHJ;
		}
		set
		{
			DOBJILKCAHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFGLBPFJAHK
	{
		get
		{
			return DCGPAAJHMOO;
		}
		set
		{
			DCGPAAJHMOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNJGHFIMECB
	{
		get
		{
			return OJDADOCHGJH;
		}
		set
		{
			OJDADOCHGJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GFJKKHNMCLK
	{
		get
		{
			return NLCNAJOLDNP;
		}
		set
		{
			NLCNAJOLDNP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public int LLHOLOLDGHL => IILPPJKCLIO;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string NOAHFPNCGBI => IJAPOAHAAJM;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint KDJGOMNJJDG => GJJAJOADEGG;

	public RepeatedField<uint> OPALIHJECHF => LFMLJDALFEK;

	public uint LCNJJMNLDJM => LLGHPMIPGFJ;

	public uint APFFONCBFJO => HFGLBPFJAHK;

	public uint NNEPIGDNEGL => MNJGHFIMECB;

	public uint KGEHLFHAECM => GFJKKHNMCLK;

	[DebuggerNonUserCode]
	public NMMFOOOJLPO(NMMFOOOJLPO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		KEEEMNPIOKE = FAGMGGJEEDO.KEEEMNPIOKE;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		DLAIHLONEDH = FAGMGGJEEDO.DLAIHLONEDH;
		IPGGAHHACHJ = FAGMGGJEEDO.IPGGAHHACHJ.Clone();
		DOBJILKCAHJ = FAGMGGJEEDO.DOBJILKCAHJ;
		DCGPAAJHMOO = FAGMGGJEEDO.DCGPAAJHMOO;
		OJDADOCHGJH = FAGMGGJEEDO.OJDADOCHGJH;
		NLCNAJOLDNP = FAGMGGJEEDO.NLCNAJOLDNP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMMFOOOJLPO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (IJAPOAHAAJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IJAPOAHAAJM);
		}
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (GJJAJOADEGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GJJAJOADEGG);
		}
		IPGGAHHACHJ.WriteTo(PIDKCNDGKEF, FDFOKCBHABJ);
		if (LLGHPMIPGFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LLGHPMIPGFJ);
		}
		if (HFGLBPFJAHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HFGLBPFJAHK);
		}
		if (MNJGHFIMECB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MNJGHFIMECB);
		}
		if (GFJKKHNMCLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GFJKKHNMCLK);
		}
	}

	[DebuggerNonUserCode]
	public NMMFOOOJLPO()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NMMFOOOJLPO Clone()
	{
		return new NMMFOOOJLPO(this);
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
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 50u:
				IJAPOAHAAJM = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GJJAJOADEGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				IPGGAHHACHJ.AddEntriesFrom(NJLELAOLJLP, FDFOKCBHABJ);
				break;
			case 88u:
				LLGHPMIPGFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HFGLBPFJAHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				MNJGHFIMECB = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				GFJKKHNMCLK = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (IJAPOAHAAJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJAPOAHAAJM);
		}
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (GJJAJOADEGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJJAJOADEGG);
		}
		num += IPGGAHHACHJ.CalculateSize(FDFOKCBHABJ);
		if (LLGHPMIPGFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLGHPMIPGFJ);
		}
		if (HFGLBPFJAHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFGLBPFJAHK);
		}
		if (MNJGHFIMECB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNJGHFIMECB);
		}
		if (GFJKKHNMCLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFJKKHNMCLK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMMFOOOJLPO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.IJAPOAHAAJM.Length != 0)
		{
			IJAPOAHAAJM = FAGMGGJEEDO.IJAPOAHAAJM;
		}
		if (FAGMGGJEEDO.JINKPHMFNAN != 0)
		{
			JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.GJJAJOADEGG != 0)
		{
			GJJAJOADEGG = FAGMGGJEEDO.GJJAJOADEGG;
		}
		IPGGAHHACHJ.Add(FAGMGGJEEDO.IPGGAHHACHJ);
		if (FAGMGGJEEDO.LLGHPMIPGFJ != 0)
		{
			LLGHPMIPGFJ = FAGMGGJEEDO.LLGHPMIPGFJ;
		}
		if (FAGMGGJEEDO.HFGLBPFJAHK != 0)
		{
			HFGLBPFJAHK = FAGMGGJEEDO.HFGLBPFJAHK;
		}
		if (FAGMGGJEEDO.MNJGHFIMECB != 0)
		{
			MNJGHFIMECB = FAGMGGJEEDO.MNJGHFIMECB;
		}
		if (FAGMGGJEEDO.GFJKKHNMCLK != 0)
		{
			GFJKKHNMCLK = FAGMGGJEEDO.GFJKKHNMCLK;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NMMFOOOJLPO FAGMGGJEEDO)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (IJAPOAHAAJM != FAGMGGJEEDO.IJAPOAHAAJM)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (GJJAJOADEGG != FAGMGGJEEDO.GJJAJOADEGG)
		{
			return false;
		}
		if (!IPGGAHHACHJ.Equals(FAGMGGJEEDO.IPGGAHHACHJ))
		{
			return false;
		}
		if (LLGHPMIPGFJ != FAGMGGJEEDO.LLGHPMIPGFJ)
		{
			return false;
		}
		if (HFGLBPFJAHK != FAGMGGJEEDO.HFGLBPFJAHK)
		{
			return false;
		}
		if (MNJGHFIMECB != FAGMGGJEEDO.MNJGHFIMECB)
		{
			return false;
		}
		if (GFJKKHNMCLK != FAGMGGJEEDO.GFJKKHNMCLK)
		{
			return false;
		}
		return true;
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
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (IJAPOAHAAJM.Length != 0)
		{
			num ^= IJAPOAHAAJM.GetHashCode();
		}
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (GJJAJOADEGG != 0)
		{
			num ^= GJJAJOADEGG.GetHashCode();
		}
		num ^= IPGGAHHACHJ.GetHashCode();
		if (LLGHPMIPGFJ != 0)
		{
			num ^= LLGHPMIPGFJ.GetHashCode();
		}
		if (HFGLBPFJAHK != 0)
		{
			num ^= HFGLBPFJAHK.GetHashCode();
		}
		if (MNJGHFIMECB != 0)
		{
			num ^= MNJGHFIMECB.GetHashCode();
		}
		if (GFJKKHNMCLK != 0)
		{
			num ^= GFJKKHNMCLK.GetHashCode();
		}
		return num;
	}
}
