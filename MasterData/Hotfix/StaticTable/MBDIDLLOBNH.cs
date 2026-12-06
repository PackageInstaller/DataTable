using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBDIDLLOBNH : FNJFJGIKAEC, IMessage<MBDIDLLOBNH>, IMessage, IEquatable<MBDIDLLOBNH>, IDeepCloneable<MBDIDLLOBNH>, OCKHJIPBLAO, LIGPKEOAEBI
{
	private static readonly MessageParser<MBDIDLLOBNH> MMNJJHHIGGP = new MessageParser<MBDIDLLOBNH>(() => new MBDIDLLOBNH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int MHMKHLLBLAG = 3;

	private uint BBFMEGMPIEK;

	public const int CDHAHFHMKMJ = 4;

	private static readonly MapField<uint, uint>.Codec BBGFKPAMCGL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> KAEDFKPDEKH = new MapField<uint, uint>();

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int GGKFBHKANLA = 6;

	private uint ANIGEPFCIAD;

	public const int ILODPIGIPJP = 7;

	private JPKBLHJDOAI APMJGIGHIMF;

	public const int DNAIMLJAGGB = 8;

	private string BFJEPCCJKCH = "";

	public const int HNMGGEKKIDI = 9;

	private string OMKEGKALLKP = "";

	public const int GIJNCNPHNGG = 10;

	private int ICFILDKBCIA;

	[CompilerGenerated]
	private KPMBBCJMLIC BDJHNGEHHNB__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<MBDIDLLOBNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardSpBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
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
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OJBADDCFKGM => KAEDFKPDEKH;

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
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public string KPOEMBNNKPI
	{
		get
		{
			return BFJEPCCJKCH;
		}
		set
		{
			BFJEPCCJKCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AHPHLIONHMJ
	{
		get
		{
			return OMKEGKALLKP;
		}
		set
		{
			OMKEGKALLKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OBAJOGNBPJO
	{
		get
		{
			return ICFILDKBCIA;
		}
		set
		{
			ICFILDKBCIA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public MapField<uint, uint> OEHBJHOIKDN => OJBADDCFKGM;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	public string JMPFMDJJLEG => KPOEMBNNKPI;

	public string ECKKJAEANAE => AHPHLIONHMJ;

	public int CBIMMKAPPAK => OBAJOGNBPJO;

	public KPMBBCJMLIC HNOOJECNHLA
	{
		[CompilerGenerated]
		get
		{
			return BDJHNGEHHNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDJHNGEHHNB__BackingField = value;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBDIDLLOBNH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		num += KAEDFKPDEKH.CalculateSize(BBGFKPAMCGL);
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		if (KPOEMBNNKPI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KPOEMBNNKPI);
		}
		if (AHPHLIONHMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHPHLIONHMJ);
		}
		if (OBAJOGNBPJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OBAJOGNBPJO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBDIDLLOBNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
		{
			KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
		}
		KAEDFKPDEKH.Add(FAGMGGJEEDO.KAEDFKPDEKH);
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
		if (FAGMGGJEEDO.KPOEMBNNKPI.Length != 0)
		{
			KPOEMBNNKPI = FAGMGGJEEDO.KPOEMBNNKPI;
		}
		if (FAGMGGJEEDO.AHPHLIONHMJ.Length != 0)
		{
			AHPHLIONHMJ = FAGMGGJEEDO.AHPHLIONHMJ;
		}
		if (FAGMGGJEEDO.OBAJOGNBPJO != 0)
		{
			OBAJOGNBPJO = FAGMGGJEEDO.OBAJOGNBPJO;
		}
	}

	public void Init()
	{
		if (Enum.IsDefined(typeof(KPMBBCJMLIC.GMLEMBKJDJC), (int)NLCEOGLCJCH))
		{
			HNOOJECNHLA = new KPMBBCJMLIC();
			HNOOJECNHLA.LPGHBBNLIFA((KPMBBCJMLIC.GMLEMBKJDJC)NLCEOGLCJCH, KPOEMBNNKPI, AHPHLIONHMJ, OBAJOGNBPJO);
		}
	}

	[DebuggerNonUserCode]
	public MBDIDLLOBNH(MBDIDLLOBNH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH.Clone();
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
		BFJEPCCJKCH = FAGMGGJEEDO.BFJEPCCJKCH;
		OMKEGKALLKP = FAGMGGJEEDO.OMKEGKALLKP;
		ICFILDKBCIA = FAGMGGJEEDO.ICFILDKBCIA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		KAEDFKPDEKH.WriteTo(PIDKCNDGKEF, BBGFKPAMCGL);
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
		if (KPOEMBNNKPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KPOEMBNNKPI);
		}
		if (AHPHLIONHMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(AHPHLIONHMJ);
		}
		if (OBAJOGNBPJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(OBAJOGNBPJO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MBDIDLLOBNH FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (!OJBADDCFKGM.Equals(FAGMGGJEEDO.OJBADDCFKGM))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		if (KPOEMBNNKPI != FAGMGGJEEDO.KPOEMBNNKPI)
		{
			return false;
		}
		if (AHPHLIONHMJ != FAGMGGJEEDO.AHPHLIONHMJ)
		{
			return false;
		}
		if (OBAJOGNBPJO != FAGMGGJEEDO.OBAJOGNBPJO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MBDIDLLOBNH Clone()
	{
		return new MBDIDLLOBNH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		num ^= OJBADDCFKGM.GetHashCode();
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		if (KPOEMBNNKPI.Length != 0)
		{
			num ^= KPOEMBNNKPI.GetHashCode();
		}
		if (AHPHLIONHMJ.Length != 0)
		{
			num ^= AHPHLIONHMJ.GetHashCode();
		}
		if (OBAJOGNBPJO != 0)
		{
			num ^= OBAJOGNBPJO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MBDIDLLOBNH()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				KAEDFKPDEKH.AddEntriesFrom(NJLELAOLJLP, BBGFKPAMCGL);
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			case 66u:
				KPOEMBNNKPI = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				AHPHLIONHMJ = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				OBAJOGNBPJO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
