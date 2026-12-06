using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FKBPCILJKFO : IMessage<FKBPCILJKFO>, IMessage, IEquatable<FKBPCILJKFO>, IDeepCloneable<FKBPCILJKFO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FKBPCILJKFO> MMNJJHHIGGP = new MessageParser<FKBPCILJKFO>(() => new FKBPCILJKFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int LGJGEALGIBK = 3;

	private uint JCGGNJMJEHE;

	public const int LFDMKHBDOGK = 4;

	private static readonly FieldCodec<uint> CFNLJIOINNF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AIKCKPBIHFL = new RepeatedField<uint>();

	public const int DGOBBDEGENA = 5;

	private bool NANJPINOMEK;

	public const int IBNICOMIFFP = 6;

	private bool IDODJANMLGD;

	public const int CNMNLNFFDAL = 7;

	private bool OPFMMENKFAL;

	public const int MMIOOCALNIF = 8;

	private LHLOIAGEOLL ALFEOMJDEJL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FKBPCILJKFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(123);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<uint> BJJKNIFBDJK => AIKCKPBIHFL;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FKHKJLLHDAL
	{
		get
		{
			return NANJPINOMEK;
		}
		set
		{
			NANJPINOMEK = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EGGNJHAPOBA
	{
		get
		{
			return IDODJANMLGD;
		}
		set
		{
			IDODJANMLGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LHEMJAPJPEP
	{
		get
		{
			return OPFMMENKFAL;
		}
		set
		{
			OPFMMENKFAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLOIAGEOLL LJDLEPMJMDL
	{
		get
		{
			return ALFEOMJDEJL;
		}
		set
		{
			ALFEOMJDEJL = value;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKBPCILJKFO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += AIKCKPBIHFL.CalculateSize(CFNLJIOINNF);
		if (FKHKJLLHDAL)
		{
			num += 2;
		}
		if (EGGNJHAPOBA)
		{
			num += 2;
		}
		if (LHEMJAPJPEP)
		{
			num += 2;
		}
		if (ALFEOMJDEJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LJDLEPMJMDL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= AIKCKPBIHFL.GetHashCode();
		if (FKHKJLLHDAL)
		{
			num ^= FKHKJLLHDAL.GetHashCode();
		}
		if (EGGNJHAPOBA)
		{
			num ^= EGGNJHAPOBA.GetHashCode();
		}
		if (LHEMJAPJPEP)
		{
			num ^= LHEMJAPJPEP.GetHashCode();
		}
		if (ALFEOMJDEJL != null)
		{
			num ^= LJDLEPMJMDL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29204u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				AIKCKPBIHFL.AddEntriesFrom(ref NJLELAOLJLP, CFNLJIOINNF);
				break;
			case 40u:
				FKHKJLLHDAL = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				EGGNJHAPOBA = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				LHEMJAPJPEP = NJLELAOLJLP.ReadBool();
				break;
			case 66u:
				if (ALFEOMJDEJL == null)
				{
					LJDLEPMJMDL = new LHLOIAGEOLL();
				}
				NJLELAOLJLP.ReadMessage(LJDLEPMJMDL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		AIKCKPBIHFL.WriteTo(ref PIDKCNDGKEF, CFNLJIOINNF);
		if (FKHKJLLHDAL)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(FKHKJLLHDAL);
		}
		if (EGGNJHAPOBA)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(EGGNJHAPOBA);
		}
		if (LHEMJAPJPEP)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(LHEMJAPJPEP);
		}
		if (ALFEOMJDEJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LJDLEPMJMDL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FKBPCILJKFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!AIKCKPBIHFL.Equals(FAGMGGJEEDO.AIKCKPBIHFL))
		{
			return false;
		}
		if (FKHKJLLHDAL != FAGMGGJEEDO.FKHKJLLHDAL)
		{
			return false;
		}
		if (EGGNJHAPOBA != FAGMGGJEEDO.EGGNJHAPOBA)
		{
			return false;
		}
		if (LHEMJAPJPEP != FAGMGGJEEDO.LHEMJAPJPEP)
		{
			return false;
		}
		if (!object.Equals(LJDLEPMJMDL, FAGMGGJEEDO.LJDLEPMJMDL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FKBPCILJKFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		AIKCKPBIHFL.Add(FAGMGGJEEDO.AIKCKPBIHFL);
		if (FAGMGGJEEDO.FKHKJLLHDAL)
		{
			FKHKJLLHDAL = FAGMGGJEEDO.FKHKJLLHDAL;
		}
		if (FAGMGGJEEDO.EGGNJHAPOBA)
		{
			EGGNJHAPOBA = FAGMGGJEEDO.EGGNJHAPOBA;
		}
		if (FAGMGGJEEDO.LHEMJAPJPEP)
		{
			LHEMJAPJPEP = FAGMGGJEEDO.LHEMJAPJPEP;
		}
		if (FAGMGGJEEDO.ALFEOMJDEJL != null)
		{
			if (ALFEOMJDEJL == null)
			{
				LJDLEPMJMDL = new LHLOIAGEOLL();
			}
			LJDLEPMJMDL.MergeFrom(FAGMGGJEEDO.LJDLEPMJMDL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKBPCILJKFO Clone()
	{
		return new FKBPCILJKFO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKBPCILJKFO(FKBPCILJKFO FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		AIKCKPBIHFL = FAGMGGJEEDO.AIKCKPBIHFL.Clone();
		NANJPINOMEK = FAGMGGJEEDO.NANJPINOMEK;
		IDODJANMLGD = FAGMGGJEEDO.IDODJANMLGD;
		OPFMMENKFAL = FAGMGGJEEDO.OPFMMENKFAL;
		ALFEOMJDEJL = ((FAGMGGJEEDO.ALFEOMJDEJL != null) ? FAGMGGJEEDO.ALFEOMJDEJL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKBPCILJKFO()
	{
	}
}
