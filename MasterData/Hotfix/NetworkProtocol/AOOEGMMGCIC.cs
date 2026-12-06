using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AOOEGMMGCIC : IMessage<AOOEGMMGCIC>, IMessage, IEquatable<AOOEGMMGCIC>, IDeepCloneable<AOOEGMMGCIC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AOOEGMMGCIC> MMNJJHHIGGP = new MessageParser<AOOEGMMGCIC>(() => new AOOEGMMGCIC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int BNKKNAFEJLO = 2;

	private uint ICFBKCJAPOK;

	public const int CEEFFCKGLHA = 3;

	private static readonly FieldCodec<uint> KPJCGDOGPJG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HELKKDEMAKN = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AOOEGMMGCIC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeV2Reflection.Descriptor.MessageTypes.get_Item(8);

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
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BNJDFMEJPJJ => HELKKDEMAKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOOEGMMGCIC(AOOEGMMGCIC FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		HELKKDEMAKN = FAGMGGJEEDO.HELKKDEMAKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOOEGMMGCIC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		HELKKDEMAKN.WriteTo(ref PIDKCNDGKEF, KPJCGDOGPJG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23148u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOOEGMMGCIC()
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HELKKDEMAKN.AddEntriesFrom(ref NJLELAOLJLP, KPJCGDOGPJG);
				break;
			}
		}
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
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		num ^= HELKKDEMAKN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOOEGMMGCIC Clone()
	{
		return new AOOEGMMGCIC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AOOEGMMGCIC FAGMGGJEEDO)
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
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (!HELKKDEMAKN.Equals(FAGMGGJEEDO.HELKKDEMAKN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		num += HELKKDEMAKN.CalculateSize(KPJCGDOGPJG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AOOEGMMGCIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			HELKKDEMAKN.Add(FAGMGGJEEDO.HELKKDEMAKN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
