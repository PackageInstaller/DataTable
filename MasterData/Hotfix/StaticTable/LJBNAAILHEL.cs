using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJBNAAILHEL : FNJFJGIKAEC, IMessage<LJBNAAILHEL>, IMessage, IEquatable<LJBNAAILHEL>, IDeepCloneable<LJBNAAILHEL>
{
	private static readonly MessageParser<LJBNAAILHEL> MMNJJHHIGGP = new MessageParser<LJBNAAILHEL>(() => new LJBNAAILHEL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LIAENAIKLMP = 2;

	private JPKBLHJDOAI EBKOAEEKBIM;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KBHEEMIDNPM = 4;

	private string JDFPCIMGDKN = "";

	public const int MJBPDGNDJGN = 5;

	private double HEGLOHLJPIK;

	public const int IIKELDLOOFM = 6;

	private string IHHBEMMENOH = "";

	public const int LNPPLLICBDM = 7;

	private static readonly FieldCodec<uint> IGBEJGHHNAH = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CNJLHJBPDIK = new RepeatedField<uint>();

	public const int LGJPDPPFIJD = 8;

	private uint OAMJINAPOIM;

	public const int NCCBCLECAJN = 9;

	private string EHEJLMOEEFE = "";

	[DebuggerNonUserCode]
	public static MessageParser<LJBNAAILHEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public double CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public string IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMAHAJBOPCJ => CNJLHJBPDIK;

	[DebuggerNonUserCode]
	public uint GKEMCGEFFHJ
	{
		get
		{
			return OAMJINAPOIM;
		}
		set
		{
			OAMJINAPOIM = value;
		}
	}

	[DebuggerNonUserCode]
	public string DOJNIMLENDA
	{
		get
		{
			return EHEJLMOEEFE;
		}
		set
		{
			EHEJLMOEEFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI EDNDKJEHOFC => NAMLFGPIBPA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string PAAGKCEAOCH => AJCPDFKMMIH;

	public double DJDIEELCCBG => CEHCLFNIAGB;

	public string AKJFLNJEBCF => IDHNKHMOEHN;

	public RepeatedField<uint> DHCGOHLGEHM => FMAHAJBOPCJ;

	public uint IKJKIJCIPIJ => GKEMCGEFFHJ;

	public string IMJEGDNPMOC => DOJNIMLENDA;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LJBNAAILHEL(LJBNAAILHEL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NAMLFGPIBPA = ((FAGMGGJEEDO.EBKOAEEKBIM != null) ? FAGMGGJEEDO.NAMLFGPIBPA.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JDFPCIMGDKN = FAGMGGJEEDO.JDFPCIMGDKN;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		CNJLHJBPDIK = FAGMGGJEEDO.CNJLHJBPDIK.Clone();
		OAMJINAPOIM = FAGMGGJEEDO.OAMJINAPOIM;
		EHEJLMOEEFE = FAGMGGJEEDO.EHEJLMOEEFE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EBKOAEEKBIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NAMLFGPIBPA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AJCPDFKMMIH);
		}
		if (CEHCLFNIAGB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(CEHCLFNIAGB);
		}
		if (IDHNKHMOEHN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IDHNKHMOEHN);
		}
		CNJLHJBPDIK.WriteTo(PIDKCNDGKEF, IGBEJGHHNAH);
		if (GKEMCGEFFHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GKEMCGEFFHJ);
		}
		if (DOJNIMLENDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(DOJNIMLENDA);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJBNAAILHEL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJBNAAILHEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
		if (FAGMGGJEEDO.CEHCLFNIAGB != 0.0)
		{
			CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN.Length != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		CNJLHJBPDIK.Add(FAGMGGJEEDO.CNJLHJBPDIK);
		if (FAGMGGJEEDO.GKEMCGEFFHJ != 0)
		{
			GKEMCGEFFHJ = FAGMGGJEEDO.GKEMCGEFFHJ;
		}
		if (FAGMGGJEEDO.DOJNIMLENDA.Length != 0)
		{
			DOJNIMLENDA = FAGMGGJEEDO.DOJNIMLENDA;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LJBNAAILHEL FAGMGGJEEDO)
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
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!CNJLHJBPDIK.Equals(FAGMGGJEEDO.CNJLHJBPDIK))
		{
			return false;
		}
		if (GKEMCGEFFHJ != FAGMGGJEEDO.GKEMCGEFFHJ)
		{
			return false;
		}
		if (DOJNIMLENDA != FAGMGGJEEDO.DOJNIMLENDA)
		{
			return false;
		}
		return true;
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
				if (EBKOAEEKBIM == null)
				{
					EBKOAEEKBIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EBKOAEEKBIM);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				AJCPDFKMMIH = NJLELAOLJLP.ReadString();
				break;
			case 41u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadDouble();
				break;
			case 50u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				CNJLHJBPDIK.AddEntriesFrom(NJLELAOLJLP, IGBEJGHHNAH);
				break;
			case 64u:
				GKEMCGEFFHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				DOJNIMLENDA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LJBNAAILHEL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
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
		if (CEHCLFNIAGB != 0.0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		if (IDHNKHMOEHN.Length != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= CNJLHJBPDIK.GetHashCode();
		if (GKEMCGEFFHJ != 0)
		{
			num ^= GKEMCGEFFHJ.GetHashCode();
		}
		if (DOJNIMLENDA.Length != 0)
		{
			num ^= DOJNIMLENDA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LJBNAAILHEL Clone()
	{
		return new LJBNAAILHEL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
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
		if (CEHCLFNIAGB != 0.0)
		{
			num += 9;
		}
		if (IDHNKHMOEHN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IDHNKHMOEHN);
		}
		num += CNJLHJBPDIK.CalculateSize(IGBEJGHHNAH);
		if (GKEMCGEFFHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKEMCGEFFHJ);
		}
		if (DOJNIMLENDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DOJNIMLENDA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
