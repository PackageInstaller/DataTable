using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HAMDIOKCGCD : IMessage<HAMDIOKCGCD>, IMessage, IEquatable<HAMDIOKCGCD>, IDeepCloneable<HAMDIOKCGCD>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class MGHPCLGPFBN
	{
		public enum JJENNNJELAG
		{
			[OriginalName("Phase_None")]
			None,
			[OriginalName("Phase_Difficulty")]
			Difficulty,
			[OriginalName("Phase_Sect")]
			Sect,
			[OriginalName("Phase_Gun")]
			Gun,
			[OriginalName("Phase_Chip")]
			Chip,
			[OriginalName("Phase_Precious")]
			Precious,
			[OriginalName("Phase_ConfirmStart")]
			ConfirmStart,
			[OriginalName("Phase_Started")]
			Started
		}
	}

	private static readonly MessageParser<HAMDIOKCGCD> MMNJJHHIGGP = new MessageParser<HAMDIOKCGCD>(() => new HAMDIOKCGCD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLGLBLBPFNP = 1;

	private uint HLOHLCDGMDN;

	public const int CHKPECBFFDL = 2;

	private static readonly FieldCodec<uint> BPKKHBJELEE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AHNBAFFDFJA = new RepeatedField<uint>();

	public const int PNMCJNAFGCM = 3;

	private uint NLKGJLCCJJF;

	public const int CFLEHIOMHBP = 4;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	public const int HCKMMDDBIHL = 5;

	private static readonly FieldCodec<uint> CEECAEOBBGD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BPCJLCOEIAC = new RepeatedField<uint>();

	public const int JONBPFEFCKM = 6;

	private static readonly FieldCodec<uint> AOGBBHHLKMJ = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> DCHIBMCDAPN = new RepeatedField<uint>();

	public const int OANJDNCLLAM = 7;

	private MGHPCLGPFBN.JJENNNJELAG PHNGNDPCFFA;

	public const int CAJMBBJJOGA = 8;

	private bool LMHHMDMOKHO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HAMDIOKCGCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NNKDMPDBBEI => AHNBAFFDFJA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHOGJINJJFJ
	{
		get
		{
			return NLKGJLCCJJF;
		}
		set
		{
			NLKGJLCCJJF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GOMHKPGCFHA => BPCJLCOEIAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BPIJLMNOCNF => DCHIBMCDAPN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGHPCLGPFBN.JJENNNJELAG APDEAGJFCDI
	{
		get
		{
			return PHNGNDPCFFA;
		}
		set
		{
			PHNGNDPCFFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AGFLKDLHECK
	{
		get
		{
			return LMHHMDMOKHO;
		}
		set
		{
			LMHHMDMOKHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HAMDIOKCGCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!AHNBAFFDFJA.Equals(FAGMGGJEEDO.AHNBAFFDFJA))
		{
			return false;
		}
		if (HHOGJINJJFJ != FAGMGGJEEDO.HHOGJINJJFJ)
		{
			return false;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		if (!BPCJLCOEIAC.Equals(FAGMGGJEEDO.BPCJLCOEIAC))
		{
			return false;
		}
		if (!DCHIBMCDAPN.Equals(FAGMGGJEEDO.DCHIBMCDAPN))
		{
			return false;
		}
		if (APDEAGJFCDI != FAGMGGJEEDO.APDEAGJFCDI)
		{
			return false;
		}
		if (AGFLKDLHECK != FAGMGGJEEDO.AGFLKDLHECK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		AHNBAFFDFJA.WriteTo(ref PIDKCNDGKEF, BPKKHBJELEE);
		if (HHOGJINJJFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HHOGJINJJFJ);
		}
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		BPCJLCOEIAC.WriteTo(ref PIDKCNDGKEF, CEECAEOBBGD);
		DCHIBMCDAPN.WriteTo(ref PIDKCNDGKEF, AOGBBHHLKMJ);
		if (APDEAGJFCDI != MGHPCLGPFBN.JJENNNJELAG.None)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)APDEAGJFCDI);
		}
		if (AGFLKDLHECK)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(AGFLKDLHECK);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HAMDIOKCGCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			AHNBAFFDFJA.Add(FAGMGGJEEDO.AHNBAFFDFJA);
			if (FAGMGGJEEDO.HHOGJINJJFJ != 0)
			{
				HHOGJINJJFJ = FAGMGGJEEDO.HHOGJINJJFJ;
			}
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
			BPCJLCOEIAC.Add(FAGMGGJEEDO.BPCJLCOEIAC);
			DCHIBMCDAPN.Add(FAGMGGJEEDO.DCHIBMCDAPN);
			if (FAGMGGJEEDO.APDEAGJFCDI != MGHPCLGPFBN.JJENNNJELAG.None)
			{
				APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
			}
			if (FAGMGGJEEDO.AGFLKDLHECK)
			{
				AGFLKDLHECK = FAGMGGJEEDO.AGFLKDLHECK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				AHNBAFFDFJA.AddEntriesFrom(ref NJLELAOLJLP, BPKKHBJELEE);
				break;
			case 24u:
				HHOGJINJJFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			case 40u:
			case 42u:
				BPCJLCOEIAC.AddEntriesFrom(ref NJLELAOLJLP, CEECAEOBBGD);
				break;
			case 48u:
			case 50u:
				DCHIBMCDAPN.AddEntriesFrom(ref NJLELAOLJLP, AOGBBHHLKMJ);
				break;
			case 56u:
				APDEAGJFCDI = (MGHPCLGPFBN.JJENNNJELAG)NJLELAOLJLP.ReadEnum();
				break;
			case 64u:
				AGFLKDLHECK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= AHNBAFFDFJA.GetHashCode();
		if (HHOGJINJJFJ != 0)
		{
			num ^= HHOGJINJJFJ.GetHashCode();
		}
		num ^= LCHJDJJBNME.GetHashCode();
		num ^= BPCJLCOEIAC.GetHashCode();
		num ^= DCHIBMCDAPN.GetHashCode();
		if (APDEAGJFCDI != MGHPCLGPFBN.JJENNNJELAG.None)
		{
			num ^= APDEAGJFCDI.GetHashCode();
		}
		if (AGFLKDLHECK)
		{
			num ^= AGFLKDLHECK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAMDIOKCGCD(HAMDIOKCGCD FAGMGGJEEDO)
		: this()
	{
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		AHNBAFFDFJA = FAGMGGJEEDO.AHNBAFFDFJA.Clone();
		NLKGJLCCJJF = FAGMGGJEEDO.NLKGJLCCJJF;
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		BPCJLCOEIAC = FAGMGGJEEDO.BPCJLCOEIAC.Clone();
		DCHIBMCDAPN = FAGMGGJEEDO.DCHIBMCDAPN.Clone();
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
		LMHHMDMOKHO = FAGMGGJEEDO.LMHHMDMOKHO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAMDIOKCGCD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAMDIOKCGCD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		num += AHNBAFFDFJA.CalculateSize(BPKKHBJELEE);
		if (HHOGJINJJFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHOGJINJJFJ);
		}
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		num += BPCJLCOEIAC.CalculateSize(CEECAEOBBGD);
		num += DCHIBMCDAPN.CalculateSize(AOGBBHHLKMJ);
		if (APDEAGJFCDI != MGHPCLGPFBN.JJENNNJELAG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)APDEAGJFCDI);
		}
		if (AGFLKDLHECK)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAMDIOKCGCD Clone()
	{
		return new HAMDIOKCGCD(this);
	}
}
