using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MHFHHPEONLH : IMessage<MHFHHPEONLH>, IMessage, IEquatable<MHFHHPEONLH>, IDeepCloneable<MHFHHPEONLH>, IBufferMessage
{
	private static readonly MessageParser<MHFHHPEONLH> MMNJJHHIGGP = new MessageParser<MHFHHPEONLH>(() => new MHFHHPEONLH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGCNKKIPBGE = 1;

	private int PMKCOPFCJPI;

	public const int FHAGBNONJAN = 2;

	private int EHKEFFCFBIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MHFHHPEONLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GKIJLNGMOPO
	{
		get
		{
			return PMKCOPFCJPI;
		}
		set
		{
			PMKCOPFCJPI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NNAONEBBOCB
	{
		get
		{
			return EHKEFFCFBIK;
		}
		set
		{
			EHKEFFCFBIK = value;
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
	public void MergeFrom(MHFHHPEONLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GKIJLNGMOPO != 0)
			{
				GKIJLNGMOPO = FAGMGGJEEDO.GKIJLNGMOPO;
			}
			if (FAGMGGJEEDO.NNAONEBBOCB != 0)
			{
				NNAONEBBOCB = FAGMGGJEEDO.NNAONEBBOCB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GKIJLNGMOPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GKIJLNGMOPO);
		}
		if (NNAONEBBOCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NNAONEBBOCB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHFHHPEONLH()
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
	public bool Equals(MHFHHPEONLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GKIJLNGMOPO != FAGMGGJEEDO.GKIJLNGMOPO)
		{
			return false;
		}
		if (NNAONEBBOCB != FAGMGGJEEDO.NNAONEBBOCB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHFHHPEONLH Clone()
	{
		return new MHFHHPEONLH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GKIJLNGMOPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(GKIJLNGMOPO);
		}
		if (NNAONEBBOCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NNAONEBBOCB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public MHFHHPEONLH(MHFHHPEONLH FAGMGGJEEDO)
		: this()
	{
		PMKCOPFCJPI = FAGMGGJEEDO.PMKCOPFCJPI;
		EHKEFFCFBIK = FAGMGGJEEDO.EHKEFFCFBIK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GKIJLNGMOPO != 0)
		{
			num ^= GKIJLNGMOPO.GetHashCode();
		}
		if (NNAONEBBOCB != 0)
		{
			num ^= NNAONEBBOCB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				GKIJLNGMOPO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				NNAONEBBOCB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHFHHPEONLH);
	}
}
