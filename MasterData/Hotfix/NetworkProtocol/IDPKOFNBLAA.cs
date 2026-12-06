using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDPKOFNBLAA : IMessage<IDPKOFNBLAA>, IMessage, IEquatable<IDPKOFNBLAA>, IDeepCloneable<IDPKOFNBLAA>, IBufferMessage
{
	private static readonly MessageParser<IDPKOFNBLAA> MMNJJHHIGGP = new MessageParser<IDPKOFNBLAA>(() => new IDPKOFNBLAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLDHJHLDPFG = 1;

	private PODCMCLBMIA KILHIIKFJIE;

	public const int KAJMNJEKBOG = 2;

	private PODCMCLBMIA LMIECCLAINK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IDPKOFNBLAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BarrackReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PODCMCLBMIA CPFILCALLPE
	{
		get
		{
			return KILHIIKFJIE;
		}
		set
		{
			KILHIIKFJIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PODCMCLBMIA KMIDLCDHJOJ
	{
		get
		{
			return LMIECCLAINK;
		}
		set
		{
			LMIECCLAINK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KILHIIKFJIE != null)
		{
			num ^= CPFILCALLPE.GetHashCode();
		}
		if (LMIECCLAINK != null)
		{
			num ^= KMIDLCDHJOJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KILHIIKFJIE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CPFILCALLPE);
		}
		if (LMIECCLAINK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMIDLCDHJOJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDPKOFNBLAA Clone()
	{
		return new IDPKOFNBLAA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDPKOFNBLAA()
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
				if (KILHIIKFJIE == null)
				{
					CPFILCALLPE = new PODCMCLBMIA();
				}
				NJLELAOLJLP.ReadMessage(CPFILCALLPE);
				break;
			case 18u:
				if (LMIECCLAINK == null)
				{
					KMIDLCDHJOJ = new PODCMCLBMIA();
				}
				NJLELAOLJLP.ReadMessage(KMIDLCDHJOJ);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDPKOFNBLAA(IDPKOFNBLAA FAGMGGJEEDO)
		: this()
	{
		KILHIIKFJIE = ((FAGMGGJEEDO.KILHIIKFJIE != null) ? FAGMGGJEEDO.KILHIIKFJIE.Clone() : null);
		LMIECCLAINK = ((FAGMGGJEEDO.LMIECCLAINK != null) ? FAGMGGJEEDO.LMIECCLAINK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDPKOFNBLAA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KILHIIKFJIE != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(CPFILCALLPE);
		}
		if (LMIECCLAINK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KMIDLCDHJOJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IDPKOFNBLAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(CPFILCALLPE, FAGMGGJEEDO.CPFILCALLPE))
		{
			return false;
		}
		if (!object.Equals(KMIDLCDHJOJ, FAGMGGJEEDO.KMIDLCDHJOJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IDPKOFNBLAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KILHIIKFJIE != null)
		{
			if (KILHIIKFJIE == null)
			{
				CPFILCALLPE = new PODCMCLBMIA();
			}
			CPFILCALLPE.MergeFrom(FAGMGGJEEDO.CPFILCALLPE);
		}
		if (FAGMGGJEEDO.LMIECCLAINK != null)
		{
			if (LMIECCLAINK == null)
			{
				KMIDLCDHJOJ = new PODCMCLBMIA();
			}
			KMIDLCDHJOJ.MergeFrom(FAGMGGJEEDO.KMIDLCDHJOJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
