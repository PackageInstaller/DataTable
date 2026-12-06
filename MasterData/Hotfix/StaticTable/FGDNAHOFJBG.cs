using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FGDNAHOFJBG : FNJFJGIKAEC, IMessage<FGDNAHOFJBG>, IMessage, IEquatable<FGDNAHOFJBG>, IDeepCloneable<FGDNAHOFJBG>
{
	private static readonly MessageParser<FGDNAHOFJBG> MMNJJHHIGGP = new MessageParser<FGDNAHOFJBG>(() => new FGDNAHOFJBG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ANMHDHEOICH = 2;

	private uint LACDDELCCFI;

	public const int BKCDBOFMIDJ = 3;

	private uint IEFPILIKGCE;

	public const int BKBEALIODLP = 4;

	private JPKBLHJDOAI FHMCEKOMIKJ;

	public const int IDCHNCFACIO = 5;

	private uint PBHBHOMAMPN;

	public const int CEAKIKACNGG = 6;

	private uint MGJMHEAACIG;

	public const int MHNDDMKGIJF = 7;

	private uint JEJDDENOHDF;

	public const int PKHDMJALKBO = 8;

	private uint PCGOGMJCKGJ;

	[DebuggerNonUserCode]
	public static MessageParser<FGDNAHOFJBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonLayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPGDGALNHOB
	{
		get
		{
			return IEFPILIKGCE;
		}
		set
		{
			IEFPILIKGCE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DODMFKKEDMF
	{
		get
		{
			return FHMCEKOMIKJ;
		}
		set
		{
			FHMCEKOMIKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJIHPPGMJMA
	{
		get
		{
			return PBHBHOMAMPN;
		}
		set
		{
			PBHBHOMAMPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMABOALALCG
	{
		get
		{
			return MGJMHEAACIG;
		}
		set
		{
			MGJMHEAACIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJHDELMNHIE
	{
		get
		{
			return JEJDDENOHDF;
		}
		set
		{
			JEJDDENOHDF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKMAGPIGBGP
	{
		get
		{
			return PCGOGMJCKGJ;
		}
		set
		{
			PCGOGMJCKGJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EHONGMEIAIK => PHFCPKNENHD;

	public uint MOOIAKONNFG => MPGDGALNHOB;

	public JPKBLHJDOAI LCGKDHGENDJ => DODMFKKEDMF;

	public uint DHEBALHNDKJ => FJIHPPGMJMA;

	public uint COEPDBMOGMP => KMABOALALCG;

	public uint PCBGHFHJAAE => FJHDELMNHIE;

	public uint ODCKJPJKOFN => JKMAGPIGBGP;

	[DebuggerNonUserCode]
	public void MergeFrom(FGDNAHOFJBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PHFCPKNENHD != 0)
		{
			PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
		}
		if (FAGMGGJEEDO.MPGDGALNHOB != 0)
		{
			MPGDGALNHOB = FAGMGGJEEDO.MPGDGALNHOB;
		}
		if (FAGMGGJEEDO.FHMCEKOMIKJ != null)
		{
			if (FHMCEKOMIKJ == null)
			{
				FHMCEKOMIKJ = new JPKBLHJDOAI();
			}
			DODMFKKEDMF.MergeFrom(FAGMGGJEEDO.DODMFKKEDMF);
		}
		if (FAGMGGJEEDO.FJIHPPGMJMA != 0)
		{
			FJIHPPGMJMA = FAGMGGJEEDO.FJIHPPGMJMA;
		}
		if (FAGMGGJEEDO.KMABOALALCG != 0)
		{
			KMABOALALCG = FAGMGGJEEDO.KMABOALALCG;
		}
		if (FAGMGGJEEDO.FJHDELMNHIE != 0)
		{
			FJHDELMNHIE = FAGMGGJEEDO.FJHDELMNHIE;
		}
		if (FAGMGGJEEDO.JKMAGPIGBGP != 0)
		{
			JKMAGPIGBGP = FAGMGGJEEDO.JKMAGPIGBGP;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGDNAHOFJBG);
	}

	[DebuggerNonUserCode]
	public FGDNAHOFJBG Clone()
	{
		return new FGDNAHOFJBG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (MPGDGALNHOB != 0)
		{
			num ^= MPGDGALNHOB.GetHashCode();
		}
		if (FHMCEKOMIKJ != null)
		{
			num ^= DODMFKKEDMF.GetHashCode();
		}
		if (FJIHPPGMJMA != 0)
		{
			num ^= FJIHPPGMJMA.GetHashCode();
		}
		if (KMABOALALCG != 0)
		{
			num ^= KMABOALALCG.GetHashCode();
		}
		if (FJHDELMNHIE != 0)
		{
			num ^= FJHDELMNHIE.GetHashCode();
		}
		if (JKMAGPIGBGP != 0)
		{
			num ^= JKMAGPIGBGP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (MPGDGALNHOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MPGDGALNHOB);
		}
		if (FHMCEKOMIKJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DODMFKKEDMF);
		}
		if (FJIHPPGMJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FJIHPPGMJMA);
		}
		if (KMABOALALCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KMABOALALCG);
		}
		if (FJHDELMNHIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FJHDELMNHIE);
		}
		if (JKMAGPIGBGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JKMAGPIGBGP);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MPGDGALNHOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (FHMCEKOMIKJ == null)
				{
					FHMCEKOMIKJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FHMCEKOMIKJ);
				break;
			case 40u:
				FJIHPPGMJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KMABOALALCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FJHDELMNHIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JKMAGPIGBGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FGDNAHOFJBG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FGDNAHOFJBG FAGMGGJEEDO)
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
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (MPGDGALNHOB != FAGMGGJEEDO.MPGDGALNHOB)
		{
			return false;
		}
		if (!object.Equals(DODMFKKEDMF, FAGMGGJEEDO.DODMFKKEDMF))
		{
			return false;
		}
		if (FJIHPPGMJMA != FAGMGGJEEDO.FJIHPPGMJMA)
		{
			return false;
		}
		if (KMABOALALCG != FAGMGGJEEDO.KMABOALALCG)
		{
			return false;
		}
		if (FJHDELMNHIE != FAGMGGJEEDO.FJHDELMNHIE)
		{
			return false;
		}
		if (JKMAGPIGBGP != FAGMGGJEEDO.JKMAGPIGBGP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (MPGDGALNHOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPGDGALNHOB);
		}
		if (FHMCEKOMIKJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DODMFKKEDMF);
		}
		if (FJIHPPGMJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJIHPPGMJMA);
		}
		if (KMABOALALCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMABOALALCG);
		}
		if (FJHDELMNHIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJHDELMNHIE);
		}
		if (JKMAGPIGBGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKMAGPIGBGP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FGDNAHOFJBG(FGDNAHOFJBG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		IEFPILIKGCE = FAGMGGJEEDO.IEFPILIKGCE;
		DODMFKKEDMF = ((FAGMGGJEEDO.FHMCEKOMIKJ != null) ? FAGMGGJEEDO.DODMFKKEDMF.Clone() : null);
		PBHBHOMAMPN = FAGMGGJEEDO.PBHBHOMAMPN;
		MGJMHEAACIG = FAGMGGJEEDO.MGJMHEAACIG;
		JEJDDENOHDF = FAGMGGJEEDO.JEJDDENOHDF;
		PCGOGMJCKGJ = FAGMGGJEEDO.PCGOGMJCKGJ;
	}
}
