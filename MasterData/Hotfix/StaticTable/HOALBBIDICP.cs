using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOALBBIDICP : FNJFJGIKAEC, IMessage<HOALBBIDICP>, IMessage, IEquatable<HOALBBIDICP>, IDeepCloneable<HOALBBIDICP>
{
	private static readonly MessageParser<HOALBBIDICP> MMNJJHHIGGP = new MessageParser<HOALBBIDICP>(() => new HOALBBIDICP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EECELNKBKIB = 2;

	private uint IIFDKJKGJDJ;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int AGJDOOLKGCB = 4;

	private static readonly MapField<uint, uint>.Codec CCJMKPHLJPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> LODICAONIHP = new MapField<uint, uint>();

	public const int LKFNDEBEKPN = 5;

	private uint FFFDKDKFKPB;

	public const int PENHCNNFNDB = 6;

	private static readonly MapField<uint, uint>.Codec EFGDAKOFGEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CBAMBELABOJ = new MapField<uint, uint>();

	public const int CBDOLPMDMBL = 7;

	private static readonly FieldCodec<uint> IAFPABLIJAL = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> FDMGNBGPNKB = new RepeatedField<uint>();

	public const int CHDOHOGNPCF = 8;

	private string EIPBMPPCBML = "";

	[DebuggerNonUserCode]
	public static MessageParser<HOALBBIDICP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardMissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GPFBGNHDHIB
	{
		get
		{
			return IIFDKJKGJDJ;
		}
		set
		{
			IIFDKJKGJDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NFHBMIDOHMF => LODICAONIHP;

	[DebuggerNonUserCode]
	public uint ACAPCNCFILK
	{
		get
		{
			return FFFDKDKFKPB;
		}
		set
		{
			FFFDKDKFKPB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DHMJJNLLCPG => CBAMBELABOJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	public string EIBCBJCHNMN
	{
		get
		{
			return EIPBMPPCBML;
		}
		set
		{
			EIPBMPPCBML = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MOPNFDFEDEC => GPFBGNHDHIB;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public MapField<uint, uint> DNEINOAIOND => NFHBMIDOHMF;

	public uint OHPKHAMMHJO => ACAPCNCFILK;

	public MapField<uint, uint> OMEJMFIGPPC => DHMJJNLLCPG;

	public RepeatedField<uint> AIGDKNCFJMJ => LNACJKKBFCK;

	public string HHGCHBFGACM => EIBCBJCHNMN;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GPFBGNHDHIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPFBGNHDHIB);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += LODICAONIHP.CalculateSize(CCJMKPHLJPD);
		if (ACAPCNCFILK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACAPCNCFILK);
		}
		num += CBAMBELABOJ.CalculateSize(EFGDAKOFGEG);
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		if (EIBCBJCHNMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIBCBJCHNMN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GPFBGNHDHIB != 0)
		{
			num ^= GPFBGNHDHIB.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= NFHBMIDOHMF.GetHashCode();
		if (ACAPCNCFILK != 0)
		{
			num ^= ACAPCNCFILK.GetHashCode();
		}
		num ^= DHMJJNLLCPG.GetHashCode();
		num ^= FDMGNBGPNKB.GetHashCode();
		if (EIBCBJCHNMN.Length != 0)
		{
			num ^= EIBCBJCHNMN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HOALBBIDICP FAGMGGJEEDO)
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
		if (GPFBGNHDHIB != FAGMGGJEEDO.GPFBGNHDHIB)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!NFHBMIDOHMF.Equals(FAGMGGJEEDO.NFHBMIDOHMF))
		{
			return false;
		}
		if (ACAPCNCFILK != FAGMGGJEEDO.ACAPCNCFILK)
		{
			return false;
		}
		if (!DHMJJNLLCPG.Equals(FAGMGGJEEDO.DHMJJNLLCPG))
		{
			return false;
		}
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (EIBCBJCHNMN != FAGMGGJEEDO.EIBCBJCHNMN)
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
		if (GPFBGNHDHIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GPFBGNHDHIB);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		LODICAONIHP.WriteTo(PIDKCNDGKEF, CCJMKPHLJPD);
		if (ACAPCNCFILK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ACAPCNCFILK);
		}
		CBAMBELABOJ.WriteTo(PIDKCNDGKEF, EFGDAKOFGEG);
		FDMGNBGPNKB.WriteTo(PIDKCNDGKEF, IAFPABLIJAL);
		if (EIBCBJCHNMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(EIBCBJCHNMN);
		}
	}

	[DebuggerNonUserCode]
	public HOALBBIDICP Clone()
	{
		return new HOALBBIDICP(this);
	}

	[DebuggerNonUserCode]
	public HOALBBIDICP()
	{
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
				GPFBGNHDHIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LODICAONIHP.AddEntriesFrom(NJLELAOLJLP, CCJMKPHLJPD);
				break;
			case 40u:
				ACAPCNCFILK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CBAMBELABOJ.AddEntriesFrom(NJLELAOLJLP, EFGDAKOFGEG);
				break;
			case 56u:
			case 58u:
				FDMGNBGPNKB.AddEntriesFrom(NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 66u:
				EIBCBJCHNMN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOALBBIDICP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOALBBIDICP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GPFBGNHDHIB != 0)
			{
				GPFBGNHDHIB = FAGMGGJEEDO.GPFBGNHDHIB;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			LODICAONIHP.Add(FAGMGGJEEDO.LODICAONIHP);
			if (FAGMGGJEEDO.ACAPCNCFILK != 0)
			{
				ACAPCNCFILK = FAGMGGJEEDO.ACAPCNCFILK;
			}
			CBAMBELABOJ.Add(FAGMGGJEEDO.CBAMBELABOJ);
			FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
			if (FAGMGGJEEDO.EIBCBJCHNMN.Length != 0)
			{
				EIBCBJCHNMN = FAGMGGJEEDO.EIBCBJCHNMN;
			}
		}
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
	public HOALBBIDICP(HOALBBIDICP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IIFDKJKGJDJ = FAGMGGJEEDO.IIFDKJKGJDJ;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		LODICAONIHP = FAGMGGJEEDO.LODICAONIHP.Clone();
		FFFDKDKFKPB = FAGMGGJEEDO.FFFDKDKFKPB;
		CBAMBELABOJ = FAGMGGJEEDO.CBAMBELABOJ.Clone();
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		EIPBMPPCBML = FAGMGGJEEDO.EIPBMPPCBML;
	}
}
