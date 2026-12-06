using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEBNLEKBNIM : FNJFJGIKAEC, IMessage<JEBNLEKBNIM>, IMessage, IEquatable<JEBNLEKBNIM>, IDeepCloneable<JEBNLEKBNIM>
{
	private static readonly MessageParser<JEBNLEKBNIM> MMNJJHHIGGP = new MessageParser<JEBNLEKBNIM>(() => new JEBNLEKBNIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DGGGMMDLHCE = 2;

	private uint NONMHGHFFIC;

	public const int KGIOBLPPIMB = 3;

	private uint GKMMOJBGELA;

	public const int NBFJNMELDCD = 4;

	private uint ACLHJDGEIBN;

	public const int EEKNOFPCPBP = 5;

	private static readonly MapField<uint, uint>.Codec AEFIKEPNFNM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> MDILLEJKOKH = new MapField<uint, uint>();

	public const int BHGMGMBAPHC = 6;

	private static readonly MapField<uint, uint>.Codec BJGACHLPGCI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> AEMGNLBAICJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JEBNLEKBNIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBpGoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PCMMOEJPPCC
	{
		get
		{
			return NONMHGHFFIC;
		}
		set
		{
			NONMHGHFFIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLJJGAPPFFH
	{
		get
		{
			return GKMMOJBGELA;
		}
		set
		{
			GKMMOJBGELA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGKGOLIALCN
	{
		get
		{
			return ACLHJDGEIBN;
		}
		set
		{
			ACLHJDGEIBN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GICJJDPCHNE => MDILLEJKOKH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGNCOIHEMFO => AEMGNLBAICJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BNMOFKOHMOO => PCMMOEJPPCC;

	public uint POHKEEJENDH => BLJJGAPPFFH;

	public uint HNJKBGPGMCB => PGKGOLIALCN;

	public MapField<uint, uint> MHCMBJDGLPF => GICJJDPCHNE;

	public MapField<uint, uint> PMDIMCANGEL => AGNCOIHEMFO;

	[DebuggerNonUserCode]
	public void MergeFrom(JEBNLEKBNIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
			{
				PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
			}
			if (FAGMGGJEEDO.BLJJGAPPFFH != 0)
			{
				BLJJGAPPFFH = FAGMGGJEEDO.BLJJGAPPFFH;
			}
			if (FAGMGGJEEDO.PGKGOLIALCN != 0)
			{
				PGKGOLIALCN = FAGMGGJEEDO.PGKGOLIALCN;
			}
			MDILLEJKOKH.Add(FAGMGGJEEDO.MDILLEJKOKH);
			AEMGNLBAICJ.Add(FAGMGGJEEDO.AEMGNLBAICJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JEBNLEKBNIM FAGMGGJEEDO)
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
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		if (BLJJGAPPFFH != FAGMGGJEEDO.BLJJGAPPFFH)
		{
			return false;
		}
		if (PGKGOLIALCN != FAGMGGJEEDO.PGKGOLIALCN)
		{
			return false;
		}
		if (!GICJJDPCHNE.Equals(FAGMGGJEEDO.GICJJDPCHNE))
		{
			return false;
		}
		if (!AGNCOIHEMFO.Equals(FAGMGGJEEDO.AGNCOIHEMFO))
		{
			return false;
		}
		return true;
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
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		if (BLJJGAPPFFH != 0)
		{
			num ^= BLJJGAPPFFH.GetHashCode();
		}
		if (PGKGOLIALCN != 0)
		{
			num ^= PGKGOLIALCN.GetHashCode();
		}
		num ^= GICJJDPCHNE.GetHashCode();
		return num ^ AGNCOIHEMFO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JEBNLEKBNIM Clone()
	{
		return new JEBNLEKBNIM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		if (BLJJGAPPFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLJJGAPPFFH);
		}
		if (PGKGOLIALCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGKGOLIALCN);
		}
		num += MDILLEJKOKH.CalculateSize(AEFIKEPNFNM);
		return num + AEMGNLBAICJ.CalculateSize(BJGACHLPGCI);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JEBNLEKBNIM()
	{
	}

	[DebuggerNonUserCode]
	public JEBNLEKBNIM(JEBNLEKBNIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		GKMMOJBGELA = FAGMGGJEEDO.GKMMOJBGELA;
		ACLHJDGEIBN = FAGMGGJEEDO.ACLHJDGEIBN;
		MDILLEJKOKH = FAGMGGJEEDO.MDILLEJKOKH.Clone();
		AEMGNLBAICJ = FAGMGGJEEDO.AEMGNLBAICJ.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		if (BLJJGAPPFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BLJJGAPPFFH);
		}
		if (PGKGOLIALCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PGKGOLIALCN);
		}
		MDILLEJKOKH.WriteTo(PIDKCNDGKEF, AEFIKEPNFNM);
		AEMGNLBAICJ.WriteTo(PIDKCNDGKEF, BJGACHLPGCI);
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
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BLJJGAPPFFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PGKGOLIALCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				MDILLEJKOKH.AddEntriesFrom(NJLELAOLJLP, AEFIKEPNFNM);
				break;
			case 50u:
				AEMGNLBAICJ.AddEntriesFrom(NJLELAOLJLP, BJGACHLPGCI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEBNLEKBNIM);
	}
}
