using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JPJELBKIKCI : IMessage<JPJELBKIKCI>, IMessage, IEquatable<JPJELBKIKCI>, IDeepCloneable<JPJELBKIKCI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JPJELBKIKCI> MMNJJHHIGGP = new MessageParser<JPJELBKIKCI>(() => new JPJELBKIKCI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOKHHPFIGCI = 1;

	private uint AJEBBHMNIJD;

	public const int AFAHGDDEMHD = 2;

	private NBCOP OHFEHAPNGJM;

	public const int HLBAODPAFKL = 3;

	private long BKCOGPJPJMM;

	public const int KAJMFLGLLFP = 10;

	private FHFJJHKNNMP BELFJGJKDJM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JPJELBKIKCI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HGHBNPOAOEP
	{
		get
		{
			return AJEBBHMNIJD;
		}
		set
		{
			AJEBBHMNIJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				HGHBNPOAOEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (OHFEHAPNGJM == null)
				{
					JHOIKBGPPNG = new NBCOP();
				}
				NJLELAOLJLP.ReadMessage(JHOIKBGPPNG);
				break;
			case 24u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPJELBKIKCI(JPJELBKIKCI FAGMGGJEEDO)
		: this()
	{
		AJEBBHMNIJD = FAGMGGJEEDO.AJEBBHMNIJD;
		OHFEHAPNGJM = ((FAGMGGJEEDO.OHFEHAPNGJM != null) ? FAGMGGJEEDO.OHFEHAPNGJM.Clone() : null);
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		BELFJGJKDJM = ((FAGMGGJEEDO.BELFJGJKDJM != null) ? FAGMGGJEEDO.BELFJGJKDJM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPJELBKIKCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HGHBNPOAOEP != FAGMGGJEEDO.HGHBNPOAOEP)
		{
			return false;
		}
		if (!object.Equals(JHOIKBGPPNG, FAGMGGJEEDO.JHOIKBGPPNG))
		{
			return false;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPJELBKIKCI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPJELBKIKCI Clone()
	{
		return new JPJELBKIKCI(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10318u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HGHBNPOAOEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGHBNPOAOEP);
		}
		if (OHFEHAPNGJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHOIKBGPPNG);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPJELBKIKCI()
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
		if (HGHBNPOAOEP != 0)
		{
			num ^= HGHBNPOAOEP.GetHashCode();
		}
		if (OHFEHAPNGJM != null)
		{
			num ^= JHOIKBGPPNG.GetHashCode();
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HGHBNPOAOEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HGHBNPOAOEP);
		}
		if (OHFEHAPNGJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JHOIKBGPPNG);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JPJELBKIKCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HGHBNPOAOEP != 0)
		{
			HGHBNPOAOEP = FAGMGGJEEDO.HGHBNPOAOEP;
		}
		if (FAGMGGJEEDO.OHFEHAPNGJM != null)
		{
			if (OHFEHAPNGJM == null)
			{
				JHOIKBGPPNG = new NBCOP();
			}
			JHOIKBGPPNG.MergeFrom(FAGMGGJEEDO.JHOIKBGPPNG);
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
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
