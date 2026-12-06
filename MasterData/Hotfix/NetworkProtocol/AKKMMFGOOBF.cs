using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AKKMMFGOOBF : IMessage<AKKMMFGOOBF>, IMessage, IEquatable<AKKMMFGOOBF>, IDeepCloneable<AKKMMFGOOBF>, IBufferMessage
{
	private static readonly MessageParser<AKKMMFGOOBF> MMNJJHHIGGP = new MessageParser<AKKMMFGOOBF>(() => new AKKMMFGOOBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECPPNNEBCAH = 1;

	private static readonly FieldCodec<uint> OCPMLLNNEJL = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GILMMLLDLEM = new RepeatedField<uint>();

	public const int PHHBFAOOFFL = 2;

	private static readonly FieldCodec<uint> ALJCCNBGOEC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HEOKECLBJJA = new RepeatedField<uint>();

	public const int IEHAPHNNPHE = 3;

	private static readonly FieldCodec<uint> NIJECHMBCCO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MCJNHBJLIMJ = new RepeatedField<uint>();

	public const int PPKCLCEKKPK = 4;

	private static readonly FieldCodec<uint> LFEBEJKPLAB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> NDLJLMHKIKI = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AKKMMFGOOBF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(106);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NBGKOOHNAFJ => GILMMLLDLEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EJEHBIOLHKP => HEOKECLBJJA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MCJHDLOJECD => MCJNHBJLIMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DBJEDKIGJHC => NDLJLMHKIKI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GILMMLLDLEM.GetHashCode();
		num ^= HEOKECLBJJA.GetHashCode();
		num ^= MCJNHBJLIMJ.GetHashCode();
		num ^= NDLJLMHKIKI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKKMMFGOOBF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKKMMFGOOBF Clone()
	{
		return new AKKMMFGOOBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AKKMMFGOOBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GILMMLLDLEM.Add(FAGMGGJEEDO.GILMMLLDLEM);
			HEOKECLBJJA.Add(FAGMGGJEEDO.HEOKECLBJJA);
			MCJNHBJLIMJ.Add(FAGMGGJEEDO.MCJNHBJLIMJ);
			NDLJLMHKIKI.Add(FAGMGGJEEDO.NDLJLMHKIKI);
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
			case 10u:
				GILMMLLDLEM.AddEntriesFrom(ref NJLELAOLJLP, OCPMLLNNEJL);
				break;
			case 16u:
			case 18u:
				HEOKECLBJJA.AddEntriesFrom(ref NJLELAOLJLP, ALJCCNBGOEC);
				break;
			case 24u:
			case 26u:
				MCJNHBJLIMJ.AddEntriesFrom(ref NJLELAOLJLP, NIJECHMBCCO);
				break;
			case 32u:
			case 34u:
				NDLJLMHKIKI.AddEntriesFrom(ref NJLELAOLJLP, LFEBEJKPLAB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GILMMLLDLEM.CalculateSize(OCPMLLNNEJL);
		num += HEOKECLBJJA.CalculateSize(ALJCCNBGOEC);
		num += MCJNHBJLIMJ.CalculateSize(NIJECHMBCCO);
		num += NDLJLMHKIKI.CalculateSize(LFEBEJKPLAB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GILMMLLDLEM.WriteTo(ref PIDKCNDGKEF, OCPMLLNNEJL);
		HEOKECLBJJA.WriteTo(ref PIDKCNDGKEF, ALJCCNBGOEC);
		MCJNHBJLIMJ.WriteTo(ref PIDKCNDGKEF, NIJECHMBCCO);
		NDLJLMHKIKI.WriteTo(ref PIDKCNDGKEF, LFEBEJKPLAB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKKMMFGOOBF(AKKMMFGOOBF FAGMGGJEEDO)
		: this()
	{
		GILMMLLDLEM = FAGMGGJEEDO.GILMMLLDLEM.Clone();
		HEOKECLBJJA = FAGMGGJEEDO.HEOKECLBJJA.Clone();
		MCJNHBJLIMJ = FAGMGGJEEDO.MCJNHBJLIMJ.Clone();
		NDLJLMHKIKI = FAGMGGJEEDO.NDLJLMHKIKI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKKMMFGOOBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AKKMMFGOOBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GILMMLLDLEM.Equals(FAGMGGJEEDO.GILMMLLDLEM))
		{
			return false;
		}
		if (!HEOKECLBJJA.Equals(FAGMGGJEEDO.HEOKECLBJJA))
		{
			return false;
		}
		if (!MCJNHBJLIMJ.Equals(FAGMGGJEEDO.MCJNHBJLIMJ))
		{
			return false;
		}
		if (!NDLJLMHKIKI.Equals(FAGMGGJEEDO.NDLJLMHKIKI))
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
