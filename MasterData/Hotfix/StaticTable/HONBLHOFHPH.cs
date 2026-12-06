using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HONBLHOFHPH : FNJFJGIKAEC, IMessage<HONBLHOFHPH>, IMessage, IEquatable<HONBLHOFHPH>, IDeepCloneable<HONBLHOFHPH>
{
	private static readonly MessageParser<HONBLHOFHPH> MMNJJHHIGGP = new MessageParser<HONBLHOFHPH>(() => new HONBLHOFHPH());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int CJKCHCNKFGM = 2;

	private JPKBLHJDOAI GHDBIJLFBLG;

	public const int IGOBELMGBEJ = 3;

	private JPKBLHJDOAI LONOJBCDNMF;

	public const int ELEDOPCPCEI = 4;

	private string INLNADIAJNH = "";

	public const int KLBNCBNOEDB = 5;

	private string ELILNOPCEBG = "";

	public const int BOPKDPLNKJP = 6;

	private string OFHDDFECOCE = "";

	public const int EHFJBFNGACC = 7;

	private uint KLEMMHAMHJO;

	[DebuggerNonUserCode]
	public static MessageParser<HONBLHOFHPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartyItemReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GKPOCLGFLIG
	{
		get
		{
			return GHDBIJLFBLG;
		}
		set
		{
			GHDBIJLFBLG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HGLPBHOBGDG
	{
		get
		{
			return LONOJBCDNMF;
		}
		set
		{
			LONOJBCDNMF = value;
		}
	}

	[DebuggerNonUserCode]
	public string LIDBADMIFNA
	{
		get
		{
			return INLNADIAJNH;
		}
		set
		{
			INLNADIAJNH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OCAOLPDDOHO
	{
		get
		{
			return ELILNOPCEBG;
		}
		set
		{
			ELILNOPCEBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NJAHFGNEPHG
	{
		get
		{
			return OFHDDFECOCE;
		}
		set
		{
			OFHDDFECOCE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KELIPCOHAJM
	{
		get
		{
			return KLEMMHAMHJO;
		}
		set
		{
			KLEMMHAMHJO = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public JPKBLHJDOAI GNKBGFNDOKG => GKPOCLGFLIG;

	public JPKBLHJDOAI INJELCBBGKF => HGLPBHOBGDG;

	public string MKDPAOGBGHC => LIDBADMIFNA;

	public string LJAMFCBLDGP => OCAOLPDDOHO;

	public string OHGPADNABCB => NJAHFGNEPHG;

	public uint NLGFOCJEPIF => KELIPCOHAJM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (GHDBIJLFBLG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKPOCLGFLIG);
		}
		if (LONOJBCDNMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HGLPBHOBGDG);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIDBADMIFNA);
		}
		if (OCAOLPDDOHO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCAOLPDDOHO);
		}
		if (NJAHFGNEPHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NJAHFGNEPHG);
		}
		if (KELIPCOHAJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KELIPCOHAJM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HONBLHOFHPH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HONBLHOFHPH);
	}

	[DebuggerNonUserCode]
	public HONBLHOFHPH(HONBLHOFHPH FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		GKPOCLGFLIG = ((FAGMGGJEEDO.GHDBIJLFBLG != null) ? FAGMGGJEEDO.GKPOCLGFLIG.Clone() : null);
		HGLPBHOBGDG = ((FAGMGGJEEDO.LONOJBCDNMF != null) ? FAGMGGJEEDO.HGLPBHOBGDG.Clone() : null);
		INLNADIAJNH = FAGMGGJEEDO.INLNADIAJNH;
		ELILNOPCEBG = FAGMGGJEEDO.ELILNOPCEBG;
		OFHDDFECOCE = FAGMGGJEEDO.OFHDDFECOCE;
		KLEMMHAMHJO = FAGMGGJEEDO.KLEMMHAMHJO;
	}

	[DebuggerNonUserCode]
	public HONBLHOFHPH Clone()
	{
		return new HONBLHOFHPH(this);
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (GHDBIJLFBLG == null)
				{
					GHDBIJLFBLG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GHDBIJLFBLG);
				break;
			case 26u:
				if (LONOJBCDNMF == null)
				{
					LONOJBCDNMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LONOJBCDNMF);
				break;
			case 34u:
				LIDBADMIFNA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				OCAOLPDDOHO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NJAHFGNEPHG = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				KELIPCOHAJM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (GHDBIJLFBLG != null)
		{
			num ^= GKPOCLGFLIG.GetHashCode();
		}
		if (LONOJBCDNMF != null)
		{
			num ^= HGLPBHOBGDG.GetHashCode();
		}
		if (LIDBADMIFNA.Length != 0)
		{
			num ^= LIDBADMIFNA.GetHashCode();
		}
		if (OCAOLPDDOHO.Length != 0)
		{
			num ^= OCAOLPDDOHO.GetHashCode();
		}
		if (NJAHFGNEPHG.Length != 0)
		{
			num ^= NJAHFGNEPHG.GetHashCode();
		}
		if (KELIPCOHAJM != 0)
		{
			num ^= KELIPCOHAJM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HONBLHOFHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!object.Equals(GKPOCLGFLIG, FAGMGGJEEDO.GKPOCLGFLIG))
		{
			return false;
		}
		if (!object.Equals(HGLPBHOBGDG, FAGMGGJEEDO.HGLPBHOBGDG))
		{
			return false;
		}
		if (LIDBADMIFNA != FAGMGGJEEDO.LIDBADMIFNA)
		{
			return false;
		}
		if (OCAOLPDDOHO != FAGMGGJEEDO.OCAOLPDDOHO)
		{
			return false;
		}
		if (NJAHFGNEPHG != FAGMGGJEEDO.NJAHFGNEPHG)
		{
			return false;
		}
		if (KELIPCOHAJM != FAGMGGJEEDO.KELIPCOHAJM)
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

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HONBLHOFHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.GHDBIJLFBLG != null)
		{
			if (GHDBIJLFBLG == null)
			{
				GHDBIJLFBLG = new JPKBLHJDOAI();
			}
			GKPOCLGFLIG.MergeFrom(FAGMGGJEEDO.GKPOCLGFLIG);
		}
		if (FAGMGGJEEDO.LONOJBCDNMF != null)
		{
			if (LONOJBCDNMF == null)
			{
				LONOJBCDNMF = new JPKBLHJDOAI();
			}
			HGLPBHOBGDG.MergeFrom(FAGMGGJEEDO.HGLPBHOBGDG);
		}
		if (FAGMGGJEEDO.LIDBADMIFNA.Length != 0)
		{
			LIDBADMIFNA = FAGMGGJEEDO.LIDBADMIFNA;
		}
		if (FAGMGGJEEDO.OCAOLPDDOHO.Length != 0)
		{
			OCAOLPDDOHO = FAGMGGJEEDO.OCAOLPDDOHO;
		}
		if (FAGMGGJEEDO.NJAHFGNEPHG.Length != 0)
		{
			NJAHFGNEPHG = FAGMGGJEEDO.NJAHFGNEPHG;
		}
		if (FAGMGGJEEDO.KELIPCOHAJM != 0)
		{
			KELIPCOHAJM = FAGMGGJEEDO.KELIPCOHAJM;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (GHDBIJLFBLG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GKPOCLGFLIG);
		}
		if (LONOJBCDNMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HGLPBHOBGDG);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LIDBADMIFNA);
		}
		if (OCAOLPDDOHO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OCAOLPDDOHO);
		}
		if (NJAHFGNEPHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NJAHFGNEPHG);
		}
		if (KELIPCOHAJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KELIPCOHAJM);
		}
	}
}
