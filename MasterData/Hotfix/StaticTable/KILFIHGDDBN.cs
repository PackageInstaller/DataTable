using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KILFIHGDDBN : FNJFJGIKAEC, IMessage<KILFIHGDDBN>, IMessage, IEquatable<KILFIHGDDBN>, IDeepCloneable<KILFIHGDDBN>
{
	private static readonly MessageParser<KILFIHGDDBN> MMNJJHHIGGP = new MessageParser<KILFIHGDDBN>(() => new KILFIHGDDBN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int LGGHMEGCALN = 3;

	private uint MJLALMLBKDN;

	public const int EMHAPCHBLCE = 4;

	private uint KKOLDLNIGNP;

	public const int GAMNCCFOAHN = 5;

	private uint NCIJMHEIIJC;

	public const int NKKNCGENBIA = 6;

	private string FPCJBLGIDJL = "";

	public const int NOMODGEFLDM = 7;

	private string BOECJAKDOOE = "";

	public const int HCLLKDMIALL = 8;

	private static readonly FieldCodec<uint> JPFILJPBINO = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> LGFKGBCOFNK = new RepeatedField<uint>();

	public const int GGKFBHKANLA = 9;

	private uint ANIGEPFCIAD;

	public const int FLLKNKPABOK = 10;

	private uint GDGNEEOFAFM;

	public const int AKBFIJGBIBL = 11;

	private bool AFJOCGCJLBG;

	public const int BKEFEHOPBAE = 12;

	private uint BBOALKPCCJK;

	public const int AJGEFCIMINH = 13;

	private uint NFIGAPHBLPF;

	[DebuggerNonUserCode]
	public static MessageParser<KILFIHGDDBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicMapGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OIGDPGDKEJO
	{
		get
		{
			return KKOLDLNIGNP;
		}
		set
		{
			KKOLDLNIGNP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFFJNBOFKEC
	{
		get
		{
			return NCIJMHEIIJC;
		}
		set
		{
			NCIJMHEIIJC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGKGNKAIOLP
	{
		get
		{
			return FPCJBLGIDJL;
		}
		set
		{
			FPCJBLGIDJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AKAGHDDIHGA
	{
		get
		{
			return BOECJAKDOOE;
		}
		set
		{
			BOECJAKDOOE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DCKHJEPAPOG => LGFKGBCOFNK;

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
	public uint KLCNAEHBMCP
	{
		get
		{
			return GDGNEEOFAFM;
		}
		set
		{
			GDGNEEOFAFM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MINPMCHOBMH
	{
		get
		{
			return AFJOCGCJLBG;
		}
		set
		{
			AFJOCGCJLBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EALGCBOKIED
	{
		get
		{
			return BBOALKPCCJK;
		}
		set
		{
			BBOALKPCCJK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJDKNMDBALO
	{
		get
		{
			return NFIGAPHBLPF;
		}
		set
		{
			NFIGAPHBLPF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint NIDGLMBIABG => OIGDPGDKEJO;

	public uint FLAJPNPHHJE => MFFJNBOFKEC;

	public string OOKIFCIIBMA => CGKGNKAIOLP;

	public string NFFIJLJBBCE => AKAGHDDIHGA;

	public RepeatedField<uint> BJCLDOAMCNB => DCKHJEPAPOG;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint JAIKEODLIDN => KLCNAEHBMCP;

	public bool BCEFICEIEHE => MINPMCHOBMH;

	public uint FGIKCADLJOH => EALGCBOKIED;

	public uint MEPPMFGAMDE => OJDKNMDBALO;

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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIGDPGDKEJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MFFJNBOFKEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CGKGNKAIOLP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				AKAGHDDIHGA = NJLELAOLJLP.ReadString();
				break;
			case 64u:
			case 66u:
				LGFKGBCOFNK.AddEntriesFrom(NJLELAOLJLP, JPFILJPBINO);
				break;
			case 72u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KLCNAEHBMCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MINPMCHOBMH = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				EALGCBOKIED = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OJDKNMDBALO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KILFIHGDDBN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KILFIHGDDBN FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (OIGDPGDKEJO != FAGMGGJEEDO.OIGDPGDKEJO)
		{
			return false;
		}
		if (MFFJNBOFKEC != FAGMGGJEEDO.MFFJNBOFKEC)
		{
			return false;
		}
		if (CGKGNKAIOLP != FAGMGGJEEDO.CGKGNKAIOLP)
		{
			return false;
		}
		if (AKAGHDDIHGA != FAGMGGJEEDO.AKAGHDDIHGA)
		{
			return false;
		}
		if (!LGFKGBCOFNK.Equals(FAGMGGJEEDO.LGFKGBCOFNK))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (KLCNAEHBMCP != FAGMGGJEEDO.KLCNAEHBMCP)
		{
			return false;
		}
		if (MINPMCHOBMH != FAGMGGJEEDO.MINPMCHOBMH)
		{
			return false;
		}
		if (EALGCBOKIED != FAGMGGJEEDO.EALGCBOKIED)
		{
			return false;
		}
		if (OJDKNMDBALO != FAGMGGJEEDO.OJDKNMDBALO)
		{
			return false;
		}
		return true;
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
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (OIGDPGDKEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIGDPGDKEJO);
		}
		if (MFFJNBOFKEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MFFJNBOFKEC);
		}
		if (CGKGNKAIOLP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CGKGNKAIOLP);
		}
		if (AKAGHDDIHGA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AKAGHDDIHGA);
		}
		LGFKGBCOFNK.WriteTo(PIDKCNDGKEF, JPFILJPBINO);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (KLCNAEHBMCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KLCNAEHBMCP);
		}
		if (MINPMCHOBMH)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(MINPMCHOBMH);
		}
		if (EALGCBOKIED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(EALGCBOKIED);
		}
		if (OJDKNMDBALO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OJDKNMDBALO);
		}
	}

	[DebuggerNonUserCode]
	public KILFIHGDDBN Clone()
	{
		return new KILFIHGDDBN(this);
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
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (OIGDPGDKEJO != 0)
		{
			num ^= OIGDPGDKEJO.GetHashCode();
		}
		if (MFFJNBOFKEC != 0)
		{
			num ^= MFFJNBOFKEC.GetHashCode();
		}
		if (CGKGNKAIOLP.Length != 0)
		{
			num ^= CGKGNKAIOLP.GetHashCode();
		}
		if (AKAGHDDIHGA.Length != 0)
		{
			num ^= AKAGHDDIHGA.GetHashCode();
		}
		num ^= LGFKGBCOFNK.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (KLCNAEHBMCP != 0)
		{
			num ^= KLCNAEHBMCP.GetHashCode();
		}
		if (MINPMCHOBMH)
		{
			num ^= MINPMCHOBMH.GetHashCode();
		}
		if (EALGCBOKIED != 0)
		{
			num ^= EALGCBOKIED.GetHashCode();
		}
		if (OJDKNMDBALO != 0)
		{
			num ^= OJDKNMDBALO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KILFIHGDDBN);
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
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (OIGDPGDKEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIGDPGDKEJO);
		}
		if (MFFJNBOFKEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFFJNBOFKEC);
		}
		if (CGKGNKAIOLP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGKGNKAIOLP);
		}
		if (AKAGHDDIHGA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AKAGHDDIHGA);
		}
		num += LGFKGBCOFNK.CalculateSize(JPFILJPBINO);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (KLCNAEHBMCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLCNAEHBMCP);
		}
		if (MINPMCHOBMH)
		{
			num += 2;
		}
		if (EALGCBOKIED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EALGCBOKIED);
		}
		if (OJDKNMDBALO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJDKNMDBALO);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KILFIHGDDBN(KILFIHGDDBN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		KKOLDLNIGNP = FAGMGGJEEDO.KKOLDLNIGNP;
		NCIJMHEIIJC = FAGMGGJEEDO.NCIJMHEIIJC;
		FPCJBLGIDJL = FAGMGGJEEDO.FPCJBLGIDJL;
		BOECJAKDOOE = FAGMGGJEEDO.BOECJAKDOOE;
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		GDGNEEOFAFM = FAGMGGJEEDO.GDGNEEOFAFM;
		AFJOCGCJLBG = FAGMGGJEEDO.AFJOCGCJLBG;
		BBOALKPCCJK = FAGMGGJEEDO.BBOALKPCCJK;
		NFIGAPHBLPF = FAGMGGJEEDO.NFIGAPHBLPF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KILFIHGDDBN FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.OIGDPGDKEJO != 0)
		{
			OIGDPGDKEJO = FAGMGGJEEDO.OIGDPGDKEJO;
		}
		if (FAGMGGJEEDO.MFFJNBOFKEC != 0)
		{
			MFFJNBOFKEC = FAGMGGJEEDO.MFFJNBOFKEC;
		}
		if (FAGMGGJEEDO.CGKGNKAIOLP.Length != 0)
		{
			CGKGNKAIOLP = FAGMGGJEEDO.CGKGNKAIOLP;
		}
		if (FAGMGGJEEDO.AKAGHDDIHGA.Length != 0)
		{
			AKAGHDDIHGA = FAGMGGJEEDO.AKAGHDDIHGA;
		}
		LGFKGBCOFNK.Add(FAGMGGJEEDO.LGFKGBCOFNK);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.KLCNAEHBMCP != 0)
		{
			KLCNAEHBMCP = FAGMGGJEEDO.KLCNAEHBMCP;
		}
		if (FAGMGGJEEDO.MINPMCHOBMH)
		{
			MINPMCHOBMH = FAGMGGJEEDO.MINPMCHOBMH;
		}
		if (FAGMGGJEEDO.EALGCBOKIED != 0)
		{
			EALGCBOKIED = FAGMGGJEEDO.EALGCBOKIED;
		}
		if (FAGMGGJEEDO.OJDKNMDBALO != 0)
		{
			OJDKNMDBALO = FAGMGGJEEDO.OJDKNMDBALO;
		}
	}
}
