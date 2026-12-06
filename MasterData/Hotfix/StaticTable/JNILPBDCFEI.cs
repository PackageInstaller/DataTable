using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JNILPBDCFEI : FNJFJGIKAEC, IMessage<JNILPBDCFEI>, IMessage, IEquatable<JNILPBDCFEI>, IDeepCloneable<JNILPBDCFEI>
{
	private static readonly MessageParser<JNILPBDCFEI> MMNJJHHIGGP = new MessageParser<JNILPBDCFEI>(() => new JNILPBDCFEI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JEKEJCIANDO = 2;

	private uint OAJNJNIDBED;

	public const int BFCPDJNCMEC = 3;

	private int PBFKIOHKDON;

	public const int PMMBJPKPHDG = 4;

	private int LCHPCPFMNJH;

	public const int JKGNOCBGKHF = 5;

	private uint MJBINCPKGMF;

	public const int GEONDMGMIOK = 6;

	private JHCFGJPMEPJ LCAGEDJBDMO;

	public const int HMEABKCMPAA = 7;

	private JHCFGJPMEPJ GMLCIOKKEDM;

	public const int POACCMAOLIF = 8;

	private JHCFGJPMEPJ AHMOKAJHBOF;

	public const int GNNLAPGFGED = 9;

	private JHCFGJPMEPJ FIFIFNAOIBO;

	public const int NAPAPOJCJIC = 10;

	private JHCFGJPMEPJ NLNAGICCILM;

	public const int POADFHOMELD = 11;

	private JHCFGJPMEPJ MDCKMHDDMPI;

	[DebuggerNonUserCode]
	public static MessageParser<JNILPBDCFEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsRepairReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FAGFEHFBEBN
	{
		get
		{
			return OAJNJNIDBED;
		}
		set
		{
			OAJNJNIDBED = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJGDEFDBBPK
	{
		get
		{
			return PBFKIOHKDON;
		}
		set
		{
			PBFKIOHKDON = value;
		}
	}

	[DebuggerNonUserCode]
	public int JOKHMGKEFND
	{
		get
		{
			return LCHPCPFMNJH;
		}
		set
		{
			LCHPCPFMNJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCAPICNPBAJ
	{
		get
		{
			return MJBINCPKGMF;
		}
		set
		{
			MJBINCPKGMF = value;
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

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ IFAKIAKMOCG
	{
		get
		{
			return AHMOKAJHBOF;
		}
		set
		{
			AHMOKAJHBOF = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JJOAFLLOEGC
	{
		get
		{
			return FIFIFNAOIBO;
		}
		set
		{
			FIFIFNAOIBO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JMDHKDODJOH
	{
		get
		{
			return NLNAGICCILM;
		}
		set
		{
			NLNAGICCILM = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ EKGPBJLPFDI
	{
		get
		{
			return MDCKMHDDMPI;
		}
		set
		{
			MDCKMHDDMPI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IDNBJBJPMJC => FAGFEHFBEBN;

	public int PEKBIEBNJLH => OJGDEFDBBPK;

	public int CNNJNEDDGKJ => JOKHMGKEFND;

	public uint JJBNAEKJMDB => DCAPICNPBAJ;

	public JHCFGJPMEPJ CAGJEAGFFID => NBGJBKAKGMN;

	public JHCFGJPMEPJ ADHCFGNDGDI => COJBKELKCPM;

	public JHCFGJPMEPJ BHIAFPKLMKE => IFAKIAKMOCG;

	public JHCFGJPMEPJ IOBLAPLPDKP => JJOAFLLOEGC;

	public JHCFGJPMEPJ NMADBBECHOK => JMDHKDODJOH;

	public JHCFGJPMEPJ IIEOJOECNJN => EKGPBJLPFDI;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JNILPBDCFEI Clone()
	{
		return new JNILPBDCFEI(this);
	}

	[DebuggerNonUserCode]
	public JNILPBDCFEI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JNILPBDCFEI(JNILPBDCFEI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OAJNJNIDBED = FAGMGGJEEDO.OAJNJNIDBED;
		PBFKIOHKDON = FAGMGGJEEDO.PBFKIOHKDON;
		LCHPCPFMNJH = FAGMGGJEEDO.LCHPCPFMNJH;
		MJBINCPKGMF = FAGMGGJEEDO.MJBINCPKGMF;
		NBGJBKAKGMN = ((FAGMGGJEEDO.LCAGEDJBDMO != null) ? FAGMGGJEEDO.NBGJBKAKGMN.Clone() : null);
		COJBKELKCPM = ((FAGMGGJEEDO.GMLCIOKKEDM != null) ? FAGMGGJEEDO.COJBKELKCPM.Clone() : null);
		IFAKIAKMOCG = ((FAGMGGJEEDO.AHMOKAJHBOF != null) ? FAGMGGJEEDO.IFAKIAKMOCG.Clone() : null);
		JJOAFLLOEGC = ((FAGMGGJEEDO.FIFIFNAOIBO != null) ? FAGMGGJEEDO.JJOAFLLOEGC.Clone() : null);
		JMDHKDODJOH = ((FAGMGGJEEDO.NLNAGICCILM != null) ? FAGMGGJEEDO.JMDHKDODJOH.Clone() : null);
		EKGPBJLPFDI = ((FAGMGGJEEDO.MDCKMHDDMPI != null) ? FAGMGGJEEDO.EKGPBJLPFDI.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(JNILPBDCFEI FAGMGGJEEDO)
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
		if (FAGFEHFBEBN != FAGMGGJEEDO.FAGFEHFBEBN)
		{
			return false;
		}
		if (OJGDEFDBBPK != FAGMGGJEEDO.OJGDEFDBBPK)
		{
			return false;
		}
		if (JOKHMGKEFND != FAGMGGJEEDO.JOKHMGKEFND)
		{
			return false;
		}
		if (DCAPICNPBAJ != FAGMGGJEEDO.DCAPICNPBAJ)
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
		if (!object.Equals(IFAKIAKMOCG, FAGMGGJEEDO.IFAKIAKMOCG))
		{
			return false;
		}
		if (!object.Equals(JJOAFLLOEGC, FAGMGGJEEDO.JJOAFLLOEGC))
		{
			return false;
		}
		if (!object.Equals(JMDHKDODJOH, FAGMGGJEEDO.JMDHKDODJOH))
		{
			return false;
		}
		if (!object.Equals(EKGPBJLPFDI, FAGMGGJEEDO.EKGPBJLPFDI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNILPBDCFEI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FAGFEHFBEBN != 0)
		{
			num ^= FAGFEHFBEBN.GetHashCode();
		}
		if (OJGDEFDBBPK != 0)
		{
			num ^= OJGDEFDBBPK.GetHashCode();
		}
		if (JOKHMGKEFND != 0)
		{
			num ^= JOKHMGKEFND.GetHashCode();
		}
		if (DCAPICNPBAJ != 0)
		{
			num ^= DCAPICNPBAJ.GetHashCode();
		}
		if (LCAGEDJBDMO != null)
		{
			num ^= NBGJBKAKGMN.GetHashCode();
		}
		if (GMLCIOKKEDM != null)
		{
			num ^= COJBKELKCPM.GetHashCode();
		}
		if (AHMOKAJHBOF != null)
		{
			num ^= IFAKIAKMOCG.GetHashCode();
		}
		if (FIFIFNAOIBO != null)
		{
			num ^= JJOAFLLOEGC.GetHashCode();
		}
		if (NLNAGICCILM != null)
		{
			num ^= JMDHKDODJOH.GetHashCode();
		}
		if (MDCKMHDDMPI != null)
		{
			num ^= EKGPBJLPFDI.GetHashCode();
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
				FAGFEHFBEBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OJGDEFDBBPK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JOKHMGKEFND = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				DCAPICNPBAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (LCAGEDJBDMO == null)
				{
					LCAGEDJBDMO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(LCAGEDJBDMO);
				break;
			case 58u:
				if (GMLCIOKKEDM == null)
				{
					GMLCIOKKEDM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GMLCIOKKEDM);
				break;
			case 66u:
				if (AHMOKAJHBOF == null)
				{
					AHMOKAJHBOF = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(AHMOKAJHBOF);
				break;
			case 74u:
				if (FIFIFNAOIBO == null)
				{
					FIFIFNAOIBO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FIFIFNAOIBO);
				break;
			case 82u:
				if (NLNAGICCILM == null)
				{
					NLNAGICCILM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NLNAGICCILM);
				break;
			case 90u:
				if (MDCKMHDDMPI == null)
				{
					MDCKMHDDMPI = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(MDCKMHDDMPI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNILPBDCFEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FAGFEHFBEBN != 0)
		{
			FAGFEHFBEBN = FAGMGGJEEDO.FAGFEHFBEBN;
		}
		if (FAGMGGJEEDO.OJGDEFDBBPK != 0)
		{
			OJGDEFDBBPK = FAGMGGJEEDO.OJGDEFDBBPK;
		}
		if (FAGMGGJEEDO.JOKHMGKEFND != 0)
		{
			JOKHMGKEFND = FAGMGGJEEDO.JOKHMGKEFND;
		}
		if (FAGMGGJEEDO.DCAPICNPBAJ != 0)
		{
			DCAPICNPBAJ = FAGMGGJEEDO.DCAPICNPBAJ;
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
		if (FAGMGGJEEDO.AHMOKAJHBOF != null)
		{
			if (AHMOKAJHBOF == null)
			{
				AHMOKAJHBOF = new JHCFGJPMEPJ();
			}
			IFAKIAKMOCG.MergeFrom(FAGMGGJEEDO.IFAKIAKMOCG);
		}
		if (FAGMGGJEEDO.FIFIFNAOIBO != null)
		{
			if (FIFIFNAOIBO == null)
			{
				FIFIFNAOIBO = new JHCFGJPMEPJ();
			}
			JJOAFLLOEGC.MergeFrom(FAGMGGJEEDO.JJOAFLLOEGC);
		}
		if (FAGMGGJEEDO.NLNAGICCILM != null)
		{
			if (NLNAGICCILM == null)
			{
				NLNAGICCILM = new JHCFGJPMEPJ();
			}
			JMDHKDODJOH.MergeFrom(FAGMGGJEEDO.JMDHKDODJOH);
		}
		if (FAGMGGJEEDO.MDCKMHDDMPI != null)
		{
			if (MDCKMHDDMPI == null)
			{
				MDCKMHDDMPI = new JHCFGJPMEPJ();
			}
			EKGPBJLPFDI.MergeFrom(FAGMGGJEEDO.EKGPBJLPFDI);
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
		if (FAGFEHFBEBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FAGFEHFBEBN);
		}
		if (OJGDEFDBBPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OJGDEFDBBPK);
		}
		if (JOKHMGKEFND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JOKHMGKEFND);
		}
		if (DCAPICNPBAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DCAPICNPBAJ);
		}
		if (LCAGEDJBDMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(COJBKELKCPM);
		}
		if (AHMOKAJHBOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(IFAKIAKMOCG);
		}
		if (FIFIFNAOIBO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JJOAFLLOEGC);
		}
		if (NLNAGICCILM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(JMDHKDODJOH);
		}
		if (MDCKMHDDMPI != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(EKGPBJLPFDI);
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
		if (FAGFEHFBEBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAGFEHFBEBN);
		}
		if (OJGDEFDBBPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OJGDEFDBBPK);
		}
		if (JOKHMGKEFND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JOKHMGKEFND);
		}
		if (DCAPICNPBAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCAPICNPBAJ);
		}
		if (LCAGEDJBDMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBGJBKAKGMN);
		}
		if (GMLCIOKKEDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COJBKELKCPM);
		}
		if (AHMOKAJHBOF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFAKIAKMOCG);
		}
		if (FIFIFNAOIBO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJOAFLLOEGC);
		}
		if (NLNAGICCILM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JMDHKDODJOH);
		}
		if (MDCKMHDDMPI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EKGPBJLPFDI);
		}
		return num;
	}
}
