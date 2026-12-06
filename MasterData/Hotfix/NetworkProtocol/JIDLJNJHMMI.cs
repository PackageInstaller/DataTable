using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JIDLJNJHMMI : IMessage<JIDLJNJHMMI>, IMessage, IEquatable<JIDLJNJHMMI>, IDeepCloneable<JIDLJNJHMMI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JIDLJNJHMMI> MMNJJHHIGGP = new MessageParser<JIDLJNJHMMI>(() => new JIDLJNJHMMI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PJONMCCCBBM = 1;

	private uint APJLOOIEFKI;

	public const int PIMFMAIFECG = 2;

	private bool HCINBOPEHKJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JIDLJNJHMMI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFBEFLKHIHE
	{
		get
		{
			return APJLOOIEFKI;
		}
		set
		{
			APJLOOIEFKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MOMJPJODJGC
	{
		get
		{
			return HCINBOPEHKJ;
		}
		set
		{
			HCINBOPEHKJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIDLJNJHMMI()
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
	public JIDLJNJHMMI Clone()
	{
		return new JIDLJNJHMMI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MFBEFLKHIHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
		}
		if (MOMJPJODJGC)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(MOMJPJODJGC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JIDLJNJHMMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
		{
			return false;
		}
		if (MOMJPJODJGC != FAGMGGJEEDO.MOMJPJODJGC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MOMJPJODJGC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIDLJNJHMMI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JIDLJNJHMMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
			{
				MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
			}
			if (FAGMGGJEEDO.MOMJPJODJGC)
			{
				MOMJPJODJGC = FAGMGGJEEDO.MOMJPJODJGC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIDLJNJHMMI(JIDLJNJHMMI FAGMGGJEEDO)
		: this()
	{
		APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
		HCINBOPEHKJ = FAGMGGJEEDO.HCINBOPEHKJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		return 10527u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFBEFLKHIHE != 0)
		{
			num ^= MFBEFLKHIHE.GetHashCode();
		}
		if (MOMJPJODJGC)
		{
			num ^= MOMJPJODJGC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MFBEFLKHIHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
		}
		if (MOMJPJODJGC)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
