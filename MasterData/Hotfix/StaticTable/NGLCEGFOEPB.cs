using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NGLCEGFOEPB : FNJFJGIKAEC, IMessage<NGLCEGFOEPB>, IMessage, IEquatable<NGLCEGFOEPB>, IDeepCloneable<NGLCEGFOEPB>
{
	private static readonly MessageParser<NGLCEGFOEPB> MMNJJHHIGGP = new MessageParser<NGLCEGFOEPB>(() => new NGLCEGFOEPB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMJKMJOFIAA = 2;

	private int JGEDAJEPGJC;

	public const int MKPAPACKILN = 3;

	private int NJJJMMKLFCK;

	public const int JLABBHBKNIB = 4;

	private int IHGBHOIMOJK;

	public const int PBOLJDOOFPB = 5;

	private int EJHMKAKALAI;

	public const int OKGKEMJDIJA = 6;

	private int ALOAEBPGNAF;

	public const int CFAJHADDCND = 7;

	private int PIMLHDBDJGL;

	public const int MGAMEICDGJL = 8;

	private int IFPEMKOCIBB;

	[DebuggerNonUserCode]
	public static MessageParser<NGLCEGFOEPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InteractionItemCreationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CPHAJOBJLKL
	{
		get
		{
			return JGEDAJEPGJC;
		}
		set
		{
			JGEDAJEPGJC = value;
		}
	}

	[DebuggerNonUserCode]
	public int MMBJPNLJEAN
	{
		get
		{
			return NJJJMMKLFCK;
		}
		set
		{
			NJJJMMKLFCK = value;
		}
	}

	[DebuggerNonUserCode]
	public int INGMPOBAMOI
	{
		get
		{
			return IHGBHOIMOJK;
		}
		set
		{
			IHGBHOIMOJK = value;
		}
	}

	[DebuggerNonUserCode]
	public int OCDKCLJJCMI
	{
		get
		{
			return EJHMKAKALAI;
		}
		set
		{
			EJHMKAKALAI = value;
		}
	}

	[DebuggerNonUserCode]
	public int MEGKGJBIGHE
	{
		get
		{
			return ALOAEBPGNAF;
		}
		set
		{
			ALOAEBPGNAF = value;
		}
	}

	[DebuggerNonUserCode]
	public int CIAEDPEJOJI
	{
		get
		{
			return PIMLHDBDJGL;
		}
		set
		{
			PIMLHDBDJGL = value;
		}
	}

	[DebuggerNonUserCode]
	public int CIBBNOEGKFJ
	{
		get
		{
			return IFPEMKOCIBB;
		}
		set
		{
			IFPEMKOCIBB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int LGAKHOFBHKD => CPHAJOBJLKL;

	public int IIHOOPNILOB => MMBJPNLJEAN;

	public int LDIEBNPOGPF => INGMPOBAMOI;

	public int LOHLBNEGCLE => OCDKCLJJCMI;

	public int LBLLJJIIABE => MEGKGJBIGHE;

	public int ELMNKPNFGMD => CIAEDPEJOJI;

	public int EPKFMGEOHMD => CIBBNOEGKFJ;

	[DebuggerNonUserCode]
	public bool Equals(NGLCEGFOEPB FAGMGGJEEDO)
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
		if (CPHAJOBJLKL != FAGMGGJEEDO.CPHAJOBJLKL)
		{
			return false;
		}
		if (MMBJPNLJEAN != FAGMGGJEEDO.MMBJPNLJEAN)
		{
			return false;
		}
		if (INGMPOBAMOI != FAGMGGJEEDO.INGMPOBAMOI)
		{
			return false;
		}
		if (OCDKCLJJCMI != FAGMGGJEEDO.OCDKCLJJCMI)
		{
			return false;
		}
		if (MEGKGJBIGHE != FAGMGGJEEDO.MEGKGJBIGHE)
		{
			return false;
		}
		if (CIAEDPEJOJI != FAGMGGJEEDO.CIAEDPEJOJI)
		{
			return false;
		}
		if (CIBBNOEGKFJ != FAGMGGJEEDO.CIBBNOEGKFJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGLCEGFOEPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CPHAJOBJLKL != 0)
			{
				CPHAJOBJLKL = FAGMGGJEEDO.CPHAJOBJLKL;
			}
			if (FAGMGGJEEDO.MMBJPNLJEAN != 0)
			{
				MMBJPNLJEAN = FAGMGGJEEDO.MMBJPNLJEAN;
			}
			if (FAGMGGJEEDO.INGMPOBAMOI != 0)
			{
				INGMPOBAMOI = FAGMGGJEEDO.INGMPOBAMOI;
			}
			if (FAGMGGJEEDO.OCDKCLJJCMI != 0)
			{
				OCDKCLJJCMI = FAGMGGJEEDO.OCDKCLJJCMI;
			}
			if (FAGMGGJEEDO.MEGKGJBIGHE != 0)
			{
				MEGKGJBIGHE = FAGMGGJEEDO.MEGKGJBIGHE;
			}
			if (FAGMGGJEEDO.CIAEDPEJOJI != 0)
			{
				CIAEDPEJOJI = FAGMGGJEEDO.CIAEDPEJOJI;
			}
			if (FAGMGGJEEDO.CIBBNOEGKFJ != 0)
			{
				CIBBNOEGKFJ = FAGMGGJEEDO.CIBBNOEGKFJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public NGLCEGFOEPB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CPHAJOBJLKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CPHAJOBJLKL);
		}
		if (MMBJPNLJEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMBJPNLJEAN);
		}
		if (INGMPOBAMOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(INGMPOBAMOI);
		}
		if (OCDKCLJJCMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(OCDKCLJJCMI);
		}
		if (MEGKGJBIGHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MEGKGJBIGHE);
		}
		if (CIAEDPEJOJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(CIAEDPEJOJI);
		}
		if (CIBBNOEGKFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(CIBBNOEGKFJ);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NGLCEGFOEPB Clone()
	{
		return new NGLCEGFOEPB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CPHAJOBJLKL != 0)
		{
			num ^= CPHAJOBJLKL.GetHashCode();
		}
		if (MMBJPNLJEAN != 0)
		{
			num ^= MMBJPNLJEAN.GetHashCode();
		}
		if (INGMPOBAMOI != 0)
		{
			num ^= INGMPOBAMOI.GetHashCode();
		}
		if (OCDKCLJJCMI != 0)
		{
			num ^= OCDKCLJJCMI.GetHashCode();
		}
		if (MEGKGJBIGHE != 0)
		{
			num ^= MEGKGJBIGHE.GetHashCode();
		}
		if (CIAEDPEJOJI != 0)
		{
			num ^= CIAEDPEJOJI.GetHashCode();
		}
		if (CIBBNOEGKFJ != 0)
		{
			num ^= CIBBNOEGKFJ.GetHashCode();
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
				CPHAJOBJLKL = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MMBJPNLJEAN = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				INGMPOBAMOI = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				OCDKCLJJCMI = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MEGKGJBIGHE = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				CIAEDPEJOJI = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				CIBBNOEGKFJ = NJLELAOLJLP.ReadInt32();
				break;
			}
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
		if (CPHAJOBJLKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CPHAJOBJLKL);
		}
		if (MMBJPNLJEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMBJPNLJEAN);
		}
		if (INGMPOBAMOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(INGMPOBAMOI);
		}
		if (OCDKCLJJCMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OCDKCLJJCMI);
		}
		if (MEGKGJBIGHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MEGKGJBIGHE);
		}
		if (CIAEDPEJOJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CIAEDPEJOJI);
		}
		if (CIBBNOEGKFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CIBBNOEGKFJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGLCEGFOEPB(NGLCEGFOEPB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JGEDAJEPGJC = FAGMGGJEEDO.JGEDAJEPGJC;
		NJJJMMKLFCK = FAGMGGJEEDO.NJJJMMKLFCK;
		IHGBHOIMOJK = FAGMGGJEEDO.IHGBHOIMOJK;
		EJHMKAKALAI = FAGMGGJEEDO.EJHMKAKALAI;
		ALOAEBPGNAF = FAGMGGJEEDO.ALOAEBPGNAF;
		PIMLHDBDJGL = FAGMGGJEEDO.PIMLHDBDJGL;
		IFPEMKOCIBB = FAGMGGJEEDO.IFPEMKOCIBB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGLCEGFOEPB);
	}
}
