using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FLCDGBIOPLE : IMessage<FLCDGBIOPLE>, IMessage, IEquatable<FLCDGBIOPLE>, IDeepCloneable<FLCDGBIOPLE>, IBufferMessage
{
	private static readonly MessageParser<FLCDGBIOPLE> MMNJJHHIGGP = new MessageParser<FLCDGBIOPLE>(() => new FLCDGBIOPLE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MAMFKCKFHJJ = 1;

	private static readonly MapField<uint, uint>.Codec PLJLBMKKLNK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> OECCGEDNEKK = new MapField<uint, uint>();

	public const int KKOMPCNADMC = 2;

	private static readonly MapField<uint, uint>.Codec GJBOIBHLCMH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> GBMIEMFFMLF = new MapField<uint, uint>();

	public const int NLLAPKGHFLA = 3;

	private static readonly MapField<uint, PGBKJMJHMEG>.Codec JKJKIOIGJKO = new MapField<uint, PGBKJMJHMEG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PGBKJMJHMEG.IDHIIDONIOL), 26u);

	private readonly MapField<uint, PGBKJMJHMEG> CHBKCMGIAAO = new MapField<uint, PGBKJMJHMEG>();

	public const int AHGAKNPNDIJ = 4;

	private static readonly MapField<uint, bool>.Codec EACFCIAEILD = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> ADDOLHLOPGI = new MapField<uint, bool>();

	public const int JBBNELFAOCD = 5;

	private static readonly MapField<uint, bool>.Codec OLMFPLOJOJM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> PCCIPLFDMHM = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FLCDGBIOPLE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> DJCEIIBKGOG => OECCGEDNEKK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JEOOIECEMAO => GBMIEMFFMLF;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PGBKJMJHMEG> AIAKJLOKFKK => CHBKCMGIAAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> EAAIDKKKMOK => ADDOLHLOPGI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> GCEELAKMJGI => PCCIPLFDMHM;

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
				OECCGEDNEKK.AddEntriesFrom(ref NJLELAOLJLP, PLJLBMKKLNK);
				break;
			case 18u:
				GBMIEMFFMLF.AddEntriesFrom(ref NJLELAOLJLP, GJBOIBHLCMH);
				break;
			case 26u:
				CHBKCMGIAAO.AddEntriesFrom(ref NJLELAOLJLP, JKJKIOIGJKO);
				break;
			case 34u:
				ADDOLHLOPGI.AddEntriesFrom(ref NJLELAOLJLP, EACFCIAEILD);
				break;
			case 42u:
				PCCIPLFDMHM.AddEntriesFrom(ref NJLELAOLJLP, OLMFPLOJOJM);
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OECCGEDNEKK.WriteTo(ref PIDKCNDGKEF, PLJLBMKKLNK);
		GBMIEMFFMLF.WriteTo(ref PIDKCNDGKEF, GJBOIBHLCMH);
		CHBKCMGIAAO.WriteTo(ref PIDKCNDGKEF, JKJKIOIGJKO);
		ADDOLHLOPGI.WriteTo(ref PIDKCNDGKEF, EACFCIAEILD);
		PCCIPLFDMHM.WriteTo(ref PIDKCNDGKEF, OLMFPLOJOJM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLCDGBIOPLE(FLCDGBIOPLE FAGMGGJEEDO)
		: this()
	{
		OECCGEDNEKK = FAGMGGJEEDO.OECCGEDNEKK.Clone();
		GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF.Clone();
		CHBKCMGIAAO = FAGMGGJEEDO.CHBKCMGIAAO.Clone();
		ADDOLHLOPGI = FAGMGGJEEDO.ADDOLHLOPGI.Clone();
		PCCIPLFDMHM = FAGMGGJEEDO.PCCIPLFDMHM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FLCDGBIOPLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OECCGEDNEKK.Add(FAGMGGJEEDO.OECCGEDNEKK);
			GBMIEMFFMLF.Add(FAGMGGJEEDO.GBMIEMFFMLF);
			CHBKCMGIAAO.Add(FAGMGGJEEDO.CHBKCMGIAAO);
			ADDOLHLOPGI.Add(FAGMGGJEEDO.ADDOLHLOPGI);
			PCCIPLFDMHM.Add(FAGMGGJEEDO.PCCIPLFDMHM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OECCGEDNEKK.CalculateSize(PLJLBMKKLNK);
		num += GBMIEMFFMLF.CalculateSize(GJBOIBHLCMH);
		num += CHBKCMGIAAO.CalculateSize(JKJKIOIGJKO);
		num += ADDOLHLOPGI.CalculateSize(EACFCIAEILD);
		num += PCCIPLFDMHM.CalculateSize(OLMFPLOJOJM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FLCDGBIOPLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DJCEIIBKGOG.Equals(FAGMGGJEEDO.DJCEIIBKGOG))
		{
			return false;
		}
		if (!JEOOIECEMAO.Equals(FAGMGGJEEDO.JEOOIECEMAO))
		{
			return false;
		}
		if (!AIAKJLOKFKK.Equals(FAGMGGJEEDO.AIAKJLOKFKK))
		{
			return false;
		}
		if (!EAAIDKKKMOK.Equals(FAGMGGJEEDO.EAAIDKKKMOK))
		{
			return false;
		}
		if (!GCEELAKMJGI.Equals(FAGMGGJEEDO.GCEELAKMJGI))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLCDGBIOPLE Clone()
	{
		return new FLCDGBIOPLE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLCDGBIOPLE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLCDGBIOPLE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DJCEIIBKGOG.GetHashCode();
		num ^= JEOOIECEMAO.GetHashCode();
		num ^= AIAKJLOKFKK.GetHashCode();
		num ^= EAAIDKKKMOK.GetHashCode();
		num ^= GCEELAKMJGI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
