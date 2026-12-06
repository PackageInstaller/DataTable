using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PIMMDFGAMGC : IMessage<PIMMDFGAMGC>, IMessage, IEquatable<PIMMDFGAMGC>, IDeepCloneable<PIMMDFGAMGC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PIMMDFGAMGC> MMNJJHHIGGP = new MessageParser<PIMMDFGAMGC>(() => new PIMMDFGAMGC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OONAOIIMBDB = 1;

	private long ICHOMKDFNLI;

	public const int JCJOABIDPPM = 2;

	private uint ILKIBLGFBHE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PIMMDFGAMGC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long NIHNJNIKMHE
	{
		get
		{
			return ICHOMKDFNLI;
		}
		set
		{
			ICHOMKDFNLI = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PIMMDFGAMGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIHNJNIKMHE != 0L)
			{
				NIHNJNIKMHE = FAGMGGJEEDO.NIHNJNIKMHE;
			}
			if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
			{
				DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11528u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIMMDFGAMGC Clone()
	{
		return new PIMMDFGAMGC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIMMDFGAMGC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIHNJNIKMHE != 0L)
		{
			num ^= NIHNJNIKMHE.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIMMDFGAMGC(PIMMDFGAMGC FAGMGGJEEDO)
		: this()
	{
		ICHOMKDFNLI = FAGMGGJEEDO.ICHOMKDFNLI;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIMMDFGAMGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIHNJNIKMHE != FAGMGGJEEDO.NIHNJNIKMHE)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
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
		if (NIHNJNIKMHE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NIHNJNIKMHE);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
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
		if (NIHNJNIKMHE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NIHNJNIKMHE);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIMMDFGAMGC);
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
				NIHNJNIKMHE = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
