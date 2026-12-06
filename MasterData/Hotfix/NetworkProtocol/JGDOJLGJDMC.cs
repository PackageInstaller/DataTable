using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JGDOJLGJDMC : IMessage<JGDOJLGJDMC>, IMessage, IEquatable<JGDOJLGJDMC>, IDeepCloneable<JGDOJLGJDMC>, IBufferMessage
{
	private static readonly MessageParser<JGDOJLGJDMC> MMNJJHHIGGP = new MessageParser<JGDOJLGJDMC>(() => new JGDOJLGJDMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMBJPADDAAN = 1;

	private uint JCLIPHBEHAN;

	public const int ECJFBHIPCCM = 2;

	private uint IONGFPCBNAC;

	public const int LGJGEALGIBK = 3;

	private uint JCGGNJMJEHE;

	public const int MKGEMJOFJCO = 4;

	private uint EIDNBGPJECN;

	public const int FBLLLCKLEOJ = 5;

	private static readonly MapField<uint, AJLDNJFGJGK>.Codec CLDDPJOGFGO = new MapField<uint, AJLDNJFGJGK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AJLDNJFGJGK.IDHIIDONIOL), 42u);

	private readonly MapField<uint, AJLDNJFGJGK> LBGOLBIDGEN = new MapField<uint, AJLDNJFGJGK>();

	public const int GJOMJDOCIDA = 6;

	private static readonly MapField<uint, uint>.Codec ENKCNJGCNMN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> OKFPLKAKKAL = new MapField<uint, uint>();

	public const int PNIJODPOANO = 7;

	private uint OEOAFAFMBPD;

	public const int PPCKKBGEFDM = 8;

	private uint MOMPLOLFABI;

	public const int KHHLKOGKBAG = 9;

	private static readonly FieldCodec<ADFBIBNEHCA> NLAGFGIPJDB = FieldCodec.ForMessage(74u, ADFBIBNEHCA.IDHIIDONIOL);

	private readonly RepeatedField<ADFBIBNEHCA> PHCIDJDLGDE = new RepeatedField<ADFBIBNEHCA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGDOJLGJDMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDKKOGGBLHG
	{
		get
		{
			return JCLIPHBEHAN;
		}
		set
		{
			JCLIPHBEHAN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LFMMHPPNMOA
	{
		get
		{
			return IONGFPCBNAC;
		}
		set
		{
			IONGFPCBNAC = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NFDFIGIEGLN
	{
		get
		{
			return EIDNBGPJECN;
		}
		set
		{
			EIDNBGPJECN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, AJLDNJFGJGK> EGHIPNALKMC => LBGOLBIDGEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AODFIDFMEDH => OKFPLKAKKAL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EAGMCKIKIIG
	{
		get
		{
			return OEOAFAFMBPD;
		}
		set
		{
			OEOAFAFMBPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CEBIILFIKEG
	{
		get
		{
			return MOMPLOLFABI;
		}
		set
		{
			MOMPLOLFABI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ADFBIBNEHCA> LPDJFDAAJIK => PHCIDJDLGDE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JGDOJLGJDMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MDKKOGGBLHG != 0)
			{
				MDKKOGGBLHG = FAGMGGJEEDO.MDKKOGGBLHG;
			}
			if (FAGMGGJEEDO.LFMMHPPNMOA != 0)
			{
				LFMMHPPNMOA = FAGMGGJEEDO.LFMMHPPNMOA;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.NFDFIGIEGLN != 0)
			{
				NFDFIGIEGLN = FAGMGGJEEDO.NFDFIGIEGLN;
			}
			LBGOLBIDGEN.Add(FAGMGGJEEDO.LBGOLBIDGEN);
			OKFPLKAKKAL.Add(FAGMGGJEEDO.OKFPLKAKKAL);
			if (FAGMGGJEEDO.EAGMCKIKIIG != 0)
			{
				EAGMCKIKIIG = FAGMGGJEEDO.EAGMCKIKIIG;
			}
			if (FAGMGGJEEDO.CEBIILFIKEG != 0)
			{
				CEBIILFIKEG = FAGMGGJEEDO.CEBIILFIKEG;
			}
			PHCIDJDLGDE.Add(FAGMGGJEEDO.PHCIDJDLGDE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGDOJLGJDMC Clone()
	{
		return new JGDOJLGJDMC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				MDKKOGGBLHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LFMMHPPNMOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NFDFIGIEGLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LBGOLBIDGEN.AddEntriesFrom(ref NJLELAOLJLP, CLDDPJOGFGO);
				break;
			case 50u:
				OKFPLKAKKAL.AddEntriesFrom(ref NJLELAOLJLP, ENKCNJGCNMN);
				break;
			case 56u:
				EAGMCKIKIIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CEBIILFIKEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				PHCIDJDLGDE.AddEntriesFrom(ref NJLELAOLJLP, NLAGFGIPJDB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MDKKOGGBLHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MDKKOGGBLHG);
		}
		if (LFMMHPPNMOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LFMMHPPNMOA);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (NFDFIGIEGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NFDFIGIEGLN);
		}
		LBGOLBIDGEN.WriteTo(ref PIDKCNDGKEF, CLDDPJOGFGO);
		OKFPLKAKKAL.WriteTo(ref PIDKCNDGKEF, ENKCNJGCNMN);
		if (EAGMCKIKIIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EAGMCKIKIIG);
		}
		if (CEBIILFIKEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CEBIILFIKEG);
		}
		PHCIDJDLGDE.WriteTo(ref PIDKCNDGKEF, NLAGFGIPJDB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGDOJLGJDMC(JGDOJLGJDMC FAGMGGJEEDO)
		: this()
	{
		JCLIPHBEHAN = FAGMGGJEEDO.JCLIPHBEHAN;
		IONGFPCBNAC = FAGMGGJEEDO.IONGFPCBNAC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		EIDNBGPJECN = FAGMGGJEEDO.EIDNBGPJECN;
		LBGOLBIDGEN = FAGMGGJEEDO.LBGOLBIDGEN.Clone();
		OKFPLKAKKAL = FAGMGGJEEDO.OKFPLKAKKAL.Clone();
		OEOAFAFMBPD = FAGMGGJEEDO.OEOAFAFMBPD;
		MOMPLOLFABI = FAGMGGJEEDO.MOMPLOLFABI;
		PHCIDJDLGDE = FAGMGGJEEDO.PHCIDJDLGDE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MDKKOGGBLHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDKKOGGBLHG);
		}
		if (LFMMHPPNMOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFMMHPPNMOA);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (NFDFIGIEGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFDFIGIEGLN);
		}
		num += LBGOLBIDGEN.CalculateSize(CLDDPJOGFGO);
		num += OKFPLKAKKAL.CalculateSize(ENKCNJGCNMN);
		if (EAGMCKIKIIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAGMCKIKIIG);
		}
		if (CEBIILFIKEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEBIILFIKEG);
		}
		num += PHCIDJDLGDE.CalculateSize(NLAGFGIPJDB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MDKKOGGBLHG != 0)
		{
			num ^= MDKKOGGBLHG.GetHashCode();
		}
		if (LFMMHPPNMOA != 0)
		{
			num ^= LFMMHPPNMOA.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (NFDFIGIEGLN != 0)
		{
			num ^= NFDFIGIEGLN.GetHashCode();
		}
		num ^= EGHIPNALKMC.GetHashCode();
		num ^= AODFIDFMEDH.GetHashCode();
		if (EAGMCKIKIIG != 0)
		{
			num ^= EAGMCKIKIIG.GetHashCode();
		}
		if (CEBIILFIKEG != 0)
		{
			num ^= CEBIILFIKEG.GetHashCode();
		}
		num ^= PHCIDJDLGDE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGDOJLGJDMC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGDOJLGJDMC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGDOJLGJDMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MDKKOGGBLHG != FAGMGGJEEDO.MDKKOGGBLHG)
		{
			return false;
		}
		if (LFMMHPPNMOA != FAGMGGJEEDO.LFMMHPPNMOA)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (NFDFIGIEGLN != FAGMGGJEEDO.NFDFIGIEGLN)
		{
			return false;
		}
		if (!EGHIPNALKMC.Equals(FAGMGGJEEDO.EGHIPNALKMC))
		{
			return false;
		}
		if (!AODFIDFMEDH.Equals(FAGMGGJEEDO.AODFIDFMEDH))
		{
			return false;
		}
		if (EAGMCKIKIIG != FAGMGGJEEDO.EAGMCKIKIIG)
		{
			return false;
		}
		if (CEBIILFIKEG != FAGMGGJEEDO.CEBIILFIKEG)
		{
			return false;
		}
		if (!PHCIDJDLGDE.Equals(FAGMGGJEEDO.PHCIDJDLGDE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
