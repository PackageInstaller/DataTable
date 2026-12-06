using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CFLMIFDGAFH : IMessage<CFLMIFDGAFH>, IMessage, IEquatable<CFLMIFDGAFH>, IDeepCloneable<CFLMIFDGAFH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CFLMIFDGAFH> MMNJJHHIGGP = new MessageParser<CFLMIFDGAFH>(() => new CFLMIFDGAFH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJGFJJBDOBJ = 1;

	private JLNOABDODAE JNEDAHGMEDE;

	public const int JCJOABIDPPM = 2;

	private uint ILKIBLGFBHE;

	public const int DCPNIIOJOCH = 3;

	private uint APNMEOPBCKI;

	public const int BJGMBKNHGMA = 4;

	private uint DPGBOBOLFMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CFLMIFDGAFH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGGEABAEABB
	{
		get
		{
			return DPGBOBOLFMH;
		}
		set
		{
			DPGBOBOLFMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFLMIFDGAFH(CFLMIFDGAFH FAGMGGJEEDO)
		: this()
	{
		JNEDAHGMEDE = FAGMGGJEEDO.JNEDAHGMEDE;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		DPGBOBOLFMH = FAGMGGJEEDO.DPGBOBOLFMH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (FGGEABAEABB != 0)
		{
			num ^= FGGEABAEABB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12328u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFLMIFDGAFH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFLMIFDGAFH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CFLMIFDGAFH FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (FGGEABAEABB != FAGMGGJEEDO.FGGEABAEABB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CFLMIFDGAFH FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
			{
				MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
			}
			if (FAGMGGJEEDO.FGGEABAEABB != 0)
			{
				FGGEABAEABB = FAGMGGJEEDO.FGGEABAEABB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				HHAOMBCNEJN = (JLNOABDODAE)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FGGEABAEABB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFLMIFDGAFH Clone()
	{
		return new CFLMIFDGAFH(this);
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
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (FGGEABAEABB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGGEABAEABB);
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
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (FGGEABAEABB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FGGEABAEABB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
