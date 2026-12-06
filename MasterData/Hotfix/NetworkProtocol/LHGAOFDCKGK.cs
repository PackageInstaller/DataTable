using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHGAOFDCKGK : IMessage<LHGAOFDCKGK>, IMessage, IEquatable<LHGAOFDCKGK>, IDeepCloneable<LHGAOFDCKGK>, IBufferMessage
{
	private static readonly MessageParser<LHGAOFDCKGK> MMNJJHHIGGP = new MessageParser<LHGAOFDCKGK>(() => new LHGAOFDCKGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JAIPMFKJLHG = 1;

	private uint ABJCENBIBJF;

	public const int NECFDMBBPPM = 2;

	private uint JDJOFDHJGNP;

	public const int BKFIFILODJO = 3;

	private static readonly FieldCodec<uint> KBGLCGLOLFL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LAOEPJEHGHH = new RepeatedField<uint>();

	public const int AICNPHGAJLJ = 4;

	private static readonly FieldCodec<uint> MCBBAEFMOFP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HGHHPBBMHOG = new RepeatedField<uint>();

	public const int HEBLFAHMAKP = 5;

	private static readonly FieldCodec<uint> CMMDNDBGIBO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BADAGCHOFGA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHGAOFDCKGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KONOAELJELG
	{
		get
		{
			return ABJCENBIBJF;
		}
		set
		{
			ABJCENBIBJF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GANBPFDDHCE
	{
		get
		{
			return JDJOFDHJGNP;
		}
		set
		{
			JDJOFDHJGNP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AKIBNHMDLIK => LAOEPJEHGHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BMDAHIJGKGP => HGHHPBBMHOG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CGJPCDKLNKH => BADAGCHOFGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KONOAELJELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KONOAELJELG);
		}
		if (GANBPFDDHCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GANBPFDDHCE);
		}
		LAOEPJEHGHH.WriteTo(ref PIDKCNDGKEF, KBGLCGLOLFL);
		HGHHPBBMHOG.WriteTo(ref PIDKCNDGKEF, MCBBAEFMOFP);
		BADAGCHOFGA.WriteTo(ref PIDKCNDGKEF, CMMDNDBGIBO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHGAOFDCKGK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHGAOFDCKGK Clone()
	{
		return new LHGAOFDCKGK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHGAOFDCKGK(LHGAOFDCKGK FAGMGGJEEDO)
		: this()
	{
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		JDJOFDHJGNP = FAGMGGJEEDO.JDJOFDHJGNP;
		LAOEPJEHGHH = FAGMGGJEEDO.LAOEPJEHGHH.Clone();
		HGHHPBBMHOG = FAGMGGJEEDO.HGHHPBBMHOG.Clone();
		BADAGCHOFGA = FAGMGGJEEDO.BADAGCHOFGA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KONOAELJELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KONOAELJELG);
		}
		if (GANBPFDDHCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GANBPFDDHCE);
		}
		num += LAOEPJEHGHH.CalculateSize(KBGLCGLOLFL);
		num += HGHHPBBMHOG.CalculateSize(MCBBAEFMOFP);
		num += BADAGCHOFGA.CalculateSize(CMMDNDBGIBO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				KONOAELJELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GANBPFDDHCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LAOEPJEHGHH.AddEntriesFrom(ref NJLELAOLJLP, KBGLCGLOLFL);
				break;
			case 32u:
			case 34u:
				HGHHPBBMHOG.AddEntriesFrom(ref NJLELAOLJLP, MCBBAEFMOFP);
				break;
			case 40u:
			case 42u:
				BADAGCHOFGA.AddEntriesFrom(ref NJLELAOLJLP, CMMDNDBGIBO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LHGAOFDCKGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KONOAELJELG != 0)
			{
				KONOAELJELG = FAGMGGJEEDO.KONOAELJELG;
			}
			if (FAGMGGJEEDO.GANBPFDDHCE != 0)
			{
				GANBPFDDHCE = FAGMGGJEEDO.GANBPFDDHCE;
			}
			LAOEPJEHGHH.Add(FAGMGGJEEDO.LAOEPJEHGHH);
			HGHHPBBMHOG.Add(FAGMGGJEEDO.HGHHPBBMHOG);
			BADAGCHOFGA.Add(FAGMGGJEEDO.BADAGCHOFGA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public LHGAOFDCKGK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KONOAELJELG != 0)
		{
			num ^= KONOAELJELG.GetHashCode();
		}
		if (GANBPFDDHCE != 0)
		{
			num ^= GANBPFDDHCE.GetHashCode();
		}
		num ^= LAOEPJEHGHH.GetHashCode();
		num ^= HGHHPBBMHOG.GetHashCode();
		num ^= BADAGCHOFGA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHGAOFDCKGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KONOAELJELG != FAGMGGJEEDO.KONOAELJELG)
		{
			return false;
		}
		if (GANBPFDDHCE != FAGMGGJEEDO.GANBPFDDHCE)
		{
			return false;
		}
		if (!LAOEPJEHGHH.Equals(FAGMGGJEEDO.LAOEPJEHGHH))
		{
			return false;
		}
		if (!HGHHPBBMHOG.Equals(FAGMGGJEEDO.HGHHPBBMHOG))
		{
			return false;
		}
		if (!BADAGCHOFGA.Equals(FAGMGGJEEDO.BADAGCHOFGA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
