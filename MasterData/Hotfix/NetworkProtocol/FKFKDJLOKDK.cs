using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FKFKDJLOKDK : IMessage<FKFKDJLOKDK>, IMessage, IEquatable<FKFKDJLOKDK>, IDeepCloneable<FKFKDJLOKDK>, IBufferMessage
{
	private static readonly MessageParser<FKFKDJLOKDK> MMNJJHHIGGP = new MessageParser<FKFKDJLOKDK>(() => new FKFKDJLOKDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int EHNAKONEFOC = 2;

	private uint OKPBJOFNPLG;

	public const int NKILOAGBDLE = 3;

	private bool IKGNDNAJLCJ;

	public const int NIFAJNFJNDB = 4;

	private static readonly MapField<uint, uint>.Codec NNAEFKNHOCK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> IJKNNFFCHLA = new MapField<uint, uint>();

	public const int KDDJOCIOGAI = 5;

	private static readonly MapField<uint, uint>.Codec LAPJGIOJCJO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> GPGKDFPFJFI = new MapField<uint, uint>();

	public const int MOMJENANDMA = 6;

	private static readonly MapField<uint, uint>.Codec BAJBBDABDCG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> IIICJNODEMI = new MapField<uint, uint>();

	public const int ELFPMILODKK = 7;

	private static readonly MapField<uint, uint>.Codec GIHBHJAEJOO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> CJBLDPJHEJG = new MapField<uint, uint>();

	public const int BEDLFONJJDG = 8;

	private static readonly FieldCodec<uint> JBPNMDDCKJL = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> OEDBKJOBFPB = new RepeatedField<uint>();

	public const int ILABFOIFMNB = 9;

	private uint HLFNJMDJLOB;

	public const int FGFOBLOAIIN = 10;

	private uint AHMDKCFKOGE;

	public const int BCIIICPNIIJ = 11;

	private uint GIHIEIKKBKP;

	public const int GOMKDOADGLI = 12;

	private static readonly FieldCodec<uint> PEKHDDPBONK = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> KMBHFNOKILM = new RepeatedField<uint>();

	public const int CHKPECBFFDL = 13;

	private static readonly FieldCodec<uint> BPKKHBJELEE = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> AHNBAFFDFJA = new RepeatedField<uint>();

	public const int DFLMOPHNHBK = 14;

	private uint PMKOPNNMPFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FKFKDJLOKDK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ODKIJNMBCCD
	{
		get
		{
			return IKGNDNAJLCJ;
		}
		set
		{
			IKGNDNAJLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KIPPKLFKIAP => IJKNNFFCHLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MOMADICGFPL => GPGKDFPFJFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GKPKAENCNGI => IIICJNODEMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LPFGKLOAOCM => CJBLDPJHEJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GDGDELMJCPI => OEDBKJOBFPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OGBKNMDCBFK
	{
		get
		{
			return HLFNJMDJLOB;
		}
		set
		{
			HLFNJMDJLOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KNBFMFGCNOP
	{
		get
		{
			return AHMDKCFKOGE;
		}
		set
		{
			AHMDKCFKOGE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABPIEOAKPFG
	{
		get
		{
			return GIHIEIKKBKP;
		}
		set
		{
			GIHIEIKKBKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BOGGAAAKMCA => KMBHFNOKILM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NNKDMPDBBEI => AHNBAFFDFJA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DFIGEBIGGAO
	{
		get
		{
			return PMKOPNNMPFC;
		}
		set
		{
			PMKOPNNMPFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		if (ODKIJNMBCCD)
		{
			num ^= ODKIJNMBCCD.GetHashCode();
		}
		num ^= KIPPKLFKIAP.GetHashCode();
		num ^= MOMADICGFPL.GetHashCode();
		num ^= GKPKAENCNGI.GetHashCode();
		num ^= LPFGKLOAOCM.GetHashCode();
		num ^= OEDBKJOBFPB.GetHashCode();
		if (OGBKNMDCBFK != 0)
		{
			num ^= OGBKNMDCBFK.GetHashCode();
		}
		if (KNBFMFGCNOP != 0)
		{
			num ^= KNBFMFGCNOP.GetHashCode();
		}
		if (ABPIEOAKPFG != 0)
		{
			num ^= ABPIEOAKPFG.GetHashCode();
		}
		num ^= KMBHFNOKILM.GetHashCode();
		num ^= AHNBAFFDFJA.GetHashCode();
		if (DFIGEBIGGAO != 0)
		{
			num ^= DFIGEBIGGAO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKFKDJLOKDK Clone()
	{
		return new FKFKDJLOKDK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		if (ODKIJNMBCCD)
		{
			num += 2;
		}
		num += IJKNNFFCHLA.CalculateSize(NNAEFKNHOCK);
		num += GPGKDFPFJFI.CalculateSize(LAPJGIOJCJO);
		num += IIICJNODEMI.CalculateSize(BAJBBDABDCG);
		num += CJBLDPJHEJG.CalculateSize(GIHBHJAEJOO);
		num += OEDBKJOBFPB.CalculateSize(JBPNMDDCKJL);
		if (OGBKNMDCBFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBKNMDCBFK);
		}
		if (KNBFMFGCNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNBFMFGCNOP);
		}
		if (ABPIEOAKPFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABPIEOAKPFG);
		}
		num += KMBHFNOKILM.CalculateSize(PEKHDDPBONK);
		num += AHNBAFFDFJA.CalculateSize(BPKKHBJELEE);
		if (DFIGEBIGGAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFIGEBIGGAO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKFKDJLOKDK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKFKDJLOKDK(FKFKDJLOKDK FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		IKGNDNAJLCJ = FAGMGGJEEDO.IKGNDNAJLCJ;
		IJKNNFFCHLA = FAGMGGJEEDO.IJKNNFFCHLA.Clone();
		GPGKDFPFJFI = FAGMGGJEEDO.GPGKDFPFJFI.Clone();
		IIICJNODEMI = FAGMGGJEEDO.IIICJNODEMI.Clone();
		CJBLDPJHEJG = FAGMGGJEEDO.CJBLDPJHEJG.Clone();
		OEDBKJOBFPB = FAGMGGJEEDO.OEDBKJOBFPB.Clone();
		HLFNJMDJLOB = FAGMGGJEEDO.HLFNJMDJLOB;
		AHMDKCFKOGE = FAGMGGJEEDO.AHMDKCFKOGE;
		GIHIEIKKBKP = FAGMGGJEEDO.GIHIEIKKBKP;
		KMBHFNOKILM = FAGMGGJEEDO.KMBHFNOKILM.Clone();
		AHNBAFFDFJA = FAGMGGJEEDO.AHNBAFFDFJA.Clone();
		PMKOPNNMPFC = FAGMGGJEEDO.PMKOPNNMPFC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKFKDJLOKDK()
	{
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ODKIJNMBCCD = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				IJKNNFFCHLA.AddEntriesFrom(ref NJLELAOLJLP, NNAEFKNHOCK);
				break;
			case 42u:
				GPGKDFPFJFI.AddEntriesFrom(ref NJLELAOLJLP, LAPJGIOJCJO);
				break;
			case 50u:
				IIICJNODEMI.AddEntriesFrom(ref NJLELAOLJLP, BAJBBDABDCG);
				break;
			case 58u:
				CJBLDPJHEJG.AddEntriesFrom(ref NJLELAOLJLP, GIHBHJAEJOO);
				break;
			case 64u:
			case 66u:
				OEDBKJOBFPB.AddEntriesFrom(ref NJLELAOLJLP, JBPNMDDCKJL);
				break;
			case 72u:
				OGBKNMDCBFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KNBFMFGCNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				ABPIEOAKPFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				KMBHFNOKILM.AddEntriesFrom(ref NJLELAOLJLP, PEKHDDPBONK);
				break;
			case 104u:
			case 106u:
				AHNBAFFDFJA.AddEntriesFrom(ref NJLELAOLJLP, BPKKHBJELEE);
				break;
			case 112u:
				DFIGEBIGGAO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		if (ODKIJNMBCCD)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(ODKIJNMBCCD);
		}
		IJKNNFFCHLA.WriteTo(ref PIDKCNDGKEF, NNAEFKNHOCK);
		GPGKDFPFJFI.WriteTo(ref PIDKCNDGKEF, LAPJGIOJCJO);
		IIICJNODEMI.WriteTo(ref PIDKCNDGKEF, BAJBBDABDCG);
		CJBLDPJHEJG.WriteTo(ref PIDKCNDGKEF, GIHBHJAEJOO);
		OEDBKJOBFPB.WriteTo(ref PIDKCNDGKEF, JBPNMDDCKJL);
		if (OGBKNMDCBFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OGBKNMDCBFK);
		}
		if (KNBFMFGCNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KNBFMFGCNOP);
		}
		if (ABPIEOAKPFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(ABPIEOAKPFG);
		}
		KMBHFNOKILM.WriteTo(ref PIDKCNDGKEF, PEKHDDPBONK);
		AHNBAFFDFJA.WriteTo(ref PIDKCNDGKEF, BPKKHBJELEE);
		if (DFIGEBIGGAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(DFIGEBIGGAO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FKFKDJLOKDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (ODKIJNMBCCD != FAGMGGJEEDO.ODKIJNMBCCD)
		{
			return false;
		}
		if (!KIPPKLFKIAP.Equals(FAGMGGJEEDO.KIPPKLFKIAP))
		{
			return false;
		}
		if (!MOMADICGFPL.Equals(FAGMGGJEEDO.MOMADICGFPL))
		{
			return false;
		}
		if (!GKPKAENCNGI.Equals(FAGMGGJEEDO.GKPKAENCNGI))
		{
			return false;
		}
		if (!LPFGKLOAOCM.Equals(FAGMGGJEEDO.LPFGKLOAOCM))
		{
			return false;
		}
		if (!OEDBKJOBFPB.Equals(FAGMGGJEEDO.OEDBKJOBFPB))
		{
			return false;
		}
		if (OGBKNMDCBFK != FAGMGGJEEDO.OGBKNMDCBFK)
		{
			return false;
		}
		if (KNBFMFGCNOP != FAGMGGJEEDO.KNBFMFGCNOP)
		{
			return false;
		}
		if (ABPIEOAKPFG != FAGMGGJEEDO.ABPIEOAKPFG)
		{
			return false;
		}
		if (!KMBHFNOKILM.Equals(FAGMGGJEEDO.KMBHFNOKILM))
		{
			return false;
		}
		if (!AHNBAFFDFJA.Equals(FAGMGGJEEDO.AHNBAFFDFJA))
		{
			return false;
		}
		if (DFIGEBIGGAO != FAGMGGJEEDO.DFIGEBIGGAO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FKFKDJLOKDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.OMLLHNECHED != 0)
			{
				OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
			}
			if (FAGMGGJEEDO.ODKIJNMBCCD)
			{
				ODKIJNMBCCD = FAGMGGJEEDO.ODKIJNMBCCD;
			}
			IJKNNFFCHLA.Add(FAGMGGJEEDO.IJKNNFFCHLA);
			GPGKDFPFJFI.Add(FAGMGGJEEDO.GPGKDFPFJFI);
			IIICJNODEMI.Add(FAGMGGJEEDO.IIICJNODEMI);
			CJBLDPJHEJG.Add(FAGMGGJEEDO.CJBLDPJHEJG);
			OEDBKJOBFPB.Add(FAGMGGJEEDO.OEDBKJOBFPB);
			if (FAGMGGJEEDO.OGBKNMDCBFK != 0)
			{
				OGBKNMDCBFK = FAGMGGJEEDO.OGBKNMDCBFK;
			}
			if (FAGMGGJEEDO.KNBFMFGCNOP != 0)
			{
				KNBFMFGCNOP = FAGMGGJEEDO.KNBFMFGCNOP;
			}
			if (FAGMGGJEEDO.ABPIEOAKPFG != 0)
			{
				ABPIEOAKPFG = FAGMGGJEEDO.ABPIEOAKPFG;
			}
			KMBHFNOKILM.Add(FAGMGGJEEDO.KMBHFNOKILM);
			AHNBAFFDFJA.Add(FAGMGGJEEDO.AHNBAFFDFJA);
			if (FAGMGGJEEDO.DFIGEBIGGAO != 0)
			{
				DFIGEBIGGAO = FAGMGGJEEDO.DFIGEBIGGAO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
