using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KNINDHGECMC : FNJFJGIKAEC, IMessage<KNINDHGECMC>, IMessage, IEquatable<KNINDHGECMC>, IDeepCloneable<KNINDHGECMC>, OCKHJIPBLAO
{
	private static readonly MessageParser<KNINDHGECMC> MMNJJHHIGGP = new MessageParser<KNINDHGECMC>(() => new KNINDHGECMC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NKOBIFOILNP = 2;

	private uint HDKECFNNJGM;

	public const int NHAAAHODGHO = 3;

	private uint EGLJDLCDMFI;

	public const int GCKLHKBILIC = 4;

	private uint DBCNHFCMDPH;

	private static readonly Dictionary<(uint miscPartId, uint originAttachmentId), uint> PHDCLMDMELG = new Dictionary<(uint, uint), uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KNINDHGECMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothesPartReplaceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANAMCANFFE
	{
		get
		{
			return HDKECFNNJGM;
		}
		set
		{
			HDKECFNNJGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DFBJBJPGEIK
	{
		get
		{
			return EGLJDLCDMFI;
		}
		set
		{
			EGLJDLCDMFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HHEIGPFLNNF
	{
		get
		{
			return DBCNHFCMDPH;
		}
		set
		{
			DBCNHFCMDPH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MBBJHJCPOCC => BANAMCANFFE;

	public uint ICFKEMHDICO => DFBJBJPGEIK;

	public uint BPNINBMCBAH => HHEIGPFLNNF;

	public static void GCOIBHGFMOC()
	{
		PHDCLMDMELG.Clear();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BANAMCANFFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANAMCANFFE);
		}
		if (DFBJBJPGEIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFBJBJPGEIK);
		}
		if (HHEIGPFLNNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHEIGPFLNNF);
		}
		return num;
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
				BANAMCANFFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DFBJBJPGEIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HHEIGPFLNNF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KNINDHGECMC()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KNINDHGECMC Clone()
	{
		return new KNINDHGECMC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KNINDHGECMC FAGMGGJEEDO)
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
		if (BANAMCANFFE != FAGMGGJEEDO.BANAMCANFFE)
		{
			return false;
		}
		if (DFBJBJPGEIK != FAGMGGJEEDO.DFBJBJPGEIK)
		{
			return false;
		}
		if (HHEIGPFLNNF != FAGMGGJEEDO.HHEIGPFLNNF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BANAMCANFFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANAMCANFFE);
		}
		if (DFBJBJPGEIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DFBJBJPGEIK);
		}
		if (HHEIGPFLNNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HHEIGPFLNNF);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNINDHGECMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANAMCANFFE != 0)
			{
				BANAMCANFFE = FAGMGGJEEDO.BANAMCANFFE;
			}
			if (FAGMGGJEEDO.DFBJBJPGEIK != 0)
			{
				DFBJBJPGEIK = FAGMGGJEEDO.DFBJBJPGEIK;
			}
			if (FAGMGGJEEDO.HHEIGPFLNNF != 0)
			{
				HHEIGPFLNNF = FAGMGGJEEDO.HHEIGPFLNNF;
			}
		}
	}

	[DebuggerNonUserCode]
	public KNINDHGECMC(KNINDHGECMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HDKECFNNJGM = FAGMGGJEEDO.HDKECFNNJGM;
		EGLJDLCDMFI = FAGMGGJEEDO.EGLJDLCDMFI;
		DBCNHFCMDPH = FAGMGGJEEDO.DBCNHFCMDPH;
	}

	public static bool EFBDHIKHHOI(uint NDPOLALECCP, uint GHPICBHNHGG, out uint IOKNANODIPN)
	{
		if (PHDCLMDMELG.Count == 0)
		{
			LKPKEOCIFAI.DLNEFOIAEEK.ForcePreLoadAll();
		}
		return PHDCLMDMELG.TryGetValue((NDPOLALECCP, GHPICBHNHGG), out IOKNANODIPN);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNINDHGECMC);
	}

	public void Init()
	{
		PHDCLMDMELG.set_Item((BANAMCANFFE, DFBJBJPGEIK), HHEIGPFLNNF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BANAMCANFFE != 0)
		{
			num ^= BANAMCANFFE.GetHashCode();
		}
		if (DFBJBJPGEIK != 0)
		{
			num ^= DFBJBJPGEIK.GetHashCode();
		}
		if (HHEIGPFLNNF != 0)
		{
			num ^= HHEIGPFLNNF.GetHashCode();
		}
		return num;
	}
}
