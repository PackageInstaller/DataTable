using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NPAFHONJKKP : FNJFJGIKAEC, IMessage<NPAFHONJKKP>, IMessage, IEquatable<NPAFHONJKKP>, IDeepCloneable<NPAFHONJKKP>
{
	private static readonly MessageParser<NPAFHONJKKP> MMNJJHHIGGP = new MessageParser<NPAFHONJKKP>(() => new NPAFHONJKKP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int MJOJOCCODOF = 3;

	private uint OKCIGEFNANL;

	public const int DOBONPOHPKE = 4;

	private long OLGEKMIJDJJ;

	public const int LIJHINFLEMJ = 5;

	private long ECIPABADPCL;

	public const int KDNDIOKOEIB = 6;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	public const int EGPDIPKHAAE = 7;

	private uint KLCDNJDDNBP;

	public const int OHBHIAJKCJB = 8;

	private JPKBLHJDOAI AIGNLOILEBG;

	public const int IONMKMEEDFM = 9;

	private JPKBLHJDOAI DCPBEEEBOFA;

	public const int BFFIJLOKJLC = 10;

	private uint GCHJHIPFAEN;

	public const int EKOHGPIAFII = 11;

	private uint HINABIGNEKH;

	[DebuggerNonUserCode]
	public static MessageParser<NPAFHONJKKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CakeShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JIPCEGJDGIF
	{
		get
		{
			return ECIPABADPCL;
		}
		set
		{
			ECIPABADPCL = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAKJIMACJMN
	{
		get
		{
			return KLCDNJDDNBP;
		}
		set
		{
			KLCDNJDDNBP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JIFEBAJMEEG
	{
		get
		{
			return AIGNLOILEBG;
		}
		set
		{
			AIGNLOILEBG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HAIJMEJBLFO
	{
		get
		{
			return DCPBEEEBOFA;
		}
		set
		{
			DCPBEEEBOFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FIGEFGJLKAA
	{
		get
		{
			return GCHJHIPFAEN;
		}
		set
		{
			GCHJHIPFAEN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HNOEEIJOPOF
	{
		get
		{
			return HINABIGNEKH;
		}
		set
		{
			HINABIGNEKH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long EIDLLAIHCCC => JIPCEGJDGIF;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	public uint JGCLALCNDOH => HAKJIMACJMN;

	public JPKBLHJDOAI DGHIOOJCBNJ => JIFEBAJMEEG;

	public JPKBLHJDOAI GKPCJGDOJNN => HAIJMEJBLFO;

	public uint CGNEGFGMPNK => FIGEFGJLKAA;

	public uint KEBOIADMGDG => HNOEEIJOPOF;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(JIPCEGJDGIF);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
		if (HAKJIMACJMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HAKJIMACJMN);
		}
		if (AIGNLOILEBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JIFEBAJMEEG);
		}
		if (DCPBEEEBOFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(HAIJMEJBLFO);
		}
		if (FIGEFGJLKAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FIGEFGJLKAA);
		}
		if (HNOEEIJOPOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HNOEEIJOPOF);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			case 56u:
				HAKJIMACJMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (AIGNLOILEBG == null)
				{
					AIGNLOILEBG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AIGNLOILEBG);
				break;
			case 74u:
				if (DCPBEEEBOFA == null)
				{
					DCPBEEEBOFA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DCPBEEEBOFA);
				break;
			case 80u:
				FIGEFGJLKAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				HNOEEIJOPOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPAFHONJKKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.JIPCEGJDGIF != 0L)
		{
			JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
		if (FAGMGGJEEDO.HAKJIMACJMN != 0)
		{
			HAKJIMACJMN = FAGMGGJEEDO.HAKJIMACJMN;
		}
		if (FAGMGGJEEDO.AIGNLOILEBG != null)
		{
			if (AIGNLOILEBG == null)
			{
				AIGNLOILEBG = new JPKBLHJDOAI();
			}
			JIFEBAJMEEG.MergeFrom(FAGMGGJEEDO.JIFEBAJMEEG);
		}
		if (FAGMGGJEEDO.DCPBEEEBOFA != null)
		{
			if (DCPBEEEBOFA == null)
			{
				DCPBEEEBOFA = new JPKBLHJDOAI();
			}
			HAIJMEJBLFO.MergeFrom(FAGMGGJEEDO.HAIJMEJBLFO);
		}
		if (FAGMGGJEEDO.FIGEFGJLKAA != 0)
		{
			FIGEFGJLKAA = FAGMGGJEEDO.FIGEFGJLKAA;
		}
		if (FAGMGGJEEDO.HNOEEIJOPOF != 0)
		{
			HNOEEIJOPOF = FAGMGGJEEDO.HNOEEIJOPOF;
		}
	}

	[DebuggerNonUserCode]
	public NPAFHONJKKP Clone()
	{
		return new NPAFHONJKKP(this);
	}

	[DebuggerNonUserCode]
	public NPAFHONJKKP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NPAFHONJKKP FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (HAKJIMACJMN != FAGMGGJEEDO.HAKJIMACJMN)
		{
			return false;
		}
		if (!object.Equals(JIFEBAJMEEG, FAGMGGJEEDO.JIFEBAJMEEG))
		{
			return false;
		}
		if (!object.Equals(HAIJMEJBLFO, FAGMGGJEEDO.HAIJMEJBLFO))
		{
			return false;
		}
		if (FIGEFGJLKAA != FAGMGGJEEDO.FIGEFGJLKAA)
		{
			return false;
		}
		if (HNOEEIJOPOF != FAGMGGJEEDO.HNOEEIJOPOF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NPAFHONJKKP(NPAFHONJKKP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
		KLCDNJDDNBP = FAGMGGJEEDO.KLCDNJDDNBP;
		JIFEBAJMEEG = ((FAGMGGJEEDO.AIGNLOILEBG != null) ? FAGMGGJEEDO.JIFEBAJMEEG.Clone() : null);
		HAIJMEJBLFO = ((FAGMGGJEEDO.DCPBEEEBOFA != null) ? FAGMGGJEEDO.HAIJMEJBLFO.Clone() : null);
		GCHJHIPFAEN = FAGMGGJEEDO.GCHJHIPFAEN;
		HINABIGNEKH = FAGMGGJEEDO.HINABIGNEKH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JIPCEGJDGIF);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		if (HAKJIMACJMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKJIMACJMN);
		}
		if (AIGNLOILEBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIFEBAJMEEG);
		}
		if (DCPBEEEBOFA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HAIJMEJBLFO);
		}
		if (FIGEFGJLKAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIGEFGJLKAA);
		}
		if (HNOEEIJOPOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNOEEIJOPOF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (JIPCEGJDGIF != 0L)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (HAKJIMACJMN != 0)
		{
			num ^= HAKJIMACJMN.GetHashCode();
		}
		if (AIGNLOILEBG != null)
		{
			num ^= JIFEBAJMEEG.GetHashCode();
		}
		if (DCPBEEEBOFA != null)
		{
			num ^= HAIJMEJBLFO.GetHashCode();
		}
		if (FIGEFGJLKAA != 0)
		{
			num ^= FIGEFGJLKAA.GetHashCode();
		}
		if (HNOEEIJOPOF != 0)
		{
			num ^= HNOEEIJOPOF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPAFHONJKKP);
	}
}
