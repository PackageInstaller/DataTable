using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNPODNALAPB : FNJFJGIKAEC, IMessage<CNPODNALAPB>, IMessage, IEquatable<CNPODNALAPB>, IDeepCloneable<CNPODNALAPB>
{
	private static readonly MessageParser<CNPODNALAPB> MMNJJHHIGGP = new MessageParser<CNPODNALAPB>(() => new CNPODNALAPB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NGPAJKKGMKN = 2;

	private uint PAAAFDCHCJJ;

	public const int JGCBFOLJJMN = 3;

	private uint KLMOEKOLMFP;

	public const int FOAICFMDFHP = 4;

	private uint PEGEBEGIDDD;

	public const int ODJPJOIBBBB = 5;

	private uint PCIAHIGBHBG;

	public const int MEGDOGNCMNO = 6;

	private uint BFACMMGJIKG;

	public const int BGMPMJDJMNB = 7;

	private JHCFGJPMEPJ HHPPFCFJHJG;

	public const int PACPDJECJAL = 8;

	private uint EDIDEDGJCGF;

	public const int ICCIKMAICAD = 9;

	private uint FDPHGCHPHMP;

	public const int OAJGDMOPLOJ = 10;

	private uint JFABEGLFKME;

	public const int IBHCEOENHEB = 11;

	private uint EJEOMIJPLIJ;

	public const int FCGADLGIAPG = 12;

	private uint ACHCMAEGFCJ;

	public const int GGOECJMOCLC = 13;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KGFHGNANPNL = 14;

	private uint IMAAFHDIEEF;

	[DebuggerNonUserCode]
	public static MessageParser<CNPODNALAPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FKFPPADFNOP
	{
		get
		{
			return PAAAFDCHCJJ;
		}
		set
		{
			PAAAFDCHCJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKEKHEKLGHP
	{
		get
		{
			return KLMOEKOLMFP;
		}
		set
		{
			KLMOEKOLMFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEOABABFLCJ
	{
		get
		{
			return PEGEBEGIDDD;
		}
		set
		{
			PEGEBEGIDDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LKENPCMGGMN
	{
		get
		{
			return PCIAHIGBHBG;
		}
		set
		{
			PCIAHIGBHBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMHOBJNADHM
	{
		get
		{
			return BFACMMGJIKG;
		}
		set
		{
			BFACMMGJIKG = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ KIGJNNGIFCL
	{
		get
		{
			return HHPPFCFJHJG;
		}
		set
		{
			HHPPFCFJHJG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBPJKPPNHCF
	{
		get
		{
			return EDIDEDGJCGF;
		}
		set
		{
			EDIDEDGJCGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDMGAFIHKND
	{
		get
		{
			return FDPHGCHPHMP;
		}
		set
		{
			FDPHGCHPHMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EHDPAHJNOBD
	{
		get
		{
			return JFABEGLFKME;
		}
		set
		{
			JFABEGLFKME = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKGLMCBIPHB
	{
		get
		{
			return EJEOMIJPLIJ;
		}
		set
		{
			EJEOMIJPLIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHAMAEPBMCP
	{
		get
		{
			return ACHCMAEGFCJ;
		}
		set
		{
			ACHCMAEGFCJ = value;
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
	public uint OGJPKCBBFFJ
	{
		get
		{
			return IMAAFHDIEEF;
		}
		set
		{
			IMAAFHDIEEF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KGGMGNODPBD => FKFPPADFNOP;

	public uint NELEEIDNLDC => MKEKHEKLGHP;

	public uint OGDEKAACNHO => GEOABABFLCJ;

	public uint CALAGKJPPDG => LKENPCMGGMN;

	public uint OGKAKOFLCON => MMHOBJNADHM;

	public JHCFGJPMEPJ OGIKDHDNIKE => KIGJNNGIFCL;

	public uint PBCLAAODMFO => LBPJKPPNHCF;

	public uint GMBGEJMOFAI => EDMGAFIHKND;

	public uint CFLBPPECCBM => EHDPAHJNOBD;

	public uint FFAMIMLFHNO => BKGLMCBIPHB;

	public uint CGHDFCFHPHO => DHAMAEPBMCP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint FEBGLPBELHK => OGJPKCBBFFJ;

	[DebuggerNonUserCode]
	public CNPODNALAPB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CNPODNALAPB FAGMGGJEEDO)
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
		if (FKFPPADFNOP != FAGMGGJEEDO.FKFPPADFNOP)
		{
			return false;
		}
		if (MKEKHEKLGHP != FAGMGGJEEDO.MKEKHEKLGHP)
		{
			return false;
		}
		if (GEOABABFLCJ != FAGMGGJEEDO.GEOABABFLCJ)
		{
			return false;
		}
		if (LKENPCMGGMN != FAGMGGJEEDO.LKENPCMGGMN)
		{
			return false;
		}
		if (MMHOBJNADHM != FAGMGGJEEDO.MMHOBJNADHM)
		{
			return false;
		}
		if (!object.Equals(KIGJNNGIFCL, FAGMGGJEEDO.KIGJNNGIFCL))
		{
			return false;
		}
		if (LBPJKPPNHCF != FAGMGGJEEDO.LBPJKPPNHCF)
		{
			return false;
		}
		if (EDMGAFIHKND != FAGMGGJEEDO.EDMGAFIHKND)
		{
			return false;
		}
		if (EHDPAHJNOBD != FAGMGGJEEDO.EHDPAHJNOBD)
		{
			return false;
		}
		if (BKGLMCBIPHB != FAGMGGJEEDO.BKGLMCBIPHB)
		{
			return false;
		}
		if (DHAMAEPBMCP != FAGMGGJEEDO.DHAMAEPBMCP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (OGJPKCBBFFJ != FAGMGGJEEDO.OGJPKCBBFFJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CNPODNALAPB(CNPODNALAPB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PAAAFDCHCJJ = FAGMGGJEEDO.PAAAFDCHCJJ;
		KLMOEKOLMFP = FAGMGGJEEDO.KLMOEKOLMFP;
		PEGEBEGIDDD = FAGMGGJEEDO.PEGEBEGIDDD;
		PCIAHIGBHBG = FAGMGGJEEDO.PCIAHIGBHBG;
		BFACMMGJIKG = FAGMGGJEEDO.BFACMMGJIKG;
		KIGJNNGIFCL = ((FAGMGGJEEDO.HHPPFCFJHJG != null) ? FAGMGGJEEDO.KIGJNNGIFCL.Clone() : null);
		EDIDEDGJCGF = FAGMGGJEEDO.EDIDEDGJCGF;
		FDPHGCHPHMP = FAGMGGJEEDO.FDPHGCHPHMP;
		JFABEGLFKME = FAGMGGJEEDO.JFABEGLFKME;
		EJEOMIJPLIJ = FAGMGGJEEDO.EJEOMIJPLIJ;
		ACHCMAEGFCJ = FAGMGGJEEDO.ACHCMAEGFCJ;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IMAAFHDIEEF = FAGMGGJEEDO.IMAAFHDIEEF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FKFPPADFNOP != 0)
		{
			num ^= FKFPPADFNOP.GetHashCode();
		}
		if (MKEKHEKLGHP != 0)
		{
			num ^= MKEKHEKLGHP.GetHashCode();
		}
		if (GEOABABFLCJ != 0)
		{
			num ^= GEOABABFLCJ.GetHashCode();
		}
		if (LKENPCMGGMN != 0)
		{
			num ^= LKENPCMGGMN.GetHashCode();
		}
		if (MMHOBJNADHM != 0)
		{
			num ^= MMHOBJNADHM.GetHashCode();
		}
		if (HHPPFCFJHJG != null)
		{
			num ^= KIGJNNGIFCL.GetHashCode();
		}
		if (LBPJKPPNHCF != 0)
		{
			num ^= LBPJKPPNHCF.GetHashCode();
		}
		if (EDMGAFIHKND != 0)
		{
			num ^= EDMGAFIHKND.GetHashCode();
		}
		if (EHDPAHJNOBD != 0)
		{
			num ^= EHDPAHJNOBD.GetHashCode();
		}
		if (BKGLMCBIPHB != 0)
		{
			num ^= BKGLMCBIPHB.GetHashCode();
		}
		if (DHAMAEPBMCP != 0)
		{
			num ^= DHAMAEPBMCP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OGJPKCBBFFJ != 0)
		{
			num ^= OGJPKCBBFFJ.GetHashCode();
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
				FKFPPADFNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MKEKHEKLGHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GEOABABFLCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LKENPCMGGMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MMHOBJNADHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (HHPPFCFJHJG == null)
				{
					HHPPFCFJHJG = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HHPPFCFJHJG);
				break;
			case 64u:
				LBPJKPPNHCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EDMGAFIHKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EHDPAHJNOBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BKGLMCBIPHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DHAMAEPBMCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 112u:
				OGJPKCBBFFJ = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (FKFPPADFNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKFPPADFNOP);
		}
		if (MKEKHEKLGHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MKEKHEKLGHP);
		}
		if (GEOABABFLCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GEOABABFLCJ);
		}
		if (LKENPCMGGMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LKENPCMGGMN);
		}
		if (MMHOBJNADHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MMHOBJNADHM);
		}
		if (HHPPFCFJHJG != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(KIGJNNGIFCL);
		}
		if (LBPJKPPNHCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LBPJKPPNHCF);
		}
		if (EDMGAFIHKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EDMGAFIHKND);
		}
		if (EHDPAHJNOBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EHDPAHJNOBD);
		}
		if (BKGLMCBIPHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BKGLMCBIPHB);
		}
		if (DHAMAEPBMCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DHAMAEPBMCP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OGJPKCBBFFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(OGJPKCBBFFJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNPODNALAPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FKFPPADFNOP != 0)
		{
			FKFPPADFNOP = FAGMGGJEEDO.FKFPPADFNOP;
		}
		if (FAGMGGJEEDO.MKEKHEKLGHP != 0)
		{
			MKEKHEKLGHP = FAGMGGJEEDO.MKEKHEKLGHP;
		}
		if (FAGMGGJEEDO.GEOABABFLCJ != 0)
		{
			GEOABABFLCJ = FAGMGGJEEDO.GEOABABFLCJ;
		}
		if (FAGMGGJEEDO.LKENPCMGGMN != 0)
		{
			LKENPCMGGMN = FAGMGGJEEDO.LKENPCMGGMN;
		}
		if (FAGMGGJEEDO.MMHOBJNADHM != 0)
		{
			MMHOBJNADHM = FAGMGGJEEDO.MMHOBJNADHM;
		}
		if (FAGMGGJEEDO.HHPPFCFJHJG != null)
		{
			if (HHPPFCFJHJG == null)
			{
				HHPPFCFJHJG = new JHCFGJPMEPJ();
			}
			KIGJNNGIFCL.MergeFrom(FAGMGGJEEDO.KIGJNNGIFCL);
		}
		if (FAGMGGJEEDO.LBPJKPPNHCF != 0)
		{
			LBPJKPPNHCF = FAGMGGJEEDO.LBPJKPPNHCF;
		}
		if (FAGMGGJEEDO.EDMGAFIHKND != 0)
		{
			EDMGAFIHKND = FAGMGGJEEDO.EDMGAFIHKND;
		}
		if (FAGMGGJEEDO.EHDPAHJNOBD != 0)
		{
			EHDPAHJNOBD = FAGMGGJEEDO.EHDPAHJNOBD;
		}
		if (FAGMGGJEEDO.BKGLMCBIPHB != 0)
		{
			BKGLMCBIPHB = FAGMGGJEEDO.BKGLMCBIPHB;
		}
		if (FAGMGGJEEDO.DHAMAEPBMCP != 0)
		{
			DHAMAEPBMCP = FAGMGGJEEDO.DHAMAEPBMCP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OGJPKCBBFFJ != 0)
		{
			OGJPKCBBFFJ = FAGMGGJEEDO.OGJPKCBBFFJ;
		}
	}

	[DebuggerNonUserCode]
	public CNPODNALAPB Clone()
	{
		return new CNPODNALAPB(this);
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
		if (FKFPPADFNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKFPPADFNOP);
		}
		if (MKEKHEKLGHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKEKHEKLGHP);
		}
		if (GEOABABFLCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEOABABFLCJ);
		}
		if (LKENPCMGGMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKENPCMGGMN);
		}
		if (MMHOBJNADHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMHOBJNADHM);
		}
		if (HHPPFCFJHJG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KIGJNNGIFCL);
		}
		if (LBPJKPPNHCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBPJKPPNHCF);
		}
		if (EDMGAFIHKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMGAFIHKND);
		}
		if (EHDPAHJNOBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EHDPAHJNOBD);
		}
		if (BKGLMCBIPHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKGLMCBIPHB);
		}
		if (DHAMAEPBMCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAMAEPBMCP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OGJPKCBBFFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGJPKCBBFFJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNPODNALAPB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
