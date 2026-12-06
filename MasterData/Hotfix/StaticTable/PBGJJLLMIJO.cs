using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PBGJJLLMIJO : FNJFJGIKAEC, IMessage<PBGJJLLMIJO>, IMessage, IEquatable<PBGJJLLMIJO>, IDeepCloneable<PBGJJLLMIJO>
{
	private static readonly MessageParser<PBGJJLLMIJO> MMNJJHHIGGP = new MessageParser<PBGJJLLMIJO>(() => new PBGJJLLMIJO());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int CJKCHCNKFGM = 2;

	private JPKBLHJDOAI GHDBIJLFBLG;

	public const int EHJLGLJHIFM = 3;

	private JPKBLHJDOAI ENCHIEIIEPG;

	public const int IGOBELMGBEJ = 4;

	private JPKBLHJDOAI LONOJBCDNMF;

	public const int ELEDOPCPCEI = 5;

	private string INLNADIAJNH = "";

	public const int KLBNCBNOEDB = 6;

	private string ELILNOPCEBG = "";

	public const int BOPKDPLNKJP = 7;

	private string OFHDDFECOCE = "";

	public const int EHFJBFNGACC = 8;

	private uint KLEMMHAMHJO;

	[DebuggerNonUserCode]
	public static MessageParser<PBGJJLLMIJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTaskItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CJHHMFPOHGD
	{
		get
		{
			return ENCHIEIIEPG;
		}
		set
		{
			ENCHIEIIEPG = value;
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

	public JPKBLHJDOAI EAJAOJPAMGL => CJHHMFPOHGD;

	public JPKBLHJDOAI INJELCBBGKF => HGLPBHOBGDG;

	public string MKDPAOGBGHC => LIDBADMIFNA;

	public string LJAMFCBLDGP => OCAOLPDDOHO;

	public string OHGPADNABCB => NJAHFGNEPHG;

	public uint NLGFOCJEPIF => KELIPCOHAJM;

	[DebuggerNonUserCode]
	public PBGJJLLMIJO Clone()
	{
		return new PBGJJLLMIJO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBGJJLLMIJO FAGMGGJEEDO)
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
		if (!object.Equals(CJHHMFPOHGD, FAGMGGJEEDO.CJHHMFPOHGD))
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
				if (ENCHIEIIEPG == null)
				{
					ENCHIEIIEPG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENCHIEIIEPG);
				break;
			case 34u:
				if (LONOJBCDNMF == null)
				{
					LONOJBCDNMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LONOJBCDNMF);
				break;
			case 42u:
				LIDBADMIFNA = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				OCAOLPDDOHO = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NJAHFGNEPHG = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				KELIPCOHAJM = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (ENCHIEIIEPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CJHHMFPOHGD);
		}
		if (LONOJBCDNMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HGLPBHOBGDG);
		}
		if (LIDBADMIFNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LIDBADMIFNA);
		}
		if (OCAOLPDDOHO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OCAOLPDDOHO);
		}
		if (NJAHFGNEPHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NJAHFGNEPHG);
		}
		if (KELIPCOHAJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KELIPCOHAJM);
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
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (GHDBIJLFBLG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKPOCLGFLIG);
		}
		if (ENCHIEIIEPG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJHHMFPOHGD);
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
		if (ENCHIEIIEPG != null)
		{
			num ^= CJHHMFPOHGD.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBGJJLLMIJO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBGJJLLMIJO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.ENCHIEIIEPG != null)
		{
			if (ENCHIEIIEPG == null)
			{
				ENCHIEIIEPG = new JPKBLHJDOAI();
			}
			CJHHMFPOHGD.MergeFrom(FAGMGGJEEDO.CJHHMFPOHGD);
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

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public PBGJJLLMIJO(PBGJJLLMIJO FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		GKPOCLGFLIG = ((FAGMGGJEEDO.GHDBIJLFBLG != null) ? FAGMGGJEEDO.GKPOCLGFLIG.Clone() : null);
		CJHHMFPOHGD = ((FAGMGGJEEDO.ENCHIEIIEPG != null) ? FAGMGGJEEDO.CJHHMFPOHGD.Clone() : null);
		HGLPBHOBGDG = ((FAGMGGJEEDO.LONOJBCDNMF != null) ? FAGMGGJEEDO.HGLPBHOBGDG.Clone() : null);
		INLNADIAJNH = FAGMGGJEEDO.INLNADIAJNH;
		ELILNOPCEBG = FAGMGGJEEDO.ELILNOPCEBG;
		OFHDDFECOCE = FAGMGGJEEDO.OFHDDFECOCE;
		KLEMMHAMHJO = FAGMGGJEEDO.KLEMMHAMHJO;
	}

	[DebuggerNonUserCode]
	public PBGJJLLMIJO()
	{
	}
}
