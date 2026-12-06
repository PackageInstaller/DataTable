using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ACGDOCIKEGC : IMessage<ACGDOCIKEGC>, IMessage, IEquatable<ACGDOCIKEGC>, IDeepCloneable<ACGDOCIKEGC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ACGDOCIKEGC> MMNJJHHIGGP = new MessageParser<ACGDOCIKEGC>(() => new ACGDOCIKEGC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEAHLCIAPEL = 1;

	private uint KAFIPENOOAF;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int PMFHODLCIII = 3;

	private MAMGJCKKPIB OMHHLGKEMPP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ACGDOCIKEGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAMGJCKKPIB JBPDIDKHCFN
	{
		get
		{
			return OMHHLGKEMPP;
		}
		set
		{
			OMHHLGKEMPP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ACGDOCIKEGC Clone()
	{
		return new ACGDOCIKEGC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACGDOCIKEGC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OMHHLGKEMPP != null)
		{
			num ^= JBPDIDKHCFN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12129u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACGDOCIKEGC(ACGDOCIKEGC FAGMGGJEEDO)
		: this()
	{
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OMHHLGKEMPP = ((FAGMGGJEEDO.OMHHLGKEMPP != null) ? FAGMGGJEEDO.OMHHLGKEMPP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OMHHLGKEMPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBPDIDKHCFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ACGDOCIKEGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
		{
			OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.OMHHLGKEMPP != null)
		{
			if (OMHHLGKEMPP == null)
			{
				JBPDIDKHCFN = new MAMGJCKKPIB();
			}
			JBPDIDKHCFN.MergeFrom(FAGMGGJEEDO.JBPDIDKHCFN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (OMHHLGKEMPP == null)
				{
					JBPDIDKHCFN = new MAMGJCKKPIB();
				}
				NJLELAOLJLP.ReadMessage(JBPDIDKHCFN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACGDOCIKEGC()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OMHHLGKEMPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JBPDIDKHCFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ACGDOCIKEGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(JBPDIDKHCFN, FAGMGGJEEDO.JBPDIDKHCFN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
