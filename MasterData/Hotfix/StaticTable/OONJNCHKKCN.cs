using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OONJNCHKKCN : FNJFJGIKAEC, IMessage<OONJNCHKKCN>, IMessage, IEquatable<OONJNCHKKCN>, IDeepCloneable<OONJNCHKKCN>
{
	private static readonly MessageParser<OONJNCHKKCN> MMNJJHHIGGP = new MessageParser<OONJNCHKKCN>(() => new OONJNCHKKCN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int PBHEIAHKNJD = 3;

	private string GNLIAMDGJOG = "";

	public const int BHHKPHMOMFO = 4;

	private string KCCNNNBMAFB = "";

	public const int JKEMHABNFGM = 5;

	private uint EHMDLIIJECL;

	public const int DNHBKHMFCHN = 6;

	private uint BCOLCPIEDGD;

	public const int ACPIONCDPEG = 7;

	private uint BAHKIPNGONF;

	[DebuggerNonUserCode]
	public static MessageParser<OONJNCHKKCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialResourceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LPKNPCOLKDJ
	{
		get
		{
			return GNLIAMDGJOG;
		}
		set
		{
			GNLIAMDGJOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AEOIJKKLFFG
	{
		get
		{
			return KCCNNNBMAFB;
		}
		set
		{
			KCCNNNBMAFB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EKPALGJNNIE
	{
		get
		{
			return EHMDLIIJECL;
		}
		set
		{
			EHMDLIIJECL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JFDGPGHLCKL
	{
		get
		{
			return BCOLCPIEDGD;
		}
		set
		{
			BCOLCPIEDGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PILLIJMCNIG
	{
		get
		{
			return BAHKIPNGONF;
		}
		set
		{
			BAHKIPNGONF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string LJOKKHADJFE => LPKNPCOLKDJ;

	public string BLIINOKMONO => AEOIJKKLFFG;

	public uint OOPAHFCDEJA => EKPALGJNNIE;

	public uint MMNGIMOKBFN => JFDGPGHLCKL;

	public uint NBGCPPDLJOJ => PILLIJMCNIG;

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
		if (LPKNPCOLKDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPKNPCOLKDJ);
		}
		if (AEOIJKKLFFG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEOIJKKLFFG);
		}
		if (EKPALGJNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKPALGJNNIE);
		}
		if (JFDGPGHLCKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDGPGHLCKL);
		}
		if (PILLIJMCNIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PILLIJMCNIG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OONJNCHKKCN()
	{
	}

	[DebuggerNonUserCode]
	public OONJNCHKKCN(OONJNCHKKCN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG;
		KCCNNNBMAFB = FAGMGGJEEDO.KCCNNNBMAFB;
		EHMDLIIJECL = FAGMGGJEEDO.EHMDLIIJECL;
		BCOLCPIEDGD = FAGMGGJEEDO.BCOLCPIEDGD;
		BAHKIPNGONF = FAGMGGJEEDO.BAHKIPNGONF;
	}

	[DebuggerNonUserCode]
	public OONJNCHKKCN Clone()
	{
		return new OONJNCHKKCN(this);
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
			case 26u:
				LPKNPCOLKDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				AEOIJKKLFFG = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				EKPALGJNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JFDGPGHLCKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PILLIJMCNIG = NJLELAOLJLP.ReadUInt32();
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num ^= LPKNPCOLKDJ.GetHashCode();
		}
		if (AEOIJKKLFFG.Length != 0)
		{
			num ^= AEOIJKKLFFG.GetHashCode();
		}
		if (EKPALGJNNIE != 0)
		{
			num ^= EKPALGJNNIE.GetHashCode();
		}
		if (JFDGPGHLCKL != 0)
		{
			num ^= JFDGPGHLCKL.GetHashCode();
		}
		if (PILLIJMCNIG != 0)
		{
			num ^= PILLIJMCNIG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OONJNCHKKCN FAGMGGJEEDO)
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
		if (LPKNPCOLKDJ != FAGMGGJEEDO.LPKNPCOLKDJ)
		{
			return false;
		}
		if (AEOIJKKLFFG != FAGMGGJEEDO.AEOIJKKLFFG)
		{
			return false;
		}
		if (EKPALGJNNIE != FAGMGGJEEDO.EKPALGJNNIE)
		{
			return false;
		}
		if (JFDGPGHLCKL != FAGMGGJEEDO.JFDGPGHLCKL)
		{
			return false;
		}
		if (PILLIJMCNIG != FAGMGGJEEDO.PILLIJMCNIG)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OONJNCHKKCN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OONJNCHKKCN FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.LPKNPCOLKDJ.Length != 0)
			{
				LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ;
			}
			if (FAGMGGJEEDO.AEOIJKKLFFG.Length != 0)
			{
				AEOIJKKLFFG = FAGMGGJEEDO.AEOIJKKLFFG;
			}
			if (FAGMGGJEEDO.EKPALGJNNIE != 0)
			{
				EKPALGJNNIE = FAGMGGJEEDO.EKPALGJNNIE;
			}
			if (FAGMGGJEEDO.JFDGPGHLCKL != 0)
			{
				JFDGPGHLCKL = FAGMGGJEEDO.JFDGPGHLCKL;
			}
			if (FAGMGGJEEDO.PILLIJMCNIG != 0)
			{
				PILLIJMCNIG = FAGMGGJEEDO.PILLIJMCNIG;
			}
		}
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
		if (LPKNPCOLKDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LPKNPCOLKDJ);
		}
		if (AEOIJKKLFFG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AEOIJKKLFFG);
		}
		if (EKPALGJNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EKPALGJNNIE);
		}
		if (JFDGPGHLCKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JFDGPGHLCKL);
		}
		if (PILLIJMCNIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PILLIJMCNIG);
		}
	}
}
