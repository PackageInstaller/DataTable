using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LGNAPJJOONK : IMessage<LGNAPJJOONK>, IMessage, IEquatable<LGNAPJJOONK>, IDeepCloneable<LGNAPJJOONK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LGNAPJJOONK> MMNJJHHIGGP = new MessageParser<LGNAPJJOONK>(() => new LGNAPJJOONK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int JFCJNGHFEIH = 2;

	private uint HACMNCHHEEC;

	public const int JHNFLJGMLJN = 3;

	private uint OCCELBOOKHD;

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	public const int KNNJDAMHEAA = 5;

	private static readonly MapField<uint, uint>.Codec KGBFCOGPLPI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> ALCPMOPEMEJ = new MapField<uint, uint>();

	public const int AGOGJFAJEPL = 6;

	private static readonly MapField<uint, uint>.Codec EAJMLBCGBFE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> OFILFGFIOOE = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LGNAPJJOONK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(98);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJHJPAEOLMP
	{
		get
		{
			return HACMNCHHEEC;
		}
		set
		{
			HACMNCHHEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OJBEPKNKBBD => ALCPMOPEMEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CBIMAIIILPB => OFILFGFIOOE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGNAPJJOONK(LGNAPJJOONK FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		HACMNCHHEEC = FAGMGGJEEDO.HACMNCHHEEC;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		ALCPMOPEMEJ = FAGMGGJEEDO.ALCPMOPEMEJ.Clone();
		OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21765u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LGNAPJJOONK FAGMGGJEEDO)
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
		if (MJHJPAEOLMP != FAGMGGJEEDO.MJHJPAEOLMP)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!OJBEPKNKBBD.Equals(FAGMGGJEEDO.OJBEPKNKBBD))
		{
			return false;
		}
		if (!CBIMAIIILPB.Equals(FAGMGGJEEDO.CBIMAIIILPB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (MJHJPAEOLMP != 0)
		{
			num ^= MJHJPAEOLMP.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= OJBEPKNKBBD.GetHashCode();
		num ^= CBIMAIIILPB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGNAPJJOONK()
	{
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
		if (MJHJPAEOLMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJHJPAEOLMP);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += ALCPMOPEMEJ.CalculateSize(KGBFCOGPLPI);
		num += OFILFGFIOOE.CalculateSize(EAJMLBCGBFE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LGNAPJJOONK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.MJHJPAEOLMP != 0)
			{
				MJHJPAEOLMP = FAGMGGJEEDO.MJHJPAEOLMP;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			ALCPMOPEMEJ.Add(FAGMGGJEEDO.ALCPMOPEMEJ);
			OFILFGFIOOE.Add(FAGMGGJEEDO.OFILFGFIOOE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGNAPJJOONK Clone()
	{
		return new LGNAPJJOONK(this);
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
		if (MJHJPAEOLMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJHJPAEOLMP);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		ALCPMOPEMEJ.WriteTo(ref PIDKCNDGKEF, KGBFCOGPLPI);
		OFILFGFIOOE.WriteTo(ref PIDKCNDGKEF, EAJMLBCGBFE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGNAPJJOONK);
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
				MJHJPAEOLMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ALCPMOPEMEJ.AddEntriesFrom(ref NJLELAOLJLP, KGBFCOGPLPI);
				break;
			case 50u:
				OFILFGFIOOE.AddEntriesFrom(ref NJLELAOLJLP, EAJMLBCGBFE);
				break;
			}
		}
	}
}
