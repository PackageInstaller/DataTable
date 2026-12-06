using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KPNPGHHAPND : IMessage<KPNPGHHAPND>, IMessage, IEquatable<KPNPGHHAPND>, IDeepCloneable<KPNPGHHAPND>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KPNPGHHAPND> MMNJJHHIGGP = new MessageParser<KPNPGHHAPND>(() => new KPNPGHHAPND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PJONMCCCBBM = 1;

	private uint APJLOOIEFKI;

	public const int KFDCFGFAPMG = 2;

	private long LNFFBLFGMHP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KPNPGHHAPND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFBEFLKHIHE
	{
		get
		{
			return APJLOOIEFKI;
		}
		set
		{
			APJLOOIEFKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EBNEIHPKDCA
	{
		get
		{
			return LNFFBLFGMHP;
		}
		set
		{
			LNFFBLFGMHP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KPNPGHHAPND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
			{
				MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
			}
			if (FAGMGGJEEDO.EBNEIHPKDCA != 0L)
			{
				EBNEIHPKDCA = FAGMGGJEEDO.EBNEIHPKDCA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10514u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPNPGHHAPND Clone()
	{
		return new KPNPGHHAPND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KPNPGHHAPND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
		{
			return false;
		}
		if (EBNEIHPKDCA != FAGMGGJEEDO.EBNEIHPKDCA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPNPGHHAPND);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MFBEFLKHIHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
		}
		if (EBNEIHPKDCA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EBNEIHPKDCA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MFBEFLKHIHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
		}
		if (EBNEIHPKDCA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(EBNEIHPKDCA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EBNEIHPKDCA = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFBEFLKHIHE != 0)
		{
			num ^= MFBEFLKHIHE.GetHashCode();
		}
		if (EBNEIHPKDCA != 0L)
		{
			num ^= EBNEIHPKDCA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPNPGHHAPND(KPNPGHHAPND FAGMGGJEEDO)
		: this()
	{
		APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
		LNFFBLFGMHP = FAGMGGJEEDO.LNFFBLFGMHP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPNPGHHAPND()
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
}
