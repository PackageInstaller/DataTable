using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AIDOIOPOLOD : FNJFJGIKAEC, IMessage<AIDOIOPOLOD>, IMessage, IEquatable<AIDOIOPOLOD>, IDeepCloneable<AIDOIOPOLOD>
{
	private static readonly MessageParser<AIDOIOPOLOD> MMNJJHHIGGP = new MessageParser<AIDOIOPOLOD>(() => new AIDOIOPOLOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int LKLGFFBMGNN = 3;

	private uint BLBHJKJBAKM;

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int LIAENAIKLMP = 5;

	private JPKBLHJDOAI EBKOAEEKBIM;

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KBHEEMIDNPM = 7;

	private string JDFPCIMGDKN = "";

	public const int BIEOJOFPEEH = 8;

	private static readonly FieldCodec<uint> MHMDCOCEGBC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> MJOHDLJGANJ = new RepeatedField<uint>();

	public const int OHDLDDKACKN = 9;

	private static readonly FieldCodec<uint> ABKHCAMOHPO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> OHEKKFEFIIN = new RepeatedField<uint>();

	public const int KJKPNOCMLFJ = 10;

	private static readonly FieldCodec<uint> OHNILAKDFGA = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> OPFNCIKIMMB = new RepeatedField<uint>();

	public const int HLANFELLEDM = 11;

	private uint FFDPHAAAJMH;

	[DebuggerNonUserCode]
	public static MessageParser<AIDOIOPOLOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillFunctionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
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
	public RepeatedField<uint> DIKIAIPKKEG => MJOHDLJGANJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KMJFHKHIHJC => OHEKKFEFIIN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PMOEFEBMMLG => OPFNCIKIMMB;

	[DebuggerNonUserCode]
	public uint NAEKKHEMIOA
	{
		get
		{
			return FFDPHAAAJMH;
		}
		set
		{
			FFDPHAAAJMH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI EDNDKJEHOFC => NAMLFGPIBPA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string PAAGKCEAOCH => AJCPDFKMMIH;

	public RepeatedField<uint> EJPEBFLLLEB => DIKIAIPKKEG;

	public RepeatedField<uint> PLDNADKNAIA => KMJFHKHIHJC;

	public RepeatedField<uint> EEKIPHJHNOP => PMOEFEBMMLG;

	public uint PLNHIIHPGPD => NAEKKHEMIOA;

	[DebuggerNonUserCode]
	public AIDOIOPOLOD(AIDOIOPOLOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		NAMLFGPIBPA = ((FAGMGGJEEDO.EBKOAEEKBIM != null) ? FAGMGGJEEDO.NAMLFGPIBPA.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JDFPCIMGDKN = FAGMGGJEEDO.JDFPCIMGDKN;
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		OPFNCIKIMMB = FAGMGGJEEDO.OPFNCIKIMMB.Clone();
		FFDPHAAAJMH = FAGMGGJEEDO.FFDPHAAAJMH;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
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
		MJOHDLJGANJ.WriteTo(PIDKCNDGKEF, MHMDCOCEGBC);
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		OPFNCIKIMMB.WriteTo(PIDKCNDGKEF, OHNILAKDFGA);
		if (NAEKKHEMIOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NAEKKHEMIOA);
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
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
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		num += OPFNCIKIMMB.CalculateSize(OHNILAKDFGA);
		if (NAEKKHEMIOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEKKHEMIOA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AIDOIOPOLOD FAGMGGJEEDO)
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
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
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
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (!OPFNCIKIMMB.Equals(FAGMGGJEEDO.OPFNCIKIMMB))
		{
			return false;
		}
		if (NAEKKHEMIOA != FAGMGGJEEDO.NAEKKHEMIOA)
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
	public AIDOIOPOLOD Clone()
	{
		return new AIDOIOPOLOD(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AIDOIOPOLOD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIDOIOPOLOD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AIDOIOPOLOD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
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
		MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
		OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
		OPFNCIKIMMB.Add(FAGMGGJEEDO.OPFNCIKIMMB);
		if (FAGMGGJEEDO.NAEKKHEMIOA != 0)
		{
			NAEKKHEMIOA = FAGMGGJEEDO.NAEKKHEMIOA;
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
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
			case 66u:
				MJOHDLJGANJ.AddEntriesFrom(NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 72u:
			case 74u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 80u:
			case 82u:
				OPFNCIKIMMB.AddEntriesFrom(NJLELAOLJLP, OHNILAKDFGA);
				break;
			case 88u:
				NAEKKHEMIOA = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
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
		num ^= MJOHDLJGANJ.GetHashCode();
		num ^= OHEKKFEFIIN.GetHashCode();
		num ^= OPFNCIKIMMB.GetHashCode();
		if (NAEKKHEMIOA != 0)
		{
			num ^= NAEKKHEMIOA.GetHashCode();
		}
		return num;
	}
}
