using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JKFMNFBGJGL : IMessage<JKFMNFBGJGL>, IMessage, IEquatable<JKFMNFBGJGL>, IDeepCloneable<JKFMNFBGJGL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JKFMNFBGJGL> MMNJJHHIGGP = new MessageParser<JKFMNFBGJGL>(() => new JKFMNFBGJGL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GKPFEPHNMFI = 1;

	private bool IPFJFDDHLGH;

	public const int AEGCDAJFADL = 2;

	private bool OCPLEFHLIJK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JKFMNFBGJGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MNLAJJJBNIK
	{
		get
		{
			return IPFJFDDHLGH;
		}
		set
		{
			IPFJFDDHLGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OELFJLNFLOA
	{
		get
		{
			return OCPLEFHLIJK;
		}
		set
		{
			OCPLEFHLIJK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MNLAJJJBNIK)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(MNLAJJJBNIK);
		}
		if (OELFJLNFLOA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(OELFJLNFLOA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				MNLAJJJBNIK = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				OELFJLNFLOA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKFMNFBGJGL()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKFMNFBGJGL Clone()
	{
		return new JKFMNFBGJGL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKFMNFBGJGL(JKFMNFBGJGL FAGMGGJEEDO)
		: this()
	{
		IPFJFDDHLGH = FAGMGGJEEDO.IPFJFDDHLGH;
		OCPLEFHLIJK = FAGMGGJEEDO.OCPLEFHLIJK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22966u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKFMNFBGJGL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MNLAJJJBNIK)
		{
			num += 2;
		}
		if (OELFJLNFLOA)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JKFMNFBGJGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MNLAJJJBNIK)
			{
				MNLAJJJBNIK = FAGMGGJEEDO.MNLAJJJBNIK;
			}
			if (FAGMGGJEEDO.OELFJLNFLOA)
			{
				OELFJLNFLOA = FAGMGGJEEDO.OELFJLNFLOA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MNLAJJJBNIK)
		{
			num ^= MNLAJJJBNIK.GetHashCode();
		}
		if (OELFJLNFLOA)
		{
			num ^= OELFJLNFLOA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JKFMNFBGJGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MNLAJJJBNIK != FAGMGGJEEDO.MNLAJJJBNIK)
		{
			return false;
		}
		if (OELFJLNFLOA != FAGMGGJEEDO.OELFJLNFLOA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
