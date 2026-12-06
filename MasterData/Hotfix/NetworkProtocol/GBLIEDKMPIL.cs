using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GBLIEDKMPIL : IMessage<GBLIEDKMPIL>, IMessage, IEquatable<GBLIEDKMPIL>, IDeepCloneable<GBLIEDKMPIL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GBLIEDKMPIL> MMNJJHHIGGP = new MessageParser<GBLIEDKMPIL>(() => new GBLIEDKMPIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLBAODPAFKL = 1;

	private long BKCOGPJPJMM;

	public const int AFAHGDDEMHD = 2;

	private NBCOP OHFEHAPNGJM;

	public const int KAJMFLGLLFP = 10;

	private FHFJJHKNNMP BELFJGJKDJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GBLIEDKMPIL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBCOP JHOIKBGPPNG
	{
		get
		{
			return OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHFJJHKNNMP CKHGCCLDHFA
	{
		get
		{
			return BELFJGJKDJM;
		}
		set
		{
			BELFJGJKDJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBLIEDKMPIL(GBLIEDKMPIL FAGMGGJEEDO)
		: this()
	{
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		OHFEHAPNGJM = ((FAGMGGJEEDO.OHFEHAPNGJM != null) ? FAGMGGJEEDO.OHFEHAPNGJM.Clone() : null);
		BELFJGJKDJM = ((FAGMGGJEEDO.BELFJGJKDJM != null) ? FAGMGGJEEDO.BELFJGJKDJM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBLIEDKMPIL Clone()
	{
		return new GBLIEDKMPIL(this);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (OHFEHAPNGJM != null)
		{
			num ^= JHOIKBGPPNG.GetHashCode();
		}
		if (BELFJGJKDJM != null)
		{
			num ^= CKHGCCLDHFA.GetHashCode();
		}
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
		return Equals(FAGMGGJEEDO as GBLIEDKMPIL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GBLIEDKMPIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (!object.Equals(JHOIKBGPPNG, FAGMGGJEEDO.JHOIKBGPPNG))
		{
			return false;
		}
		if (!object.Equals(CKHGCCLDHFA, FAGMGGJEEDO.CKHGCCLDHFA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (OHFEHAPNGJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHOIKBGPPNG);
		}
		if (BELFJGJKDJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKHGCCLDHFA);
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
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (OHFEHAPNGJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JHOIKBGPPNG);
		}
		if (BELFJGJKDJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CKHGCCLDHFA);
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
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (OHFEHAPNGJM == null)
				{
					JHOIKBGPPNG = new NBCOP();
				}
				NJLELAOLJLP.ReadMessage(JHOIKBGPPNG);
				break;
			case 82u:
				if (BELFJGJKDJM == null)
				{
					CKHGCCLDHFA = new FHFJJHKNNMP();
				}
				NJLELAOLJLP.ReadMessage(CKHGCCLDHFA);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10317u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBLIEDKMPIL()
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
	public void MergeFrom(GBLIEDKMPIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
		}
		if (FAGMGGJEEDO.OHFEHAPNGJM != null)
		{
			if (OHFEHAPNGJM == null)
			{
				JHOIKBGPPNG = new NBCOP();
			}
			JHOIKBGPPNG.MergeFrom(FAGMGGJEEDO.JHOIKBGPPNG);
		}
		if (FAGMGGJEEDO.BELFJGJKDJM != null)
		{
			if (BELFJGJKDJM == null)
			{
				CKHGCCLDHFA = new FHFJJHKNNMP();
			}
			CKHGCCLDHFA.MergeFrom(FAGMGGJEEDO.CKHGCCLDHFA);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
