using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GCIMOALPICD : IMessage<GCIMOALPICD>, IMessage, IEquatable<GCIMOALPICD>, IDeepCloneable<GCIMOALPICD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GCIMOALPICD> MMNJJHHIGGP = new MessageParser<GCIMOALPICD>(() => new GCIMOALPICD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJGFJJBDOBJ = 1;

	private JLNOABDODAE JNEDAHGMEDE;

	public const int JCJOABIDPPM = 2;

	private uint ILKIBLGFBHE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GCIMOALPICD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLNOABDODAE HHAOMBCNEJN
	{
		get
		{
			return JNEDAHGMEDE;
		}
		set
		{
			JNEDAHGMEDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public GCIMOALPICD(GCIMOALPICD FAGMGGJEEDO)
		: this()
	{
		JNEDAHGMEDE = FAGMGGJEEDO.JNEDAHGMEDE;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HHAOMBCNEJN != JLNOABDODAE.Share)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HHAOMBCNEJN);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCIMOALPICD Clone()
	{
		return new GCIMOALPICD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GCIMOALPICD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HHAOMBCNEJN != JLNOABDODAE.Share)
			{
				HHAOMBCNEJN = FAGMGGJEEDO.HHAOMBCNEJN;
			}
			if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
			{
				DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HHAOMBCNEJN != JLNOABDODAE.Share)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)HHAOMBCNEJN);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GCIMOALPICD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HHAOMBCNEJN != FAGMGGJEEDO.HHAOMBCNEJN)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12327u;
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
				HHAOMBCNEJN = (JLNOABDODAE)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCIMOALPICD()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCIMOALPICD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HHAOMBCNEJN != JLNOABDODAE.Share)
		{
			num ^= HHAOMBCNEJN.GetHashCode();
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
}
