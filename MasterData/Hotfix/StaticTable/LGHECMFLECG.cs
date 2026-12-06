using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LGHECMFLECG : FNJFJGIKAEC, IMessage<LGHECMFLECG>, IMessage, IEquatable<LGHECMFLECG>, IDeepCloneable<LGHECMFLECG>
{
	private static readonly MessageParser<LGHECMFLECG> MMNJJHHIGGP = new MessageParser<LGHECMFLECG>(() => new LGHECMFLECG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PGBEPHMLAHB = 2;

	private uint GCOPAPDHFMH;

	public const int APIEEDLDCHE = 3;

	private uint CFKGPDKNMIA;

	public const int KMDGOIONNDB = 4;

	private double DMMBJONBFON;

	public const int KNPMBHFAKDN = 5;

	private double ENFBPCACLGJ;

	public const int NONFGIJBMMP = 6;

	private double FCHIPMGJLIA;

	public const int NFDGHOCKOKC = 7;

	private uint NPNBILLABOL;

	public const int OLJBIAPFKBN = 8;

	private uint BJBOCDKNOON;

	[DebuggerNonUserCode]
	public static MessageParser<LGHECMFLECG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeSceneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DOFBDHPABJD
	{
		get
		{
			return GCOPAPDHFMH;
		}
		set
		{
			GCOPAPDHFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFFJBBCMHMP
	{
		get
		{
			return CFKGPDKNMIA;
		}
		set
		{
			CFKGPDKNMIA = value;
		}
	}

	[DebuggerNonUserCode]
	public double JNNAKAKIDGO
	{
		get
		{
			return DMMBJONBFON;
		}
		set
		{
			DMMBJONBFON = value;
		}
	}

	[DebuggerNonUserCode]
	public double LKMBBDOKBHO
	{
		get
		{
			return ENFBPCACLGJ;
		}
		set
		{
			ENFBPCACLGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public double JBMMAKGHJDB
	{
		get
		{
			return FCHIPMGJLIA;
		}
		set
		{
			FCHIPMGJLIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGBHEEJGMBK
	{
		get
		{
			return NPNBILLABOL;
		}
		set
		{
			NPNBILLABOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JDGAIIGCKAL
	{
		get
		{
			return BJBOCDKNOON;
		}
		set
		{
			BJBOCDKNOON = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LGKIOPEAFFL => DOFBDHPABJD;

	public uint LIHMGAABBDM => MFFJBBCMHMP;

	public double LKGKGNMHHPP => JNNAKAKIDGO;

	public double DLMKBBDEOPD => LKMBBDOKBHO;

	public double PLIKBAKOILJ => JBMMAKGHJDB;

	public uint MEADJEFAKLH => OGBHEEJGMBK;

	public uint OFGOLHHNPDF => JDGAIIGCKAL;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LGHECMFLECG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DOFBDHPABJD != 0)
		{
			num ^= DOFBDHPABJD.GetHashCode();
		}
		if (MFFJBBCMHMP != 0)
		{
			num ^= MFFJBBCMHMP.GetHashCode();
		}
		if (JNNAKAKIDGO != 0.0)
		{
			num ^= JNNAKAKIDGO.GetHashCode();
		}
		if (LKMBBDOKBHO != 0.0)
		{
			num ^= LKMBBDOKBHO.GetHashCode();
		}
		if (JBMMAKGHJDB != 0.0)
		{
			num ^= JBMMAKGHJDB.GetHashCode();
		}
		if (OGBHEEJGMBK != 0)
		{
			num ^= OGBHEEJGMBK.GetHashCode();
		}
		if (JDGAIIGCKAL != 0)
		{
			num ^= JDGAIIGCKAL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGHECMFLECG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DOFBDHPABJD != 0)
			{
				DOFBDHPABJD = FAGMGGJEEDO.DOFBDHPABJD;
			}
			if (FAGMGGJEEDO.MFFJBBCMHMP != 0)
			{
				MFFJBBCMHMP = FAGMGGJEEDO.MFFJBBCMHMP;
			}
			if (FAGMGGJEEDO.JNNAKAKIDGO != 0.0)
			{
				JNNAKAKIDGO = FAGMGGJEEDO.JNNAKAKIDGO;
			}
			if (FAGMGGJEEDO.LKMBBDOKBHO != 0.0)
			{
				LKMBBDOKBHO = FAGMGGJEEDO.LKMBBDOKBHO;
			}
			if (FAGMGGJEEDO.JBMMAKGHJDB != 0.0)
			{
				JBMMAKGHJDB = FAGMGGJEEDO.JBMMAKGHJDB;
			}
			if (FAGMGGJEEDO.OGBHEEJGMBK != 0)
			{
				OGBHEEJGMBK = FAGMGGJEEDO.OGBHEEJGMBK;
			}
			if (FAGMGGJEEDO.JDGAIIGCKAL != 0)
			{
				JDGAIIGCKAL = FAGMGGJEEDO.JDGAIIGCKAL;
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
		if (DOFBDHPABJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DOFBDHPABJD);
		}
		if (MFFJBBCMHMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MFFJBBCMHMP);
		}
		if (JNNAKAKIDGO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(JNNAKAKIDGO);
		}
		if (LKMBBDOKBHO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(LKMBBDOKBHO);
		}
		if (JBMMAKGHJDB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(JBMMAKGHJDB);
		}
		if (OGBHEEJGMBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OGBHEEJGMBK);
		}
		if (JDGAIIGCKAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JDGAIIGCKAL);
		}
	}

	[DebuggerNonUserCode]
	public LGHECMFLECG(LGHECMFLECG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCOPAPDHFMH = FAGMGGJEEDO.GCOPAPDHFMH;
		CFKGPDKNMIA = FAGMGGJEEDO.CFKGPDKNMIA;
		DMMBJONBFON = FAGMGGJEEDO.DMMBJONBFON;
		ENFBPCACLGJ = FAGMGGJEEDO.ENFBPCACLGJ;
		FCHIPMGJLIA = FAGMGGJEEDO.FCHIPMGJLIA;
		NPNBILLABOL = FAGMGGJEEDO.NPNBILLABOL;
		BJBOCDKNOON = FAGMGGJEEDO.BJBOCDKNOON;
	}

	[DebuggerNonUserCode]
	public LGHECMFLECG Clone()
	{
		return new LGHECMFLECG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DOFBDHPABJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOFBDHPABJD);
		}
		if (MFFJBBCMHMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFFJBBCMHMP);
		}
		if (JNNAKAKIDGO != 0.0)
		{
			num += 9;
		}
		if (LKMBBDOKBHO != 0.0)
		{
			num += 9;
		}
		if (JBMMAKGHJDB != 0.0)
		{
			num += 9;
		}
		if (OGBHEEJGMBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBHEEJGMBK);
		}
		if (JDGAIIGCKAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDGAIIGCKAL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LGHECMFLECG FAGMGGJEEDO)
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
		if (DOFBDHPABJD != FAGMGGJEEDO.DOFBDHPABJD)
		{
			return false;
		}
		if (MFFJBBCMHMP != FAGMGGJEEDO.MFFJBBCMHMP)
		{
			return false;
		}
		if (JNNAKAKIDGO != FAGMGGJEEDO.JNNAKAKIDGO)
		{
			return false;
		}
		if (LKMBBDOKBHO != FAGMGGJEEDO.LKMBBDOKBHO)
		{
			return false;
		}
		if (JBMMAKGHJDB != FAGMGGJEEDO.JBMMAKGHJDB)
		{
			return false;
		}
		if (OGBHEEJGMBK != FAGMGGJEEDO.OGBHEEJGMBK)
		{
			return false;
		}
		if (JDGAIIGCKAL != FAGMGGJEEDO.JDGAIIGCKAL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGHECMFLECG);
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
				DOFBDHPABJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MFFJBBCMHMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 33u:
				JNNAKAKIDGO = NJLELAOLJLP.ReadDouble();
				break;
			case 41u:
				LKMBBDOKBHO = NJLELAOLJLP.ReadDouble();
				break;
			case 49u:
				JBMMAKGHJDB = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				OGBHEEJGMBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JDGAIIGCKAL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
