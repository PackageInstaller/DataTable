using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HLOLDIMHKNO : FNJFJGIKAEC, IMessage<HLOLDIMHKNO>, IMessage, IEquatable<HLOLDIMHKNO>, IDeepCloneable<HLOLDIMHKNO>
{
	private static readonly MessageParser<HLOLDIMHKNO> MMNJJHHIGGP = new MessageParser<HLOLDIMHKNO>(() => new HLOLDIMHKNO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int KKJHBHBHHGC = 3;

	private uint EJANLFAKBLK;

	public const int IPAMNNKGIHJ = 4;

	private string AMKJFACAGPA = "";

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 6;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int BBDJJICJJPA = 7;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 8;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 9;

	private int LJECEHADFGE;

	public const int BHFJEENIMAH = 10;

	private int BHDNJECHABP;

	public const int PFPBEEMBPMA = 11;

	private int KJMAHCLANJM;

	public const int CKOMCLJOJFI = 12;

	private int KGDMOLJLJHB;

	public const int ENEPLLHODIB = 13;

	private uint NBNBKLJFLCJ;

	public const int HEJDNPFJAJD = 14;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	public const int MDCFIHIILLO = 15;

	private uint LJKNFLPAMMN;

	[DebuggerNonUserCode]
	public static MessageParser<HLOLDIMHKNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public string GNJJIDLEOAK
	{
		get
		{
			return AMKJFACAGPA;
		}
		set
		{
			AMKJFACAGPA = ProtoPreconditions.CheckNotNull(value, "value");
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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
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
	public int OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public int AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public int HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[DebuggerNonUserCode]
	public int IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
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
	public uint CGLOBFDDGLJ
	{
		get
		{
			return LJKNFLPAMMN;
		}
		set
		{
			LJKNFLPAMMN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint LCHEENAAGGA => OBMPCABEPHF;

	public string BDIIAODMIIM => GNJJIDLEOAK;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public int KCPPDJDPNHJ => OKDAGLLAMKB;

	public int NMILCOEHABC => AEPHFEFIGGM;

	public int GGJKEBCKKLP => HEGBFAIENNA;

	public int DOFMPDKOKCL => IJIGKJONFIF;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	public uint HDJGHIGNODI => CGLOBFDDGLJ;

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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (GNJJIDLEOAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GNJJIDLEOAK);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		if (CGLOBFDDGLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGLOBFDDGLJ);
		}
		return num;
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
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GNJJIDLEOAK = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 56u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				HEGBFAIENNA = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				IJIGKJONFIF = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			case 120u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HLOLDIMHKNO(HLOLDIMHKNO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		AMKJFACAGPA = FAGMGGJEEDO.AMKJFACAGPA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLOLDIMHKNO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OBMPCABEPHF != 0)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
		}
		if (FAGMGGJEEDO.GNJJIDLEOAK.Length != 0)
		{
			GNJJIDLEOAK = FAGMGGJEEDO.GNJJIDLEOAK;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
		{
			OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
		}
		if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
		{
			AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
		}
		if (FAGMGGJEEDO.HEGBFAIENNA != 0)
		{
			HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
		}
		if (FAGMGGJEEDO.IJIGKJONFIF != 0)
		{
			IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
		if (FAGMGGJEEDO.CGLOBFDDGLJ != 0)
		{
			CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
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
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (GNJJIDLEOAK.Length != 0)
		{
			num ^= GNJJIDLEOAK.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		if (CGLOBFDDGLJ != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HLOLDIMHKNO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLOLDIMHKNO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HLOLDIMHKNO FAGMGGJEEDO)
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
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (GNJJIDLEOAK != FAGMGGJEEDO.GNJJIDLEOAK)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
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
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HLOLDIMHKNO Clone()
	{
		return new HLOLDIMHKNO(this);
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
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (GNJJIDLEOAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GNJJIDLEOAK);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(IJIGKJONFIF);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
		if (CGLOBFDDGLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CGLOBFDDGLJ);
		}
	}
}
