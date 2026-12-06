using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MEMGOAMIMBH : FNJFJGIKAEC, IMessage<MEMGOAMIMBH>, IMessage, IEquatable<MEMGOAMIMBH>, IDeepCloneable<MEMGOAMIMBH>
{
	private static readonly MessageParser<MEMGOAMIMBH> MMNJJHHIGGP = new MessageParser<MEMGOAMIMBH>(() => new MEMGOAMIMBH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int HKLGPGBBGEP = 3;

	private uint MJPGMLOANAB;

	public const int KPLKCADFECM = 4;

	private uint JCPOKFOKIDE;

	public const int IJPEICFKOLG = 5;

	private uint BBMMAHKNKOK;

	public const int CLHDLCLEDFL = 6;

	private uint DHEHKOECAHL;

	public const int GEONDMGMIOK = 7;

	private JHCFGJPMEPJ LCAGEDJBDMO;

	public const int HMEABKCMPAA = 8;

	private JHCFGJPMEPJ GMLCIOKKEDM;

	[DebuggerNonUserCode]
	public static MessageParser<MEMGOAMIMBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponUpgradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CDKIMPJAELO
	{
		get
		{
			return MJPGMLOANAB;
		}
		set
		{
			MJPGMLOANAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMDJMLNBGJ
	{
		get
		{
			return JCPOKFOKIDE;
		}
		set
		{
			JCPOKFOKIDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GKOBIMBCBJH
	{
		get
		{
			return BBMMAHKNKOK;
		}
		set
		{
			BBMMAHKNKOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LPBOJCPHGDO
	{
		get
		{
			return DHEHKOECAHL;
		}
		set
		{
			DHEHKOECAHL = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NBGJBKAKGMN
	{
		get
		{
			return LCAGEDJBDMO;
		}
		set
		{
			LCAGEDJBDMO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ COJBKELKCPM
	{
		get
		{
			return GMLCIOKKEDM;
		}
		set
		{
			GMLCIOKKEDM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint MNGMKIDOFDP => CDKIMPJAELO;

	public uint CHABEIIEBML => LBMDJMLNBGJ;

	public uint JBLKGLKAKGH => GKOBIMBCBJH;

	public uint AKOMBMIHKFL => LPBOJCPHGDO;

	public JHCFGJPMEPJ CAGJEAGFFID => NBGJBKAKGMN;

	public JHCFGJPMEPJ ADHCFGNDGDI => COJBKELKCPM;

	[DebuggerNonUserCode]
	public MEMGOAMIMBH Clone()
	{
		return new MEMGOAMIMBH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LBMDJMLNBGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GKOBIMBCBJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LPBOJCPHGDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (LCAGEDJBDMO == null)
				{
					LCAGEDJBDMO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(LCAGEDJBDMO);
				break;
			case 66u:
				if (GMLCIOKKEDM == null)
				{
					GMLCIOKKEDM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GMLCIOKKEDM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEMGOAMIMBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.CDKIMPJAELO != 0)
		{
			CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
		}
		if (FAGMGGJEEDO.LBMDJMLNBGJ != 0)
		{
			LBMDJMLNBGJ = FAGMGGJEEDO.LBMDJMLNBGJ;
		}
		if (FAGMGGJEEDO.GKOBIMBCBJH != 0)
		{
			GKOBIMBCBJH = FAGMGGJEEDO.GKOBIMBCBJH;
		}
		if (FAGMGGJEEDO.LPBOJCPHGDO != 0)
		{
			LPBOJCPHGDO = FAGMGGJEEDO.LPBOJCPHGDO;
		}
		if (FAGMGGJEEDO.LCAGEDJBDMO != null)
		{
			if (LCAGEDJBDMO == null)
			{
				LCAGEDJBDMO = new JHCFGJPMEPJ();
			}
			NBGJBKAKGMN.MergeFrom(FAGMGGJEEDO.NBGJBKAKGMN);
		}
		if (FAGMGGJEEDO.GMLCIOKKEDM != null)
		{
			if (GMLCIOKKEDM == null)
			{
				GMLCIOKKEDM = new JHCFGJPMEPJ();
			}
			COJBKELKCPM.MergeFrom(FAGMGGJEEDO.COJBKELKCPM);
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CDKIMPJAELO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
		}
		if (LBMDJMLNBGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LBMDJMLNBGJ);
		}
		if (GKOBIMBCBJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GKOBIMBCBJH);
		}
		if (LPBOJCPHGDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LPBOJCPHGDO);
		}
		if (LCAGEDJBDMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(COJBKELKCPM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CDKIMPJAELO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
		}
		if (LBMDJMLNBGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMDJMLNBGJ);
		}
		if (GKOBIMBCBJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKOBIMBCBJH);
		}
		if (LPBOJCPHGDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPBOJCPHGDO);
		}
		if (LCAGEDJBDMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COJBKELKCPM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MEMGOAMIMBH(MEMGOAMIMBH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		JCPOKFOKIDE = FAGMGGJEEDO.JCPOKFOKIDE;
		BBMMAHKNKOK = FAGMGGJEEDO.BBMMAHKNKOK;
		DHEHKOECAHL = FAGMGGJEEDO.DHEHKOECAHL;
		NBGJBKAKGMN = ((FAGMGGJEEDO.LCAGEDJBDMO != null) ? FAGMGGJEEDO.NBGJBKAKGMN.Clone() : null);
		COJBKELKCPM = ((FAGMGGJEEDO.GMLCIOKKEDM != null) ? FAGMGGJEEDO.COJBKELKCPM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CDKIMPJAELO != 0)
		{
			num ^= CDKIMPJAELO.GetHashCode();
		}
		if (LBMDJMLNBGJ != 0)
		{
			num ^= LBMDJMLNBGJ.GetHashCode();
		}
		if (GKOBIMBCBJH != 0)
		{
			num ^= GKOBIMBCBJH.GetHashCode();
		}
		if (LPBOJCPHGDO != 0)
		{
			num ^= LPBOJCPHGDO.GetHashCode();
		}
		if (LCAGEDJBDMO != null)
		{
			num ^= NBGJBKAKGMN.GetHashCode();
		}
		if (GMLCIOKKEDM != null)
		{
			num ^= COJBKELKCPM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEMGOAMIMBH);
	}

	[DebuggerNonUserCode]
	public MEMGOAMIMBH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MEMGOAMIMBH FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
		{
			return false;
		}
		if (LBMDJMLNBGJ != FAGMGGJEEDO.LBMDJMLNBGJ)
		{
			return false;
		}
		if (GKOBIMBCBJH != FAGMGGJEEDO.GKOBIMBCBJH)
		{
			return false;
		}
		if (LPBOJCPHGDO != FAGMGGJEEDO.LPBOJCPHGDO)
		{
			return false;
		}
		if (!object.Equals(NBGJBKAKGMN, FAGMGGJEEDO.NBGJBKAKGMN))
		{
			return false;
		}
		if (!object.Equals(COJBKELKCPM, FAGMGGJEEDO.COJBKELKCPM))
		{
			return false;
		}
		return true;
	}
}
