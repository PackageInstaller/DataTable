using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DJMNMHIKDGE : IMessage<DJMNMHIKDGE>, IMessage, IEquatable<DJMNMHIKDGE>, IDeepCloneable<DJMNMHIKDGE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DJMNMHIKDGE> MMNJJHHIGGP = new MessageParser<DJMNMHIKDGE>(() => new DJMNMHIKDGE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOEJANCIAAE = 1;

	private HLDACAIIHBP JCBELJILGAD;

	public const int COPPCPLECKF = 2;

	private MHFIKIPKGJJ IHPEBMFCJKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DJMNMHIKDGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(95);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLDACAIIHBP KFADGNCMBGM
	{
		get
		{
			return JCBELJILGAD;
		}
		set
		{
			JCBELJILGAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHFIKIPKGJJ ACKBJCHJADL
	{
		get
		{
			return IHPEBMFCJKG;
		}
		set
		{
			IHPEBMFCJKG = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (JCBELJILGAD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KFADGNCMBGM);
		}
		if (IHPEBMFCJKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACKBJCHJADL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJMNMHIKDGE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJMNMHIKDGE(DJMNMHIKDGE FAGMGGJEEDO)
		: this()
	{
		JCBELJILGAD = ((FAGMGGJEEDO.JCBELJILGAD != null) ? FAGMGGJEEDO.JCBELJILGAD.Clone() : null);
		IHPEBMFCJKG = ((FAGMGGJEEDO.IHPEBMFCJKG != null) ? FAGMGGJEEDO.IHPEBMFCJKG.Clone() : null);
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
				if (JCBELJILGAD == null)
				{
					KFADGNCMBGM = new HLDACAIIHBP();
				}
				NJLELAOLJLP.ReadMessage(KFADGNCMBGM);
				break;
			case 18u:
				if (IHPEBMFCJKG == null)
				{
					ACKBJCHJADL = new MHFIKIPKGJJ();
				}
				NJLELAOLJLP.ReadMessage(ACKBJCHJADL);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJMNMHIKDGE()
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
	public DJMNMHIKDGE Clone()
	{
		return new DJMNMHIKDGE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JCBELJILGAD != null)
		{
			num ^= KFADGNCMBGM.GetHashCode();
		}
		if (IHPEBMFCJKG != null)
		{
			num ^= ACKBJCHJADL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJMNMHIKDGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KFADGNCMBGM, FAGMGGJEEDO.KFADGNCMBGM))
		{
			return false;
		}
		if (!object.Equals(ACKBJCHJADL, FAGMGGJEEDO.ACKBJCHJADL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DJMNMHIKDGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JCBELJILGAD != null)
		{
			if (JCBELJILGAD == null)
			{
				KFADGNCMBGM = new HLDACAIIHBP();
			}
			KFADGNCMBGM.MergeFrom(FAGMGGJEEDO.KFADGNCMBGM);
		}
		if (FAGMGGJEEDO.IHPEBMFCJKG != null)
		{
			if (IHPEBMFCJKG == null)
			{
				ACKBJCHJADL = new MHFIKIPKGJJ();
			}
			ACKBJCHJADL.MergeFrom(FAGMGGJEEDO.ACKBJCHJADL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26077u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JCBELJILGAD != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KFADGNCMBGM);
		}
		if (IHPEBMFCJKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ACKBJCHJADL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
