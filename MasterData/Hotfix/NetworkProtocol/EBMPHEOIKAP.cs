using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EBMPHEOIKAP : IMessage<EBMPHEOIKAP>, IMessage, IEquatable<EBMPHEOIKAP>, IDeepCloneable<EBMPHEOIKAP>, IBufferMessage
{
	public enum JMEGHAPGELO
	{
		None = 0,
		GuildId = 3
	}

	private static readonly MessageParser<EBMPHEOIKAP> MMNJJHHIGGP = new MessageParser<EBMPHEOIKAP>(() => new EBMPHEOIKAP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int DBDPBLCIFFM = 2;

	private bool DKCNHBKEMEC;

	public const int NPLDAGIPMHO = 3;

	private object DJKLNPMFBGE;

	private JMEGHAPGELO PFJFMOMIGNK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBMPHEOIKAP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CLMHKIKNFKA
	{
		get
		{
			return DKCNHBKEMEC;
		}
		set
		{
			DKCNHBKEMEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			if (PFJFMOMIGNK != JMEGHAPGELO.GuildId)
			{
				return 0uL;
			}
			return (ulong)DJKLNPMFBGE;
		}
		set
		{
			DJKLNPMFBGE = value;
			PFJFMOMIGNK = JMEGHAPGELO.GuildId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMEGHAPGELO MHBGBDGAKGH => PFJFMOMIGNK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBMPHEOIKAP(EBMPHEOIKAP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DKCNHBKEMEC = FAGMGGJEEDO.DKCNHBKEMEC;
		JMEGHAPGELO jMEGHAPGELO = FAGMGGJEEDO.MHBGBDGAKGH;
		if (jMEGHAPGELO == JMEGHAPGELO.GuildId)
		{
			JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (CLMHKIKNFKA)
		{
			num += 2;
		}
		if (PFJFMOMIGNK == JMEGHAPGELO.GuildId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CLMHKIKNFKA)
		{
			num ^= CLMHKIKNFKA.GetHashCode();
		}
		if (PFJFMOMIGNK == JMEGHAPGELO.GuildId)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		num ^= (int)PFJFMOMIGNK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBMPHEOIKAP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void JEDDEAIANED()
	{
		PFJFMOMIGNK = JMEGHAPGELO.None;
		DJKLNPMFBGE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EBMPHEOIKAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (CLMHKIKNFKA != FAGMGGJEEDO.CLMHKIKNFKA)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (MHBGBDGAKGH != FAGMGGJEEDO.MHBGBDGAKGH)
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				CLMHKIKNFKA = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EBMPHEOIKAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CLMHKIKNFKA)
			{
				CLMHKIKNFKA = FAGMGGJEEDO.CLMHKIKNFKA;
			}
			JMEGHAPGELO jMEGHAPGELO = FAGMGGJEEDO.MHBGBDGAKGH;
			if (jMEGHAPGELO == JMEGHAPGELO.GuildId)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (CLMHKIKNFKA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CLMHKIKNFKA);
		}
		if (PFJFMOMIGNK == JMEGHAPGELO.GuildId)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBMPHEOIKAP Clone()
	{
		return new EBMPHEOIKAP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBMPHEOIKAP()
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
