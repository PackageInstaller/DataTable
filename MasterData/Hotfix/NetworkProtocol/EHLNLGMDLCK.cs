using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EHLNLGMDLCK : IMessage<EHLNLGMDLCK>, IMessage, IEquatable<EHLNLGMDLCK>, IDeepCloneable<EHLNLGMDLCK>, IBufferMessage
{
	private static readonly MessageParser<EHLNLGMDLCK> MMNJJHHIGGP = new MessageParser<EHLNLGMDLCK>(() => new EHLNLGMDLCK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKGBIMMJFME = 1;

	private static readonly FieldCodec<MHFIKIPKGJJ> JPGGFCGHLMJ = FieldCodec.ForMessage(10u, MHFIKIPKGJJ.IDHIIDONIOL);

	private readonly RepeatedField<MHFIKIPKGJJ> EJLBNPGPJAF = new RepeatedField<MHFIKIPKGJJ>();

	public const int KELJBCJMDGC = 2;

	private static readonly FieldCodec<uint> DICEFFPFAHJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JMLNOHEJNMB = new RepeatedField<uint>();

	public const int ODAMLOHNKGO = 4;

	private static readonly FieldCodec<uint> NKMFBKMFICK = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CJHJAJAKJAK = new RepeatedField<uint>();

	public const int OGPABOCHCEN = 5;

	private static readonly FieldCodec<uint> FHPNCKCPANE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NKGGGPLAANA = new RepeatedField<uint>();

	public const int OPAEOBBPPJD = 6;

	private static readonly FieldCodec<uint> POMKKIPFAGO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OAPIEABJLLD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EHLNLGMDLCK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MHFIKIPKGJJ> BKBOJJGDJMC => EJLBNPGPJAF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IPGIMOAEKGF => JMLNOHEJNMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IDEKMPCEKKL => CJHJAJAKJAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HJDIOPOCJEK => NKGGGPLAANA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JNHCOAGNJCA => OAPIEABJLLD;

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
			case 10u:
				EJLBNPGPJAF.AddEntriesFrom(ref NJLELAOLJLP, JPGGFCGHLMJ);
				break;
			case 16u:
			case 18u:
				JMLNOHEJNMB.AddEntriesFrom(ref NJLELAOLJLP, DICEFFPFAHJ);
				break;
			case 32u:
			case 34u:
				CJHJAJAKJAK.AddEntriesFrom(ref NJLELAOLJLP, NKMFBKMFICK);
				break;
			case 40u:
			case 42u:
				NKGGGPLAANA.AddEntriesFrom(ref NJLELAOLJLP, FHPNCKCPANE);
				break;
			case 48u:
			case 50u:
				OAPIEABJLLD.AddEntriesFrom(ref NJLELAOLJLP, POMKKIPFAGO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHLNLGMDLCK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EJLBNPGPJAF.CalculateSize(JPGGFCGHLMJ);
		num += JMLNOHEJNMB.CalculateSize(DICEFFPFAHJ);
		num += CJHJAJAKJAK.CalculateSize(NKMFBKMFICK);
		num += NKGGGPLAANA.CalculateSize(FHPNCKCPANE);
		num += OAPIEABJLLD.CalculateSize(POMKKIPFAGO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EHLNLGMDLCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EJLBNPGPJAF.Add(FAGMGGJEEDO.EJLBNPGPJAF);
			JMLNOHEJNMB.Add(FAGMGGJEEDO.JMLNOHEJNMB);
			CJHJAJAKJAK.Add(FAGMGGJEEDO.CJHJAJAKJAK);
			NKGGGPLAANA.Add(FAGMGGJEEDO.NKGGGPLAANA);
			OAPIEABJLLD.Add(FAGMGGJEEDO.OAPIEABJLLD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHLNLGMDLCK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EJLBNPGPJAF.WriteTo(ref PIDKCNDGKEF, JPGGFCGHLMJ);
		JMLNOHEJNMB.WriteTo(ref PIDKCNDGKEF, DICEFFPFAHJ);
		CJHJAJAKJAK.WriteTo(ref PIDKCNDGKEF, NKMFBKMFICK);
		NKGGGPLAANA.WriteTo(ref PIDKCNDGKEF, FHPNCKCPANE);
		OAPIEABJLLD.WriteTo(ref PIDKCNDGKEF, POMKKIPFAGO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHLNLGMDLCK Clone()
	{
		return new EHLNLGMDLCK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EHLNLGMDLCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EJLBNPGPJAF.Equals(FAGMGGJEEDO.EJLBNPGPJAF))
		{
			return false;
		}
		if (!JMLNOHEJNMB.Equals(FAGMGGJEEDO.JMLNOHEJNMB))
		{
			return false;
		}
		if (!CJHJAJAKJAK.Equals(FAGMGGJEEDO.CJHJAJAKJAK))
		{
			return false;
		}
		if (!NKGGGPLAANA.Equals(FAGMGGJEEDO.NKGGGPLAANA))
		{
			return false;
		}
		if (!OAPIEABJLLD.Equals(FAGMGGJEEDO.OAPIEABJLLD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHLNLGMDLCK(EHLNLGMDLCK FAGMGGJEEDO)
		: this()
	{
		EJLBNPGPJAF = FAGMGGJEEDO.EJLBNPGPJAF.Clone();
		JMLNOHEJNMB = FAGMGGJEEDO.JMLNOHEJNMB.Clone();
		CJHJAJAKJAK = FAGMGGJEEDO.CJHJAJAKJAK.Clone();
		NKGGGPLAANA = FAGMGGJEEDO.NKGGGPLAANA.Clone();
		OAPIEABJLLD = FAGMGGJEEDO.OAPIEABJLLD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EJLBNPGPJAF.GetHashCode();
		num ^= JMLNOHEJNMB.GetHashCode();
		num ^= CJHJAJAKJAK.GetHashCode();
		num ^= NKGGGPLAANA.GetHashCode();
		num ^= OAPIEABJLLD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
