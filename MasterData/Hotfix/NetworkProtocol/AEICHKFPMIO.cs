using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AEICHKFPMIO : IMessage<AEICHKFPMIO>, IMessage, IEquatable<AEICHKFPMIO>, IDeepCloneable<AEICHKFPMIO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AEICHKFPMIO> MMNJJHHIGGP = new MessageParser<AEICHKFPMIO>(() => new AEICHKFPMIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJJIMCCIBBB = 1;

	private uint CIIMKCAPEMP;

	public const int FONLCNPNFKO = 2;

	private uint MOBOGLPGJMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AEICHKFPMIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BICLOCIFADB
	{
		get
		{
			return CIIMKCAPEMP;
		}
		set
		{
			CIIMKCAPEMP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OKKOOLHAJIJ
	{
		get
		{
			return MOBOGLPGJMH;
		}
		set
		{
			MOBOGLPGJMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BICLOCIFADB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BICLOCIFADB);
		}
		if (OKKOOLHAJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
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
		if (BICLOCIFADB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BICLOCIFADB);
		}
		if (OKKOOLHAJIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AEICHKFPMIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BICLOCIFADB != FAGMGGJEEDO.BICLOCIFADB)
		{
			return false;
		}
		if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	public uint KGGCAEPMFHB()
	{
		return 10901u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BICLOCIFADB != 0)
		{
			num ^= BICLOCIFADB.GetHashCode();
		}
		if (OKKOOLHAJIJ != 0)
		{
			num ^= OKKOOLHAJIJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEICHKFPMIO(AEICHKFPMIO FAGMGGJEEDO)
		: this()
	{
		CIIMKCAPEMP = FAGMGGJEEDO.CIIMKCAPEMP;
		MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEICHKFPMIO()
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
	public void MergeFrom(AEICHKFPMIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BICLOCIFADB != 0)
			{
				BICLOCIFADB = FAGMGGJEEDO.BICLOCIFADB;
			}
			if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
			{
				OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BICLOCIFADB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEICHKFPMIO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEICHKFPMIO Clone()
	{
		return new AEICHKFPMIO(this);
	}
}
