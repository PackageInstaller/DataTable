using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHDEOGFAJEI : IMessage<LHDEOGFAJEI>, IMessage, IEquatable<LHDEOGFAJEI>, IDeepCloneable<LHDEOGFAJEI>, IBufferMessage
{
	private static readonly MessageParser<LHDEOGFAJEI> MMNJJHHIGGP = new MessageParser<LHDEOGFAJEI>(() => new LHDEOGFAJEI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FEJLKMJPEIB = 1;

	private static readonly MapField<uint, bool>.Codec KCEPGDMGAJL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> GNGGOHAJDLL = new MapField<uint, bool>();

	public const int KPCJANDPJPA = 2;

	private static readonly MapField<uint, PHLLHIOEKEE>.Codec IMGMNKKHEJB = new MapField<uint, PHLLHIOEKEE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PHLLHIOEKEE.IDHIIDONIOL), 18u);

	private readonly MapField<uint, PHLLHIOEKEE> BAJAPEPBOLL = new MapField<uint, PHLLHIOEKEE>();

	public const int CDDAOINBDLP = 3;

	private static readonly MapField<uint, PHLLHIOEKEE>.Codec NBAKCJEBFBF = new MapField<uint, PHLLHIOEKEE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PHLLHIOEKEE.IDHIIDONIOL), 26u);

	private readonly MapField<uint, PHLLHIOEKEE> PPOIDLEOBAJ = new MapField<uint, PHLLHIOEKEE>();

	public const int PLFJNGDNNKK = 4;

	private static readonly FieldCodec<uint> OBLHFPHALCP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AKNMKJBIIAG = new RepeatedField<uint>();

	public const int GOGBOODFDBB = 5;

	private static readonly FieldCodec<uint> FMEDNFFFPDA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IADJBALAKDD = new RepeatedField<uint>();

	public const int KIIGPBGDFKK = 6;

	private static readonly FieldCodec<uint> DJGNEGKHCPK = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> CPKDAFOFIHK = new RepeatedField<uint>();

	public const int LEMHBNANHGC = 7;

	private static readonly FieldCodec<uint> FFNMFIOBDMB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> OMFAHNJAJBG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHDEOGFAJEI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> NPBCDFCGMHO => GNGGOHAJDLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PHLLHIOEKEE> HHKKPMPJPNG => BAJAPEPBOLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PHLLHIOEKEE> NAEOGHNJAFC => PPOIDLEOBAJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PFJDPKLMFBG => AKNMKJBIIAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OOPLNNCGHJD => IADJBALAKDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JCMFPABFIDI => CPKDAFOFIHK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BDDPEOPODPE => OMFAHNJAJBG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHDEOGFAJEI Clone()
	{
		return new LHDEOGFAJEI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHDEOGFAJEI(LHDEOGFAJEI FAGMGGJEEDO)
		: this()
	{
		GNGGOHAJDLL = FAGMGGJEEDO.GNGGOHAJDLL.Clone();
		BAJAPEPBOLL = FAGMGGJEEDO.BAJAPEPBOLL.Clone();
		PPOIDLEOBAJ = FAGMGGJEEDO.PPOIDLEOBAJ.Clone();
		AKNMKJBIIAG = FAGMGGJEEDO.AKNMKJBIIAG.Clone();
		IADJBALAKDD = FAGMGGJEEDO.IADJBALAKDD.Clone();
		CPKDAFOFIHK = FAGMGGJEEDO.CPKDAFOFIHK.Clone();
		OMFAHNJAJBG = FAGMGGJEEDO.OMFAHNJAJBG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GNGGOHAJDLL.WriteTo(ref PIDKCNDGKEF, KCEPGDMGAJL);
		BAJAPEPBOLL.WriteTo(ref PIDKCNDGKEF, IMGMNKKHEJB);
		PPOIDLEOBAJ.WriteTo(ref PIDKCNDGKEF, NBAKCJEBFBF);
		AKNMKJBIIAG.WriteTo(ref PIDKCNDGKEF, OBLHFPHALCP);
		IADJBALAKDD.WriteTo(ref PIDKCNDGKEF, FMEDNFFFPDA);
		CPKDAFOFIHK.WriteTo(ref PIDKCNDGKEF, DJGNEGKHCPK);
		OMFAHNJAJBG.WriteTo(ref PIDKCNDGKEF, FFNMFIOBDMB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHDEOGFAJEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NPBCDFCGMHO.Equals(FAGMGGJEEDO.NPBCDFCGMHO))
		{
			return false;
		}
		if (!HHKKPMPJPNG.Equals(FAGMGGJEEDO.HHKKPMPJPNG))
		{
			return false;
		}
		if (!NAEOGHNJAFC.Equals(FAGMGGJEEDO.NAEOGHNJAFC))
		{
			return false;
		}
		if (!AKNMKJBIIAG.Equals(FAGMGGJEEDO.AKNMKJBIIAG))
		{
			return false;
		}
		if (!IADJBALAKDD.Equals(FAGMGGJEEDO.IADJBALAKDD))
		{
			return false;
		}
		if (!CPKDAFOFIHK.Equals(FAGMGGJEEDO.CPKDAFOFIHK))
		{
			return false;
		}
		if (!OMFAHNJAJBG.Equals(FAGMGGJEEDO.OMFAHNJAJBG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				GNGGOHAJDLL.AddEntriesFrom(ref NJLELAOLJLP, KCEPGDMGAJL);
				break;
			case 18u:
				BAJAPEPBOLL.AddEntriesFrom(ref NJLELAOLJLP, IMGMNKKHEJB);
				break;
			case 26u:
				PPOIDLEOBAJ.AddEntriesFrom(ref NJLELAOLJLP, NBAKCJEBFBF);
				break;
			case 32u:
			case 34u:
				AKNMKJBIIAG.AddEntriesFrom(ref NJLELAOLJLP, OBLHFPHALCP);
				break;
			case 40u:
			case 42u:
				IADJBALAKDD.AddEntriesFrom(ref NJLELAOLJLP, FMEDNFFFPDA);
				break;
			case 48u:
			case 50u:
				CPKDAFOFIHK.AddEntriesFrom(ref NJLELAOLJLP, DJGNEGKHCPK);
				break;
			case 56u:
			case 58u:
				OMFAHNJAJBG.AddEntriesFrom(ref NJLELAOLJLP, FFNMFIOBDMB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHDEOGFAJEI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LHDEOGFAJEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GNGGOHAJDLL.Add(FAGMGGJEEDO.GNGGOHAJDLL);
			BAJAPEPBOLL.Add(FAGMGGJEEDO.BAJAPEPBOLL);
			PPOIDLEOBAJ.Add(FAGMGGJEEDO.PPOIDLEOBAJ);
			AKNMKJBIIAG.Add(FAGMGGJEEDO.AKNMKJBIIAG);
			IADJBALAKDD.Add(FAGMGGJEEDO.IADJBALAKDD);
			CPKDAFOFIHK.Add(FAGMGGJEEDO.CPKDAFOFIHK);
			OMFAHNJAJBG.Add(FAGMGGJEEDO.OMFAHNJAJBG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GNGGOHAJDLL.CalculateSize(KCEPGDMGAJL);
		num += BAJAPEPBOLL.CalculateSize(IMGMNKKHEJB);
		num += PPOIDLEOBAJ.CalculateSize(NBAKCJEBFBF);
		num += AKNMKJBIIAG.CalculateSize(OBLHFPHALCP);
		num += IADJBALAKDD.CalculateSize(FMEDNFFFPDA);
		num += CPKDAFOFIHK.CalculateSize(DJGNEGKHCPK);
		num += OMFAHNJAJBG.CalculateSize(FFNMFIOBDMB);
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
		num ^= NPBCDFCGMHO.GetHashCode();
		num ^= HHKKPMPJPNG.GetHashCode();
		num ^= NAEOGHNJAFC.GetHashCode();
		num ^= AKNMKJBIIAG.GetHashCode();
		num ^= IADJBALAKDD.GetHashCode();
		num ^= CPKDAFOFIHK.GetHashCode();
		num ^= OMFAHNJAJBG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHDEOGFAJEI()
	{
	}
}
