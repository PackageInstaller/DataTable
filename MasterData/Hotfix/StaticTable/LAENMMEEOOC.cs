using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LAENMMEEOOC : FNJFJGIKAEC, IMessage<LAENMMEEOOC>, IMessage, IEquatable<LAENMMEEOOC>, IDeepCloneable<LAENMMEEOOC>
{
	private static readonly MessageParser<LAENMMEEOOC> MMNJJHHIGGP = new MessageParser<LAENMMEEOOC>(() => new LAENMMEEOOC());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int LIAENAIKLMP = 5;

	private JPKBLHJDOAI EBKOAEEKBIM;

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KBHEEMIDNPM = 7;

	private string JDFPCIMGDKN = "";

	public const int JJJOLOKFCCN = 8;

	private uint MMHFOFGPKKK;

	public const int IGMPKLCLNBP = 9;

	private uint GBCGOEPJJHP;

	public const int LMEEMKPKHJF = 10;

	private uint PJJCMGPNKPE;

	public const int AJDBFPGNBNI = 11;

	private static readonly FieldCodec<uint> KLONPCBACFB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> IMNLGIOICCI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LAENMMEEOOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSkillGReflection.Descriptor.MessageTypes.get_Item(0);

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

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI EDNDKJEHOFC => NAMLFGPIBPA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string PAAGKCEAOCH => AJCPDFKMMIH;

	public uint PHMEJEHLKFH => JKFLKCJPHNA;

	public uint HHCHMDHLKCF => MDECIIJKBMJ;

	public uint CHDBDNOHNOD => MPIKMIDNEPN;

	public RepeatedField<uint> KFHOOKCDIGK => JBGAPMEEFPB;

	[DebuggerNonUserCode]
	public LAENMMEEOOC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAENMMEEOOC);
	}

	[DebuggerNonUserCode]
	public LAENMMEEOOC(LAENMMEEOOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		NAMLFGPIBPA = ((FAGMGGJEEDO.EBKOAEEKBIM != null) ? FAGMGGJEEDO.NAMLFGPIBPA.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JDFPCIMGDKN = FAGMGGJEEDO.JDFPCIMGDKN;
		MMHFOFGPKKK = FAGMGGJEEDO.MMHFOFGPKKK;
		GBCGOEPJJHP = FAGMGGJEEDO.GBCGOEPJJHP;
		PJJCMGPNKPE = FAGMGGJEEDO.PJJCMGPNKPE;
		IMNLGIOICCI = FAGMGGJEEDO.IMNLGIOICCI.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LAENMMEEOOC FAGMGGJEEDO)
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
		return num ^ IMNLGIOICCI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(LAENMMEEOOC FAGMGGJEEDO)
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
		return true;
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
		return num + IMNLGIOICCI.CalculateSize(KLONPCBACFB);
	}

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
		if (EBKOAEEKBIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NAMLFGPIBPA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AJCPDFKMMIH);
		}
		if (JKFLKCJPHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JKFLKCJPHNA);
		}
		if (MDECIIJKBMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MDECIIJKBMJ);
		}
		if (MPIKMIDNEPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MPIKMIDNEPN);
		}
		IMNLGIOICCI.WriteTo(PIDKCNDGKEF, KLONPCBACFB);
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
			case 42u:
				if (EBKOAEEKBIM == null)
				{
					EBKOAEEKBIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EBKOAEEKBIM);
				break;
			case 50u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 58u:
				AJCPDFKMMIH = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				JKFLKCJPHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MDECIIJKBMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MPIKMIDNEPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				IMNLGIOICCI.AddEntriesFrom(NJLELAOLJLP, KLONPCBACFB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LAENMMEEOOC Clone()
	{
		return new LAENMMEEOOC(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
