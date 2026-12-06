using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CEBFIIEDKFD : IMessage<CEBFIIEDKFD>, IMessage, IEquatable<CEBFIIEDKFD>, IDeepCloneable<CEBFIIEDKFD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CEBFIIEDKFD> MMNJJHHIGGP = new MessageParser<CEBFIIEDKFD>(() => new CEBFIIEDKFD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int PLOMKJNABHL = 2;

	private long IOIOEPPHIIM;

	public const int MEJJNNEHLIB = 3;

	private LKAOHPHJKKC EAIGKPPHHDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CEBFIIEDKFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(71);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BKAGOCOOCAE
	{
		get
		{
			return IOIOEPPHIIM;
		}
		set
		{
			IOIOEPPHIIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKAOHPHJKKC MDDKNJNEOHB
	{
		get
		{
			return EAIGKPPHHDL;
		}
		set
		{
			EAIGKPPHHDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEBFIIEDKFD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BKAGOCOOCAE != 0L)
		{
			num ^= BKAGOCOOCAE.GetHashCode();
		}
		if (EAIGKPPHHDL != null)
		{
			num ^= MDDKNJNEOHB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEBFIIEDKFD(CEBFIIEDKFD FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		IOIOEPPHIIM = FAGMGGJEEDO.IOIOEPPHIIM;
		EAIGKPPHHDL = ((FAGMGGJEEDO.EAIGKPPHHDL != null) ? FAGMGGJEEDO.EAIGKPPHHDL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CEBFIIEDKFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (BKAGOCOOCAE != FAGMGGJEEDO.BKAGOCOOCAE)
		{
			return false;
		}
		if (!object.Equals(MDDKNJNEOHB, FAGMGGJEEDO.MDDKNJNEOHB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (BKAGOCOOCAE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BKAGOCOOCAE);
		}
		if (EAIGKPPHHDL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MDDKNJNEOHB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEBFIIEDKFD Clone()
	{
		return new CEBFIIEDKFD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CEBFIIEDKFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.BKAGOCOOCAE != 0L)
		{
			BKAGOCOOCAE = FAGMGGJEEDO.BKAGOCOOCAE;
		}
		if (FAGMGGJEEDO.EAIGKPPHHDL != null)
		{
			if (EAIGKPPHHDL == null)
			{
				MDDKNJNEOHB = new LKAOHPHJKKC();
			}
			MDDKNJNEOHB.MergeFrom(FAGMGGJEEDO.MDDKNJNEOHB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (BKAGOCOOCAE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(BKAGOCOOCAE);
		}
		if (EAIGKPPHHDL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MDDKNJNEOHB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEBFIIEDKFD()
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

	public uint KGGCAEPMFHB()
	{
		return 26010u;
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				BKAGOCOOCAE = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				if (EAIGKPPHHDL == null)
				{
					MDDKNJNEOHB = new LKAOHPHJKKC();
				}
				NJLELAOLJLP.ReadMessage(MDDKNJNEOHB);
				break;
			}
		}
	}
}
