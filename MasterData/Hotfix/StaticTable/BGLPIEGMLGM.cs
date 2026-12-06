using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BGLPIEGMLGM : FNJFJGIKAEC, IMessage<BGLPIEGMLGM>, IMessage, IEquatable<BGLPIEGMLGM>, IDeepCloneable<BGLPIEGMLGM>
{
	private static readonly MessageParser<BGLPIEGMLGM> MMNJJHHIGGP = new MessageParser<BGLPIEGMLGM>(() => new BGLPIEGMLGM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HEJDNPFJAJD = 2;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	public const int HCLLKDMIALL = 3;

	private string LGFKGBCOFNK = "";

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int FEDNNMDOGBP = 5;

	private string GEALGHJJCLG = "";

	public const int GFONBOLHHHA = 6;

	private JPKBLHJDOAI BGLGIEGNPCB;

	[DebuggerNonUserCode]
	public static MessageParser<BGLPIEGMLGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuideQuestPhaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ BAAFFGEDLBK
	{
		get
		{
			return OMGJGEFHFGD;
		}
		set
		{
			OMGJGEFHFGD = value;
		}
	}

	[DebuggerNonUserCode]
	public string DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string OBFGOELNFAH
	{
		get
		{
			return GEALGHJJCLG;
		}
		set
		{
			GEALGHJJCLG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FMOMJCPFIJE
	{
		get
		{
			return BGLGIEGNPCB;
		}
		set
		{
			BGLGIEGNPCB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	public string BJCLDOAMCNB => DCKHJEPAPOG;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string ABBNPDIFNFK => OBFGOELNFAH;

	public JPKBLHJDOAI PAGAFLLEGCM => FMOMJCPFIJE;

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
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			case 26u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 42u:
				OBFGOELNFAH = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (BGLGIEGNPCB == null)
				{
					BGLGIEGNPCB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BGLGIEGNPCB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BGLPIEGMLGM Clone()
	{
		return new BGLPIEGMLGM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BGLPIEGMLGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
		if (FAGMGGJEEDO.DCKHJEPAPOG.Length != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.OBFGOELNFAH.Length != 0)
		{
			OBFGOELNFAH = FAGMGGJEEDO.OBFGOELNFAH;
		}
		if (FAGMGGJEEDO.BGLGIEGNPCB != null)
		{
			if (BGLGIEGNPCB == null)
			{
				BGLGIEGNPCB = new JPKBLHJDOAI();
			}
			FMOMJCPFIJE.MergeFrom(FAGMGGJEEDO.FMOMJCPFIJE);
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
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (OBFGOELNFAH.Length != 0)
		{
			num ^= OBFGOELNFAH.GetHashCode();
		}
		if (BGLGIEGNPCB != null)
		{
			num ^= FMOMJCPFIJE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BGLPIEGMLGM FAGMGGJEEDO)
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
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (OBFGOELNFAH != FAGMGGJEEDO.OBFGOELNFAH)
		{
			return false;
		}
		if (!object.Equals(FMOMJCPFIJE, FAGMGGJEEDO.FMOMJCPFIJE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGLPIEGMLGM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DCKHJEPAPOG);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (OBFGOELNFAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OBFGOELNFAH);
		}
		if (BGLGIEGNPCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FMOMJCPFIJE);
		}
	}

	[DebuggerNonUserCode]
	public BGLPIEGMLGM()
	{
	}

	[DebuggerNonUserCode]
	public BGLPIEGMLGM(BGLPIEGMLGM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GEALGHJJCLG = FAGMGGJEEDO.GEALGHJJCLG;
		FMOMJCPFIJE = ((FAGMGGJEEDO.BGLGIEGNPCB != null) ? FAGMGGJEEDO.FMOMJCPFIJE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCKHJEPAPOG);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (OBFGOELNFAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBFGOELNFAH);
		}
		if (BGLGIEGNPCB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FMOMJCPFIJE);
		}
		return num;
	}
}
