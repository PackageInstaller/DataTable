using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NBJLFPDCGEO : FNJFJGIKAEC, IMessage<NBJLFPDCGEO>, IMessage, IEquatable<NBJLFPDCGEO>, IDeepCloneable<NBJLFPDCGEO>
{
	private static readonly MessageParser<NBJLFPDCGEO> MMNJJHHIGGP = new MessageParser<NBJLFPDCGEO>(() => new NBJLFPDCGEO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int PIFOHCLBJGF = 3;

	private uint MHJJIDKKMGD;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KBHEEMIDNPM = 5;

	private string JDFPCIMGDKN = "";

	public const int EMOIJKNKBDJ = 6;

	private uint ELOOJIBOGJO;

	public const int ENKEAJJFBOI = 7;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int BBDJJICJJPA = 8;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 9;

	private uint ILMJGEDPJPN;

	public const int NGBAMENIMJK = 10;

	private int OHAKCCMEIIO;

	[DebuggerNonUserCode]
	public static MessageParser<NBJLFPDCGEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingPicReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CLPGOAKMEDD
	{
		get
		{
			return ELOOJIBOGJO;
		}
		set
		{
			ELOOJIBOGJO = value;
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
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public int AAMOLCCODLP
	{
		get
		{
			return OHAKCCMEIIO;
		}
		set
		{
			OHAKCCMEIIO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint KKPPGNAGBME => AOJLKMGGJCD;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string PAAGKCEAOCH => AJCPDFKMMIH;

	public uint CEFNODENJHB => CLPGOAKMEDD;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public int IKIAINLGHPE => AAMOLCCODLP;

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
		if (AOJLKMGGJCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AOJLKMGGJCD);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AJCPDFKMMIH);
		}
		if (CLPGOAKMEDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CLPGOAKMEDD);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (AAMOLCCODLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(AAMOLCCODLP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NBJLFPDCGEO FAGMGGJEEDO)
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
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (AJCPDFKMMIH != FAGMGGJEEDO.AJCPDFKMMIH)
		{
			return false;
		}
		if (CLPGOAKMEDD != FAGMGGJEEDO.CLPGOAKMEDD)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (AAMOLCCODLP != FAGMGGJEEDO.AAMOLCCODLP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBJLFPDCGEO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.AOJLKMGGJCD != 0)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.AJCPDFKMMIH.Length != 0)
		{
			AJCPDFKMMIH = FAGMGGJEEDO.AJCPDFKMMIH;
		}
		if (FAGMGGJEEDO.CLPGOAKMEDD != 0)
		{
			CLPGOAKMEDD = FAGMGGJEEDO.CLPGOAKMEDD;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.AAMOLCCODLP != 0)
		{
			AAMOLCCODLP = FAGMGGJEEDO.AAMOLCCODLP;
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
				AOJLKMGGJCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				AJCPDFKMMIH = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				CLPGOAKMEDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 64u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AAMOLCCODLP = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (AOJLKMGGJCD != 0)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			num ^= AJCPDFKMMIH.GetHashCode();
		}
		if (CLPGOAKMEDD != 0)
		{
			num ^= CLPGOAKMEDD.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (AAMOLCCODLP != 0)
		{
			num ^= AAMOLCCODLP.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (AOJLKMGGJCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOJLKMGGJCD);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (AJCPDFKMMIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AJCPDFKMMIH);
		}
		if (CLPGOAKMEDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLPGOAKMEDD);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (AAMOLCCODLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AAMOLCCODLP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBJLFPDCGEO);
	}

	[DebuggerNonUserCode]
	public NBJLFPDCGEO Clone()
	{
		return new NBJLFPDCGEO(this);
	}

	[DebuggerNonUserCode]
	public NBJLFPDCGEO()
	{
	}

	[DebuggerNonUserCode]
	public NBJLFPDCGEO(NBJLFPDCGEO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JDFPCIMGDKN = FAGMGGJEEDO.JDFPCIMGDKN;
		ELOOJIBOGJO = FAGMGGJEEDO.ELOOJIBOGJO;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		OHAKCCMEIIO = FAGMGGJEEDO.OHAKCCMEIIO;
	}
}
