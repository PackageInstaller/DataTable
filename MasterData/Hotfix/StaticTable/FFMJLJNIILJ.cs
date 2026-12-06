using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFMJLJNIILJ : FNJFJGIKAEC, IMessage<FFMJLJNIILJ>, IMessage, IEquatable<FFMJLJNIILJ>, IDeepCloneable<FFMJLJNIILJ>
{
	private static readonly MessageParser<FFMJLJNIILJ> MMNJJHHIGGP = new MessageParser<FFMJLJNIILJ>(() => new FFMJLJNIILJ());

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

	[DebuggerNonUserCode]
	public static MessageParser<FFMJLJNIILJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2SceneReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LGKIOPEAFFL => DOFBDHPABJD;

	public uint LIHMGAABBDM => MFFJBBCMHMP;

	public double LKGKGNMHHPP => JNNAKAKIDGO;

	public double DLMKBBDEOPD => LKMBBDOKBHO;

	public double PLIKBAKOILJ => JBMMAKGHJDB;

	public uint MEADJEFAKLH => OGBHEEJGMBK;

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
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFMJLJNIILJ);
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
			}
		}
	}

	[DebuggerNonUserCode]
	public FFMJLJNIILJ(FFMJLJNIILJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCOPAPDHFMH = FAGMGGJEEDO.GCOPAPDHFMH;
		CFKGPDKNMIA = FAGMGGJEEDO.CFKGPDKNMIA;
		DMMBJONBFON = FAGMGGJEEDO.DMMBJONBFON;
		ENFBPCACLGJ = FAGMGGJEEDO.ENFBPCACLGJ;
		FCHIPMGJLIA = FAGMGGJEEDO.FCHIPMGJLIA;
		NPNBILLABOL = FAGMGGJEEDO.NPNBILLABOL;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFMJLJNIILJ FAGMGGJEEDO)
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
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FFMJLJNIILJ FAGMGGJEEDO)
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
		return true;
	}

	[DebuggerNonUserCode]
	public FFMJLJNIILJ Clone()
	{
		return new FFMJLJNIILJ(this);
	}

	[DebuggerNonUserCode]
	public FFMJLJNIILJ()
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
		return num;
	}
}
