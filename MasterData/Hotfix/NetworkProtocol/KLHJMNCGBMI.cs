using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KLHJMNCGBMI : IMessage<KLHJMNCGBMI>, IMessage, IEquatable<KLHJMNCGBMI>, IDeepCloneable<KLHJMNCGBMI>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ICAAEFENACL
	{
		public enum BJGOHJAPDKG
		{
			[OriginalName("None")]
			None,
			[OriginalName("Unlock")]
			Unlock,
			[OriginalName("Received")]
			Received
		}
	}

	private static readonly MessageParser<KLHJMNCGBMI> MMNJJHHIGGP = new MessageParser<KLHJMNCGBMI>(() => new KLHJMNCGBMI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FADNLGGHGGN = 1;

	private ICAAEFENACL.BJGOHJAPDKG BELHPHEDMHH;

	public const int FMHCBPAMGJK = 2;

	private ICAAEFENACL.BJGOHJAPDKG JAIODHKKEJK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KLHJMNCGBMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICAAEFENACL.BJGOHJAPDKG KOIOODFPDLJ
	{
		get
		{
			return BELHPHEDMHH;
		}
		set
		{
			BELHPHEDMHH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICAAEFENACL.BJGOHJAPDKG JMFCMOJBHEO
	{
		get
		{
			return JAIODHKKEJK;
		}
		set
		{
			JAIODHKKEJK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KOIOODFPDLJ != ICAAEFENACL.BJGOHJAPDKG.None)
		{
			num ^= KOIOODFPDLJ.GetHashCode();
		}
		if (JMFCMOJBHEO != ICAAEFENACL.BJGOHJAPDKG.None)
		{
			num ^= JMFCMOJBHEO.GetHashCode();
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
		if (KOIOODFPDLJ != ICAAEFENACL.BJGOHJAPDKG.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KOIOODFPDLJ);
		}
		if (JMFCMOJBHEO != ICAAEFENACL.BJGOHJAPDKG.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JMFCMOJBHEO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLHJMNCGBMI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KLHJMNCGBMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KOIOODFPDLJ != FAGMGGJEEDO.KOIOODFPDLJ)
		{
			return false;
		}
		if (JMFCMOJBHEO != FAGMGGJEEDO.JMFCMOJBHEO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KOIOODFPDLJ != ICAAEFENACL.BJGOHJAPDKG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KOIOODFPDLJ);
		}
		if (JMFCMOJBHEO != ICAAEFENACL.BJGOHJAPDKG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JMFCMOJBHEO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KLHJMNCGBMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KOIOODFPDLJ != ICAAEFENACL.BJGOHJAPDKG.None)
			{
				KOIOODFPDLJ = FAGMGGJEEDO.KOIOODFPDLJ;
			}
			if (FAGMGGJEEDO.JMFCMOJBHEO != ICAAEFENACL.BJGOHJAPDKG.None)
			{
				JMFCMOJBHEO = FAGMGGJEEDO.JMFCMOJBHEO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				KOIOODFPDLJ = (ICAAEFENACL.BJGOHJAPDKG)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				JMFCMOJBHEO = (ICAAEFENACL.BJGOHJAPDKG)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLHJMNCGBMI()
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
	public KLHJMNCGBMI(KLHJMNCGBMI FAGMGGJEEDO)
		: this()
	{
		BELHPHEDMHH = FAGMGGJEEDO.BELHPHEDMHH;
		JAIODHKKEJK = FAGMGGJEEDO.JAIODHKKEJK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLHJMNCGBMI Clone()
	{
		return new KLHJMNCGBMI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
