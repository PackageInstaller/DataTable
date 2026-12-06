using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GBMPANHBHBE : IMessage<GBMPANHBHBE>, IMessage, IEquatable<GBMPANHBHBE>, IDeepCloneable<GBMPANHBHBE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GBMPANHBHBE> MMNJJHHIGGP = new MessageParser<GBMPANHBHBE>(() => new GBMPANHBHBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int FDKHLMIMDFN = 4;

	private uint KNMOEHPGIFE;

	public const int OGLAIJFCCMC = 5;

	private uint DKPKAHOMFFC;

	public const int IACFADAFLIG = 6;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int HKDGDFGDDNP = 7;

	private KLEEELOBOAA NOGOFIHBMNO;

	public const int HNBACMEKJNK = 8;

	private PGAKLIGGILP HEFJJNCLMCC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GBMPANHBHBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(51);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLEEELOBOAA ACDBIDFPPPC
	{
		get
		{
			return NOGOFIHBMNO;
		}
		set
		{
			NOGOFIHBMNO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGAKLIGGILP LKFDNAABKHC
	{
		get
		{
			return HEFJJNCLMCC;
		}
		set
		{
			HEFJJNCLMCC = value;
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
	public bool Equals(GBMPANHBHBE FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (!object.Equals(ACDBIDFPPPC, FAGMGGJEEDO.ACDBIDFPPPC))
		{
			return false;
		}
		if (!object.Equals(LKFDNAABKHC, FAGMGGJEEDO.LKFDNAABKHC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBMPANHBHBE()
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
	public void MergeFrom(GBMPANHBHBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
		}
		if (FAGMGGJEEDO.NOGOFIHBMNO != null)
		{
			if (NOGOFIHBMNO == null)
			{
				ACDBIDFPPPC = new KLEEELOBOAA();
			}
			ACDBIDFPPPC.MergeFrom(FAGMGGJEEDO.ACDBIDFPPPC);
		}
		if (FAGMGGJEEDO.HEFJJNCLMCC != null)
		{
			if (HEFJJNCLMCC == null)
			{
				LKFDNAABKHC = new PGAKLIGGILP();
			}
			LKFDNAABKHC.MergeFrom(FAGMGGJEEDO.LKFDNAABKHC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12191u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBMPANHBHBE);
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
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		if (NOGOFIHBMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ACDBIDFPPPC);
		}
		if (HEFJJNCLMCC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LKFDNAABKHC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		if (NOGOFIHBMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDBIDFPPPC);
		}
		if (HEFJJNCLMCC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKFDNAABKHC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBMPANHBHBE(GBMPANHBHBE FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		NOGOFIHBMNO = ((FAGMGGJEEDO.NOGOFIHBMNO != null) ? FAGMGGJEEDO.NOGOFIHBMNO.Clone() : null);
		HEFJJNCLMCC = ((FAGMGGJEEDO.HEFJJNCLMCC != null) ? FAGMGGJEEDO.HEFJJNCLMCC.Clone() : null);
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
			case 32u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 58u:
				if (NOGOFIHBMNO == null)
				{
					ACDBIDFPPPC = new KLEEELOBOAA();
				}
				NJLELAOLJLP.ReadMessage(ACDBIDFPPPC);
				break;
			case 66u:
				if (HEFJJNCLMCC == null)
				{
					LKFDNAABKHC = new PGAKLIGGILP();
				}
				NJLELAOLJLP.ReadMessage(LKFDNAABKHC);
				break;
			}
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		if (NOGOFIHBMNO != null)
		{
			num ^= ACDBIDFPPPC.GetHashCode();
		}
		if (HEFJJNCLMCC != null)
		{
			num ^= LKFDNAABKHC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBMPANHBHBE Clone()
	{
		return new GBMPANHBHBE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
