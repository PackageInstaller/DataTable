using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGPAELDAODB : FNJFJGIKAEC, IMessage<GGPAELDAODB>, IMessage, IEquatable<GGPAELDAODB>, IDeepCloneable<GGPAELDAODB>
{
	private static readonly MessageParser<GGPAELDAODB> MMNJJHHIGGP = new MessageParser<GGPAELDAODB>(() => new GGPAELDAODB());

	public const int GPAJLMJIFAO = 1;

	private uint AHDNFNECOFG;

	public const int AIBEIALIIAC = 2;

	private bool FJFCLJLKEGO;

	public const int CCCLKEBICLG = 3;

	private JPKBLHJDOAI EBHCJIEMMAJ;

	public const int IBNAMAJCFPD = 4;

	private JPKBLHJDOAI GNEECHGGNEL;

	public const int DJFADAMJMKB = 5;

	private JPKBLHJDOAI FGACOJLMGBN;

	public const int NPDIBNPOHBJ = 6;

	private JPKBLHJDOAI MPFOEAFOOIE;

	public const int HGPNGKLMIDD = 7;

	private JPKBLHJDOAI NHOHGLJBNKF;

	public const int OGDPOICNIGC = 8;

	private JPKBLHJDOAI CPPHDEDIBCF;

	public const int ANBFBCDOCMC = 9;

	private uint DFDJKCIPKND;

	public const int LAMCGINHFCM = 10;

	private uint LKPDIBCCCNK;

	public const int FPKLINPIEBP = 11;

	private uint OBFIIJDKPAK;

	[DebuggerNonUserCode]
	public static MessageParser<GGPAELDAODB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDialogueReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KJKPDAPPHND
	{
		get
		{
			return AHDNFNECOFG;
		}
		set
		{
			AHDNFNECOFG = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GFCAGPNEDNF
	{
		get
		{
			return FJFCLJLKEGO;
		}
		set
		{
			FJFCLJLKEGO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BGGMMLPKNJB
	{
		get
		{
			return EBHCJIEMMAJ;
		}
		set
		{
			EBHCJIEMMAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LDIAFPOGIGA
	{
		get
		{
			return GNEECHGGNEL;
		}
		set
		{
			GNEECHGGNEL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LNGJPHPICJH
	{
		get
		{
			return FGACOJLMGBN;
		}
		set
		{
			FGACOJLMGBN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BJHDBFEOOLF
	{
		get
		{
			return MPFOEAFOOIE;
		}
		set
		{
			MPFOEAFOOIE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI APFACGKLBLG
	{
		get
		{
			return NHOHGLJBNKF;
		}
		set
		{
			NHOHGLJBNKF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BKCKNCPPDHI
	{
		get
		{
			return CPPHDEDIBCF;
		}
		set
		{
			CPPHDEDIBCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJFCFBPJJPG
	{
		get
		{
			return DFDJKCIPKND;
		}
		set
		{
			DFDJKCIPKND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGOMBMHIEMB
	{
		get
		{
			return LKPDIBCCCNK;
		}
		set
		{
			LKPDIBCCCNK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDLAJJGIFMG
	{
		get
		{
			return OBFIIJDKPAK;
		}
		set
		{
			OBFIIJDKPAK = value;
		}
	}

	public uint HJFGLKJJCKE => KJKPDAPPHND;

	public bool OLFMCAFGJIA => GFCAGPNEDNF;

	public JPKBLHJDOAI DIKICFPGOJN => BGGMMLPKNJB;

	public JPKBLHJDOAI IFMMAILHMNJ => LDIAFPOGIGA;

	public JPKBLHJDOAI KCGFHKGIKLM => LNGJPHPICJH;

	public JPKBLHJDOAI LIBMCELJEPO => BJHDBFEOOLF;

	public JPKBLHJDOAI NHIIPBIAKEJ => APFACGKLBLG;

	public JPKBLHJDOAI EBGDENLIMHJ => BKCKNCPPDHI;

	public uint MPOHELFDAEN => OJFCFBPJJPG;

	public uint OCMNHLFBBPB => MGOMBMHIEMB;

	public uint CAPCKGILGFG => PDLAJJGIFMG;

	[DebuggerNonUserCode]
	public bool Equals(GGPAELDAODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJKPDAPPHND != FAGMGGJEEDO.KJKPDAPPHND)
		{
			return false;
		}
		if (GFCAGPNEDNF != FAGMGGJEEDO.GFCAGPNEDNF)
		{
			return false;
		}
		if (!object.Equals(BGGMMLPKNJB, FAGMGGJEEDO.BGGMMLPKNJB))
		{
			return false;
		}
		if (!object.Equals(LDIAFPOGIGA, FAGMGGJEEDO.LDIAFPOGIGA))
		{
			return false;
		}
		if (!object.Equals(LNGJPHPICJH, FAGMGGJEEDO.LNGJPHPICJH))
		{
			return false;
		}
		if (!object.Equals(BJHDBFEOOLF, FAGMGGJEEDO.BJHDBFEOOLF))
		{
			return false;
		}
		if (!object.Equals(APFACGKLBLG, FAGMGGJEEDO.APFACGKLBLG))
		{
			return false;
		}
		if (!object.Equals(BKCKNCPPDHI, FAGMGGJEEDO.BKCKNCPPDHI))
		{
			return false;
		}
		if (OJFCFBPJJPG != FAGMGGJEEDO.OJFCFBPJJPG)
		{
			return false;
		}
		if (MGOMBMHIEMB != FAGMGGJEEDO.MGOMBMHIEMB)
		{
			return false;
		}
		if (PDLAJJGIFMG != FAGMGGJEEDO.PDLAJJGIFMG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJKPDAPPHND != 0)
		{
			num ^= KJKPDAPPHND.GetHashCode();
		}
		if (GFCAGPNEDNF)
		{
			num ^= GFCAGPNEDNF.GetHashCode();
		}
		if (EBHCJIEMMAJ != null)
		{
			num ^= BGGMMLPKNJB.GetHashCode();
		}
		if (GNEECHGGNEL != null)
		{
			num ^= LDIAFPOGIGA.GetHashCode();
		}
		if (FGACOJLMGBN != null)
		{
			num ^= LNGJPHPICJH.GetHashCode();
		}
		if (MPFOEAFOOIE != null)
		{
			num ^= BJHDBFEOOLF.GetHashCode();
		}
		if (NHOHGLJBNKF != null)
		{
			num ^= APFACGKLBLG.GetHashCode();
		}
		if (CPPHDEDIBCF != null)
		{
			num ^= BKCKNCPPDHI.GetHashCode();
		}
		if (OJFCFBPJJPG != 0)
		{
			num ^= OJFCFBPJJPG.GetHashCode();
		}
		if (MGOMBMHIEMB != 0)
		{
			num ^= MGOMBMHIEMB.GetHashCode();
		}
		if (PDLAJJGIFMG != 0)
		{
			num ^= PDLAJJGIFMG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GGPAELDAODB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJKPDAPPHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJKPDAPPHND);
		}
		if (GFCAGPNEDNF)
		{
			num += 2;
		}
		if (EBHCJIEMMAJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BGGMMLPKNJB);
		}
		if (GNEECHGGNEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LDIAFPOGIGA);
		}
		if (FGACOJLMGBN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNGJPHPICJH);
		}
		if (MPFOEAFOOIE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJHDBFEOOLF);
		}
		if (NHOHGLJBNKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APFACGKLBLG);
		}
		if (CPPHDEDIBCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKCKNCPPDHI);
		}
		if (OJFCFBPJJPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFCFBPJJPG);
		}
		if (MGOMBMHIEMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGOMBMHIEMB);
		}
		if (PDLAJJGIFMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDLAJJGIFMG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GGPAELDAODB Clone()
	{
		return new GGPAELDAODB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KJKPDAPPHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJKPDAPPHND);
		}
		if (GFCAGPNEDNF)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(GFCAGPNEDNF);
		}
		if (EBHCJIEMMAJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BGGMMLPKNJB);
		}
		if (GNEECHGGNEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LDIAFPOGIGA);
		}
		if (FGACOJLMGBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LNGJPHPICJH);
		}
		if (MPFOEAFOOIE != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BJHDBFEOOLF);
		}
		if (NHOHGLJBNKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(APFACGKLBLG);
		}
		if (CPPHDEDIBCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BKCKNCPPDHI);
		}
		if (OJFCFBPJJPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OJFCFBPJJPG);
		}
		if (MGOMBMHIEMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MGOMBMHIEMB);
		}
		if (PDLAJJGIFMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PDLAJJGIFMG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return KJKPDAPPHND;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGPAELDAODB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGPAELDAODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJKPDAPPHND != 0)
		{
			KJKPDAPPHND = FAGMGGJEEDO.KJKPDAPPHND;
		}
		if (FAGMGGJEEDO.GFCAGPNEDNF)
		{
			GFCAGPNEDNF = FAGMGGJEEDO.GFCAGPNEDNF;
		}
		if (FAGMGGJEEDO.EBHCJIEMMAJ != null)
		{
			if (EBHCJIEMMAJ == null)
			{
				EBHCJIEMMAJ = new JPKBLHJDOAI();
			}
			BGGMMLPKNJB.MergeFrom(FAGMGGJEEDO.BGGMMLPKNJB);
		}
		if (FAGMGGJEEDO.GNEECHGGNEL != null)
		{
			if (GNEECHGGNEL == null)
			{
				GNEECHGGNEL = new JPKBLHJDOAI();
			}
			LDIAFPOGIGA.MergeFrom(FAGMGGJEEDO.LDIAFPOGIGA);
		}
		if (FAGMGGJEEDO.FGACOJLMGBN != null)
		{
			if (FGACOJLMGBN == null)
			{
				FGACOJLMGBN = new JPKBLHJDOAI();
			}
			LNGJPHPICJH.MergeFrom(FAGMGGJEEDO.LNGJPHPICJH);
		}
		if (FAGMGGJEEDO.MPFOEAFOOIE != null)
		{
			if (MPFOEAFOOIE == null)
			{
				MPFOEAFOOIE = new JPKBLHJDOAI();
			}
			BJHDBFEOOLF.MergeFrom(FAGMGGJEEDO.BJHDBFEOOLF);
		}
		if (FAGMGGJEEDO.NHOHGLJBNKF != null)
		{
			if (NHOHGLJBNKF == null)
			{
				NHOHGLJBNKF = new JPKBLHJDOAI();
			}
			APFACGKLBLG.MergeFrom(FAGMGGJEEDO.APFACGKLBLG);
		}
		if (FAGMGGJEEDO.CPPHDEDIBCF != null)
		{
			if (CPPHDEDIBCF == null)
			{
				CPPHDEDIBCF = new JPKBLHJDOAI();
			}
			BKCKNCPPDHI.MergeFrom(FAGMGGJEEDO.BKCKNCPPDHI);
		}
		if (FAGMGGJEEDO.OJFCFBPJJPG != 0)
		{
			OJFCFBPJJPG = FAGMGGJEEDO.OJFCFBPJJPG;
		}
		if (FAGMGGJEEDO.MGOMBMHIEMB != 0)
		{
			MGOMBMHIEMB = FAGMGGJEEDO.MGOMBMHIEMB;
		}
		if (FAGMGGJEEDO.PDLAJJGIFMG != 0)
		{
			PDLAJJGIFMG = FAGMGGJEEDO.PDLAJJGIFMG;
		}
	}

	[DebuggerNonUserCode]
	public GGPAELDAODB(GGPAELDAODB FAGMGGJEEDO)
		: this()
	{
		AHDNFNECOFG = FAGMGGJEEDO.AHDNFNECOFG;
		FJFCLJLKEGO = FAGMGGJEEDO.FJFCLJLKEGO;
		BGGMMLPKNJB = ((FAGMGGJEEDO.EBHCJIEMMAJ != null) ? FAGMGGJEEDO.BGGMMLPKNJB.Clone() : null);
		LDIAFPOGIGA = ((FAGMGGJEEDO.GNEECHGGNEL != null) ? FAGMGGJEEDO.LDIAFPOGIGA.Clone() : null);
		LNGJPHPICJH = ((FAGMGGJEEDO.FGACOJLMGBN != null) ? FAGMGGJEEDO.LNGJPHPICJH.Clone() : null);
		BJHDBFEOOLF = ((FAGMGGJEEDO.MPFOEAFOOIE != null) ? FAGMGGJEEDO.BJHDBFEOOLF.Clone() : null);
		APFACGKLBLG = ((FAGMGGJEEDO.NHOHGLJBNKF != null) ? FAGMGGJEEDO.APFACGKLBLG.Clone() : null);
		BKCKNCPPDHI = ((FAGMGGJEEDO.CPPHDEDIBCF != null) ? FAGMGGJEEDO.BKCKNCPPDHI.Clone() : null);
		DFDJKCIPKND = FAGMGGJEEDO.DFDJKCIPKND;
		LKPDIBCCCNK = FAGMGGJEEDO.LKPDIBCCCNK;
		OBFIIJDKPAK = FAGMGGJEEDO.OBFIIJDKPAK;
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
				KJKPDAPPHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GFCAGPNEDNF = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				if (EBHCJIEMMAJ == null)
				{
					EBHCJIEMMAJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EBHCJIEMMAJ);
				break;
			case 34u:
				if (GNEECHGGNEL == null)
				{
					GNEECHGGNEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GNEECHGGNEL);
				break;
			case 42u:
				if (FGACOJLMGBN == null)
				{
					FGACOJLMGBN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FGACOJLMGBN);
				break;
			case 50u:
				if (MPFOEAFOOIE == null)
				{
					MPFOEAFOOIE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MPFOEAFOOIE);
				break;
			case 58u:
				if (NHOHGLJBNKF == null)
				{
					NHOHGLJBNKF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NHOHGLJBNKF);
				break;
			case 66u:
				if (CPPHDEDIBCF == null)
				{
					CPPHDEDIBCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CPPHDEDIBCF);
				break;
			case 72u:
				OJFCFBPJJPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MGOMBMHIEMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PDLAJJGIFMG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
