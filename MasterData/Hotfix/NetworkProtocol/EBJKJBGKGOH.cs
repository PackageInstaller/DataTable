using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EBJKJBGKGOH : IMessage<EBJKJBGKGOH>, IMessage, IEquatable<EBJKJBGKGOH>, IDeepCloneable<EBJKJBGKGOH>, IBufferMessage
{
	private static readonly MessageParser<EBJKJBGKGOH> MMNJJHHIGGP = new MessageParser<EBJKJBGKGOH>(() => new EBJKJBGKGOH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJLMDDNPIKG = 1;

	private ulong IGPBMCCLFOI;

	public const int IOACENFPLJK = 2;

	private ulong HAIBMCBGPCG;

	public const int DGOBBDEGENA = 3;

	private bool NANJPINOMEK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBJKJBGKGOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(53);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BHJJHABHLIL
	{
		get
		{
			return IGPBMCCLFOI;
		}
		set
		{
			IGPBMCCLFOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LPKAJKGHDLL
	{
		get
		{
			return HAIBMCBGPCG;
		}
		set
		{
			HAIBMCBGPCG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FKHKJLLHDAL
	{
		get
		{
			return NANJPINOMEK;
		}
		set
		{
			NANJPINOMEK = value;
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
				BHJJHABHLIL = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				LPKAJKGHDLL = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				FKHKJLLHDAL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BHJJHABHLIL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BHJJHABHLIL);
		}
		if (LPKAJKGHDLL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LPKAJKGHDLL);
		}
		if (FKHKJLLHDAL)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBJKJBGKGOH(EBJKJBGKGOH FAGMGGJEEDO)
		: this()
	{
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		HAIBMCBGPCG = FAGMGGJEEDO.HAIBMCBGPCG;
		NANJPINOMEK = FAGMGGJEEDO.NANJPINOMEK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBJKJBGKGOH()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BHJJHABHLIL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BHJJHABHLIL);
		}
		if (LPKAJKGHDLL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(LPKAJKGHDLL);
		}
		if (FKHKJLLHDAL)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(FKHKJLLHDAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHJJHABHLIL != 0L)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (LPKAJKGHDLL != 0L)
		{
			num ^= LPKAJKGHDLL.GetHashCode();
		}
		if (FKHKJLLHDAL)
		{
			num ^= FKHKJLLHDAL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EBJKJBGKGOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BHJJHABHLIL != 0L)
			{
				BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
			}
			if (FAGMGGJEEDO.LPKAJKGHDLL != 0L)
			{
				LPKAJKGHDLL = FAGMGGJEEDO.LPKAJKGHDLL;
			}
			if (FAGMGGJEEDO.FKHKJLLHDAL)
			{
				FKHKJLLHDAL = FAGMGGJEEDO.FKHKJLLHDAL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBJKJBGKGOH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBJKJBGKGOH Clone()
	{
		return new EBJKJBGKGOH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EBJKJBGKGOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (LPKAJKGHDLL != FAGMGGJEEDO.LPKAJKGHDLL)
		{
			return false;
		}
		if (FKHKJLLHDAL != FAGMGGJEEDO.FKHKJLLHDAL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
