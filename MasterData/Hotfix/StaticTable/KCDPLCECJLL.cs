using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KCDPLCECJLL : FNJFJGIKAEC, IMessage<KCDPLCECJLL>, IMessage, IEquatable<KCDPLCECJLL>, IDeepCloneable<KCDPLCECJLL>
{
	private static readonly MessageParser<KCDPLCECJLL> MMNJJHHIGGP = new MessageParser<KCDPLCECJLL>(() => new KCDPLCECJLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NJJKKGFHHHB = 2;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int ADPNKPMOJBA = 3;

	private uint NCMPPBGHBLJ;

	public const int EOCGGHMIFEC = 4;

	private uint JNGIAJIPGIH;

	public const int ABDPBJCKMMJ = 5;

	private JPKBLHJDOAI FJJPJMNCOBP;

	public const int PFJPCHAINKH = 6;

	private string LOCIFJIFCHD = "";

	public const int LIHBGBCBIFP = 7;

	private static readonly FieldCodec<uint> KCFDEPPDIAN = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> MHAEDCOCMOE = new RepeatedField<uint>();

	public const int PBOIIPFMPAI = 8;

	private JPKBLHJDOAI OBKFBDGDEPB;

	public const int EPFMOOMLJMJ = 9;

	private JPKBLHJDOAI PIONNIPAJKC;

	public const int OKFKNNBHEOE = 10;

	private bool NBIGMCCAPMO;

	public const int KKNGHPDOJJP = 11;

	private static readonly MapField<uint, uint>.Codec HNKHDGABOIM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> HFCHPDOGCFG = new MapField<uint, uint>();

	public const int BMJKMJOFIAA = 12;

	private static readonly MapField<uint, uint>.Codec CGKDABDBLOM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> JGEDAJEPGJC = new MapField<uint, uint>();

	public const int PIFOHCLBJGF = 13;

	private uint MHJJIDKKMGD;

	[DebuggerNonUserCode]
	public static MessageParser<KCDPLCECJLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneWishCreateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMKODAGDPBE
	{
		get
		{
			return JNGIAJIPGIH;
		}
		set
		{
			JNGIAJIPGIH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FNIMNDLFEDL
	{
		get
		{
			return FJJPJMNCOBP;
		}
		set
		{
			FJJPJMNCOBP = value;
		}
	}

	[DebuggerNonUserCode]
	public string CKHEJFABKIO
	{
		get
		{
			return LOCIFJIFCHD;
		}
		set
		{
			LOCIFJIFCHD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FLININDPHBA => MHAEDCOCMOE;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AKCLHNJONAD
	{
		get
		{
			return OBKFBDGDEPB;
		}
		set
		{
			OBKFBDGDEPB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NJPBHAPODHJ
	{
		get
		{
			return PIONNIPAJKC;
		}
		set
		{
			PIONNIPAJKC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PNHPKGPKHKN
	{
		get
		{
			return NBIGMCCAPMO;
		}
		set
		{
			NBIGMCCAPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IEDCOHHHLFK => HFCHPDOGCFG;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CPHAJOBJLKL => JGEDAJEPGJC;

	[DebuggerNonUserCode]
	public uint AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public uint LEEOJJADBJO => KEAADGMADJC;

	public uint GIFEJAGKPIB => EMKODAGDPBE;

	public JPKBLHJDOAI HBACKMCGNDL => FNIMNDLFEDL;

	public string LPJJJAIBMCO => CKHEJFABKIO;

	public RepeatedField<uint> GPFCHDJAEEM => FLININDPHBA;

	public JPKBLHJDOAI CBDIIFPONDP => AKCLHNJONAD;

	public JPKBLHJDOAI KOAAKFGDKDP => NJPBHAPODHJ;

	public bool FFEPFPONMFB => PNHPKGPKHKN;

	public MapField<uint, uint> GBHHJDCNCLH => IEDCOHHHLFK;

	public MapField<uint, uint> LGAKHOFBHKD => CPHAJOBJLKL;

	public uint KKPPGNAGBME => AOJLKMGGJCD;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		if (EMKODAGDPBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKODAGDPBE);
		}
		if (FJJPJMNCOBP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FNIMNDLFEDL);
		}
		if (CKHEJFABKIO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CKHEJFABKIO);
		}
		num += MHAEDCOCMOE.CalculateSize(KCFDEPPDIAN);
		if (OBKFBDGDEPB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKCLHNJONAD);
		}
		if (PIONNIPAJKC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJPBHAPODHJ);
		}
		if (PNHPKGPKHKN)
		{
			num += 2;
		}
		num += HFCHPDOGCFG.CalculateSize(HNKHDGABOIM);
		num += JGEDAJEPGJC.CalculateSize(CGKDABDBLOM);
		if (AOJLKMGGJCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOJLKMGGJCD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCDPLCECJLL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		if (EMKODAGDPBE != 0)
		{
			num ^= EMKODAGDPBE.GetHashCode();
		}
		if (FJJPJMNCOBP != null)
		{
			num ^= FNIMNDLFEDL.GetHashCode();
		}
		if (CKHEJFABKIO.Length != 0)
		{
			num ^= CKHEJFABKIO.GetHashCode();
		}
		num ^= MHAEDCOCMOE.GetHashCode();
		if (OBKFBDGDEPB != null)
		{
			num ^= AKCLHNJONAD.GetHashCode();
		}
		if (PIONNIPAJKC != null)
		{
			num ^= NJPBHAPODHJ.GetHashCode();
		}
		if (PNHPKGPKHKN)
		{
			num ^= PNHPKGPKHKN.GetHashCode();
		}
		num ^= IEDCOHHHLFK.GetHashCode();
		num ^= CPHAJOBJLKL.GetHashCode();
		if (AOJLKMGGJCD != 0)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KCDPLCECJLL(KCDPLCECJLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
		JNGIAJIPGIH = FAGMGGJEEDO.JNGIAJIPGIH;
		FNIMNDLFEDL = ((FAGMGGJEEDO.FJJPJMNCOBP != null) ? FAGMGGJEEDO.FNIMNDLFEDL.Clone() : null);
		LOCIFJIFCHD = FAGMGGJEEDO.LOCIFJIFCHD;
		MHAEDCOCMOE = FAGMGGJEEDO.MHAEDCOCMOE.Clone();
		AKCLHNJONAD = ((FAGMGGJEEDO.OBKFBDGDEPB != null) ? FAGMGGJEEDO.AKCLHNJONAD.Clone() : null);
		NJPBHAPODHJ = ((FAGMGGJEEDO.PIONNIPAJKC != null) ? FAGMGGJEEDO.NJPBHAPODHJ.Clone() : null);
		NBIGMCCAPMO = FAGMGGJEEDO.NBIGMCCAPMO;
		HFCHPDOGCFG = FAGMGGJEEDO.HFCHPDOGCFG.Clone();
		JGEDAJEPGJC = FAGMGGJEEDO.JGEDAJEPGJC.Clone();
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCDPLCECJLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.KEAADGMADJC != 0)
		{
			KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
		}
		if (FAGMGGJEEDO.EMKODAGDPBE != 0)
		{
			EMKODAGDPBE = FAGMGGJEEDO.EMKODAGDPBE;
		}
		if (FAGMGGJEEDO.FJJPJMNCOBP != null)
		{
			if (FJJPJMNCOBP == null)
			{
				FJJPJMNCOBP = new JPKBLHJDOAI();
			}
			FNIMNDLFEDL.MergeFrom(FAGMGGJEEDO.FNIMNDLFEDL);
		}
		if (FAGMGGJEEDO.CKHEJFABKIO.Length != 0)
		{
			CKHEJFABKIO = FAGMGGJEEDO.CKHEJFABKIO;
		}
		MHAEDCOCMOE.Add(FAGMGGJEEDO.MHAEDCOCMOE);
		if (FAGMGGJEEDO.OBKFBDGDEPB != null)
		{
			if (OBKFBDGDEPB == null)
			{
				OBKFBDGDEPB = new JPKBLHJDOAI();
			}
			AKCLHNJONAD.MergeFrom(FAGMGGJEEDO.AKCLHNJONAD);
		}
		if (FAGMGGJEEDO.PIONNIPAJKC != null)
		{
			if (PIONNIPAJKC == null)
			{
				PIONNIPAJKC = new JPKBLHJDOAI();
			}
			NJPBHAPODHJ.MergeFrom(FAGMGGJEEDO.NJPBHAPODHJ);
		}
		if (FAGMGGJEEDO.PNHPKGPKHKN)
		{
			PNHPKGPKHKN = FAGMGGJEEDO.PNHPKGPKHKN;
		}
		HFCHPDOGCFG.Add(FAGMGGJEEDO.HFCHPDOGCFG);
		JGEDAJEPGJC.Add(FAGMGGJEEDO.JGEDAJEPGJC);
		if (FAGMGGJEEDO.AOJLKMGGJCD != 0)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
	}

	[DebuggerNonUserCode]
	public KCDPLCECJLL()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KCDPLCECJLL FAGMGGJEEDO)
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
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		if (EMKODAGDPBE != FAGMGGJEEDO.EMKODAGDPBE)
		{
			return false;
		}
		if (!object.Equals(FNIMNDLFEDL, FAGMGGJEEDO.FNIMNDLFEDL))
		{
			return false;
		}
		if (CKHEJFABKIO != FAGMGGJEEDO.CKHEJFABKIO)
		{
			return false;
		}
		if (!MHAEDCOCMOE.Equals(FAGMGGJEEDO.MHAEDCOCMOE))
		{
			return false;
		}
		if (!object.Equals(AKCLHNJONAD, FAGMGGJEEDO.AKCLHNJONAD))
		{
			return false;
		}
		if (!object.Equals(NJPBHAPODHJ, FAGMGGJEEDO.NJPBHAPODHJ))
		{
			return false;
		}
		if (PNHPKGPKHKN != FAGMGGJEEDO.PNHPKGPKHKN)
		{
			return false;
		}
		if (!IEDCOHHHLFK.Equals(FAGMGGJEEDO.IEDCOHHHLFK))
		{
			return false;
		}
		if (!CPHAJOBJLKL.Equals(FAGMGGJEEDO.CPHAJOBJLKL))
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KCDPLCECJLL Clone()
	{
		return new KCDPLCECJLL(this);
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
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 24u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EMKODAGDPBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (FJJPJMNCOBP == null)
				{
					FJJPJMNCOBP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FJJPJMNCOBP);
				break;
			case 50u:
				CKHEJFABKIO = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				MHAEDCOCMOE.AddEntriesFrom(NJLELAOLJLP, KCFDEPPDIAN);
				break;
			case 66u:
				if (OBKFBDGDEPB == null)
				{
					OBKFBDGDEPB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OBKFBDGDEPB);
				break;
			case 74u:
				if (PIONNIPAJKC == null)
				{
					PIONNIPAJKC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PIONNIPAJKC);
				break;
			case 80u:
				PNHPKGPKHKN = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				HFCHPDOGCFG.AddEntriesFrom(NJLELAOLJLP, HNKHDGABOIM);
				break;
			case 98u:
				JGEDAJEPGJC.AddEntriesFrom(NJLELAOLJLP, CGKDABDBLOM);
				break;
			case 104u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
		if (EMKODAGDPBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMKODAGDPBE);
		}
		if (FJJPJMNCOBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FNIMNDLFEDL);
		}
		if (CKHEJFABKIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CKHEJFABKIO);
		}
		MHAEDCOCMOE.WriteTo(PIDKCNDGKEF, KCFDEPPDIAN);
		if (OBKFBDGDEPB != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AKCLHNJONAD);
		}
		if (PIONNIPAJKC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(NJPBHAPODHJ);
		}
		if (PNHPKGPKHKN)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(PNHPKGPKHKN);
		}
		HFCHPDOGCFG.WriteTo(PIDKCNDGKEF, HNKHDGABOIM);
		JGEDAJEPGJC.WriteTo(PIDKCNDGKEF, CGKDABDBLOM);
		if (AOJLKMGGJCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(AOJLKMGGJCD);
		}
	}
}
