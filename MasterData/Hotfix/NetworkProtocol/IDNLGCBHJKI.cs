using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDNLGCBHJKI : IMessage<IDNLGCBHJKI>, IMessage, IEquatable<IDNLGCBHJKI>, IDeepCloneable<IDNLGCBHJKI>, IBufferMessage
{
	public enum PKINDPMAHHH
	{
		None = 0,
		TaskCardId = 10,
		SkillUnitUuid = 11
	}

	private static readonly MessageParser<IDNLGCBHJKI> MMNJJHHIGGP = new MessageParser<IDNLGCBHJKI>(() => new IDNLGCBHJKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBEJHFCMLMN = 1;

	private long MJCDHJFGGIO;

	public const int JCNLAJELEIA = 2;

	private uint GAOGFOMMBDA;

	public const int DAMKKIONBBA = 3;

	private uint MINODOCJIDG;

	public const int PAEKIGJDCKP = 4;

	private uint AHDBIJENIDO;

	public const int LBKPOOHMEDI = 5;

	private uint CBJNICELMIF;

	public const int LDGJKGIHCPA = 10;

	public const int HHOOHEGJHJK = 11;

	private object FHLIIJMNDGP;

	private PKINDPMAHHH LNEBAFOAFEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDNLGCBHJKI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EDJKLFHIFMB
	{
		get
		{
			return MINODOCJIDG;
		}
		set
		{
			MINODOCJIDG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HFFANBPOHJN
	{
		get
		{
			return AHDBIJENIDO;
		}
		set
		{
			AHDBIJENIDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAACOKCAKKA
	{
		get
		{
			return CBJNICELMIF;
		}
		set
		{
			CBJNICELMIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APNNFDMPBNC
	{
		get
		{
			if (LNEBAFOAFEN != PKINDPMAHHH.TaskCardId)
			{
				return 0u;
			}
			return (uint)FHLIIJMNDGP;
		}
		set
		{
			FHLIIJMNDGP = value;
			LNEBAFOAFEN = PKINDPMAHHH.TaskCardId;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GBCJMHFKBGF
	{
		get
		{
			if (LNEBAFOAFEN != PKINDPMAHHH.SkillUnitUuid)
			{
				return 0L;
			}
			return (long)FHLIIJMNDGP;
		}
		set
		{
			FHLIIJMNDGP = value;
			LNEBAFOAFEN = PKINDPMAHHH.SkillUnitUuid;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKINDPMAHHH IJAINPHBJPA => LNEBAFOAFEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDNLGCBHJKI Clone()
	{
		return new IDNLGCBHJKI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDNLGCBHJKI()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDNLGCBHJKI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void CGCNKOIDJHL()
	{
		LNEBAFOAFEN = PKINDPMAHHH.None;
		FHLIIJMNDGP = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (ODFNNDKHJOC != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		if (EDJKLFHIFMB != 0)
		{
			num ^= EDJKLFHIFMB.GetHashCode();
		}
		if (HFFANBPOHJN != 0)
		{
			num ^= HFFANBPOHJN.GetHashCode();
		}
		if (KAACOKCAKKA != 0)
		{
			num ^= KAACOKCAKKA.GetHashCode();
		}
		if (LNEBAFOAFEN == PKINDPMAHHH.TaskCardId)
		{
			num ^= APNNFDMPBNC.GetHashCode();
		}
		if (LNEBAFOAFEN == PKINDPMAHHH.SkillUnitUuid)
		{
			num ^= GBCJMHFKBGF.GetHashCode();
		}
		num ^= (int)LNEBAFOAFEN;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDNLGCBHJKI(IDNLGCBHJKI FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
		MINODOCJIDG = FAGMGGJEEDO.MINODOCJIDG;
		AHDBIJENIDO = FAGMGGJEEDO.AHDBIJENIDO;
		CBJNICELMIF = FAGMGGJEEDO.CBJNICELMIF;
		switch (FAGMGGJEEDO.IJAINPHBJPA)
		{
		case PKINDPMAHHH.TaskCardId:
			APNNFDMPBNC = FAGMGGJEEDO.APNNFDMPBNC;
			break;
		case PKINDPMAHHH.SkillUnitUuid:
			GBCJMHFKBGF = FAGMGGJEEDO.GBCJMHFKBGF;
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDNLGCBHJKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.ODFNNDKHJOC != 0)
			{
				ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
			}
			if (FAGMGGJEEDO.EDJKLFHIFMB != 0)
			{
				EDJKLFHIFMB = FAGMGGJEEDO.EDJKLFHIFMB;
			}
			if (FAGMGGJEEDO.HFFANBPOHJN != 0)
			{
				HFFANBPOHJN = FAGMGGJEEDO.HFFANBPOHJN;
			}
			if (FAGMGGJEEDO.KAACOKCAKKA != 0)
			{
				KAACOKCAKKA = FAGMGGJEEDO.KAACOKCAKKA;
			}
			switch (FAGMGGJEEDO.IJAINPHBJPA)
			{
			case PKINDPMAHHH.TaskCardId:
				APNNFDMPBNC = FAGMGGJEEDO.APNNFDMPBNC;
				break;
			case PKINDPMAHHH.SkillUnitUuid:
				GBCJMHFKBGF = FAGMGGJEEDO.GBCJMHFKBGF;
				break;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (ODFNNDKHJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODFNNDKHJOC);
		}
		if (EDJKLFHIFMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDJKLFHIFMB);
		}
		if (HFFANBPOHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFFANBPOHJN);
		}
		if (KAACOKCAKKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAACOKCAKKA);
		}
		if (LNEBAFOAFEN == PKINDPMAHHH.TaskCardId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APNNFDMPBNC);
		}
		if (LNEBAFOAFEN == PKINDPMAHHH.SkillUnitUuid)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GBCJMHFKBGF);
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
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (ODFNNDKHJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ODFNNDKHJOC);
		}
		if (EDJKLFHIFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EDJKLFHIFMB);
		}
		if (HFFANBPOHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HFFANBPOHJN);
		}
		if (KAACOKCAKKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KAACOKCAKKA);
		}
		if (LNEBAFOAFEN == PKINDPMAHHH.TaskCardId)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(APNNFDMPBNC);
		}
		if (LNEBAFOAFEN == PKINDPMAHHH.SkillUnitUuid)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(GBCJMHFKBGF);
		}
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
				MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EDJKLFHIFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HFFANBPOHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KAACOKCAKKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				APNNFDMPBNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				GBCJMHFKBGF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDNLGCBHJKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
		{
			return false;
		}
		if (EDJKLFHIFMB != FAGMGGJEEDO.EDJKLFHIFMB)
		{
			return false;
		}
		if (HFFANBPOHJN != FAGMGGJEEDO.HFFANBPOHJN)
		{
			return false;
		}
		if (KAACOKCAKKA != FAGMGGJEEDO.KAACOKCAKKA)
		{
			return false;
		}
		if (APNNFDMPBNC != FAGMGGJEEDO.APNNFDMPBNC)
		{
			return false;
		}
		if (GBCJMHFKBGF != FAGMGGJEEDO.GBCJMHFKBGF)
		{
			return false;
		}
		if (IJAINPHBJPA != FAGMGGJEEDO.IJAINPHBJPA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
