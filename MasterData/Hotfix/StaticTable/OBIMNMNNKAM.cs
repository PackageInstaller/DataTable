using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBIMNMNNKAM : FNJFJGIKAEC, IMessage<OBIMNMNNKAM>, IMessage, IEquatable<OBIMNMNNKAM>, IDeepCloneable<OBIMNMNNKAM>
{
	private static readonly MessageParser<OBIMNMNNKAM> MMNJJHHIGGP = new MessageParser<OBIMNMNNKAM>(() => new OBIMNMNNKAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int CLMBFEALHKE = 4;

	private static readonly FieldCodec<uint> PHLLEONJAJB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KOHNIJKMLGI = new RepeatedField<uint>();

	public const int JJGOGCKMNHB = 5;

	private static readonly FieldCodec<uint> GLIMPEBONIC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BJFDGMBGPLD = new RepeatedField<uint>();

	public const int LOLHNBMAAMJ = 6;

	private static readonly FieldCodec<uint> OIOLGFOEIOJ = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> GMAFGEFIIDM = new RepeatedField<uint>();

	public const int FGGHJPDCIBI = 7;

	private uint DBGMLDLIGKD;

	public const int MOPHPJLDGBC = 8;

	private static readonly FieldCodec<uint> GDIMPCGBGNN = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> IBPIKBIHHCL = new RepeatedField<uint>();

	public const int KMOPFLJEDFI = 9;

	private uint OBLDMMEGHOO;

	public const int HPONOEJOPNG = 10;

	private static readonly FieldCodec<uint> DOMKPCJGAEM = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> JGKHCHDHFLF = new RepeatedField<uint>();

	public const int BNNEPIKJNFA = 11;

	private static readonly FieldCodec<uint> HAPCADKMDOE = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> JDLJJAGLBKF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OBIMNMNNKAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightSubStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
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
	public RepeatedField<uint> HKFFHFLJEGF => KOHNIJKMLGI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JMOEFLACDBG => BJFDGMBGPLD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LMGHLCGBMMG => GMAFGEFIIDM;

	[DebuggerNonUserCode]
	public uint BCMPOHPDNFF
	{
		get
		{
			return DBGMLDLIGKD;
		}
		set
		{
			DBGMLDLIGKD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AGPOLKACNJA => IBPIKBIHHCL;

	[DebuggerNonUserCode]
	public uint CIDJGEDNGJI
	{
		get
		{
			return OBLDMMEGHOO;
		}
		set
		{
			OBLDMMEGHOO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IDGBNEPJBIH => JGKHCHDHFLF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FLGHFHEMMDC => JDLJJAGLBKF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public RepeatedField<uint> IGBJIIBHIFM => HKFFHFLJEGF;

	public RepeatedField<uint> GKAJPKOLCPD => JMOEFLACDBG;

	public RepeatedField<uint> IILAKGEMCCP => LMGHLCGBMMG;

	public uint BDAPOGLDCDN => BCMPOHPDNFF;

	public RepeatedField<uint> ADJOAIELBEB => AGPOLKACNJA;

	public uint BHOKGOAJMDD => CIDJGEDNGJI;

	public RepeatedField<uint> LIHGDDFKHOE => IDGBNEPJBIH;

	public RepeatedField<uint> MBNOBIHOIOM => FLGHFHEMMDC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBIMNMNNKAM);
	}

	[DebuggerNonUserCode]
	public bool Equals(OBIMNMNNKAM FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!KOHNIJKMLGI.Equals(FAGMGGJEEDO.KOHNIJKMLGI))
		{
			return false;
		}
		if (!BJFDGMBGPLD.Equals(FAGMGGJEEDO.BJFDGMBGPLD))
		{
			return false;
		}
		if (!GMAFGEFIIDM.Equals(FAGMGGJEEDO.GMAFGEFIIDM))
		{
			return false;
		}
		if (BCMPOHPDNFF != FAGMGGJEEDO.BCMPOHPDNFF)
		{
			return false;
		}
		if (!IBPIKBIHHCL.Equals(FAGMGGJEEDO.IBPIKBIHHCL))
		{
			return false;
		}
		if (CIDJGEDNGJI != FAGMGGJEEDO.CIDJGEDNGJI)
		{
			return false;
		}
		if (!JGKHCHDHFLF.Equals(FAGMGGJEEDO.JGKHCHDHFLF))
		{
			return false;
		}
		if (!JDLJJAGLBKF.Equals(FAGMGGJEEDO.JDLJJAGLBKF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OBIMNMNNKAM Clone()
	{
		return new OBIMNMNNKAM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += KOHNIJKMLGI.CalculateSize(PHLLEONJAJB);
		num += BJFDGMBGPLD.CalculateSize(GLIMPEBONIC);
		num += GMAFGEFIIDM.CalculateSize(OIOLGFOEIOJ);
		if (BCMPOHPDNFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCMPOHPDNFF);
		}
		num += IBPIKBIHHCL.CalculateSize(GDIMPCGBGNN);
		if (CIDJGEDNGJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIDJGEDNGJI);
		}
		num += JGKHCHDHFLF.CalculateSize(DOMKPCJGAEM);
		return num + JDLJJAGLBKF.CalculateSize(HAPCADKMDOE);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				KOHNIJKMLGI.AddEntriesFrom(NJLELAOLJLP, PHLLEONJAJB);
				break;
			case 40u:
			case 42u:
				BJFDGMBGPLD.AddEntriesFrom(NJLELAOLJLP, GLIMPEBONIC);
				break;
			case 48u:
			case 50u:
				GMAFGEFIIDM.AddEntriesFrom(NJLELAOLJLP, OIOLGFOEIOJ);
				break;
			case 56u:
				BCMPOHPDNFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				IBPIKBIHHCL.AddEntriesFrom(NJLELAOLJLP, GDIMPCGBGNN);
				break;
			case 72u:
				CIDJGEDNGJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				JGKHCHDHFLF.AddEntriesFrom(NJLELAOLJLP, DOMKPCJGAEM);
				break;
			case 88u:
			case 90u:
				JDLJJAGLBKF.AddEntriesFrom(NJLELAOLJLP, HAPCADKMDOE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBIMNMNNKAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			KOHNIJKMLGI.Add(FAGMGGJEEDO.KOHNIJKMLGI);
			BJFDGMBGPLD.Add(FAGMGGJEEDO.BJFDGMBGPLD);
			GMAFGEFIIDM.Add(FAGMGGJEEDO.GMAFGEFIIDM);
			if (FAGMGGJEEDO.BCMPOHPDNFF != 0)
			{
				BCMPOHPDNFF = FAGMGGJEEDO.BCMPOHPDNFF;
			}
			IBPIKBIHHCL.Add(FAGMGGJEEDO.IBPIKBIHHCL);
			if (FAGMGGJEEDO.CIDJGEDNGJI != 0)
			{
				CIDJGEDNGJI = FAGMGGJEEDO.CIDJGEDNGJI;
			}
			JGKHCHDHFLF.Add(FAGMGGJEEDO.JGKHCHDHFLF);
			JDLJJAGLBKF.Add(FAGMGGJEEDO.JDLJJAGLBKF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= KOHNIJKMLGI.GetHashCode();
		num ^= BJFDGMBGPLD.GetHashCode();
		num ^= GMAFGEFIIDM.GetHashCode();
		if (BCMPOHPDNFF != 0)
		{
			num ^= BCMPOHPDNFF.GetHashCode();
		}
		num ^= IBPIKBIHHCL.GetHashCode();
		if (CIDJGEDNGJI != 0)
		{
			num ^= CIDJGEDNGJI.GetHashCode();
		}
		num ^= JGKHCHDHFLF.GetHashCode();
		return num ^ JDLJJAGLBKF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		KOHNIJKMLGI.WriteTo(PIDKCNDGKEF, PHLLEONJAJB);
		BJFDGMBGPLD.WriteTo(PIDKCNDGKEF, GLIMPEBONIC);
		GMAFGEFIIDM.WriteTo(PIDKCNDGKEF, OIOLGFOEIOJ);
		if (BCMPOHPDNFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BCMPOHPDNFF);
		}
		IBPIKBIHHCL.WriteTo(PIDKCNDGKEF, GDIMPCGBGNN);
		if (CIDJGEDNGJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CIDJGEDNGJI);
		}
		JGKHCHDHFLF.WriteTo(PIDKCNDGKEF, DOMKPCJGAEM);
		JDLJJAGLBKF.WriteTo(PIDKCNDGKEF, HAPCADKMDOE);
	}

	[DebuggerNonUserCode]
	public OBIMNMNNKAM(OBIMNMNNKAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		KOHNIJKMLGI = FAGMGGJEEDO.KOHNIJKMLGI.Clone();
		BJFDGMBGPLD = FAGMGGJEEDO.BJFDGMBGPLD.Clone();
		GMAFGEFIIDM = FAGMGGJEEDO.GMAFGEFIIDM.Clone();
		DBGMLDLIGKD = FAGMGGJEEDO.DBGMLDLIGKD;
		IBPIKBIHHCL = FAGMGGJEEDO.IBPIKBIHHCL.Clone();
		OBLDMMEGHOO = FAGMGGJEEDO.OBLDMMEGHOO;
		JGKHCHDHFLF = FAGMGGJEEDO.JGKHCHDHFLF.Clone();
		JDLJJAGLBKF = FAGMGGJEEDO.JDLJJAGLBKF.Clone();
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
	public OBIMNMNNKAM()
	{
	}
}
