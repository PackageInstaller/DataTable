using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EOKKFBANODA : IMessage<EOKKFBANODA>, IMessage, IEquatable<EOKKFBANODA>, IDeepCloneable<EOKKFBANODA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EOKKFBANODA> MMNJJHHIGGP = new MessageParser<EOKKFBANODA>(() => new EOKKFBANODA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NEIGEBILLPF = 1;

	private JBMCOJOIJKO.FNFAPNNDOMG.JKLEEFFGAGM NMLPGGDCAFJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EOKKFBANODA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RichmanReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBMCOJOIJKO.FNFAPNNDOMG.JKLEEFFGAGM ALGOJEBBBGM
	{
		get
		{
			return NMLPGGDCAFJ;
		}
		set
		{
			NMLPGGDCAFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EOKKFBANODA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ALGOJEBBBGM, FAGMGGJEEDO.ALGOJEBBBGM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOKKFBANODA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EOKKFBANODA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NMLPGGDCAFJ != null)
		{
			if (NMLPGGDCAFJ == null)
			{
				ALGOJEBBBGM = new JBMCOJOIJKO.FNFAPNNDOMG.JKLEEFFGAGM();
			}
			ALGOJEBBBGM.MergeFrom(FAGMGGJEEDO.ALGOJEBBBGM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOKKFBANODA Clone()
	{
		return new EOKKFBANODA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOKKFBANODA()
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
		return 23011u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NMLPGGDCAFJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ALGOJEBBBGM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NMLPGGDCAFJ != null)
		{
			num ^= ALGOJEBBBGM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NMLPGGDCAFJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ALGOJEBBBGM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOKKFBANODA(EOKKFBANODA FAGMGGJEEDO)
		: this()
	{
		NMLPGGDCAFJ = ((FAGMGGJEEDO.NMLPGGDCAFJ != null) ? FAGMGGJEEDO.NMLPGGDCAFJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (NMLPGGDCAFJ == null)
			{
				ALGOJEBBBGM = new JBMCOJOIJKO.FNFAPNNDOMG.JKLEEFFGAGM();
			}
			NJLELAOLJLP.ReadMessage(ALGOJEBBBGM);
		}
	}
}
