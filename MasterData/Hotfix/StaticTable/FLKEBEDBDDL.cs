using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FLKEBEDBDDL : FNJFJGIKAEC, IMessage<FLKEBEDBDDL>, IMessage, IEquatable<FLKEBEDBDDL>, IDeepCloneable<FLKEBEDBDDL>
{
	private static readonly MessageParser<FLKEBEDBDDL> MMNJJHHIGGP = new MessageParser<FLKEBEDBDDL>(() => new FLKEBEDBDDL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IDCHNCFACIO = 2;

	private uint PBHBHOMAMPN;

	public const int NFBAMJOOFPI = 3;

	private uint HNPIBCDJKBD;

	public const int FJMDIBPBLOC = 4;

	private JPKBLHJDOAI NKNMBFNGCNL;

	public const int FKKIDLONKAD = 5;

	private JPKBLHJDOAI GMBDJCHCIAE;

	public const int DCPBEJHBOKP = 6;

	private string KJOLJOOIPKM = "";

	public const int ANOIFKFAHCL = 7;

	private string CDPOKOCOBPH = "";

	public const int HGDPAEDOMCG = 8;

	private uint NPLJLMHKGDE;

	public const int FFHECHICMEB = 9;

	private uint PADFJMAKLDI;

	[DebuggerNonUserCode]
	public static MessageParser<FLKEBEDBDDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2MapLibraryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FJIHPPGMJMA
	{
		get
		{
			return PBHBHOMAMPN;
		}
		set
		{
			PBHBHOMAMPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PHOBEMONMCL
	{
		get
		{
			return HNPIBCDJKBD;
		}
		set
		{
			HNPIBCDJKBD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PLGCFOFCNHJ
	{
		get
		{
			return NKNMBFNGCNL;
		}
		set
		{
			NKNMBFNGCNL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DMLPCAJDLCK
	{
		get
		{
			return GMBDJCHCIAE;
		}
		set
		{
			GMBDJCHCIAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string MENOJKPEIKI
	{
		get
		{
			return KJOLJOOIPKM;
		}
		set
		{
			KJOLJOOIPKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AMGOCKEDBDE
	{
		get
		{
			return CDPOKOCOBPH;
		}
		set
		{
			CDPOKOCOBPH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPHHJONAAHL
	{
		get
		{
			return PADFJMAKLDI;
		}
		set
		{
			PADFJMAKLDI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DHEBALHNDKJ => FJIHPPGMJMA;

	public uint BDILEPBKMFG => PHOBEMONMCL;

	public JPKBLHJDOAI LJCCNPAIANC => PLGCFOFCNHJ;

	public JPKBLHJDOAI CKCNNJEKHKC => DMLPCAJDLCK;

	public string GMBJDMJJJJM => MENOJKPEIKI;

	public string EPLGFLLACCI => AMGOCKEDBDE;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint GJNAPIEMMJM => EPHHJONAAHL;

	[DebuggerNonUserCode]
	public void MergeFrom(FLKEBEDBDDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FJIHPPGMJMA != 0)
		{
			FJIHPPGMJMA = FAGMGGJEEDO.FJIHPPGMJMA;
		}
		if (FAGMGGJEEDO.PHOBEMONMCL != 0)
		{
			PHOBEMONMCL = FAGMGGJEEDO.PHOBEMONMCL;
		}
		if (FAGMGGJEEDO.NKNMBFNGCNL != null)
		{
			if (NKNMBFNGCNL == null)
			{
				NKNMBFNGCNL = new JPKBLHJDOAI();
			}
			PLGCFOFCNHJ.MergeFrom(FAGMGGJEEDO.PLGCFOFCNHJ);
		}
		if (FAGMGGJEEDO.GMBDJCHCIAE != null)
		{
			if (GMBDJCHCIAE == null)
			{
				GMBDJCHCIAE = new JPKBLHJDOAI();
			}
			DMLPCAJDLCK.MergeFrom(FAGMGGJEEDO.DMLPCAJDLCK);
		}
		if (FAGMGGJEEDO.MENOJKPEIKI.Length != 0)
		{
			MENOJKPEIKI = FAGMGGJEEDO.MENOJKPEIKI;
		}
		if (FAGMGGJEEDO.AMGOCKEDBDE.Length != 0)
		{
			AMGOCKEDBDE = FAGMGGJEEDO.AMGOCKEDBDE;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.EPHHJONAAHL != 0)
		{
			EPHHJONAAHL = FAGMGGJEEDO.EPHHJONAAHL;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLKEBEDBDDL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FJIHPPGMJMA != 0)
		{
			num ^= FJIHPPGMJMA.GetHashCode();
		}
		if (PHOBEMONMCL != 0)
		{
			num ^= PHOBEMONMCL.GetHashCode();
		}
		if (NKNMBFNGCNL != null)
		{
			num ^= PLGCFOFCNHJ.GetHashCode();
		}
		if (GMBDJCHCIAE != null)
		{
			num ^= DMLPCAJDLCK.GetHashCode();
		}
		if (MENOJKPEIKI.Length != 0)
		{
			num ^= MENOJKPEIKI.GetHashCode();
		}
		if (AMGOCKEDBDE.Length != 0)
		{
			num ^= AMGOCKEDBDE.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (EPHHJONAAHL != 0)
		{
			num ^= EPHHJONAAHL.GetHashCode();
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
		if (FJIHPPGMJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FJIHPPGMJMA);
		}
		if (PHOBEMONMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PHOBEMONMCL);
		}
		if (NKNMBFNGCNL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PLGCFOFCNHJ);
		}
		if (GMBDJCHCIAE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DMLPCAJDLCK);
		}
		if (MENOJKPEIKI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MENOJKPEIKI);
		}
		if (AMGOCKEDBDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AMGOCKEDBDE);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (EPHHJONAAHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EPHHJONAAHL);
		}
	}

	[DebuggerNonUserCode]
	public FLKEBEDBDDL(FLKEBEDBDDL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBHBHOMAMPN = FAGMGGJEEDO.PBHBHOMAMPN;
		HNPIBCDJKBD = FAGMGGJEEDO.HNPIBCDJKBD;
		PLGCFOFCNHJ = ((FAGMGGJEEDO.NKNMBFNGCNL != null) ? FAGMGGJEEDO.PLGCFOFCNHJ.Clone() : null);
		DMLPCAJDLCK = ((FAGMGGJEEDO.GMBDJCHCIAE != null) ? FAGMGGJEEDO.DMLPCAJDLCK.Clone() : null);
		KJOLJOOIPKM = FAGMGGJEEDO.KJOLJOOIPKM;
		CDPOKOCOBPH = FAGMGGJEEDO.CDPOKOCOBPH;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		PADFJMAKLDI = FAGMGGJEEDO.PADFJMAKLDI;
	}

	[DebuggerNonUserCode]
	public FLKEBEDBDDL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FLKEBEDBDDL FAGMGGJEEDO)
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
		if (FJIHPPGMJMA != FAGMGGJEEDO.FJIHPPGMJMA)
		{
			return false;
		}
		if (PHOBEMONMCL != FAGMGGJEEDO.PHOBEMONMCL)
		{
			return false;
		}
		if (!object.Equals(PLGCFOFCNHJ, FAGMGGJEEDO.PLGCFOFCNHJ))
		{
			return false;
		}
		if (!object.Equals(DMLPCAJDLCK, FAGMGGJEEDO.DMLPCAJDLCK))
		{
			return false;
		}
		if (MENOJKPEIKI != FAGMGGJEEDO.MENOJKPEIKI)
		{
			return false;
		}
		if (AMGOCKEDBDE != FAGMGGJEEDO.AMGOCKEDBDE)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (EPHHJONAAHL != FAGMGGJEEDO.EPHHJONAAHL)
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
			case 16u:
				FJIHPPGMJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PHOBEMONMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (NKNMBFNGCNL == null)
				{
					NKNMBFNGCNL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NKNMBFNGCNL);
				break;
			case 42u:
				if (GMBDJCHCIAE == null)
				{
					GMBDJCHCIAE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GMBDJCHCIAE);
				break;
			case 50u:
				MENOJKPEIKI = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				AMGOCKEDBDE = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EPHHJONAAHL = NJLELAOLJLP.ReadUInt32();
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FJIHPPGMJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJIHPPGMJMA);
		}
		if (PHOBEMONMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHOBEMONMCL);
		}
		if (NKNMBFNGCNL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PLGCFOFCNHJ);
		}
		if (GMBDJCHCIAE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMLPCAJDLCK);
		}
		if (MENOJKPEIKI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MENOJKPEIKI);
		}
		if (AMGOCKEDBDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMGOCKEDBDE);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (EPHHJONAAHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPHHJONAAHL);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FLKEBEDBDDL Clone()
	{
		return new FLKEBEDBDDL(this);
	}
}
