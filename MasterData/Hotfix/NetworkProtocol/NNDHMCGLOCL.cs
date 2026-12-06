using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NNDHMCGLOCL : IMessage<NNDHMCGLOCL>, IMessage, IEquatable<NNDHMCGLOCL>, IDeepCloneable<NNDHMCGLOCL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NNDHMCGLOCL> MMNJJHHIGGP = new MessageParser<NNDHMCGLOCL>(() => new NNDHMCGLOCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LNFFNKHFKME = 1;

	private MKBLPBHKKOK.CFGNNNFCJLL.OLODDNJKKEK GNENCPBOAAP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NNDHMCGLOCL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(93);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKBLPBHKKOK.CFGNNNFCJLL.OLODDNJKKEK NMDMIFEDCHK
	{
		get
		{
			return GNENCPBOAAP;
		}
		set
		{
			GNENCPBOAAP = value;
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
	public NNDHMCGLOCL()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GNENCPBOAAP != null)
		{
			num ^= NMDMIFEDCHK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 26075u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNDHMCGLOCL(NNDHMCGLOCL FAGMGGJEEDO)
		: this()
	{
		GNENCPBOAAP = ((FAGMGGJEEDO.GNENCPBOAAP != null) ? FAGMGGJEEDO.GNENCPBOAAP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (GNENCPBOAAP == null)
			{
				NMDMIFEDCHK = new MKBLPBHKKOK.CFGNNNFCJLL.OLODDNJKKEK();
			}
			NJLELAOLJLP.ReadMessage(NMDMIFEDCHK);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNDHMCGLOCL Clone()
	{
		return new NNDHMCGLOCL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GNENCPBOAAP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMDMIFEDCHK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GNENCPBOAAP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NMDMIFEDCHK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NNDHMCGLOCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GNENCPBOAAP != null)
		{
			if (GNENCPBOAAP == null)
			{
				NMDMIFEDCHK = new MKBLPBHKKOK.CFGNNNFCJLL.OLODDNJKKEK();
			}
			NMDMIFEDCHK.MergeFrom(FAGMGGJEEDO.NMDMIFEDCHK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NNDHMCGLOCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NMDMIFEDCHK, FAGMGGJEEDO.NMDMIFEDCHK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNDHMCGLOCL);
	}
}
