using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJIJACFLDLL : FNJFJGIKAEC, IMessage<EJIJACFLDLL>, IMessage, IEquatable<EJIJACFLDLL>, IDeepCloneable<EJIJACFLDLL>
{
	private static readonly MessageParser<EJIJACFLDLL> MMNJJHHIGGP = new MessageParser<EJIJACFLDLL>(() => new EJIJACFLDLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int OAGMJJIGLHF = 3;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	public const int MOODGJFENHK = 4;

	private static readonly FieldCodec<uint> DEEMGNLJHGJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EFGDALFCENL = new RepeatedField<uint>();

	public const int ECAMFPIEKLH = 5;

	private uint OHAMBHDECEH;

	public const int FAEINPKOPJO = 6;

	private uint FJCPCNICLLF;

	public const int BAFJHBFLPMC = 7;

	private uint GBGLHAHNPKL;

	public const int LACPNBFJKHH = 8;

	private static readonly FieldCodec<uint> KICHAMHIKPO = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> BKNHBBEPDGG = new RepeatedField<uint>();

	public const int OHEIDJGIFDA = 9;

	private static readonly FieldCodec<uint> AKKNNABJEFK = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EKOFDNEHECD = new RepeatedField<uint>();

	public const int LIAENAIKLMP = 10;

	private JPKBLHJDOAI EBKOAEEKBIM;

	public const int LEJJCNAEBIP = 11;

	private JPKBLHJDOAI ALNNOEDCGJP;

	public const int ILMDIFAHIIG = 12;

	private string PLGGAPEFEGI = "";

	public const int NPLCKONFHAM = 13;

	private string KOENKENBCJI = "";

	public const int KNFFIHHJJMA = 14;

	private uint BKJGECDPAFG;

	[DebuggerNonUserCode]
	public static MessageParser<EJIJACFLDLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLFHDBOKJBD => EFGDALFCENL;

	[DebuggerNonUserCode]
	public uint HAAIPHNEGLK
	{
		get
		{
			return OHAMBHDECEH;
		}
		set
		{
			OHAMBHDECEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAGJOGKMMNO
	{
		get
		{
			return FJCPCNICLLF;
		}
		set
		{
			FJCPCNICLLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGADLIMGCHG
	{
		get
		{
			return GBGLHAHNPKL;
		}
		set
		{
			GBGLHAHNPKL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OIGMIAGNGBD => BKNHBBEPDGG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CFLCHODADNC => EKOFDNEHECD;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NAMLFGPIBPA
	{
		get
		{
			return EBKOAEEKBIM;
		}
		set
		{
			EBKOAEEKBIM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BKMBNPFIAAE
	{
		get
		{
			return ALNNOEDCGJP;
		}
		set
		{
			ALNNOEDCGJP = value;
		}
	}

	[DebuggerNonUserCode]
	public string MAMIGCCIMAK
	{
		get
		{
			return PLGGAPEFEGI;
		}
		set
		{
			PLGGAPEFEGI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HJOODPGDDIG
	{
		get
		{
			return KOENKENBCJI;
		}
		set
		{
			KOENKENBCJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ODJFFJANFMP
	{
		get
		{
			return BKJGECDPAFG;
		}
		set
		{
			BKJGECDPAFG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> MOELFJNGPDD => MCECGOJNAPA;

	public RepeatedField<uint> JLABLMGFMKC => NLFHDBOKJBD;

	public uint KAMKEEKOFNL => HAAIPHNEGLK;

	public uint LMIOHLDEPHG => MAGJOGKMMNO;

	public uint DLHBPIPIJGK => IGADLIMGCHG;

	public RepeatedField<uint> OFDDHDJLKAP => OIGMIAGNGBD;

	public RepeatedField<uint> PJEFBOMEHLN => CFLCHODADNC;

	public JPKBLHJDOAI ILKIEMINLIB => NAMLFGPIBPA;

	public JPKBLHJDOAI FCACDNJAGMD => BKMBNPFIAAE;

	public string BDPLMAEIGEC => MAMIGCCIMAK;

	public string LKLKHPPHNIH => HJOODPGDDIG;

	public uint MEAMCEJCIIN => ODJFFJANFMP;

	[DebuggerNonUserCode]
	public EJIJACFLDLL Clone()
	{
		return new EJIJACFLDLL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJIJACFLDLL FAGMGGJEEDO)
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
		EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		EFGDALFCENL.Add(FAGMGGJEEDO.EFGDALFCENL);
		if (FAGMGGJEEDO.HAAIPHNEGLK != 0)
		{
			HAAIPHNEGLK = FAGMGGJEEDO.HAAIPHNEGLK;
		}
		if (FAGMGGJEEDO.MAGJOGKMMNO != 0)
		{
			MAGJOGKMMNO = FAGMGGJEEDO.MAGJOGKMMNO;
		}
		if (FAGMGGJEEDO.IGADLIMGCHG != 0)
		{
			IGADLIMGCHG = FAGMGGJEEDO.IGADLIMGCHG;
		}
		BKNHBBEPDGG.Add(FAGMGGJEEDO.BKNHBBEPDGG);
		EKOFDNEHECD.Add(FAGMGGJEEDO.EKOFDNEHECD);
		if (FAGMGGJEEDO.EBKOAEEKBIM != null)
		{
			if (EBKOAEEKBIM == null)
			{
				EBKOAEEKBIM = new JPKBLHJDOAI();
			}
			NAMLFGPIBPA.MergeFrom(FAGMGGJEEDO.NAMLFGPIBPA);
		}
		if (FAGMGGJEEDO.ALNNOEDCGJP != null)
		{
			if (ALNNOEDCGJP == null)
			{
				ALNNOEDCGJP = new JPKBLHJDOAI();
			}
			BKMBNPFIAAE.MergeFrom(FAGMGGJEEDO.BKMBNPFIAAE);
		}
		if (FAGMGGJEEDO.MAMIGCCIMAK.Length != 0)
		{
			MAMIGCCIMAK = FAGMGGJEEDO.MAMIGCCIMAK;
		}
		if (FAGMGGJEEDO.HJOODPGDDIG.Length != 0)
		{
			HJOODPGDDIG = FAGMGGJEEDO.HJOODPGDDIG;
		}
		if (FAGMGGJEEDO.ODJFFJANFMP != 0)
		{
			ODJFFJANFMP = FAGMGGJEEDO.ODJFFJANFMP;
		}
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
		num ^= EMPOALIKOMG.GetHashCode();
		num ^= EFGDALFCENL.GetHashCode();
		if (HAAIPHNEGLK != 0)
		{
			num ^= HAAIPHNEGLK.GetHashCode();
		}
		if (MAGJOGKMMNO != 0)
		{
			num ^= MAGJOGKMMNO.GetHashCode();
		}
		if (IGADLIMGCHG != 0)
		{
			num ^= IGADLIMGCHG.GetHashCode();
		}
		num ^= BKNHBBEPDGG.GetHashCode();
		num ^= EKOFDNEHECD.GetHashCode();
		if (EBKOAEEKBIM != null)
		{
			num ^= NAMLFGPIBPA.GetHashCode();
		}
		if (ALNNOEDCGJP != null)
		{
			num ^= BKMBNPFIAAE.GetHashCode();
		}
		if (MAMIGCCIMAK.Length != 0)
		{
			num ^= MAMIGCCIMAK.GetHashCode();
		}
		if (HJOODPGDDIG.Length != 0)
		{
			num ^= HJOODPGDDIG.GetHashCode();
		}
		if (ODJFFJANFMP != 0)
		{
			num ^= ODJFFJANFMP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJIJACFLDLL);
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
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		num += EFGDALFCENL.CalculateSize(DEEMGNLJHGJ);
		if (HAAIPHNEGLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAAIPHNEGLK);
		}
		if (MAGJOGKMMNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGJOGKMMNO);
		}
		if (IGADLIMGCHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGADLIMGCHG);
		}
		num += BKNHBBEPDGG.CalculateSize(KICHAMHIKPO);
		num += EKOFDNEHECD.CalculateSize(AKKNNABJEFK);
		if (EBKOAEEKBIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NAMLFGPIBPA);
		}
		if (ALNNOEDCGJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKMBNPFIAAE);
		}
		if (MAMIGCCIMAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MAMIGCCIMAK);
		}
		if (HJOODPGDDIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJOODPGDDIG);
		}
		if (ODJFFJANFMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODJFFJANFMP);
		}
		return num;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
		EFGDALFCENL.WriteTo(PIDKCNDGKEF, DEEMGNLJHGJ);
		if (HAAIPHNEGLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HAAIPHNEGLK);
		}
		if (MAGJOGKMMNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MAGJOGKMMNO);
		}
		if (IGADLIMGCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IGADLIMGCHG);
		}
		BKNHBBEPDGG.WriteTo(PIDKCNDGKEF, KICHAMHIKPO);
		EKOFDNEHECD.WriteTo(PIDKCNDGKEF, AKKNNABJEFK);
		if (EBKOAEEKBIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NAMLFGPIBPA);
		}
		if (ALNNOEDCGJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(BKMBNPFIAAE);
		}
		if (MAMIGCCIMAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(MAMIGCCIMAK);
		}
		if (HJOODPGDDIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(HJOODPGDDIG);
		}
		if (ODJFFJANFMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(ODJFFJANFMP);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			case 32u:
			case 34u:
				EFGDALFCENL.AddEntriesFrom(NJLELAOLJLP, DEEMGNLJHGJ);
				break;
			case 40u:
				HAAIPHNEGLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MAGJOGKMMNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IGADLIMGCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				BKNHBBEPDGG.AddEntriesFrom(NJLELAOLJLP, KICHAMHIKPO);
				break;
			case 72u:
			case 74u:
				EKOFDNEHECD.AddEntriesFrom(NJLELAOLJLP, AKKNNABJEFK);
				break;
			case 82u:
				if (EBKOAEEKBIM == null)
				{
					EBKOAEEKBIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EBKOAEEKBIM);
				break;
			case 90u:
				if (ALNNOEDCGJP == null)
				{
					ALNNOEDCGJP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ALNNOEDCGJP);
				break;
			case 98u:
				MAMIGCCIMAK = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				HJOODPGDDIG = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				ODJFFJANFMP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EJIJACFLDLL FAGMGGJEEDO)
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
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		if (!EFGDALFCENL.Equals(FAGMGGJEEDO.EFGDALFCENL))
		{
			return false;
		}
		if (HAAIPHNEGLK != FAGMGGJEEDO.HAAIPHNEGLK)
		{
			return false;
		}
		if (MAGJOGKMMNO != FAGMGGJEEDO.MAGJOGKMMNO)
		{
			return false;
		}
		if (IGADLIMGCHG != FAGMGGJEEDO.IGADLIMGCHG)
		{
			return false;
		}
		if (!BKNHBBEPDGG.Equals(FAGMGGJEEDO.BKNHBBEPDGG))
		{
			return false;
		}
		if (!EKOFDNEHECD.Equals(FAGMGGJEEDO.EKOFDNEHECD))
		{
			return false;
		}
		if (!object.Equals(NAMLFGPIBPA, FAGMGGJEEDO.NAMLFGPIBPA))
		{
			return false;
		}
		if (!object.Equals(BKMBNPFIAAE, FAGMGGJEEDO.BKMBNPFIAAE))
		{
			return false;
		}
		if (MAMIGCCIMAK != FAGMGGJEEDO.MAMIGCCIMAK)
		{
			return false;
		}
		if (HJOODPGDDIG != FAGMGGJEEDO.HJOODPGDDIG)
		{
			return false;
		}
		if (ODJFFJANFMP != FAGMGGJEEDO.ODJFFJANFMP)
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
	public EJIJACFLDLL()
	{
	}

	[DebuggerNonUserCode]
	public EJIJACFLDLL(EJIJACFLDLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		EFGDALFCENL = FAGMGGJEEDO.EFGDALFCENL.Clone();
		OHAMBHDECEH = FAGMGGJEEDO.OHAMBHDECEH;
		FJCPCNICLLF = FAGMGGJEEDO.FJCPCNICLLF;
		GBGLHAHNPKL = FAGMGGJEEDO.GBGLHAHNPKL;
		BKNHBBEPDGG = FAGMGGJEEDO.BKNHBBEPDGG.Clone();
		EKOFDNEHECD = FAGMGGJEEDO.EKOFDNEHECD.Clone();
		NAMLFGPIBPA = ((FAGMGGJEEDO.EBKOAEEKBIM != null) ? FAGMGGJEEDO.NAMLFGPIBPA.Clone() : null);
		BKMBNPFIAAE = ((FAGMGGJEEDO.ALNNOEDCGJP != null) ? FAGMGGJEEDO.BKMBNPFIAAE.Clone() : null);
		PLGGAPEFEGI = FAGMGGJEEDO.PLGGAPEFEGI;
		KOENKENBCJI = FAGMGGJEEDO.KOENKENBCJI;
		BKJGECDPAFG = FAGMGGJEEDO.BKJGECDPAFG;
	}
}
