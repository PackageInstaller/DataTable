using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJDHGNEBEPI : FNJFJGIKAEC, IMessage<KJDHGNEBEPI>, IMessage, IEquatable<KJDHGNEBEPI>, IDeepCloneable<KJDHGNEBEPI>
{
	private static readonly MessageParser<KJDHGNEBEPI> MMNJJHHIGGP = new MessageParser<KJDHGNEBEPI>(() => new KJDHGNEBEPI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AHPCCAMPION = 2;

	private int FGKHLDKKLJL;

	public const int GGJPECHFGAG = 3;

	private JPKBLHJDOAI HDIILBFGJLC;

	public const int IHDHKIMFFDH = 4;

	private uint HLHDIDNHIHF;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HOKBCGJMFMC = 6;

	private uint FDEDHAHMGNB;

	public const int LGGHMEGCALN = 7;

	private uint MJLALMLBKDN;

	public const int IFKEGEKEFHB = 8;

	private string IKINIOKBIPH = "";

	public const int AMHBICOKHIL = 9;

	private static readonly FieldCodec<uint> LHDOFHIIEHD = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EPJCECBLKAG = new RepeatedField<uint>();

	public const int NEHHOABOADL = 10;

	private string LKIKMHPKHGA = "";

	public const int IFFKPNFBKAB = 11;

	private static readonly FieldCodec<uint> MGHBAJPCPFJ = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> JFNDFGDKMNP = new RepeatedField<uint>();

	public const int GGKFBHKANLA = 12;

	private uint ANIGEPFCIAD;

	[DebuggerNonUserCode]
	public static MessageParser<KJDHGNEBEPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpDummyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FONDJIHJDND
	{
		get
		{
			return HDIILBFGJLC;
		}
		set
		{
			HDIILBFGJLC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPNLFHJKAGP
	{
		get
		{
			return HLHDIDNHIHF;
		}
		set
		{
			HLHDIDNHIHF = value;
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
	public uint GDCAAELMKBE
	{
		get
		{
			return FDEDHAHMGNB;
		}
		set
		{
			FDEDHAHMGNB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public string KFIFHONPFOH
	{
		get
		{
			return IKINIOKBIPH;
		}
		set
		{
			IKINIOKBIPH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACDMMBKNKAJ => EPJCECBLKAG;

	[DebuggerNonUserCode]
	public string MKPAKOGDGEA
	{
		get
		{
			return LKIKMHPKHGA;
		}
		set
		{
			LKIKMHPKHGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFFFIDCBIPE => JFNDFGDKMNP;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int MGGAMAAKFEI => IJKEAFKNBND;

	public JPKBLHJDOAI IAIJNOLCJLE => FONDJIHJDND;

	public uint PADGDNLDBBF => EPNLFHJKAGP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NICODGJNKBK => GDCAAELMKBE;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public string OMCEIPCFBPD => KFIFHONPFOH;

	public RepeatedField<uint> HMAJBHGINGM => ACDMMBKNKAJ;

	public string HFBJBPIBIJD => MKPAKOGDGEA;

	public RepeatedField<uint> OLBLDAPHLBF => HFFFIDCBIPE;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	[DebuggerNonUserCode]
	public void MergeFrom(KJDHGNEBEPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.HDIILBFGJLC != null)
		{
			if (HDIILBFGJLC == null)
			{
				HDIILBFGJLC = new JPKBLHJDOAI();
			}
			FONDJIHJDND.MergeFrom(FAGMGGJEEDO.FONDJIHJDND);
		}
		if (FAGMGGJEEDO.EPNLFHJKAGP != 0)
		{
			EPNLFHJKAGP = FAGMGGJEEDO.EPNLFHJKAGP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GDCAAELMKBE != 0)
		{
			GDCAAELMKBE = FAGMGGJEEDO.GDCAAELMKBE;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.KFIFHONPFOH.Length != 0)
		{
			KFIFHONPFOH = FAGMGGJEEDO.KFIFHONPFOH;
		}
		EPJCECBLKAG.Add(FAGMGGJEEDO.EPJCECBLKAG);
		if (FAGMGGJEEDO.MKPAKOGDGEA.Length != 0)
		{
			MKPAKOGDGEA = FAGMGGJEEDO.MKPAKOGDGEA;
		}
		JFNDFGDKMNP.Add(FAGMGGJEEDO.JFNDFGDKMNP);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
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
				IJKEAFKNBND = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (HDIILBFGJLC == null)
				{
					HDIILBFGJLC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HDIILBFGJLC);
				break;
			case 32u:
				EPNLFHJKAGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
				GDCAAELMKBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				KFIFHONPFOH = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				EPJCECBLKAG.AddEntriesFrom(NJLELAOLJLP, LHDOFHIIEHD);
				break;
			case 82u:
				MKPAKOGDGEA = NJLELAOLJLP.ReadString();
				break;
			case 88u:
			case 90u:
				JFNDFGDKMNP.AddEntriesFrom(NJLELAOLJLP, MGHBAJPCPFJ);
				break;
			case 96u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KJDHGNEBEPI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KJDHGNEBEPI(KJDHGNEBEPI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		FONDJIHJDND = ((FAGMGGJEEDO.HDIILBFGJLC != null) ? FAGMGGJEEDO.FONDJIHJDND.Clone() : null);
		HLHDIDNHIHF = FAGMGGJEEDO.HLHDIDNHIHF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		FDEDHAHMGNB = FAGMGGJEEDO.FDEDHAHMGNB;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		IKINIOKBIPH = FAGMGGJEEDO.IKINIOKBIPH;
		EPJCECBLKAG = FAGMGGJEEDO.EPJCECBLKAG.Clone();
		LKIKMHPKHGA = FAGMGGJEEDO.LKIKMHPKHGA;
		JFNDFGDKMNP = FAGMGGJEEDO.JFNDFGDKMNP.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
	}

	[DebuggerNonUserCode]
	public bool Equals(KJDHGNEBEPI FAGMGGJEEDO)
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
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (!object.Equals(FONDJIHJDND, FAGMGGJEEDO.FONDJIHJDND))
		{
			return false;
		}
		if (EPNLFHJKAGP != FAGMGGJEEDO.EPNLFHJKAGP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GDCAAELMKBE != FAGMGGJEEDO.GDCAAELMKBE)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (KFIFHONPFOH != FAGMGGJEEDO.KFIFHONPFOH)
		{
			return false;
		}
		if (!EPJCECBLKAG.Equals(FAGMGGJEEDO.EPJCECBLKAG))
		{
			return false;
		}
		if (MKPAKOGDGEA != FAGMGGJEEDO.MKPAKOGDGEA)
		{
			return false;
		}
		if (!JFNDFGDKMNP.Equals(FAGMGGJEEDO.JFNDFGDKMNP))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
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
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (HDIILBFGJLC != null)
		{
			num ^= FONDJIHJDND.GetHashCode();
		}
		if (EPNLFHJKAGP != 0)
		{
			num ^= EPNLFHJKAGP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GDCAAELMKBE != 0)
		{
			num ^= GDCAAELMKBE.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (KFIFHONPFOH.Length != 0)
		{
			num ^= KFIFHONPFOH.GetHashCode();
		}
		num ^= EPJCECBLKAG.GetHashCode();
		if (MKPAKOGDGEA.Length != 0)
		{
			num ^= MKPAKOGDGEA.GetHashCode();
		}
		num ^= JFNDFGDKMNP.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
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
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IJKEAFKNBND);
		}
		if (HDIILBFGJLC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FONDJIHJDND);
		}
		if (EPNLFHJKAGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EPNLFHJKAGP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GDCAAELMKBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GDCAAELMKBE);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (KFIFHONPFOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KFIFHONPFOH);
		}
		EPJCECBLKAG.WriteTo(PIDKCNDGKEF, LHDOFHIIEHD);
		if (MKPAKOGDGEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(MKPAKOGDGEA);
		}
		JFNDFGDKMNP.WriteTo(PIDKCNDGKEF, MGHBAJPCPFJ);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KJDHGNEBEPI Clone()
	{
		return new KJDHGNEBEPI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJKEAFKNBND);
		}
		if (HDIILBFGJLC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FONDJIHJDND);
		}
		if (EPNLFHJKAGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPNLFHJKAGP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GDCAAELMKBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDCAAELMKBE);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (KFIFHONPFOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KFIFHONPFOH);
		}
		num += EPJCECBLKAG.CalculateSize(LHDOFHIIEHD);
		if (MKPAKOGDGEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MKPAKOGDGEA);
		}
		num += JFNDFGDKMNP.CalculateSize(MGHBAJPCPFJ);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJDHGNEBEPI);
	}
}
