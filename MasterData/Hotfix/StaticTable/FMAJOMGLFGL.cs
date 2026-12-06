using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMAJOMGLFGL : FNJFJGIKAEC, IMessage<FMAJOMGLFGL>, IMessage, IEquatable<FMAJOMGLFGL>, IDeepCloneable<FMAJOMGLFGL>
{
	private static readonly MessageParser<FMAJOMGLFGL> MMNJJHHIGGP = new MessageParser<FMAJOMGLFGL>(() => new FMAJOMGLFGL());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int KHGCJGGLCON = 5;

	private bool HEHADJDOOEA;

	public const int LIAENAIKLMP = 6;

	private JPKBLHJDOAI EBKOAEEKBIM;

	public const int ENKEAJJFBOI = 7;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KBHEEMIDNPM = 8;

	private string JDFPCIMGDKN = "";

	public const int JJJOLOKFCCN = 9;

	private uint MMHFOFGPKKK;

	public const int IGMPKLCLNBP = 10;

	private uint GBCGOEPJJHP;

	public const int LMEEMKPKHJF = 11;

	private uint PJJCMGPNKPE;

	public const int AJDBFPGNBNI = 12;

	private static readonly FieldCodec<uint> KLONPCBACFB = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> IMNLGIOICCI = new RepeatedField<uint>();

	public const int HPLOMAMEGNK = 13;

	private bool JFBEGKLAMAL;

	[DebuggerNonUserCode]
	public static MessageParser<FMAJOMGLFGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSkillReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public bool EBDAIPJIGCC
	{
		get
		{
			return HEHADJDOOEA;
		}
		set
		{
			HEHADJDOOEA = value;
		}
	}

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
	public string AJCPDFKMMIH
	{
		get
		{
			return JDFPCIMGDKN;
		}
		set
		{
			JDFPCIMGDKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JKFLKCJPHNA
	{
		get
		{
			return MMHFOFGPKKK;
		}
		set
		{
			MMHFOFGPKKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MDECIIJKBMJ
	{
		get
		{
			return GBCGOEPJJHP;
		}
		set
		{
			GBCGOEPJJHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPIKMIDNEPN
	{
		get
		{
			return PJJCMGPNKPE;
		}
		set
		{
			PJJCMGPNKPE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JBGAPMEEFPB => IMNLGIOICCI;

	[DebuggerNonUserCode]
	public bool DPOHFKEJOFO
	{
		get
		{
			return JFBEGKLAMAL;
		}
		set
		{
			JFBEGKLAMAL = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public bool NNLCMOKNGCN => EBDAIPJIGCC;

	public JPKBLHJDOAI EDNDKJEHOFC => NAMLFGPIBPA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string PAAGKCEAOCH => AJCPDFKMMIH;

	public uint PHMEJEHLKFH => JKFLKCJPHNA;

	public uint HHCHMDHLKCF => MDECIIJKBMJ;

	public uint CHDBDNOHNOD => MPIKMIDNEPN;

	public RepeatedField<uint> KFHOOKCDIGK => JBGAPMEEFPB;

	public bool LBGNFPCOIHM => DPOHFKEJOFO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (EBDAIPJIGCC)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(EBDAIPJIGCC);
		}
		if (EBKOAEEKBIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NAMLFGPIBPA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AJCPDFKMMIH);
		}
		if (JKFLKCJPHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JKFLKCJPHNA);
		}
		if (MDECIIJKBMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MDECIIJKBMJ);
		}
		if (MPIKMIDNEPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MPIKMIDNEPN);
		}
		IMNLGIOICCI.WriteTo(PIDKCNDGKEF, KLONPCBACFB);
		if (DPOHFKEJOFO)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(DPOHFKEJOFO);
		}
	}

	[DebuggerNonUserCode]
	public FMAJOMGLFGL(FMAJOMGLFGL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		HEHADJDOOEA = FAGMGGJEEDO.HEHADJDOOEA;
		NAMLFGPIBPA = ((FAGMGGJEEDO.EBKOAEEKBIM != null) ? FAGMGGJEEDO.NAMLFGPIBPA.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JDFPCIMGDKN = FAGMGGJEEDO.JDFPCIMGDKN;
		MMHFOFGPKKK = FAGMGGJEEDO.MMHFOFGPKKK;
		GBCGOEPJJHP = FAGMGGJEEDO.GBCGOEPJJHP;
		PJJCMGPNKPE = FAGMGGJEEDO.PJJCMGPNKPE;
		IMNLGIOICCI = FAGMGGJEEDO.IMNLGIOICCI.Clone();
		JFBEGKLAMAL = FAGMGGJEEDO.JFBEGKLAMAL;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EBDAIPJIGCC = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				if (EBKOAEEKBIM == null)
				{
					EBKOAEEKBIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EBKOAEEKBIM);
				break;
			case 58u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 66u:
				AJCPDFKMMIH = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JKFLKCJPHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MDECIIJKBMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MPIKMIDNEPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				IMNLGIOICCI.AddEntriesFrom(NJLELAOLJLP, KLONPCBACFB);
				break;
			case 104u:
				DPOHFKEJOFO = NJLELAOLJLP.ReadBool();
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
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (EBDAIPJIGCC)
		{
			num += 2;
		}
		if (EBKOAEEKBIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NAMLFGPIBPA);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AJCPDFKMMIH);
		}
		if (JKFLKCJPHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKFLKCJPHNA);
		}
		if (MDECIIJKBMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDECIIJKBMJ);
		}
		if (MPIKMIDNEPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPIKMIDNEPN);
		}
		num += IMNLGIOICCI.CalculateSize(KLONPCBACFB);
		if (DPOHFKEJOFO)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FMAJOMGLFGL FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (EBDAIPJIGCC != FAGMGGJEEDO.EBDAIPJIGCC)
		{
			return false;
		}
		if (!object.Equals(NAMLFGPIBPA, FAGMGGJEEDO.NAMLFGPIBPA))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (AJCPDFKMMIH != FAGMGGJEEDO.AJCPDFKMMIH)
		{
			return false;
		}
		if (JKFLKCJPHNA != FAGMGGJEEDO.JKFLKCJPHNA)
		{
			return false;
		}
		if (MDECIIJKBMJ != FAGMGGJEEDO.MDECIIJKBMJ)
		{
			return false;
		}
		if (MPIKMIDNEPN != FAGMGGJEEDO.MPIKMIDNEPN)
		{
			return false;
		}
		if (!IMNLGIOICCI.Equals(FAGMGGJEEDO.IMNLGIOICCI))
		{
			return false;
		}
		if (DPOHFKEJOFO != FAGMGGJEEDO.DPOHFKEJOFO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FMAJOMGLFGL()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FMAJOMGLFGL Clone()
	{
		return new FMAJOMGLFGL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (EBDAIPJIGCC)
		{
			num ^= EBDAIPJIGCC.GetHashCode();
		}
		if (EBKOAEEKBIM != null)
		{
			num ^= NAMLFGPIBPA.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			num ^= AJCPDFKMMIH.GetHashCode();
		}
		if (JKFLKCJPHNA != 0)
		{
			num ^= JKFLKCJPHNA.GetHashCode();
		}
		if (MDECIIJKBMJ != 0)
		{
			num ^= MDECIIJKBMJ.GetHashCode();
		}
		if (MPIKMIDNEPN != 0)
		{
			num ^= MPIKMIDNEPN.GetHashCode();
		}
		num ^= IMNLGIOICCI.GetHashCode();
		if (DPOHFKEJOFO)
		{
			num ^= DPOHFKEJOFO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMAJOMGLFGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.EBDAIPJIGCC)
		{
			EBDAIPJIGCC = FAGMGGJEEDO.EBDAIPJIGCC;
		}
		if (FAGMGGJEEDO.EBKOAEEKBIM != null)
		{
			if (EBKOAEEKBIM == null)
			{
				EBKOAEEKBIM = new JPKBLHJDOAI();
			}
			NAMLFGPIBPA.MergeFrom(FAGMGGJEEDO.NAMLFGPIBPA);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.AJCPDFKMMIH.Length != 0)
		{
			AJCPDFKMMIH = FAGMGGJEEDO.AJCPDFKMMIH;
		}
		if (FAGMGGJEEDO.JKFLKCJPHNA != 0)
		{
			JKFLKCJPHNA = FAGMGGJEEDO.JKFLKCJPHNA;
		}
		if (FAGMGGJEEDO.MDECIIJKBMJ != 0)
		{
			MDECIIJKBMJ = FAGMGGJEEDO.MDECIIJKBMJ;
		}
		if (FAGMGGJEEDO.MPIKMIDNEPN != 0)
		{
			MPIKMIDNEPN = FAGMGGJEEDO.MPIKMIDNEPN;
		}
		IMNLGIOICCI.Add(FAGMGGJEEDO.IMNLGIOICCI);
		if (FAGMGGJEEDO.DPOHFKEJOFO)
		{
			DPOHFKEJOFO = FAGMGGJEEDO.DPOHFKEJOFO;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMAJOMGLFGL);
	}
}
