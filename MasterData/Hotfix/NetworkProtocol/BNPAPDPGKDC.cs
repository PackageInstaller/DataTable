using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BNPAPDPGKDC : IMessage<BNPAPDPGKDC>, IMessage, IEquatable<BNPAPDPGKDC>, IDeepCloneable<BNPAPDPGKDC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BNPAPDPGKDC> MMNJJHHIGGP = new MessageParser<BNPAPDPGKDC>(() => new BNPAPDPGKDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int JCJOABIDPPM = 2;

	private uint ILKIBLGFBHE;

	public const int HHCEJBMCGII = 3;

	private static readonly FieldCodec<uint> LNPJBIHDLMB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CNENAJGKAFI = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BNPAPDPGKDC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FCHJBJPJHMK => CNENAJGKAFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNPAPDPGKDC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BNPAPDPGKDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
			{
				DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
			}
			CNENAJGKAFI.Add(FAGMGGJEEDO.CNENAJGKAFI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		num ^= CNENAJGKAFI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNPAPDPGKDC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BNPAPDPGKDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (!CNENAJGKAFI.Equals(FAGMGGJEEDO.CNENAJGKAFI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				CNENAJGKAFI.AddEntriesFrom(ref NJLELAOLJLP, LNPJBIHDLMB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNPAPDPGKDC Clone()
	{
		return new BNPAPDPGKDC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		CNENAJGKAFI.WriteTo(ref PIDKCNDGKEF, LNPJBIHDLMB);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNPAPDPGKDC(BNPAPDPGKDC FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		CNENAJGKAFI = FAGMGGJEEDO.CNENAJGKAFI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
		num += CNENAJGKAFI.CalculateSize(LNPJBIHDLMB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11534u;
	}
}
