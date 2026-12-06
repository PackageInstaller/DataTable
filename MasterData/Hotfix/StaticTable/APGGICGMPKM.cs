using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class APGGICGMPKM : FNJFJGIKAEC, IMessage<APGGICGMPKM>, IMessage, IEquatable<APGGICGMPKM>, IDeepCloneable<APGGICGMPKM>
{
	private static readonly MessageParser<APGGICGMPKM> MMNJJHHIGGP = new MessageParser<APGGICGMPKM>(() => new APGGICGMPKM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int DOBONPOHPKE = 3;

	private uint OLGEKMIJDJJ;

	public const int LIJHINFLEMJ = 4;

	private uint ECIPABADPCL;

	public const int KLCJMIIPCIC = 5;

	private uint ANGLNHPKLGM;

	public const int EGOHLHCAFLK = 6;

	private uint PHENDBCKANE;

	public const int BJLAFDNCFGI = 7;

	private uint EHGHHLGFBLJ;

	public const int ADFOLLOFLDC = 8;

	private uint OIAMKHLMFHF;

	public const int EIKMCEAMDBE = 9;

	private uint JBICNDDMAKC;

	[DebuggerNonUserCode]
	public static MessageParser<APGGICGMPKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageSchemeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OLFFCCHBKAN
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
	public uint JIPCEGJDGIF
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
	public uint BBEMADFJCNO
	{
		get
		{
			return ANGLNHPKLGM;
		}
		set
		{
			ANGLNHPKLGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMDLFEDPPDD
	{
		get
		{
			return PHENDBCKANE;
		}
		set
		{
			PHENDBCKANE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCGOIDLJLCP
	{
		get
		{
			return EHGHHLGFBLJ;
		}
		set
		{
			EHGHHLGFBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJBLMBFPLDF
	{
		get
		{
			return OIAMKHLMFHF;
		}
		set
		{
			OIAMKHLMFHF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJNKAJMPFPL
	{
		get
		{
			return JBICNDDMAKC;
		}
		set
		{
			JBICNDDMAKC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint ACFFDNHHDGH => OLFFCCHBKAN;

	public uint EIDLLAIHCCC => JIPCEGJDGIF;

	public uint FIKGBNBAOAI => BBEMADFJCNO;

	public uint LMCLLHKLKJH => DMDLFEDPPDD;

	public uint HNBPEIIKILJ => NCGOIDLJLCP;

	public uint FPIMOADJOEF => BJBLMBFPLDF;

	public uint DGCCOJJENLL => BJNKAJMPFPL;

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
				OLFFCCHBKAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BBEMADFJCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DMDLFEDPPDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NCGOIDLJLCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BJBLMBFPLDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BJNKAJMPFPL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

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
		if (OLFFCCHBKAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JIPCEGJDGIF);
		}
		if (BBEMADFJCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BBEMADFJCNO);
		}
		if (DMDLFEDPPDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DMDLFEDPPDD);
		}
		if (NCGOIDLJLCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NCGOIDLJLCP);
		}
		if (BJBLMBFPLDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BJBLMBFPLDF);
		}
		if (BJNKAJMPFPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BJNKAJMPFPL);
		}
	}

	[DebuggerNonUserCode]
	public APGGICGMPKM(APGGICGMPKM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
		ANGLNHPKLGM = FAGMGGJEEDO.ANGLNHPKLGM;
		PHENDBCKANE = FAGMGGJEEDO.PHENDBCKANE;
		EHGHHLGFBLJ = FAGMGGJEEDO.EHGHHLGFBLJ;
		OIAMKHLMFHF = FAGMGGJEEDO.OIAMKHLMFHF;
		JBICNDDMAKC = FAGMGGJEEDO.JBICNDDMAKC;
	}

	[DebuggerNonUserCode]
	public bool Equals(APGGICGMPKM FAGMGGJEEDO)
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
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		if (BBEMADFJCNO != FAGMGGJEEDO.BBEMADFJCNO)
		{
			return false;
		}
		if (DMDLFEDPPDD != FAGMGGJEEDO.DMDLFEDPPDD)
		{
			return false;
		}
		if (NCGOIDLJLCP != FAGMGGJEEDO.NCGOIDLJLCP)
		{
			return false;
		}
		if (BJBLMBFPLDF != FAGMGGJEEDO.BJBLMBFPLDF)
		{
			return false;
		}
		if (BJNKAJMPFPL != FAGMGGJEEDO.BJNKAJMPFPL)
		{
			return false;
		}
		return true;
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
		if (OLFFCCHBKAN != 0)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (JIPCEGJDGIF != 0)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		if (BBEMADFJCNO != 0)
		{
			num ^= BBEMADFJCNO.GetHashCode();
		}
		if (DMDLFEDPPDD != 0)
		{
			num ^= DMDLFEDPPDD.GetHashCode();
		}
		if (NCGOIDLJLCP != 0)
		{
			num ^= NCGOIDLJLCP.GetHashCode();
		}
		if (BJBLMBFPLDF != 0)
		{
			num ^= BJBLMBFPLDF.GetHashCode();
		}
		if (BJNKAJMPFPL != 0)
		{
			num ^= BJNKAJMPFPL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APGGICGMPKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.JIPCEGJDGIF != 0)
			{
				JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
			}
			if (FAGMGGJEEDO.BBEMADFJCNO != 0)
			{
				BBEMADFJCNO = FAGMGGJEEDO.BBEMADFJCNO;
			}
			if (FAGMGGJEEDO.DMDLFEDPPDD != 0)
			{
				DMDLFEDPPDD = FAGMGGJEEDO.DMDLFEDPPDD;
			}
			if (FAGMGGJEEDO.NCGOIDLJLCP != 0)
			{
				NCGOIDLJLCP = FAGMGGJEEDO.NCGOIDLJLCP;
			}
			if (FAGMGGJEEDO.BJBLMBFPLDF != 0)
			{
				BJBLMBFPLDF = FAGMGGJEEDO.BJBLMBFPLDF;
			}
			if (FAGMGGJEEDO.BJNKAJMPFPL != 0)
			{
				BJNKAJMPFPL = FAGMGGJEEDO.BJNKAJMPFPL;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APGGICGMPKM);
	}

	[DebuggerNonUserCode]
	public APGGICGMPKM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public APGGICGMPKM Clone()
	{
		return new APGGICGMPKM(this);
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
		if (OLFFCCHBKAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCEGJDGIF);
		}
		if (BBEMADFJCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBEMADFJCNO);
		}
		if (DMDLFEDPPDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMDLFEDPPDD);
		}
		if (NCGOIDLJLCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCGOIDLJLCP);
		}
		if (BJBLMBFPLDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJBLMBFPLDF);
		}
		if (BJNKAJMPFPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJNKAJMPFPL);
		}
		return num;
	}
}
