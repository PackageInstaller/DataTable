using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MGNCCPDKJDH : IMessage<MGNCCPDKJDH>, IMessage, IEquatable<MGNCCPDKJDH>, IDeepCloneable<MGNCCPDKJDH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MGNCCPDKJDH> MMNJJHHIGGP = new MessageParser<MGNCCPDKJDH>(() => new MGNCCPDKJDH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IOOENDFMKFB = 1;

	private ICEGCOAINHF GHPIKNGJKDJ;

	public const int MDIMHHKLJMI = 2;

	private DLMIHLHPLMK AMPACCEAFHO;

	public const int EBPKCGOHPKD = 3;

	private uint ADIGBNCLOPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MGNCCPDKJDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICEGCOAINHF ICJLPNAMLJO
	{
		get
		{
			return GHPIKNGJKDJ;
		}
		set
		{
			GHPIKNGJKDJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLMIHLHPLMK LOPFDOPGCMA
	{
		get
		{
			return AMPACCEAFHO;
		}
		set
		{
			AMPACCEAFHO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGNCCPDKJDH(MGNCCPDKJDH FAGMGGJEEDO)
		: this()
	{
		GHPIKNGJKDJ = ((FAGMGGJEEDO.GHPIKNGJKDJ != null) ? FAGMGGJEEDO.GHPIKNGJKDJ.Clone() : null);
		AMPACCEAFHO = ((FAGMGGJEEDO.AMPACCEAFHO != null) ? FAGMGGJEEDO.AMPACCEAFHO.Clone() : null);
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (GHPIKNGJKDJ == null)
				{
					ICJLPNAMLJO = new ICEGCOAINHF();
				}
				NJLELAOLJLP.ReadMessage(ICJLPNAMLJO);
				break;
			case 18u:
				if (AMPACCEAFHO == null)
				{
					LOPFDOPGCMA = new DLMIHLHPLMK();
				}
				NJLELAOLJLP.ReadMessage(LOPFDOPGCMA);
				break;
			case 24u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGNCCPDKJDH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 23100u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGNCCPDKJDH()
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
	public int CalculateSize()
	{
		int num = 0;
		if (GHPIKNGJKDJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICJLPNAMLJO);
		}
		if (AMPACCEAFHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOPFDOPGCMA);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGNCCPDKJDH Clone()
	{
		return new MGNCCPDKJDH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MGNCCPDKJDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GHPIKNGJKDJ != null)
		{
			if (GHPIKNGJKDJ == null)
			{
				ICJLPNAMLJO = new ICEGCOAINHF();
			}
			ICJLPNAMLJO.MergeFrom(FAGMGGJEEDO.ICJLPNAMLJO);
		}
		if (FAGMGGJEEDO.AMPACCEAFHO != null)
		{
			if (AMPACCEAFHO == null)
			{
				LOPFDOPGCMA = new DLMIHLHPLMK();
			}
			LOPFDOPGCMA.MergeFrom(FAGMGGJEEDO.LOPFDOPGCMA);
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GHPIKNGJKDJ != null)
		{
			num ^= ICJLPNAMLJO.GetHashCode();
		}
		if (AMPACCEAFHO != null)
		{
			num ^= LOPFDOPGCMA.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GHPIKNGJKDJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ICJLPNAMLJO);
		}
		if (AMPACCEAFHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LOPFDOPGCMA);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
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
	public bool Equals(MGNCCPDKJDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ICJLPNAMLJO, FAGMGGJEEDO.ICJLPNAMLJO))
		{
			return false;
		}
		if (!object.Equals(LOPFDOPGCMA, FAGMGGJEEDO.LOPFDOPGCMA))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
